using Opc.Ua.Client;
using VJ_SIPING_INSPECTOR_SYSTEM.Application;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Each endpoint owns its own session and connection deadline.
public sealed class OpcUaParallelInspectionPublisher : IStationStatusPublisher, IDisposable
{
    private readonly OpcUaSettings _settings;
    private readonly IOpcUaPublisher _connectionMonitor;
    private readonly OpcUaSettings _activeSettings = new();
    private readonly OpcUaSettings _standbySettings = new();
    private readonly OpcUaPublisher _active;
    private readonly OpcUaPublisher _standby;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public OpcUaParallelInspectionPublisher(OpcUaSettings settings, IOpcUaPublisher connectionMonitor,
        CsvLogService? logger = null, Func<OpcUaSettings, CancellationToken, Task<ISession>>? sessionConnector = null)
    {
        _settings = settings;
        _connectionMonitor = connectionMonitor;
        _active = new(_activeSettings, logger, sessionConnector);
        _standby = new(_standbySettings, logger, sessionConnector);
    }

    public Task<PublishResult> CheckConnectionAsync(CancellationToken cancellationToken = default) =>
        _connectionMonitor.CheckConnectionAsync(cancellationToken);

    public Task<PublishResult> PublishAsync(OpcUaWriteRequest request, CancellationToken cancellationToken = default) =>
        PublishInspectionAsync(request, _ => Task.CompletedTask, cancellationToken);

    public async Task<PublishResult> PublishInspectionAsync(OpcUaWriteRequest request, Func<PublishResult, Task> confirm,
        CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var error = ConfigureEndpoints();
            if (error is not null) return new(false, error, PublishFailureKind.Configuration);

            var active = WriteToEndpointAsync(OpcUaServerRole.Active, () => _active.PublishAsync(request, cancellationToken), cancellationToken);
            if (string.IsNullOrWhiteSpace(_standbySettings.EndpointUrl))
            {
                var only = await active.ConfigureAwait(false);
                if (only.Success) await confirm(only).ConfigureAwait(false);
                return only;
            }

            var standby = WriteToEndpointAsync(OpcUaServerRole.Standby, () => _standby.PublishAsync(request, cancellationToken), cancellationToken);
            var first = await Task.WhenAny(active, standby).ConfigureAwait(false);
            var second = first == active ? standby : active;
            try
            {
                var result = await first.ConfigureAwait(false);
                if (result.Success) await confirm(result).ConfigureAwait(false);
                var other = await second.ConfigureAwait(false);
                if (!result.Success && other.Success) await confirm(other).ConfigureAwait(false);

                var activeResult = first == active ? result : other;
                var standbyResult = first == standby ? result : other;
                var selected = activeResult.Success || !standbyResult.Success ? activeResult : standbyResult;
                // Without Good, retain the address rejection code instead of an unreachable peer's error.
                if (!selected.Success && !selected.NodeAddressRejected && standbyResult.NodeAddressRejected)
                    selected = standbyResult;
                var failureKind = selected.Success ? selected.FailureKind : CombineFailures(activeResult, standbyResult);
                return selected with
                {
                    Message = $"ACTIVE: {activeResult.Message}; STANDBY: {standbyResult.Message}",
                    FailureKind = failureKind,
                    NodeAddressRejected = !selected.Success && failureKind == PublishFailureKind.Permanent &&
                        (activeResult.NodeAddressRejected || standbyResult.NodeAddressRejected)
                };
            }
            finally
            {
                // Keep endpoint settings stable until both writes have finished, even if persisting Good failed.
                try { await Task.WhenAll(active, standby).ConfigureAwait(false); }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { }
            }
        }
        finally { _gate.Release(); }
    }

    public Task<PublishResult> PublishStationStatusAsync(StationStatusWriteRequest request,
        CancellationToken cancellationToken = default) =>
        WriteToBothEndpointsAsync(publisher => publisher.PublishStationStatusAsync(request, cancellationToken), cancellationToken);

    public Task<PublishResult> PublishLoadingStopAsync(string lineNumber, string machineNumber, string workstationId,
        CancellationToken cancellationToken = default) =>
        WriteToBothEndpointsAsync(publisher => publisher.PublishLoadingStopAsync(lineNumber, machineNumber, workstationId, cancellationToken),
            cancellationToken);

    public Task<PublishResult> PublishTeamCallAsync(string lineNumber, string machineNumber, string workstationId, int teamCode,
        CancellationToken cancellationToken = default) =>
        WriteToBothEndpointsAsync(publisher => publisher.PublishTeamCallAsync(lineNumber, machineNumber, workstationId, teamCode, cancellationToken),
            cancellationToken);

    private async Task<PublishResult> WriteToBothEndpointsAsync(Func<OpcUaPublisher, Task<PublishResult>> write,
        CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var error = ConfigureEndpoints();
            if (error is not null) return new(false, error, PublishFailureKind.Configuration);

            var active = WriteToEndpointAsync(OpcUaServerRole.Active, () => write(_active), cancellationToken);
            if (string.IsNullOrWhiteSpace(_standbySettings.EndpointUrl)) return await active.ConfigureAwait(false);
            var standby = WriteToEndpointAsync(OpcUaServerRole.Standby, () => write(_standby), cancellationToken);
            var results = await Task.WhenAll(active, standby).ConfigureAwait(false);
            var activeResult = results[0];
            var standbyResult = results[1];
            var selected = activeResult.Success || !standbyResult.Success ? activeResult : standbyResult;
            return selected with
            {
                Message = $"ACTIVE: {(activeResult.Success ? "OK" : "ERROR")} {activeResult.Message}; " +
                          $"STANDBY: {(standbyResult.Success ? "OK" : "ERROR")} {standbyResult.Message}",
                PartialSuccess = activeResult.Success != standbyResult.Success,
                EndpointStatusKey = $"{activeResult.Success}/{activeResult.FailureKind}/{activeResult.StatusCode}|" +
                                    $"{standbyResult.Success}/{standbyResult.FailureKind}/{standbyResult.StatusCode}"
            };
        }
        finally { _gate.Release(); }
    }

    private string? ConfigureEndpoints()
    {
        lock (_settings)
        {
            var error = OpcUaSettings.ValidateEndpoints(_settings.EndpointUrl, _settings.StandbyEndpointUrl);
            if (error is not null) return error;
            CopyEndpoint(_activeSettings, _settings.EndpointUrl);
            CopyEndpoint(_standbySettings, _settings.StandbyEndpointUrl);
            return null;
        }
    }

    private void CopyEndpoint(OpcUaSettings destination, string endpoint)
    {
        destination.EndpointUrl = endpoint?.Trim() ?? string.Empty;
        destination.StandbyEndpointUrl = string.Empty;
        destination.Enabled = _settings.Enabled;
        destination.AuthenticationMode = _settings.AuthenticationMode;
        destination.UserId = _settings.UserId;
        destination.Password = _settings.Password;
    }

    private static async Task<PublishResult> WriteToEndpointAsync(OpcUaServerRole role,
        Func<Task<PublishResult>> write, CancellationToken cancellationToken)
    {
        try
        {
            var result = await write().ConfigureAwait(false);
            // Each fixed endpoint publisher sees itself as Active. Report the real role in the combined log.
            const string fixedRole = "Server=ACTIVE, ";
            return result with { ServerRole = role, Message = result.Message.StartsWith(fixedRole, StringComparison.Ordinal)
                ? result.Message[fixedRole.Length..] : result.Message };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception error) { return new(false, ExceptionText.English(error), ServerRole: role); }
    }

    private static PublishFailureKind CombineFailures(PublishResult active, PublishResult standby)
    {
        // A definite tag address error requires operator correction even when the peer cannot reply.
        if (active.NodeAddressRejected || standby.NodeAddressRejected)
            return PublishFailureKind.Permanent;
        if (active.FailureKind == PublishFailureKind.Permanent && standby.FailureKind == PublishFailureKind.Permanent)
            return PublishFailureKind.Permanent;
        return active.FailureKind == PublishFailureKind.Transient || standby.FailureKind == PublishFailureKind.Transient
            ? PublishFailureKind.Transient : PublishFailureKind.Configuration;
    }

    public async Task ResetConnectionsAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            _activeSettings.Enabled = false;
            _standbySettings.Enabled = false;
            await Task.WhenAll(_active.CheckConnectionAsync(cancellationToken),
                _standby.CheckConnectionAsync(cancellationToken)).ConfigureAwait(false);
        }
        finally { _gate.Release(); }
    }

    public void Dispose()
    {
        _active.Dispose();
        _standby.Dispose();
        _gate.Dispose();
    }
}
