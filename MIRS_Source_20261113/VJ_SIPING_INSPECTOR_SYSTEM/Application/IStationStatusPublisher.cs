using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Application;

// Scalar station telemetry is sent independently of the inspection queue.
public interface IStationStatusPublisher : IOpcUaPublisher
{
    Task<PublishResult> PublishStationStatusAsync(StationStatusWriteRequest request, CancellationToken cancellationToken = default);
}
