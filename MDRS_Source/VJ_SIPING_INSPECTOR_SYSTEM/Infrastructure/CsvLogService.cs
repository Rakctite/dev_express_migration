using System.Text;
using System.Globalization;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Daily UTF-8 CSV audit logs; Timeline mirrors user, inspection, system and communication events.
public sealed class CsvLogService : IDisposable
{
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private readonly TimeProvider _time;
    private readonly string _logsRoot;
    public event Action? DailyLogFileCreated;

    public CsvLogService(TimeProvider? timeProvider = null, string? root = null)
    {
        _time = timeProvider ?? TimeProvider.System;
        _logsRoot = Path.Combine(Path.GetFullPath(root ?? AppPaths.Root), "Logs");
    }

    public async Task WriteSystemAsync(
        string level,
        string eventName,
        string message,
        CancellationToken cancellationToken = default)
    {
        var loggedAt = _time.GetLocalNow();
        var path = Path.Combine(_logsRoot, "System", $"system_{loggedAt:yyyy-MM-dd}.csv");
        await AppendAsync(
            path,
            ["Timestamp", "Level", "Event", "Message"],
            [loggedAt.ToString("O"), level, eventName, message],
            cancellationToken);
        await WriteTimelineCoreAsync(
            loggedAt,
            "SYSTEM",
            eventName,
            level.ToUpperInvariant(),
            string.Empty,
            message,
            cancellationToken);
    }

    public async Task WriteInspectionAsync(
        InspectionResult result,
        string status,
        CancellationToken cancellationToken = default)
    {
        var issueCodes = result.IssueCodes
            .Take(3)
            .Select(code => code.ToString("D2", CultureInfo.InvariantCulture))
            .ToArray();
        string[] headers =
        [
            "LastId", "Season", "Model", "Size", "Side", "LineNumber", "MachineNumber", "Robot",
            "Count", "ColorCode", "InDate", "OutDate", "WorkstationId", "IssueCode1", "IssueCode2", "IssueCode3",
            "Timestamp", "EventId", "Status", "Mode", "RawRfid"
        ];
        var loggedAt = _time.GetLocalNow();
        var basePath = Path.Combine(_logsRoot, "Inspection", $"inspection_{loggedAt:yyyy-MM-dd}.csv");
        var path = ResolveSchemaCompatiblePath(basePath, headers);
        await AppendAsync(
            path,
            headers,
            [
                result.LastId, result.Season, result.Model, result.Size, result.Side,
                result.LineNumber, result.MachineNumber, result.Robot, result.Count, result.ColorCode,
                result.InDate, result.OutDate, result.WorkstationNumber,
                issueCodes.ElementAtOrDefault(0) ?? "NA",
                issueCodes.ElementAtOrDefault(1) ?? "NA",
                issueCodes.ElementAtOrDefault(2) ?? "NA",
                result.CreatedAt.ToString("O"), result.EventId.ToString(), status, result.Mode.ToString(),
                result.RawRfid ?? string.Empty
            ],
            cancellationToken);
        await WriteTimelineCoreAsync(
            loggedAt,
            "INSPECTION",
            "SAVE",
            status.ToUpperInvariant(),
            result.EventId.ToString(),
            BuildInspectionDetails(result),
            cancellationToken);
    }

    private static string ResolveSchemaCompatiblePath(
        string basePath,
        IReadOnlyList<string> headers)
    {
        // A schema change starts a versioned file instead of mixing incompatible CSV columns.
        var expectedHeader = string.Join(',', headers.Select(Escape));
        if (HasCompatibleHeader(basePath, expectedHeader))
        {
            return basePath;
        }

        var directory = Path.GetDirectoryName(basePath)!;
        var fileName = Path.GetFileNameWithoutExtension(basePath);
        var extension = Path.GetExtension(basePath);
        for (var version = 2; ; version++)
        {
            var versionedPath = Path.Combine(directory, $"{fileName}_v{version}{extension}");
            if (HasCompatibleHeader(versionedPath, expectedHeader))
            {
                return versionedPath;
            }
        }
    }

    private static bool HasCompatibleHeader(string path, string expectedHeader)
    {
        if (!File.Exists(path) || new FileInfo(path).Length == 0)
        {
            return true;
        }

        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return string.Equals(reader.ReadLine(), expectedHeader, StringComparison.Ordinal);
    }

    public Task WriteCommunicationAsync(
        string target,
        string action,
        string result,
        string message,
        CancellationToken cancellationToken = default) =>
        WriteCommunicationAsync(target, action, result, message, null, cancellationToken);

    public async Task WriteCommunicationAsync(
        string target,
        string action,
        string result,
        string message,
        Guid? eventId,
        CancellationToken cancellationToken = default)
    {
        var loggedAt = _time.GetLocalNow();
        string[] headers = ["Timestamp", "EventId", "Target", "Action", "Result", "Message"];
        var basePath = Path.Combine(_logsRoot, "Communication", $"communication_{loggedAt:yyyy-MM-dd}.csv");
        var path = ResolveSchemaCompatiblePath(basePath, headers);
        await AppendAsync(
            path,
            headers,
            [loggedAt.ToString("O"), eventId?.ToString() ?? string.Empty, target, action, result, message],
            cancellationToken);
        await WriteTimelineCoreAsync(
            loggedAt,
            "COMMUNICATION",
            $"{target} {action}",
            result.ToUpperInvariant(),
            eventId?.ToString() ?? string.Empty,
            message,
            cancellationToken);
    }

    public async Task WriteButtonTouchAsync(
        ButtonTouchRecord record,
        CancellationToken cancellationToken = default)
    {
        var path = Path.Combine(_logsRoot, "OperatorActions", $"operator_actions_{_time.GetLocalNow():yyyy-MM-dd}.csv");
        string[] headers =
        [
            "Time", "WorkstationId", "Mode", "Group", "Button", "Progress", "Line", "Machine",
            "Robot", "Model", "Size", "Side", "Issues"
        ];
        string[] values =
        [
            record.TouchedAt.ToString("yyyy-MM-dd HH:mm:ss.fff zzz"), record.Workstation, record.Mode, record.Group,
            record.Button, $"STEP {record.ProgressBefore}", record.LineBefore, record.MachineBefore,
            record.RobotBefore, record.ModelBefore, record.SizeBefore, record.SideBefore,
            record.IssueCodesBefore
        ];

        try
        {
            path = ResolveSchemaCompatiblePath(path, headers);
            await AppendAsync(path, headers, values, cancellationToken);
        }
        catch (IOException)
        {
            var continuedPath = Path.Combine(
                _logsRoot, "OperatorActions",
                $"operator_actions_{_time.GetLocalNow():yyyy-MM-dd}_continued.csv");
            await AppendAsync(ResolveSchemaCompatiblePath(continuedPath, headers), headers, values, cancellationToken);
        }

        await WriteTimelineCoreAsync(
            record.TouchedAt,
            "USER",
            $"{record.Group} / {record.Button}",
            "TOUCHED",
            string.Empty,
            $"WorkstationId={record.Workstation}; Mode={record.Mode}; Progress={record.ProgressBefore}; " +
            $"Line={record.LineBefore}; Machine={record.MachineBefore}; Robot={record.RobotBefore}; " +
            $"Model={record.ModelBefore}; Size={record.SizeBefore}; Side={record.SideBefore}; " +
            $"Issues={record.IssueCodesBefore}",
            cancellationToken);
    }

    private Task WriteTimelineCoreAsync(
        DateTimeOffset timestamp,
        string category,
        string action,
        string result,
        string eventId,
        string details,
        CancellationToken cancellationToken)
    {
        var path = Path.Combine(_logsRoot, "Timeline", $"timeline_{timestamp:yyyy-MM-dd}.csv");
        return AppendAsync(
            path,
            ["Timestamp", "Category", "Action", "Result", "EventId", "Details"],
            [timestamp.ToString("O"), category, action, result, eventId, details],
            cancellationToken);
    }

    private static string BuildInspectionDetails(InspectionResult result)
    {
        var issueCodes = result.IssueCodes
            .Take(3)
            .Select(code => code.ToString("D2", CultureInfo.InvariantCulture))
            .Concat(Enumerable.Repeat("NA", 3))
            .Take(3);
        return $"Mode={result.Mode}; LastId={result.LastId}; Season={result.Season}; " +
               $"Model={result.Model}; Size={result.Size}; Side={result.Side}; " +
               $"Line={result.LineNumber}; Machine={result.MachineNumber}; Robot={result.Robot}; " +
               $"Count={result.Count}; Color={result.ColorCode}; InDate={result.InDate}; " +
               $"OutDate={result.OutDate}; WorkstationId={result.WorkstationNumber}; " +
               $"IssueCodes={string.Join('|', issueCodes)}";
    }

    private async Task AppendAsync(
        string path,
        IReadOnlyList<string> headers,
        IReadOnlyList<string> values,
        CancellationToken cancellationToken)
    {
        // Serialize writes from the UI and background services to preserve row ordering.
        var created = false;
        await _writeLock.WaitAsync(cancellationToken);
        try
        {
            if (!File.Exists(path) || new FileInfo(path).Length == 0)
            {
                await File.WriteAllTextAsync(
                    path,
                    string.Join(',', headers.Select(Escape)) + Environment.NewLine,
                    new UTF8Encoding(true),
                    cancellationToken);
                created = true;
            }

            await File.AppendAllTextAsync(
                path,
                string.Join(',', values.Select(Escape)) + Environment.NewLine,
                new UTF8Encoding(false),
                cancellationToken);
        }
        finally
        {
            _writeLock.Release();
            if (created)
            {
                try { DailyLogFileCreated?.Invoke(); }
                catch { /* Maintenance notification must not change the result of a log write. */ }
            }
        }
    }

    internal static string Escape(string value)
    {
        if (value.IndexOfAny([',', '"', '\r', '\n']) < 0)
        {
            return value;
        }

        return $"\"{value.Replace("\"", "\"\"")}\"";
    }

    public void Dispose() => _writeLock.Dispose();
}
