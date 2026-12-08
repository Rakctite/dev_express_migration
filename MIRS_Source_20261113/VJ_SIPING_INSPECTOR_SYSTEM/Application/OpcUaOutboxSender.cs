using System.Globalization;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Application;

// Thread-safe delivery progress read by the inspection screen.
public sealed record OutboxSenderStatus(string State, OutboxCounts Counts, DateTimeOffset? NextAttemptAt = null,
    string? WriteErrorCode = null, DateTimeOffset? WriteErrorUntil = null);

// Single FIFO worker for new and retried inspections; never send two items concurrently.
public sealed class OpcUaOutboxSender(
    IOutboxRepository outbox,
    IOpcUaPublisher publisher,
    CsvLogService logger,
    OpcUaSettings settings,
    TimeProvider? timeProvider = null) : IAsyncDisposable
{
    private static readonly TimeSpan WriteErrorDisplayTime = TimeSpan.FromSeconds(10);
    private readonly TimeProvider _time = timeProvider ?? TimeProvider.System;
    private readonly SemaphoreSlim _sendGate = new(1, 1);
    private readonly CancellationTokenSource _stop = new();
    private Task? _loop;
    private DateTimeOffset _nextSendAt;
    private QueuedInspection? _terminalItem;
    private long _inspectionResultVersion;
    private PublishResult? _lastInspectionResult;
    private int _lineMachineWarning;
    private readonly object _inspectionResultLock = new();
    private OutboxSenderStatus _status = new("STARTING", new(0, 0));
    public OutboxSenderStatus Status
    {
        get
        {
            var status = Volatile.Read(ref _status);
            return status with
            {
                Counts = outbox.Counts,
                WriteErrorCode = status.WriteErrorUntil > _time.GetUtcNow() ? status.WriteErrorCode : null
            };
        }
    }

    public PublishResult? LastInspectionResult
    {
        get { lock (_inspectionResultLock) return _lastInspectionResult; }
    }

    public bool HasLineMachineWarning => Volatile.Read(ref _lineMachineWarning) != 0;

    public void AcknowledgeLineMachineWarning() => Interlocked.Exchange(ref _lineMachineWarning, 0);

    public void ResetInspectionResult()
    {
        lock (_inspectionResultLock)
        {
            _inspectionResultVersion++;
            _lastInspectionResult = null;
        }
    }

    public Task ResetInspectionConnectionsAsync(CancellationToken cancellationToken) =>
        publisher is OpcUaParallelInspectionPublisher parallel
            ? parallel.ResetConnectionsAsync(cancellationToken)
            : Task.CompletedTask;

    private void ReportInspectionResult(long version, PublishResult result)
    {
        lock (_inspectionResultLock)
            if (version == _inspectionResultVersion) _lastInspectionResult = result;
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (_loop is not null) throw new InvalidOperationException("The OPC UA sender is already running.");
        await outbox.InitializeAsync(cancellationToken).ConfigureAwait(false);
        _nextSendAt = _time.GetUtcNow() + settings.SendInterval;
        await LogAsync("Queue", "Resumed", $"Pending={outbox.Counts.Pending}, Failed={outbox.Counts.Failed}.", null);
        _loop = Task.Run(RunAsync);
    }

    private async Task RunAsync()
    {
        try
        {
            while (!_stop.IsCancellationRequested)
            {
                try { await ProcessNextAsync(_stop.Token).ConfigureAwait(false); }
                catch (OperationCanceledException) when (_stop.IsCancellationRequested) { break; }
                catch (Exception exception)
                {
                    SetStatus("STORAGE ERROR", _time.GetUtcNow().AddSeconds(5));
                    await LogAsync("Queue", "Error", ExceptionText.English(exception), null);
                    await Task.Delay(TimeSpan.FromSeconds(5), _time, _stop.Token).ConfigureAwait(false);
                }
                await Task.Delay(TimeSpan.FromMilliseconds(250), _time, _stop.Token).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) when (_stop.IsCancellationRequested) { }
        finally { SetStatus("STOPPED"); }
    }

    // One attempt only. All callers, including newly saved inspections, share this gate and cadence.
    public async Task ProcessNextAsync(CancellationToken cancellationToken = default)
    {
        await _sendGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var item = _terminalItem ?? await outbox.GetNextAsync(cancellationToken).ConfigureAwait(false);
            if (item is null) { SetStatus("UP TO DATE"); return; }
            if (item.WriteConfirmed || item.RequiresReview)
            {
                _terminalItem = item;
                await FinishAsync(item, cancellationToken).ConfigureAwait(false);
                return;
            }
            if (!settings.Enabled) { SetStatus("PAUSED - OPC OFF"); return; }
            // Respect both the oldest item's retry time and the gap after the previous attempt.
            var dueAt = item.NextAttemptAt > _nextSendAt ? item.NextAttemptAt.Value : _nextSendAt;
            if (_time.GetUtcNow() < dueAt)
            {
                SetStatus(item.Attempts > 0 ? "AUTO RETRY" : "WAITING", dueAt);
                return;
            }

            var attemptedAt = _time.GetUtcNow();
            item = FillManualTransmissionTimes(item, attemptedAt);
            item = item with
            {
                Attempts = item.Attempts + 1,
                LastAttemptAt = attemptedAt,
                NextAttemptAt = attemptedAt + settings.RetryDelay(item.Attempts + 1)
            };
            try
            {
                var write = OpcUaPayloadBuilder.NormalizeRequest(item.Write, item.Inspection.Mode);
                var values = write.Payload;
                item = item with
                {
                    Write = write,
                    Inspection = item.Inspection with
                    {
                        LastId = values[0], Season = values[1], Model = values[2], Size = values[3], Side = values[4],
                        LineNumber = values[5], MachineNumber = values[6], Robot = values[7], Count = values[8],
                        ColorCode = values[9], InDate = values[10], OutDate = values[11], WorkstationNumber = values[12],
                        IssueCodes = values.Skip(13).Where(value => value != "NA")
                            .Select(value => int.Parse(value, CultureInfo.InvariantCulture)).ToArray()
                    }
                };
            }
            catch (InvalidDataException error)
            {
                // Preserve invalid older inspections for review; never transmit guessed/truncated values.
                item = item with { RequiresReview = true, NextAttemptAt = null, LastStatusCode = null,
                    LastMessage = "Local protocol validation failed before OPC UA Write. " + error.Message };
                _terminalItem = item;
                await FinishAsync(item, cancellationToken).ConfigureAwait(false);
                return;
            }
            // Persist wire formatting and generated times before Write so retries/restarts reuse them.
            await outbox.UpdateAsync(item, cancellationToken).ConfigureAwait(false);
            SetStatus("SENDING");
            await LogAsync("Write", "Started", $"Attempt={item.Attempts}, {OpcUaPublisher.Describe(item.Write)}", item);
            long resultVersion;
            lock (_inspectionResultLock) resultVersion = _inspectionResultVersion;
            PublishResult? confirmed = null;
            async Task ConfirmFirstGoodAsync(PublishResult firstGood)
            {
                item = item with { WriteConfirmed = true, SentAt = _time.GetUtcNow(), NextAttemptAt = null,
                    LastMessage = firstGood.Message, LastStatusCode = firstGood.StatusCode };
                _terminalItem = item;
                // A Good already received must survive shutdown and a slower second response.
                await FinishAsync(item, CancellationToken.None).ConfigureAwait(false);
                confirmed = firstGood;
                ReportInspectionResult(resultVersion, firstGood);
            }

            PublishResult result;
            try { result = await publisher.PublishInspectionAsync(item.Write, ConfirmFirstGoodAsync, cancellationToken).ConfigureAwait(false); }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
            catch (Exception exception) when (_terminalItem is null && confirmed is null)
            { result = new(false, ExceptionText.English(exception)); }

            var completedAt = _time.GetUtcNow();
            _nextSendAt = completedAt + settings.SendInterval;
            ReportInspectionResult(resultVersion, result);
            if (confirmed is not null)
            {
                if (result != confirmed) await LogAsync("Write", "Endpoints", result.Message, item);
                return;
            }

            item = item with { LastMessage = result.Message, LastStatusCode = result.StatusCode };
            if (result.Success)
            {
                item = item with { WriteConfirmed = true, SentAt = completedAt, NextAttemptAt = null };
                // Retain this in memory as well: disk/archive errors must not issue the same Write again.
                _terminalItem = item;
                await FinishAsync(item, cancellationToken).ConfigureAwait(false);
            }
            else if (result.FailureKind == PublishFailureKind.Permanent)
            {
                // Finish a rejected write without retrying the network request.
                if (result.NodeAddressRejected) Interlocked.Exchange(ref _lineMachineWarning, 1);
                item = item with { RequiresReview = true, NextAttemptAt = null };
                _terminalItem = item;
                await FinishAsync(item, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                var retryAt = completedAt + settings.RetryDelay(item.Attempts);
                item = item with { NextAttemptAt = retryAt > _nextSendAt ? retryAt : _nextSendAt };
                await outbox.UpdateAsync(item, cancellationToken).ConfigureAwait(false);
                SetStatus(result.FailureKind == PublishFailureKind.Configuration ? "CHECK CONNECTION SETTINGS" : "AUTO RETRY", item.NextAttemptAt);
                await LogAsync("Write", "Pending",
                    $"Attempt={item.Attempts}, NextRetry={item.NextAttemptAt:O}, {OpcUaPublisher.Describe(item.Write)}, {result.Message}", item);
            }
        }
        finally { _sendGate.Release(); }
    }

    private QueuedInspection FillManualTransmissionTimes(QueuedInspection item, DateTimeOffset attemptedAt)
    {
        if (item.Inspection.Mode != RunMode.Manual) return item;
        var needsInDate = IsUnavailableTime(item.Write.Payload[10]);
        var needsOutDate = IsUnavailableTime(item.Write.Payload[11]);
        if (!needsInDate && !needsOutDate) return item;

        // RFID SEQ 11/12 use local 24-hour HHmmss. Do not alter AUTO data or already assigned times.
        var time = TimeZoneInfo.ConvertTime(attemptedAt, _time.LocalTimeZone)
            .ToString("HHmmss", CultureInfo.InvariantCulture);
        var payload = (string[])item.Write.Payload.Clone();
        if (needsInDate) payload[10] = time;
        if (needsOutDate) payload[11] = time;
        return item with
        {
            Inspection = item.Inspection with { InDate = payload[10], OutDate = payload[11] },
            Write = item.Write with { Payload = payload }
        };
    }

    private static bool IsUnavailableTime(string? value) =>
        string.IsNullOrWhiteSpace(value) || value.Trim().Equals("NA", StringComparison.OrdinalIgnoreCase) ||
        value.Trim().Equals("N/A", StringComparison.OrdinalIgnoreCase);

    private async Task FinishAsync(QueuedInspection item, CancellationToken cancellationToken)
    {
        var details = $"Attempt={item.Attempts}, Status={item.LastStatusCode}, {OpcUaPublisher.Describe(item.Write)}, {item.LastMessage}";
        if (item.WriteRejected)
        {
            // If logging or deletion fails, a restart can finish the record without sending it again.
            await outbox.UpdateAsync(item, cancellationToken).ConfigureAwait(false);
            await logger.WriteCommunicationAsync("OPC UA", "Write", "Failed", details,
                item.Inspection.EventId, cancellationToken).ConfigureAwait(false);
        }

        await outbox.CompleteAsync(item, cancellationToken).ConfigureAwait(false);
        _terminalItem = null;
        _nextSendAt = _time.GetUtcNow() + settings.SendInterval;
        SetStatus(item.WriteConfirmed ? "SENT" : "FAILED",
            writeErrorCode: item.WriteConfirmed ? null : item.LastStatusCode);
        if (!item.WriteRejected) await LogAsync("Write", item.WriteConfirmed ? "Success" : "Failed", details, item);
        try { await logger.WriteInspectionAsync(item.Inspection, item.WriteConfirmed ? "Sent" : "Failed"); }
        catch { /* The outcome has already been recorded in the archive or communication log. */ }
    }

    private void SetStatus(string state, DateTimeOffset? nextAttemptAt = null, string? writeErrorCode = null)
    {
        var status = Volatile.Read(ref _status) with { State = state, Counts = outbox.Counts, NextAttemptAt = nextAttemptAt };
        // Keep the error visible even as the worker updates the next inspection's status.
        if (writeErrorCode is not null)
            status = status with { WriteErrorCode = writeErrorCode, WriteErrorUntil = _time.GetUtcNow() + WriteErrorDisplayTime };
        Volatile.Write(ref _status, status);
    }

    private async Task LogAsync(string action, string result, string message, QueuedInspection? item)
    {
        try { await logger.WriteCommunicationAsync("OPC UA", action, result, message, item?.Inspection.EventId); }
        catch { /* Log failures cannot cause another network Write. */ }
    }

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync().ConfigureAwait(false);
        if (_loop is not null) await _loop.ConfigureAwait(false);
        _stop.Dispose();
        _sendGate.Dispose();
    }
}
