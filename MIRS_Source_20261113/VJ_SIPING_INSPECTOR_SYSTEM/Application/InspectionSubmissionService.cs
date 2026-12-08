using VJ_SIPING_INSPECTOR_SYSTEM.Domain;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Application;

// Result of local submission, not an acknowledgement from the upper production system.
public sealed record SubmissionOutcome(Guid EventId, bool Sent, string Message, bool Duplicate = false);

// Commit the inspection locally; the separate outbox worker handles network delivery.
public sealed class InspectionSubmissionService(IOutboxRepository outbox, CsvLogService logger)
{
    public async Task<SubmissionOutcome> SubmitAsync(
        InspectionResult result,
        CancellationToken cancellationToken = default)
    {
        // Validate and freeze the same canonical values in Pending and the inspection log.
        result = InspectionProtocol.Normalize(result);
        // SAVE never waits for the network. The durable queue is the source of truth.
        if (!await outbox.EnqueueAsync(result, cancellationToken, rejectConsecutiveAutoDuplicate: true))
            return new SubmissionOutcome(result.EventId, false, "ALREADY SAVED - SAME LAST ID, SIZE AND L/R", Duplicate: true);
        try
        {
            await logger.WriteInspectionAsync(result, "Pending", cancellationToken);
            await logger.WriteCommunicationAsync("OPC UA", "Queue", "Pending",
                "Saved locally and queued for automatic transmission.", result.EventId, cancellationToken);
        }
        catch
        {
            // A CSV failure after durable storage must not prompt the operator to save the inspection twice.
        }
        return new SubmissionOutcome(result.EventId, false, "Saved locally; automatic OPC UA transmission queued.");
    }
}
