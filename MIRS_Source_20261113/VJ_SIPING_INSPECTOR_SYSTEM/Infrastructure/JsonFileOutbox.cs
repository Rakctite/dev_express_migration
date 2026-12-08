using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Nodes;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Durable queue contract: local SAVE, oldest-item delivery, retry updates and terminal archives.
public interface IOutboxRepository
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
    Task<bool> EnqueueAsync(InspectionResult result, CancellationToken cancellationToken = default,
        bool rejectConsecutiveAutoDuplicate = false);
    Task<QueuedInspection?> GetNextAsync(CancellationToken cancellationToken = default);
    Task UpdateAsync(QueuedInspection item, CancellationToken cancellationToken = default);
    Task CompleteAsync(QueuedInspection item, CancellationToken cancellationToken = default);
    OutboxCounts Counts { get; }
}

// File-backed queue with atomic writes and a process lock; no external database is required.
public sealed class JsonFileOutbox : IOutboxRepository, IDisposable
{
    private readonly string _root;
    private readonly ShiftProductionStore? _production;
    private string Pending => Path.Combine(_root, "Pending");
    private string Failed => Path.Combine(_root, "Failed");
    private string Sent => Path.Combine(_root, "Sent");
    private string LastSavePath => Path.Combine(_root, "last-save.json");
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly Dictionary<Guid, QueuedInspection> _pending = [];
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };
    private FileStream? _processLock;
    private bool _initialized;
    private long _sequence;
    private LastSave? _lastSave;
    private int _failedCount;
    private OutboxCounts _counts = new(0, 0);
    public OutboxCounts Counts => Volatile.Read(ref _counts);

    public JsonFileOutbox(string? root = null, ShiftProductionStore? production = null)
    {
        _root = root ?? AppPaths.Outbox;
        _production = production;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try { await InitializeCoreAsync(cancellationToken); }
        finally { _gate.Release(); }
    }

    private async Task InitializeCoreAsync(CancellationToken cancellationToken)
    {
        if (_initialized) return;
        Directory.CreateDirectory(Pending);
        Directory.CreateDirectory(Failed);
        Directory.CreateDirectory(Sent);
        // One owner per data folder, including other Windows sessions/processes.
        _processLock ??= new FileStream(Path.Combine(_root, "sender.lock"),
            FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        _lastSave = await ReadLastSaveAsync(cancellationToken);
        _sequence = _lastSave?.Sequence ?? 0;
        _pending.Clear();
        foreach (var temporaryPath in Directory.EnumerateFiles(Pending, "*.json.tmp"))
        {
            try
            {
                await ReadAsync(temporaryPath, cancellationToken);
                File.Move(temporaryPath, temporaryPath[..^4], true);
            }
            catch (Exception exception) when (IsInvalidData(exception))
            {
                Quarantine(temporaryPath, ExceptionText.English(exception));
            }
        }

        foreach (var path in Directory.EnumerateFiles(Pending, "*.json"))
        {
            try
            {
                var item = await ReadAsync(path, cancellationToken);
                // Legacy records acquire an immutable write snapshot before sending.
                await WriteAtomicAsync(path, item, cancellationToken);
                _pending.Add(item.Inspection.EventId, item);
                if (item.Sequence > _sequence || _lastSave is null)
                {
                    _sequence = item.Sequence;
                    _lastSave = LastSave.From(item.Inspection, item.Sequence);
                }
                await TryRecordProductionAsync(item, cancellationToken);
            }
            catch (Exception exception) when (IsInvalidData(exception))
            {
                Quarantine(path, ExceptionText.English(exception));
            }
        }
        _failedCount = Directory.EnumerateFiles(Failed, "*.json").Count();
        _initialized = true;
        RefreshCounts();
    }

    public async Task<bool> EnqueueAsync(InspectionResult result, CancellationToken cancellationToken = default,
        bool rejectConsecutiveAutoDuplicate = false)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            await InitializeCoreAsync(cancellationToken);
            if (_pending.ContainsKey(result.EventId) || File.Exists(Path.Combine(Sent, FileName(result.EventId))) ||
                File.Exists(Path.Combine(Failed, FileName(result.EventId)))) return true;

            var item = CreateItem(result);
            var key = AutoSaveKey.From(item.Inspection);
            if (rejectConsecutiveAutoDuplicate && key is not null && key == _lastSave?.AutoKey)
                return false;

            item = item with
            {
                Sequence = Math.Max(DateTime.UtcNow.Ticks, _sequence + 1),
                ProductionPeriod = _production?.GetPeriod(result.CreatedAt)
            };
            await WriteAtomicAsync(GetPendingPath(result.EventId), item, cancellationToken);
            _sequence = item.Sequence;
            _lastSave = new LastSave(item.Sequence, key);
            _pending.Add(result.EventId, item);
            RefreshCounts();
            await TryRecordProductionAsync(item, cancellationToken);
            return true;
        }
        finally { _gate.Release(); }
    }

    public async Task<QueuedInspection?> GetNextAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            await InitializeCoreAsync(cancellationToken);
            var next = _pending.Values.OrderBy(item => item.Sequence).ThenBy(item => item.Inspection.EventId).FirstOrDefault();
            // Keep the original SAVE snapshot until the independent production record is durable.
            if (next is { ProductionPeriod: { } period } && _production is not null)
                await _production.RecordAsync(period, next.Inspection, cancellationToken);
            return next;
        }
        finally { _gate.Release(); }
    }

    private async Task TryRecordProductionAsync(QueuedInspection item, CancellationToken cancellationToken)
    {
        if (_production is null || item.ProductionPeriod is not { } period) return;
        try { await _production.RecordAsync(period, item.Inspection, cancellationToken); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            // The committed outbox entry retains the SAVE for retry and reports storage errors through the sender.
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { }
    }

    public async Task UpdateAsync(QueuedInspection item, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            await WriteAtomicAsync(GetPendingPath(item.Inspection.EventId), item, cancellationToken);
            _pending[item.Inspection.EventId] = item;
            RefreshCounts();
        }
        finally { _gate.Release(); }
    }

    public async Task CompleteAsync(QueuedInspection item, CancellationToken cancellationToken = default)
    {
        if (!item.WriteConfirmed && !item.RequiresReview)
            throw new InvalidOperationException("Only confirmed or rejected writes can leave Pending.");
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var path = GetPendingPath(item.Inspection.EventId);
            if (item.WriteRejected)
            {
                // The sender persists and logs a rejection before asking the repository to remove it.
                if (!_pending.TryGetValue(item.Inspection.EventId, out var saved) || !saved.WriteRejected)
                    throw new InvalidOperationException("Persist the rejected write before removing it.");
            }
            else
            {
                // Persist the terminal state first. Archive errors must not repeat a confirmed Write.
                await WriteAtomicAsync(path, item, cancellationToken);
                _pending[item.Inspection.EventId] = item;
            }

            // Pending holds the latest key until that entry leaves the queue, even after a restart.
            if (_lastSave is { } lastSave && lastSave.Sequence == item.Sequence)
                await WriteAtomicAsync(LastSavePath, lastSave, cancellationToken);

            if (item.WriteRejected)
            {
                File.Delete(path);
            }
            else
            {
                File.Move(path, Path.Combine(item.WriteConfirmed ? Sent : Failed, FileName(item.Inspection.EventId)), true);
                if (!item.WriteConfirmed) _failedCount++;
            }
            _pending.Remove(item.Inspection.EventId);
            RefreshCounts();
        }
        finally { _gate.Release(); }
    }

    private QueuedInspection CreateItem(InspectionResult result)
    {
        // Freeze canonical selections/destination at SAVE; the sender finalizes missing Manual times before Write.
        result = result with { IssueCodes = result.IssueCodes.ToArray() };
        try
        {
            result = InspectionProtocol.Normalize(result);
            return new QueuedInspection
            {
                Inspection = result,
                Sequence = result.CreatedAt.UtcTicks,
                EnqueuedAt = result.CreatedAt,
                Write = new(result.EventId, OpcUaNodeIdBuilder.Build(result.LineNumber, result.MachineNumber, result.Robot),
                    OpcUaPayloadBuilder.Build(result))
            };
        }
        catch (Exception exception) when (IsInvalidData(exception))
        {
            return new QueuedInspection
            {
                Inspection = result,
                Sequence = result.CreatedAt.UtcTicks,
                EnqueuedAt = result.CreatedAt,
                Write = new(result.EventId, string.Empty, []),
                RequiresReview = true,
                LastMessage = ExceptionText.English(exception)
            };
        }
    }

    private async Task<QueuedInspection> ReadAsync(string path, CancellationToken cancellationToken)
    {
        var json = await File.ReadAllTextAsync(path, cancellationToken);
        using var document = JsonDocument.Parse(json);
        var isEnvelope = document.RootElement.EnumerateObject().Any(p => p.Name.Equals("Inspection", StringComparison.OrdinalIgnoreCase));
        if (!isEnvelope)
        {
            // Early MIRS versions did not persist these RFID fields. Missing values remain NA.
            var legacy = JsonNode.Parse(json)!.AsObject();
            foreach (var name in new[] { "LastId", "Season", "Count", "ColorCode", "InDate", "OutDate" })
                if (!legacy.Any(p => p.Key.Equals(name, StringComparison.OrdinalIgnoreCase))) legacy[name] = "NA";
            json = legacy.ToJsonString();
        }
        var item = isEnvelope
            ? JsonSerializer.Deserialize<QueuedInspection>(json, _jsonOptions) ?? throw new InvalidDataException("Empty queue entry.")
            : CreateItem(JsonSerializer.Deserialize<InspectionResult>(json, _jsonOptions) ?? throw new InvalidDataException("Empty inspection."));
        var expectedName = FileName(item.Inspection.EventId);
        if (!Path.GetFileName(path).Equals(expectedName, StringComparison.OrdinalIgnoreCase) &&
            !Path.GetFileName(path).Equals(expectedName + ".tmp", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Queue filename and EventId do not match.");
        if (item.Version != 1 || item.Write.EventId != item.Inspection.EventId)
            throw new InvalidDataException("Invalid queue version or write EventId.");
        if (item.Write.Payload is null || (!item.RequiresReview && item.Write.Payload.Length != 16))
            throw new InvalidDataException("Invalid queue payload. Expected exactly 16 items.");
        return item;
    }

    private async Task<LastSave?> ReadLastSaveAsync(CancellationToken cancellationToken)
    {
        if (File.Exists(LastSavePath))
        {
            await using var stream = File.OpenRead(LastSavePath);
            return await JsonSerializer.DeserializeAsync<LastSave>(stream, _jsonOptions, cancellationToken);
        }

        // Existing installations can recover the last save from the production journal on upgrade.
        try
        {
            if (_production is not null && await _production.GetLatestInspectionAsync(cancellationToken) is { } inspection)
                return LastSave.From(inspection, inspection.CreatedAt.UtcTicks);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            // A legacy report can be unavailable independently of the durable queue.
        }
        return null;
    }

    private sealed record AutoSaveKey(string LastId, string Size, string Side)
    {
        public static AutoSaveKey? From(InspectionResult inspection) =>
            inspection.Mode == RunMode.Auto ? new(inspection.LastId, inspection.Size, inspection.Side) : null;
    }

    private sealed record LastSave(long Sequence, AutoSaveKey? AutoKey)
    {
        public static LastSave From(InspectionResult inspection, long sequence) => new(sequence, AutoSaveKey.From(inspection));
    }

    private async Task WriteAtomicAsync<T>(string path, T item, CancellationToken cancellationToken)
    {
        var temporaryPath = path + ".tmp";
        await using (var stream = new FileStream(temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None,
                         4096, FileOptions.Asynchronous | FileOptions.WriteThrough))
        {
            await JsonSerializer.SerializeAsync(stream, item, _jsonOptions, cancellationToken);
            await stream.FlushAsync(cancellationToken);
            stream.Flush(flushToDisk: true);
        }
        File.Move(temporaryPath, path, true);
    }

    private void Quarantine(string path, string reason)
    {
        // Keep unreadable records for support instead of silently losing inspection data.
        var destination = Path.Combine(Failed, $"corrupt_{Guid.NewGuid():N}.json");
        File.Move(path, destination);
        File.WriteAllText(destination + ".error.txt", reason);
    }

    private static bool IsInvalidData(Exception exception) =>
        exception is JsonException or InvalidDataException or ArgumentException or NullReferenceException or InvalidOperationException;
    private void RefreshCounts() => Volatile.Write(ref _counts, new(_pending.Count, _failedCount));
    private static string FileName(Guid id) => $"{id:N}.json";
    private string GetPendingPath(Guid id) => Path.Combine(Pending, FileName(id));
    public void Dispose() { _processLock?.Dispose(); _gate.Dispose(); }
}
