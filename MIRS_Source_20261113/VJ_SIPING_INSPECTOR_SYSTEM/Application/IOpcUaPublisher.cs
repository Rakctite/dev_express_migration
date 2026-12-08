using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Application;

// Classify failures so the sender can retry, wait for settings, or isolate a rejected item.
public enum PublishFailureKind { Transient, Permanent, Configuration }
public enum OpcUaServerRole { Active, Standby }

public sealed record PublishResult(
    bool Success,
    string Message,
    PublishFailureKind FailureKind = PublishFailureKind.Transient,
    string? StatusCode = null,
    OpcUaServerRole? ServerRole = null)
{
    public bool NodeAddressRejected { get; init; }
    // A paired write received Good from exactly one of the two configured servers.
    public bool PartialSuccess { get; init; }
    internal string? EndpointStatusKey { get; init; }
}

// One connection check or Write attempt; scheduling and retries belong to the outbox sender.
public interface IOpcUaPublisher
{
    Task<PublishResult> CheckConnectionAsync(CancellationToken cancellationToken = default);
    Task<PublishResult> PublishAsync(OpcUaWriteRequest request, CancellationToken cancellationToken = default);

    Task<PublishResult> PublishInspectionAsync(OpcUaWriteRequest request, Func<PublishResult, Task> confirm,
        CancellationToken cancellationToken = default) => PublishAsync(request, cancellationToken);

    Task<PublishResult> PublishLoadingStopAsync(string lineNumber, string machineNumber, string workstationId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(new PublishResult(false, "OPC UA loading stop is not configured.", PublishFailureKind.Configuration));

    Task<PublishResult> PublishTeamCallAsync(string lineNumber, string machineNumber, string workstationId, int teamCode,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(new PublishResult(false, "OPC UA team call is not configured.", PublishFailureKind.Configuration));
}
