using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Application;

// Current station telemetry only: no persisted backlog and no inspection/SAVE dependency.
public sealed class StationStatusReporter : IAsyncDisposable
{
    public static readonly TimeSpan Interval = TimeSpan.FromSeconds(2);
    private readonly AppSettings _settings;
    private readonly IRfidReader _reader;
    private readonly IStationStatusPublisher _publisher;
    private readonly Func<bool> _networkAvailable;
    private readonly CsvLogService? _logger;
    private readonly TimeProvider _time;
    private readonly CancellationTokenSource _stop = new();
    private readonly SemaphoreSlim _gate = new(1, 1);
    private Task? _loop;
    private int _rfidState = (int)RfidReaderState.Off;
    private int _invalidTag;
    private RfidTagData? _lastTag;
    private ushort _nextHeartbeat;
    private int _maintenanceCallPending;
    private string? _lastLogKey;
    private long _lastLogTimestamp;
    private int _suppressed;
    private int _disposed;

    public StationStatusReporter(AppSettings settings, IRfidReader reader, IStationStatusPublisher publisher,
        Func<bool> networkAvailable, CsvLogService? logger = null, TimeProvider? timeProvider = null)
    {
        _settings = settings;
        _reader = reader;
        _publisher = publisher;
        _networkAvailable = networkAvailable;
        _logger = logger;
        _time = timeProvider ?? TimeProvider.System;
        reader.StatusChanged += OnRfidStatus;
        reader.TagRead += OnTagRead;
        reader.TagRemoved += OnTagRemoved;
        if (reader is IRfidTagValidationSource validation) validation.TagRejected += OnTagRejected;
    }

    public Task StartAsync()
    {
        ObjectDisposedException.ThrowIf(_disposed != 0, this);
        if (_loop is not null) throw new InvalidOperationException("The station status reporter is already running.");
        _loop = Task.Run(RunAsync);
        return Task.CompletedTask;
    }

    public void RequestMaintenance() => Interlocked.Exchange(ref _maintenanceCallPending, 1);

    private async Task RunAsync()
    {
        using var timer = new PeriodicTimer(Interval, _time);
        try
        {
            while (await timer.WaitForNextTickAsync(_stop.Token).ConfigureAwait(false))
            {
                try { await SendOnceAsync(_stop.Token).ConfigureAwait(false); }
                catch (OperationCanceledException) when (_stop.IsCancellationRequested) { break; }
                catch (Exception error)
                {
                    try { if (_logger is not null) await _logger.WriteSystemAsync("Warning", "StationStatusFailed", ExceptionText.English(error)).ConfigureAwait(false); }
                    catch { /* Monitoring must keep running when a log file is unavailable. */ }
                }
            }
        }
        catch (OperationCanceledException) when (_stop.IsCancellationRequested) { }
    }

    // Exposed for deterministic scheduling tests; the runtime loop invokes this once per timer tick.
    public async Task<PublishResult> SendOnceAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed != 0, this);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _stop.Token);
        var token = linked.Token;
        await _gate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            if (!_settings.OpcUa.Enabled)
                return new(false, "OPC UA is disabled; station reporting is paused.", PublishFailureKind.Configuration);
            var heartbeat = _nextHeartbeat;
            _nextHeartbeat = (ushort)(1 - _nextHeartbeat);
            bool network;
            try { network = _networkAvailable(); } catch { network = false; }
            var tag = Volatile.Read(ref _lastTag);
            // RFID OFF is expected in MANUAL. AUTO requires a ready reader and valid registered tag data, if present.
            var rfid = _settings.RunMode == RunMode.Manual ||
                _settings.Rfid.Enabled && (RfidReaderState)Volatile.Read(ref _rfidState) == RfidReaderState.Ready &&
                Volatile.Read(ref _invalidTag) == 0 && (tag is null || _settings.InspectionOptions.TryValidateTag(tag, out _));
            PublishResult connection;
            try { connection = await _publisher.CheckConnectionAsync(token).ConfigureAwait(false); }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
            catch (Exception error) { connection = new(false, ExceptionText.English(error)); }
            var request = new StationStatusWriteRequest(_settings.WorkstationNumber,
                (ushort)(network && rfid && connection.Success ? 1 : 3), heartbeat);
            PublishResult result;
            try
            {
                request.Validate();
                // Keep one pending call until a connected report can attempt to write it.
                if (connection.Success && Interlocked.Exchange(ref _maintenanceCallPending, 0) != 0)
                    request = request with { Status = StationStatusWriteRequest.MaintenanceCallStatus };
                // Both endpoints unavailable: wait for the next tick rather than attempting a second connection now.
                result = connection.Success
                    ? await _publisher.PublishStationStatusAsync(request, token).ConfigureAwait(false) : connection;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
            catch (Exception error) { result = new(false, ExceptionText.English(error)); }
            await LogAsync(request, network, rfid, connection.Success, result).ConfigureAwait(false);
            return result;
        }
        finally { _gate.Release(); }
    }

    private async Task LogAsync(StationStatusWriteRequest request, bool network, bool rfid, bool opc, PublishResult result)
    {
        if (_logger is null) return;
        try
        {
            // Healthy toggles do not create a log row on every tick. Repeated failures are summarized each minute.
            var key = $"{request.TagPrefix}|{request.Status}|{network}|{rfid}|{opc}|{result.Success}|{result.FailureKind}|{result.StatusCode}|{result.EndpointStatusKey}";
            var now = _time.GetTimestamp();
            if (key == _lastLogKey && (result.Success || _time.GetElapsedTime(_lastLogTimestamp, now) < TimeSpan.FromMinutes(1)))
            {
                _suppressed++;
                return;
            }
            await _logger.WriteCommunicationAsync("OPC UA", "StationStatus", result.Success ? "Success" : "Failed",
                $"Node={request.StatusNodeId}, STATUS={request.Status}, Node={request.HeartbeatNodeId}, HEARTBEAT={request.Heartbeat}, Type=UInt16, " +
                $"NET={(network ? "OK" : "ERROR")}, RFID={(rfid ? "OK" : "ERROR")}, OPC={(opc ? "OK" : "ERROR")}, " +
                $"SuppressedSinceLastLog={_suppressed}; {result.Message}").ConfigureAwait(false);
            _lastLogKey = key;
            _lastLogTimestamp = now;
            _suppressed = 0;
        }
        catch { /* Telemetry writes must not depend on CSV availability. */ }
    }

    private void OnRfidStatus(object? sender, RfidStatusChangedEventArgs status) => Volatile.Write(ref _rfidState, (int)status.State);
    private void OnTagRead(object? sender, RfidTagData tag)
    {
        var valid = RfidTagData.TryParse(tag.RawText, out var parsed, out _);
        Volatile.Write(ref _lastTag, parsed);
        Volatile.Write(ref _invalidTag, valid ? 0 : 1);
    }
    private void OnTagRejected(object? sender, RfidTagRejectedEventArgs rejection) => Volatile.Write(ref _invalidTag, 1);
    private void OnTagRemoved(object? sender, EventArgs args)
    {
        Volatile.Write(ref _lastTag, null);
        Volatile.Write(ref _invalidTag, 0);
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
        _reader.StatusChanged -= OnRfidStatus;
        _reader.TagRead -= OnTagRead;
        _reader.TagRemoved -= OnTagRemoved;
        if (_reader is IRfidTagValidationSource validation) validation.TagRejected -= OnTagRejected;
        await _stop.CancelAsync().ConfigureAwait(false);
        if (_loop is not null) await _loop.ConfigureAwait(false);
        await _gate.WaitAsync().ConfigureAwait(false);
        _gate.Release();
        _gate.Dispose();
        _stop.Dispose();
    }
}
