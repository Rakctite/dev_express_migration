using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using VJ_SIPING_INSPECTOR_SYSTEM.Application;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

/// <summary>
/// Reads the 32-byte cyclic process image of a DTI513 connected to an ifm IO-Link master.
/// Process outputs send read commands only; inspection results are never written to tag memory.
/// </summary>
public sealed class Dti513RestRfidReader : IRfidReader, IRfidRawDataSource, IRfidTagValidationSource
{
    private const int ProcessImageLength = 32;
    private const int TagDataOffset = 2;
    private const int TagDataLength = 28;
    private const int LargeTagDataLength = TagDataLength * 2;
    private const int BlockSelectorOffset = 30;
    private const int MaxImmediateReadRetries = 3;
    private const long MaxCorrelationId = short.MaxValue;
    private const byte AutoReadCommand = 1;
    private const byte ReadCommand = 3;
    private const byte TagPresentMask = 1 << 2;
    private const byte CommandEndMask = 1 << 1;
    private static readonly TimeSpan EmptyDataGracePeriod = TimeSpan.FromMilliseconds(300);
    private static readonly TimeSpan CommandSettleDelay = TimeSpan.FromMilliseconds(150);
    private static readonly TimeSpan ReadRetryInterval = TimeSpan.FromMilliseconds(250);
    private static readonly TimeSpan FaultRetryInterval = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan RepeatedFailureLogInterval = TimeSpan.FromMinutes(1);

    private readonly RfidSettings _settings;
    private readonly HttpClient _httpClient;
    private readonly CsvLogService? _logger;
    private readonly TimeProvider _time;
    private readonly object _requestLogGate = new();
    private readonly object _tagValidationLogGate = new();
    private readonly SemaphoreSlim _lifecycleGate = new(1, 1);
    private CancellationTokenSource? _runCancellation;
    private Task? _pollingTask;
    private Uri? _masterUri;
    private long _correlationId;
    private RequestFailure? _requestFailure;
    private TagValidationFailure? _tagValidationFailure;
    private bool _tagPresent;
    private string? _lastRawText;
    private string? _lastPreviewRawText;
    private DateTime _tagDetectedAtUtc;
    private DateTime _nextReadRetryUtc;
    private int _readRetryCount;
    private RfidReaderState? _reportedState;
    private string? _reportedMessage;
    private bool _disposed;

    public Dti513RestRfidReader(RfidSettings settings, HttpMessageHandler? messageHandler = null,
        CsvLogService? logger = null, TimeProvider? timeProvider = null)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _logger = logger;
        _time = timeProvider ?? TimeProvider.System;
        _httpClient = messageHandler is null
            ? new HttpClient()
            : new HttpClient(messageHandler, disposeHandler: true);
        _httpClient.Timeout = TimeSpan.FromSeconds(3);
    }

    public event EventHandler<RfidTagData>? TagRead;
    public event EventHandler<string>? RawDataReceived;
    public event EventHandler<RfidTagRejectedEventArgs>? TagRejected;
    public event EventHandler? TagRemoved;
    public event EventHandler<RfidStatusChangedEventArgs>? StatusChanged;

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        await _lifecycleGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_pollingTask is { IsCompleted: false })
            {
                return;
            }

            if (!_settings.Enabled)
            {
                ReportStatus(RfidReaderState.Off, "RFID is disabled in settings.json.");
                return;
            }

            if (!TryCreateMasterUri(_settings.MasterBaseUrl, out var masterUri))
            {
                ReportStatus(RfidReaderState.Faulted, "RFID MasterBaseUrl is missing or invalid.");
                return;
            }

            _masterUri = masterUri;

            if (_settings.Port is < 1 or > 4)
            {
                ReportStatus(RfidReaderState.Faulted, $"RFID port {_settings.Port} is invalid.");
                return;
            }

            _runCancellation?.Dispose();
            _runCancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            ReportStatus(
                RfidReaderState.Connecting,
                $"Connecting to {_settings.DeviceModel} on {masterUri.Host}, port {_settings.Port}.");
            _pollingTask = PollAsync(_runCancellation.Token);
        }
        finally
        {
            _lifecycleGate.Release();
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        await _lifecycleGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            // Final disposal follows FormClosing; do not send a second idle command after a completed stop.
            if (_pollingTask is null && _runCancellation is null && _reportedState == RfidReaderState.Off) return;
            var pollingTask = _pollingTask;
            _pollingTask = null;
            _runCancellation?.Cancel();

            if (pollingTask is not null)
            {
                try
                {
                    await pollingTask.ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                }
            }

            _runCancellation?.Dispose();
            _runCancellation = null;

            if (_masterUri is not null && _settings.Enabled)
            {
                try
                {
                    await SetProcessOutputAsync(CreateIdleProcessOutput(), cancellationToken).ConfigureAwait(false);
                }
                catch
                {
                    // Stopping the application must not be blocked by an unavailable IO-Link master.
                }
            }

            await FlushRequestFailuresAsync().ConfigureAwait(false);
            await ClearTagAsync("RFID stopped; tag validation recovery not confirmed.").ConfigureAwait(false);
            ReportStatus(RfidReaderState.Off, "RFID is off.");
        }
        finally
        {
            _lifecycleGate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        await StopAsync(CancellationToken.None).ConfigureAwait(false);
        _disposed = true;
        _httpClient.Dispose();
        _lifecycleGate.Dispose();
    }

    private async Task PollAsync(CancellationToken cancellationToken)
    {
        var initialized = false;
        var consecutiveFailures = 0;
        var pollDelay = TimeSpan.FromMilliseconds(Math.Clamp(_settings.PollIntervalMilliseconds, 50, 5000));

        while (!cancellationToken.IsCancellationRequested)
        {
            var attemptStarted = _time.GetTimestamp();
            try
            {
                var connectionInitialized = !initialized;
                if (!initialized)
                {
                    await InitializeDeviceAsync(cancellationToken).ConfigureAwait(false);
                    initialized = true;
                    ReportStatus(
                        RfidReaderState.Ready,
                        $"{_settings.DeviceModel} is ready on port {_settings.Port}.");
                }

                if (_settings.ReadMode == RfidReadMode.Command)
                {
                    await ProcessCommandReadAsync(cancellationToken).ConfigureAwait(false);
                }
                else
                {
                    var processInput = await GetProcessInputAsync(cancellationToken).ConfigureAwait(false);
                    await ProcessInputAsync(processInput, cancellationToken).ConfigureAwait(false);
                }
                // Reset backoff only after a complete polling pass, not a successful initialization request.
                consecutiveFailures = 0;
                // Do not emit Ready on every reinitialization while process-input requests still fail.
                if (connectionInitialized)
                    await LogCommunicationAsync("Connection", "Ready",
                        $"Master={_masterUri}, Port={_settings.Port}, Device={_settings.DeviceModel}, ReadMode={_settings.ReadMode}.").ConfigureAwait(false);
                await Task.Delay(pollDelay, cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                if (consecutiveFailures < int.MaxValue) consecutiveFailures++;
                initialized = false;
                await ClearTagAsync("Communication interrupted; tag validation recovery not confirmed.").ConfigureAwait(false);
                ReportStatus(RfidReaderState.Faulted, $"RFID communication failed: {ExceptionText.English(exception)}");

                try
                {
                    // Include request time in the configured interval; requests never overlap.
                    var retryDelay = GetCommunicationRetryDelay(attemptStarted, consecutiveFailures);
                    if (retryDelay > TimeSpan.Zero) await Task.Delay(retryDelay, cancellationToken).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    break;
                }
            }
        }
    }

    private async Task InitializeDeviceAsync(CancellationToken cancellationToken)
    {
        var productName = await GetValueAsync(DeviceAddress("productname/getdata"), cancellationToken).ConfigureAwait(false);
        if (!string.Equals(productName.Trim(), _settings.DeviceModel, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException(
                $"Port {_settings.Port} contains '{productName}', not '{_settings.DeviceModel}'.");
        }

        if (_settings.ReadMode == RfidReadMode.Auto)
        {
            // A start pulse makes Auto Read run immediately even when a tag was already on the antenna.
            await PulseAutoReadAsync(cancellationToken).ConfigureAwait(false);
        }
        else
        {
            // Command mode leaves DTI513 Auto Read disabled. PollAsync issues every 0x03 read itself.
            await SetProcessOutputAsync(CreateIdleProcessOutput(), cancellationToken).ConfigureAwait(false);
            await Task.Delay(CommandSettleDelay, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task PulseAutoReadAsync(CancellationToken cancellationToken)
    {
        await SetProcessOutputAsync(CreateProcessOutput(startCommand: true), cancellationToken).ConfigureAwait(false);
        await Task.Delay(TimeSpan.FromMilliseconds(100), cancellationToken).ConfigureAwait(false);
        await SetProcessOutputAsync(CreateProcessOutput(startCommand: false), cancellationToken).ConfigureAwait(false);
    }

    private async Task<byte[]> GetProcessInputAsync(CancellationToken cancellationToken)
    {
        var value = await GetValueAsync(DeviceAddress("pdin/getdata"), cancellationToken).ConfigureAwait(false);
        if (value.Length != ProcessImageLength * 2)
        {
            throw new InvalidDataException(
                $"DTI513 process input must be {ProcessImageLength} bytes, but {value.Length / 2} were received.");
        }

        try
        {
            return Convert.FromHexString(value);
        }
        catch (FormatException exception)
        {
            throw new InvalidDataException("DTI513 process input is not valid hexadecimal data.", exception);
        }
    }

    private async Task ProcessInputAsync(byte[] processInput, CancellationToken cancellationToken)
    {
        // Auto mode watches tag presence first, then reads a stable two-block product record.
        var status = processInput[1];
        var isTagPresent = (status & TagPresentMask) != 0;
        if (!isTagPresent)
        {
            await ClearTagAsync().ConfigureAwait(false);
            ReportStatus(
                RfidReaderState.Ready,
                $"{_settings.DeviceModel} is ready on port {_settings.Port}.");
            return;
        }

        if (!_tagPresent)
        {
            _tagDetectedAtUtc = DateTime.UtcNow;
            _nextReadRetryUtc = DateTime.MinValue;
            _readRetryCount = 0;
        }
        _tagPresent = true;

        var errorCode = processInput[^1];
        if (errorCode != 0)
        {
            if (errorCode is 0x11 or 0x12)
            {
                await RetryReadAsync($"DTI513 read error 0x{errorCode:X2}", cancellationToken).ConfigureAwait(false);
            }
            else
            {
                ReportStatus(RfidReaderState.Faulted, $"DTI513 reported RFID error 0x{errorCode:X2}.");
            }
            return;
        }

        if (_lastRawText is not null)
        {
            ReportStatus(RfidReaderState.Ready, $"RFID tag data is stable ({_lastRawText}).");
            return;
        }

        if (DateTime.UtcNow < _nextReadRetryUtc)
        {
            return;
        }

        string rawText;
        try
        {
            rawText = await ReadLargeTagTextAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Dti513TagReadException exception) when (!exception.TagPresent)
        {
            await ClearTagAsync().ConfigureAwait(false);
            ReportStatus(
                RfidReaderState.Ready,
                $"{_settings.DeviceModel} is ready on port {_settings.Port}.");
            return;
        }
        catch (Dti513TagReadException exception) when (exception.ErrorCode is 0x11 or 0x12)
        {
            await RetryReadAsync($"DTI513 read error 0x{exception.ErrorCode:X2}", cancellationToken).ConfigureAwait(false);
            return;
        }
        catch (Dti513TagReadException exception)
        {
            ReportStatus(RfidReaderState.Faulted, ExceptionText.English(exception));
            return;
        }

        await ProcessRawTagTextAsync(rawText, cancellationToken).ConfigureAwait(false);
    }

    private async Task ProcessCommandReadAsync(CancellationToken cancellationToken)
    {
        // Command mode issues its own read; timing also includes HTTP and command-settle delays.
        if (DateTime.UtcNow < _nextReadRetryUtc)
        {
            return;
        }

        string rawText;
        try
        {
            rawText = await ReadLargeTagTextAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Dti513TagReadException exception) when (!exception.TagPresent)
        {
            await ClearTagAsync().ConfigureAwait(false);
            ReportStatus(
                RfidReaderState.Ready,
                $"{_settings.DeviceModel} is waiting for a system-command RFID read on port {_settings.Port}.");
            return;
        }
        catch (Dti513TagReadException exception) when (exception.ErrorCode is 0x11 or 0x12)
        {
            await RetryReadAsync($"DTI513 command read error 0x{exception.ErrorCode:X2}", cancellationToken).ConfigureAwait(false);
            return;
        }
        catch (Dti513TagReadException exception)
        {
            ReportStatus(RfidReaderState.Faulted, ExceptionText.English(exception));
            return;
        }

        if (!_tagPresent)
        {
            _tagDetectedAtUtc = DateTime.UtcNow;
            _nextReadRetryUtc = DateTime.MinValue;
            _readRetryCount = 0;
        }
        _tagPresent = true;

        await ProcessRawTagTextAsync(rawText, cancellationToken).ConfigureAwait(false);
    }

    private async Task ProcessRawTagTextAsync(string rawText, CancellationToken cancellationToken)
    {
        // Ignore repeated data and publish TagRead only after a complete, valid parse.
        cancellationToken.ThrowIfCancellationRequested();
        if (!string.Equals(rawText, _lastPreviewRawText, StringComparison.Ordinal))
        {
            _lastPreviewRawText = rawText;
            RawDataReceived?.Invoke(this, rawText);
        }
        if (string.IsNullOrWhiteSpace(rawText))
        {
            if (DateTime.UtcNow - _tagDetectedAtUtc < EmptyDataGracePeriod)
            {
                return;
            }

            _lastRawText = null;
            TagRejected?.Invoke(this, new(rawText, "RFID data is empty."));
            await RetryReadAsync("RFID data is still empty", cancellationToken,
                rawText, "RFID data is empty.").ConfigureAwait(false);
            return;
        }

        if (string.Equals(rawText, _lastRawText, StringComparison.Ordinal))
        {
            ReportStatus(RfidReaderState.Ready, $"RFID tag data is stable ({rawText}).");
            return;
        }

        if (!RfidTagData.TryParse(rawText, out var tag, out var parseError) || tag is null)
        {
            _lastRawText = null;
            TagRejected?.Invoke(this, new(rawText, parseError));
            await RetryReadAsync($"RFID tag data is incomplete: {parseError}", cancellationToken,
                rawText, parseError).ConfigureAwait(false);
            return;
        }

        await CompleteTagValidationFailureAsync(recovered: true, "A valid RFID tag was read.").ConfigureAwait(false);
        ResetReadRetryState();
        _lastRawText = rawText;
        ReportStatus(RfidReaderState.Ready, $"RFID tag {tag.LastId} was read.");
        TagRead?.Invoke(this, tag);
    }

    private async Task<string> ReadLargeTagTextAsync(CancellationToken cancellationToken)
    {
        // Keep the established two-block transport; only the first 48 bytes belong to this RFID record.
        var assembler = new RfidBlockAssembler();
        string? completedText = null;

        try
        {
            await SetProcessOutputAsync(new byte[ProcessImageLength], cancellationToken).ConfigureAwait(false);
            await Task.Delay(CommandSettleDelay, cancellationToken).ConfigureAwait(false);

            for (var blockIndex = 0; blockIndex < 2; blockIndex++)
            {
                await SetProcessOutputAsync(CreateLargeReadOutput(blockIndex), cancellationToken).ConfigureAwait(false);
                await Task.Delay(CommandSettleDelay, cancellationToken).ConfigureAwait(false);

                var processInput = await GetProcessInputAsync(cancellationToken).ConfigureAwait(false);
                ValidateLargeReadBlock(processInput, blockIndex);

                if (!assembler.TryAppend(
                        blockIndex + 1,
                        processInput.AsSpan(TagDataOffset,
                            Math.Min(TagDataLength, InspectionProtocol.RfidDataLength - blockIndex * TagDataLength)),
                        isComplete: blockIndex == 1,
                        out var text,
                        out var blockError))
                {
                    throw new Dti513TagReadException($"DTI513 block read failed: {blockError}");
                }

                completedText = text ?? completedText;
            }
        }
        finally
        {
            if (!cancellationToken.IsCancellationRequested)
            {
                await SetProcessOutputAsync(CreateIdleProcessOutput(), cancellationToken).ConfigureAwait(false);
            }
        }

        return completedText ?? string.Empty;
    }

    private static void ValidateLargeReadBlock(byte[] processInput, int blockIndex)
    {
        var status = processInput[1];
        if ((status & TagPresentMask) == 0)
        {
            throw new Dti513TagReadException("RFID tag was removed during the two-block read.", tagPresent: false);
        }

        var errorCode = processInput[^1];
        if (errorCode != 0)
        {
            throw new Dti513TagReadException(
                $"DTI513 reported RFID error 0x{errorCode:X2} while reading block {blockIndex + 1}.",
                errorCode);
        }

        var commandEnded = (status & CommandEndMask) != 0;
        if (blockIndex == 1 && !commandEnded)
        {
            throw new Dti513TagReadException("DTI513 did not complete the 56-byte transport read.");
        }
    }

    private async Task RetryReadAsync(string reason, CancellationToken cancellationToken,
        string? invalidRawText = null, string? validationError = null)
    {
        // Tag read errors have short retries; HTTP/connection failures use the outer polling backoff.
        var now = DateTime.UtcNow;
        if (now < _nextReadRetryUtc)
        {
            return;
        }

        if (_readRetryCount < int.MaxValue) _readRetryCount++;
        // Count actual retry attempts, not polling passes while the retry delay is still active.
        if (validationError is not null)
            await LogTagValidationFailureAsync(invalidRawText ?? string.Empty, validationError, _readRetryCount).ConfigureAwait(false);
        if (_readRetryCount <= MaxImmediateReadRetries)
        {
            ReportStatus(
                RfidReaderState.Connecting,
                $"{reason}. Retrying RFID read ({_readRetryCount}/{MaxImmediateReadRetries}).");
        }
        else
        {
            ReportStatus(
                RfidReaderState.Faulted,
                $"{reason}. Immediate retries failed; retrying while the tag remains present.");
        }

        if (_settings.ReadMode == RfidReadMode.Auto)
        {
            await PulseAutoReadAsync(cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await SetProcessOutputAsync(CreateIdleProcessOutput(), cancellationToken).ConfigureAwait(false);
        }
        _nextReadRetryUtc = DateTime.UtcNow +
                              (_readRetryCount <= MaxImmediateReadRetries
                                  ? ReadRetryInterval
                                  : FaultRetryInterval);
    }

    private void ResetReadRetryState()
    {
        _tagDetectedAtUtc = DateTime.MinValue;
        _nextReadRetryUtc = DateTime.MinValue;
        _readRetryCount = 0;
    }

    private async Task ClearTagAsync(string reason = "Tag removed; validation recovery not confirmed.")
    {
        await CompleteTagValidationFailureAsync(recovered: false, reason).ConfigureAwait(false);
        ClearTag(raiseRemoved: true);
    }

    private void ClearTag(bool raiseRemoved)
    {
        var wasPresent = _tagPresent;
        _tagPresent = false;
        _lastRawText = null;
        _lastPreviewRawText = null;
        ResetReadRetryState();
        if (raiseRemoved && wasPresent)
        {
            TagRemoved?.Invoke(this, EventArgs.Empty);
        }
    }

    private byte[] CreateProcessOutput(bool startCommand)
    {
        var processOutput = new byte[ProcessImageLength];
        processOutput[0] = AutoReadCommand;
        processOutput[1] = startCommand ? (byte)1 : (byte)0;
        return processOutput;
    }

    private byte[] CreateIdleProcessOutput() =>
        _settings.ReadMode == RfidReadMode.Auto
            ? CreateProcessOutput(startCommand: false)
            : new byte[ProcessImageLength];

    private static byte[] CreateLargeReadOutput(int completedBlockCount)
    {
        var processOutput = new byte[ProcessImageLength];
        processOutput[0] = ReadCommand;
        processOutput[1] = 1;
        processOutput[7] = LargeTagDataLength;
        processOutput[BlockSelectorOffset] = checked((byte)completedBlockCount);
        return processOutput;
    }

    private Task SetProcessOutputAsync(byte[] processOutput, CancellationToken cancellationToken) =>
        SetValueAsync(DeviceAddress("pdout/setdata"), Convert.ToHexString(processOutput), cancellationToken);

    private async Task<string> GetValueAsync(string address, CancellationToken cancellationToken)
    {
        using var document = await SendRequestAsync(address, data: null, cancellationToken).ConfigureAwait(false);
        if (!document.RootElement.TryGetProperty("data", out var data) ||
            !data.TryGetProperty("value", out var value) ||
            value.ValueKind != JsonValueKind.String)
        {
            throw new InvalidDataException($"ifm response for '{address}' contains no data.value.");
        }

        return value.GetString() ?? string.Empty;
    }

    private async Task SetValueAsync(string address, string newValue, CancellationToken cancellationToken)
    {
        using var document = await SendRequestAsync(address, new { newvalue = newValue }, cancellationToken).ConfigureAwait(false);
    }

    private async Task<JsonDocument> SendRequestAsync(
        string address,
        object? data,
        CancellationToken cancellationToken)
    {
        var correlationId = NextCorrelationId();
        var request = data is null
            ? new
            {
                code = "request",
                cid = correlationId,
                adr = address
            }
            : (object)new
            {
                code = "request",
                cid = correlationId,
                adr = address,
                data
            };
        var context = $"CID={correlationId}, Address={address}, Master={_masterUri}";
        var endpoint = $"{_masterUri}|{address}";
        string? responseFailureKind = null;
        try
        {
            using var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync(_masterUri, content, cancellationToken).ConfigureAwait(false);
            if (response.StatusCode is < HttpStatusCode.OK or >= HttpStatusCode.MultipleChoices)
            {
                throw new HttpRequestException(
                    $"ifm master returned HTTP {(int)response.StatusCode} ({response.ReasonPhrase}).",
                    null, response.StatusCode);
            }

            await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            var document = await JsonDocument.ParseAsync(responseStream, cancellationToken: cancellationToken).ConfigureAwait(false);
            try
            {
                var responseCode = 0;
                var hasValidCode = document.RootElement.ValueKind == JsonValueKind.Object &&
                    document.RootElement.TryGetProperty("code", out var code) &&
                    code.ValueKind == JsonValueKind.Number && code.TryGetInt32(out responseCode);
                if (!hasValidCode || responseCode != 200)
                {
                    // Response JSON echoes CID, so it must not be used as the repeating-error key.
                    responseFailureKind = hasValidCode ? $"API:{responseCode}" : "API:InvalidCode";
                    throw new InvalidDataException($"ifm response has an unsuccessful or invalid code: {document.RootElement}.");
                }
            }
            catch
            {
                document.Dispose();
                throw;
            }

            await LogRequestRecoveryAsync(endpoint, $"{context}, HTTP={(int)response.StatusCode}, Code=200.").ConfigureAwait(false);
            return document;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            var errorText = exception is OperationCanceledException ? "The HTTP request timed out." : ExceptionText.English(exception);
            var message = $"{context}, Error={errorText}";
            var kind = responseFailureKind ?? (exception switch
            {
                OperationCanceledException => "Timeout",
                HttpRequestException http => $"HTTP:{http.StatusCode}:{http.HttpRequestError}",
                JsonException => "InvalidJson",
                _ => $"{exception.GetType().FullName}:{ExceptionText.English(exception)}"
            });
            await LogRequestFailureAsync(endpoint, kind, correlationId, message).ConfigureAwait(false);
            throw new IOException(message, exception);
        }
    }

    private TimeSpan GetCommunicationRetryDelay(long attemptStarted, int consecutiveFailures)
    {
        var remaining = _settings.RetryDelay(consecutiveFailures) - _time.GetElapsedTime(attemptStarted);
        return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
    }

    private async Task LogRequestFailureAsync(string endpoint, string kind, long cid, string message)
    {
        // Keep retries running while logging only the first error and periodic repeat summaries.
        var entries = new List<(string Result, string Message)>();
        lock (_requestLogGate)
        {
            var now = _time.GetTimestamp();
            if (_requestFailure is not { } previous || previous.Endpoint != endpoint || previous.Kind != kind)
            {
                if (_requestFailure is { Suppressed: > 0 } changed)
                    entries.Add(("Repeated", $"{DescribeFailure(changed)} Error changed."));
                _requestFailure = new(endpoint, kind, _time.GetUtcNow(), now, now, cid, cid, message, 1, 0);
                entries.Add(("Failed", DescribeFailure(_requestFailure)));
            }
            else
            {
                var current = previous with { LastCid = cid, LatestMessage = message, Count = previous.Count + 1 };
                if (_time.GetElapsedTime(previous.LastLoggedTimestamp, now) >= RepeatedFailureLogInterval)
                {
                    entries.Add(("Repeated", DescribeFailure(current)));
                    current = current with { LastLoggedTimestamp = now, Suppressed = 0 };
                }
                else current = current with { Suppressed = previous.Suppressed + 1 };
                _requestFailure = current;
            }
        }
        foreach (var entry in entries)
            await LogCommunicationAsync("Request", entry.Result, entry.Message).ConfigureAwait(false);
    }

    private async Task LogRequestRecoveryAsync(string endpoint, string message)
    {
        string? recovery = null;
        lock (_requestLogGate)
        {
            // Successful initialization calls must not reset a different failing request's throttle.
            if (_requestFailure is { } failure && failure.Endpoint == endpoint)
            {
                recovery = $"{message} {DescribeFailureCounts(failure)} LastFailedCID={failure.LastCid}.";
                _requestFailure = null;
            }
        }
        if (recovery is not null)
            await LogCommunicationAsync("Request", "Recovered", recovery).ConfigureAwait(false);
    }

    private async Task FlushRequestFailuresAsync()
    {
        string? summary = null;
        lock (_requestLogGate)
        {
            if (_requestFailure is { Suppressed: > 0 } failure)
                summary = $"{DescribeFailure(failure)} RFID stopped; connection recovery not confirmed.";
            _requestFailure = null;
        }
        if (summary is not null)
            await LogCommunicationAsync("Request", "Repeated", summary).ConfigureAwait(false);
    }

    private string DescribeFailure(RequestFailure failure) =>
        $"{failure.LatestMessage}, {DescribeFailureCounts(failure)}";

    private string DescribeFailureCounts(RequestFailure failure) =>
        $"FailureCount={failure.Count}, SuppressedSinceLastLog={failure.Suppressed}, " +
        $"FirstFailureAt={failure.StartedAt:O}, DurationSeconds={_time.GetElapsedTime(failure.StartedTimestamp).TotalSeconds:F1}, " +
        $"FirstCID={failure.FirstCid}.";

    private sealed record RequestFailure(string Endpoint, string Kind, DateTimeOffset StartedAt,
        long StartedTimestamp, long LastLoggedTimestamp, long FirstCid, long LastCid,
        string LatestMessage, long Count, long Suppressed);

    private async Task LogTagValidationFailureAsync(string rawText, string reason, int retryCount)
    {
        // Keep data errors separate from HTTP errors: a successful read request does not validate a tag.
        var context = $"Master={_masterUri}, Port={_settings.Port}, ReadMode={_settings.ReadMode}";
        var entries = new List<(string Result, string Message)>();
        lock (_tagValidationLogGate)
        {
            var now = _time.GetTimestamp();
            if (_tagValidationFailure is not { } previous || previous.Context != context ||
                previous.RawText != rawText || previous.Reason != reason)
            {
                if (_tagValidationFailure is { Suppressed: > 0 } changed)
                    entries.Add(("Repeated", $"{DescribeTagValidationFailure(changed)} Invalid tag data or reason changed."));
                _tagValidationFailure = new(context, rawText, reason, retryCount, _time.GetUtcNow(), now, now, 1, 0);
                entries.Add(("Failed", DescribeTagValidationFailure(_tagValidationFailure)));
            }
            else
            {
                var current = previous with { RetryCount = retryCount, Count = previous.Count + 1 };
                if (_time.GetElapsedTime(previous.LastLoggedTimestamp, now) >= RepeatedFailureLogInterval)
                {
                    entries.Add(("Repeated", DescribeTagValidationFailure(current)));
                    current = current with { LastLoggedTimestamp = now, Suppressed = 0 };
                }
                else current = current with { Suppressed = previous.Suppressed + 1 };
                _tagValidationFailure = current;
            }
        }
        foreach (var entry in entries)
            await LogCommunicationAsync("TagValidation", entry.Result, entry.Message).ConfigureAwait(false);
    }

    private async Task CompleteTagValidationFailureAsync(bool recovered, string reason)
    {
        string? summary = null;
        lock (_tagValidationLogGate)
        {
            if (_tagValidationFailure is { } failure && (recovered || failure.Suppressed > 0))
                summary = $"{DescribeTagValidationFailure(failure)} {reason}";
            _tagValidationFailure = null;
        }
        if (summary is not null)
            await LogCommunicationAsync("TagValidation", recovered ? "Recovered" : "Repeated", summary).ConfigureAwait(false);
    }

    private string DescribeTagValidationFailure(TagValidationFailure failure) =>
        $"{failure.Context}, RawText={JsonSerializer.Serialize(failure.RawText)}, Reason={failure.Reason}, " +
        $"RetryCount={failure.RetryCount}, FailureCount={failure.Count}, SuppressedSinceLastLog={failure.Suppressed}, " +
        $"FirstFailureAt={failure.StartedAt:O}, DurationSeconds={_time.GetElapsedTime(failure.StartedTimestamp).TotalSeconds:F1}.";

    private sealed record TagValidationFailure(string Context, string RawText, string Reason, int RetryCount,
        DateTimeOffset StartedAt, long StartedTimestamp, long LastLoggedTimestamp, long Count, long Suppressed);

    private long NextCorrelationId()
    {
        // ifm CID uses positive signed-16-bit values; wrap back to 1 instead of growing indefinitely.
        // The connected ifm master accepts CID 1..32767; 32768 returns HTTP 400.
        // Allocate one ID per request and recover even from an already out-of-range counter.
        while (true)
        {
            var current = Volatile.Read(ref _correlationId);
            var next = current is < 0 or >= MaxCorrelationId ? 1 : current + 1;
            if (Interlocked.CompareExchange(ref _correlationId, next, current) == current) return next;
        }
    }

    private async Task LogCommunicationAsync(string action, string result, string message)
    {
        if (_logger is null) return;
        try { await _logger.WriteCommunicationAsync("RFID", action, result, message).ConfigureAwait(false); }
        catch { /* Logging must not interrupt RFID recovery or shutdown. */ }
    }

    private string DeviceAddress(string operation) =>
        $"/iolinkmaster/port[{_settings.Port}]/iolinkdevice/{operation}";

    private void ReportStatus(RfidReaderState state, string message)
    {
        if (_reportedState == state && string.Equals(_reportedMessage, message, StringComparison.Ordinal))
        {
            return;
        }

        _reportedState = state;
        _reportedMessage = message;
        StatusChanged?.Invoke(this, new RfidStatusChangedEventArgs(state, message));
    }

    private static bool TryCreateMasterUri(string value, out Uri uri)
    {
        uri = null!;
        if (!Uri.TryCreate(value, UriKind.Absolute, out var parsed) ||
            (parsed.Scheme != Uri.UriSchemeHttp && parsed.Scheme != Uri.UriSchemeHttps))
        {
            return false;
        }

        uri = parsed;
        return true;
    }

    private sealed class Dti513TagReadException : IOException
    {
        public Dti513TagReadException(string message, byte errorCode = 0, bool tagPresent = true)
            : base(message)
        {
            ErrorCode = errorCode;
            TagPresent = tagPresent;
        }

        public byte ErrorCode { get; }
        public bool TagPresent { get; }
    }
}
