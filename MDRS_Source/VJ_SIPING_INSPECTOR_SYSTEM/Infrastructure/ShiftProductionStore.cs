using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.FileIO;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// A daily journal is the source of truth; the totals file is a small, readable copy of its counts.
public sealed class ShiftProductionStore(string root, Func<ShiftSchedule> getSchedule) : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetFullPath(root), "Production");
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly Dictionary<DateOnly, Day> _days = [];
    private long? _totalCount;
    private static readonly JsonSerializerOptions JsonOptions = new() { Converters = { new JsonStringEnumConverter() } };
    private static readonly string[] SaveColumns =
    [
        "EventId", "CreatedAt", "Shift", "Mode", "WorkstationId", "LineNumber", "MachineNumber", "Robot",
        "Model", "Size", "Side", "LastId", "Season", "Count", "ColorCode", "InTime", "OutTime",
        "IssueCode1", "IssueCode2", "IssueCode3", "RawRfid"
    ];

    public ShiftPeriod GetPeriod(DateTimeOffset localTime) => getSchedule().GetPeriod(localTime);

    public async Task<int> GetCountAsync(ShiftPeriod period, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try { return (await LoadDayAsync(period.ProductionDate, cancellationToken).ConfigureAwait(false)).Count(period.Shift); }
        finally { _gate.Release(); }
    }

    public async Task<ProductionDashboard> GetDashboardAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            // An edited counter reset can put early saves in the previous production folder.
            var previous = await LoadDayAsync(date.AddDays(-1), cancellationToken).ConfigureAwait(false);
            var current = await LoadDayAsync(date, cancellationToken).ConfigureAwait(false);
            return new(date, [.. previous.CopyDashboardSizes(date), .. current.CopyDashboardSizes(date)]);
        }
        finally { _gate.Release(); }
    }

    public async Task<long> GetTotalCountAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_totalCount is long cached) return cached;

            // Rebuild once from the durable journals. New saves update the cached count under the same gate.
            var total = 0L;
            foreach (var date in ReportDates(legacyOnly: false))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var day = await LoadDayAsync(date, cancellationToken).ConfigureAwait(false);
                total += day.Events.Count;
            }
            _totalCount = total;
            return total;
        }
        finally { _gate.Release(); }
    }

    public async Task<IReadOnlyList<string>> MigrateLegacyReportsAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            _totalCount = null;
            var warnings = new List<string>();
            foreach (var date in ReportDates(legacyOnly: true))
            {
                try
                {
                    var day = await LoadDayAsync(date, cancellationToken).ConfigureAwait(false);
                    await WriteSummaryIfDirtyAsync(date, day, cancellationToken).ConfigureAwait(false);
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
                {
                    warnings.Add($"Production report {date:yyyy-MM-dd} could not be migrated. {ExceptionText.English(error)}");
                }
            }
            return warnings;
        }
        finally { _gate.Release(); }
    }

    internal async Task<InspectionResult?> GetLatestInspectionAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            InspectionResult? latest = null;
            // A cutoff edit can put a newer save in the previous production day's journal.
            var journals = 0;
            foreach (var date in ReportDates(legacyOnly: false))
            {
                var day = await LoadDayAsync(date, cancellationToken).ConfigureAwait(false);
                if (day.Latest is not { } inspection) continue;
                if (latest is null || inspection.CreatedAt > latest.CreatedAt) latest = inspection;
                if (++journals == 2) break;
            }
            return latest;
        }
        finally { _gate.Release(); }
    }

    internal async Task RecordAsync(ShiftPeriod period, InspectionResult inspection, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var day = await LoadDayAsync(period.ProductionDate, cancellationToken).ConfigureAwait(false);
            if (!day.Events.Contains(inspection.EventId))
            {
                var directory = DayDirectory(period.ProductionDate);
                Directory.CreateDirectory(directory);
                var entry = new SavedInspection(period.Shift, inspection);
                var path = Path.Combine(directory, "saves.csv");
                try
                {
                    if (File.Exists(path))
                    {
                        await using var stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read,
                            4096, FileOptions.Asynchronous | FileOptions.WriteThrough);
                        await stream.WriteAsync(Encoding.UTF8.GetBytes(FormatSave(entry)), cancellationToken).ConfigureAwait(false);
                        stream.Flush(flushToDisk: true);
                    }
                    else await WriteCsvAsync(path, CsvLine(SaveColumns), [FormatSave(entry)], cancellationToken).ConfigureAwait(false);
                }
                catch
                {
                    // Reload next time so an interrupted append is either recovered or written once.
                    _days.Remove(period.ProductionDate);
                    _totalCount = null;
                    throw;
                }
                day.Add(entry);
                if (_totalCount.HasValue) _totalCount++;
                day.SummaryDirty = true;
            }
            await WriteSummaryIfDirtyAsync(period.ProductionDate, day, cancellationToken).ConfigureAwait(false);
        }
        finally { _gate.Release(); }
    }

    private async Task<Day> LoadDayAsync(DateOnly date, CancellationToken cancellationToken)
    {
        if (_days.TryGetValue(date, out var existing)) return existing;
        var directory = DayDirectory(date);
        var path = Path.Combine(directory, "saves.csv");
        var csv = await ReadIfPresentAsync(path, cancellationToken).ConfigureAwait(false);
        var entries = csv is null ? new List<SavedInspection>() : ReadCsv(path, csv);
        var day = new Day();
        foreach (var entry in entries) day.Add(entry);

        var existingCount = entries.Count;
        var legacy = await ReadIfPresentAsync(Path.Combine(directory, "saves.jsonl"), cancellationToken).ConfigureAwait(false);
        if (legacy is not null)
        {
            // Older builds can leave additional rows after CSV creation. Merge by the original SAVE ID.
            var committedLength = Array.LastIndexOf(legacy, (byte)'\n') + 1;
            using var stream = new MemoryStream(legacy, 0, committedLength);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            while (reader.ReadLine() is { } line)
            {
                if (line.Length == 0) continue;
                var entry = JsonSerializer.Deserialize<SavedInspection>(line, JsonOptions);
                if (entry is not { Shift: 1 or 2, Inspection: not null }) throw new InvalidDataException("Invalid legacy shift save record.");
                if (day.Add(entry)) entries.Add(entry);
            }
        }
        if (entries.Count != existingCount)
        {
            await WriteCsvAsync(path, CsvLine(SaveColumns), entries.Select(FormatSave), cancellationToken).ConfigureAwait(false);
        }
        day.SummaryDirty = day.Events.Count > 0;
        if (_days.Count >= 3) _days.Remove(_days.Keys.Min());
        return _days[date] = day;
    }

    private static async Task<byte[]?> ReadIfPresentAsync(string path, CancellationToken cancellationToken)
    {
        try { return await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false); }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
    }

    private async Task WriteSummaryIfDirtyAsync(DateOnly date, Day day, CancellationToken cancellationToken)
    {
        if (!day.SummaryDirty) return;
        var row = CsvLine([ReportDate(date), FormatNumber(day.Shift1Total), FormatNumber(day.Shift2Total)]);
        await WriteCsvAsync(Path.Combine(DayDirectory(date), "totals.csv"), CsvLine(["ProductionDate", "Shift1Total", "Shift2Total"]),
            [row], cancellationToken).ConfigureAwait(false);
        day.SummaryDirty = false;
    }

    private static async Task WriteCsvAsync(string path, string header, IEnumerable<string> rows, CancellationToken cancellationToken)
    {
        var temporary = path + ".tmp";
        await using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None,
                         4096, FileOptions.Asynchronous | FileOptions.WriteThrough))
        {
            // Write the BOM once so spreadsheet applications detect UTF-8.
            await using var writer = new StreamWriter(stream, new UTF8Encoding(true), leaveOpen: true);
            await writer.WriteAsync(header.AsMemory(), cancellationToken).ConfigureAwait(false);
            foreach (var row in rows) await writer.WriteAsync(row.AsMemory(), cancellationToken).ConfigureAwait(false);
            await writer.FlushAsync(cancellationToken).ConfigureAwait(false);
            stream.Flush(flushToDisk: true);
        }
        File.Move(temporary, path, overwrite: true);
    }

    private IEnumerable<DateOnly> ReportDates(bool legacyOnly)
    {
        if (!Directory.Exists(_root)) yield break;
        foreach (var folder in Directory.EnumerateDirectories(_root).OrderDescending(StringComparer.Ordinal))
        {
            if (DateOnly.TryParseExact(Path.GetFileName(folder), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) &&
                (File.Exists(Path.Combine(folder, "saves.jsonl")) || !legacyOnly && File.Exists(Path.Combine(folder, "saves.csv"))))
                yield return date;
        }
    }

    private static List<SavedInspection> ReadCsv(string path, byte[] bytes)
    {
        // Newlines inside quotes are part of the field. Only a complete, terminated record survives an interrupted append.
        var committedLength = 0;
        var quoted = false;
        for (var index = 0; index < bytes.Length; index++)
        {
            if (bytes[index] == '"') quoted = !quoted;
            else if (bytes[index] == '\n' && !quoted) committedLength = index + 1;
        }

        using var stream = new MemoryStream(bytes, 0, committedLength);
        using var parser = new TextFieldParser(stream, Encoding.UTF8, detectEncoding: true)
        {
            HasFieldsEnclosedInQuotes = true,
            TrimWhiteSpace = false
        };
        parser.SetDelimiters(",");
        var entries = new List<SavedInspection>();
        try
        {
            if (parser.ReadFields() is not { } header || !header.SequenceEqual(SaveColumns))
                throw new InvalidDataException("Invalid production CSV header.");
            while (parser.ReadFields() is { } row) entries.Add(ParseSave(row));
        }
        catch (Exception error) when (error is MalformedLineException or FormatException or OverflowException or ArgumentException)
        {
            throw new InvalidDataException("Invalid production CSV record.", error);
        }
        if (committedLength < bytes.Length)
        {
            using var file = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.Read);
            file.SetLength(committedLength);
            file.Flush(flushToDisk: true);
        }
        return entries;
    }

    private static SavedInspection ParseSave(string[] row)
    {
        if (row.Length != SaveColumns.Length ||
            !Guid.TryParse(row[0], out var eventId) ||
            !DateTimeOffset.TryParseExact(row[1], "O", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time) ||
            !int.TryParse(row[2], NumberStyles.None, CultureInfo.InvariantCulture, out var shift) || shift is not (1 or 2) ||
            !Enum.TryParse<RunMode>(row[3], out var mode) || mode is not (RunMode.Auto or RunMode.Manual))
            throw new InvalidDataException("Invalid production CSV record.");

        return new(shift, new InspectionResult
        {
            EventId = eventId, CreatedAt = time, Mode = mode, WorkstationNumber = row[4],
            LineNumber = row[5], MachineNumber = row[6], Robot = row[7], Model = row[8], Size = row[9], Side = row[10],
            LastId = row[11], Season = row[12], Count = row[13], ColorCode = row[14], InDate = row[15], OutDate = row[16],
            IssueCodes = row[17..20].Where(code => code != "NA")
                .Select(code => int.Parse(code, NumberStyles.None, CultureInfo.InvariantCulture)).ToArray(),
            RawRfid = row[20].Length == 0 ? null : Regex.Unescape(row[20])
        });
    }

    private static string FormatSave(SavedInspection entry)
    {
        var result = entry.Inspection;
        var codes = result.IssueCodes.Select(code => FormatNumber(code, "D2")).Concat(Enumerable.Repeat("NA", 3)).Take(3).ToArray();
        // Escape raw control characters so one SAVE always occupies one spreadsheet row.
        var raw = result.RawRfid?.Replace("\\", "\\\\").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\0", "\\u0000");
        return CsvLine(
        [
            result.EventId.ToString("D"), result.CreatedAt.ToString("O", CultureInfo.InvariantCulture), FormatNumber(entry.Shift),
            result.Mode.ToString(), result.WorkstationNumber, result.LineNumber, result.MachineNumber, result.Robot,
            result.Model, result.Size, result.Side, result.LastId, result.Season, result.Count, result.ColorCode,
            result.InDate, result.OutDate, codes[0], codes[1], codes[2], raw ?? string.Empty
        ]);
    }

    private static string CsvLine(string[] fields) => string.Join(',', fields.Select(CsvLogService.Escape)) + "\r\n";
    private static string FormatNumber(int value, string? format = null) => value.ToString(format, CultureInfo.InvariantCulture);
    private static string ReportDate(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    private string DayDirectory(DateOnly date) => Path.Combine(_root, ReportDate(date));

    private sealed record SavedInspection(int Shift, InspectionResult Inspection);

    private sealed class Day
    {
        private readonly Dictionary<(DateOnly Date, int Shift, string Model, string Size), DashboardCounts> _dashboard = [];
        public HashSet<Guid> Events { get; } = [];
        public int Shift1Total { get; private set; }
        public int Shift2Total { get; private set; }
        public InspectionResult? Latest { get; private set; }
        public bool SummaryDirty { get; set; }

        public bool Add(SavedInspection entry)
        {
            var inspection = entry.Inspection;
            if (!Events.Add(inspection.EventId)) return false;
            if (Latest is null || inspection.CreatedAt >= Latest.CreatedAt) Latest = inspection;
            if (entry.Shift == 1) Shift1Total++;
            else Shift2Total++;

            var shift = ProductionDashboard.GetShift(TimeOnly.FromDateTime(inspection.CreatedAt.DateTime));
            if (shift != 0)
            {
                var key = (DateOnly.FromDateTime(inspection.CreatedAt.DateTime), shift,
                    InspectionProtocol.ModelAlias(inspection.Model), InspectionProtocol.SizeAlias(inspection.Size));
                if (!_dashboard.TryGetValue(key, out var counts)) _dashboard[key] = counts = new();
                counts.Add(inspection);
            }
            return true;
        }

        public int Count(int shift) => shift == 1 ? Shift1Total : Shift2Total;

        public IEnumerable<ProductionSizeTotals> CopyDashboardSizes(DateOnly date) => _dashboard
            .Where(item => item.Key.Date == date)
            .Select(item => new ProductionSizeTotals(item.Key.Shift, item.Key.Model, item.Key.Size,
                item.Value.Count, item.Value.LeftCount, item.Value.RightCount, item.Value.Defective,
                new Dictionary<int, int>(item.Value.DefectCounts)));
    }

    private sealed class DashboardCounts
    {
        public int Count { get; private set; }
        public int LeftCount { get; private set; }
        public int RightCount { get; private set; }
        public int Defective { get; private set; }
        public Dictionary<int, int> DefectCounts { get; } = [];

        public void Add(InspectionResult inspection)
        {
            Count++;
            var side = InspectionProtocol.SideAlias(inspection.Side);
            if (side == "L_") LeftCount++;
            else if (side == "R_") RightCount++;
            var defects = inspection.IssueCodes.Where(code => code is >= 1 and <= 99).Distinct().ToArray();
            if (defects.Length != 0) Defective++;
            foreach (var code in defects) DefectCounts[code] = DefectCounts.GetValueOrDefault(code) + 1;
        }
    }

    public void Dispose() => _gate.Dispose();
}
