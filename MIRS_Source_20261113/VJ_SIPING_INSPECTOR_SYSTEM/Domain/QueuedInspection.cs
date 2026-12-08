using System.Text.Json.Serialization;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Domain;

// Freeze at SAVE; prepare missing Manual times and canonical wire formatting before sending, never from later settings.
public sealed record OpcUaWriteRequest(Guid EventId, string NodeId, string[] Payload);

// Durable delivery state persisted in Outbox; retries survive application restarts.
public sealed record QueuedInspection
{
    public int Version { get; init; } = 1;
    public required InspectionResult Inspection { get; init; }
    public required OpcUaWriteRequest Write { get; init; }
    public long Sequence { get; init; }
    public DateTimeOffset EnqueuedAt { get; init; } = DateTimeOffset.UtcNow;
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ShiftPeriod? ProductionPeriod { get; init; }
    public int Attempts { get; init; }
    public DateTimeOffset? LastAttemptAt { get; init; }
    public DateTimeOffset? NextAttemptAt { get; init; }
    public DateTimeOffset? SentAt { get; init; }
    // Once confirmed, only archive/log work may be retried; never send this item again.
    public bool WriteConfirmed { get; init; }
    public bool RequiresReview { get; init; }
    public string LastMessage { get; init; } = string.Empty;
    public string? LastStatusCode { get; init; }

    [JsonIgnore]
    public bool WriteRejected => !WriteConfirmed && RequiresReview && !string.IsNullOrEmpty(LastStatusCode);
}

// Pending items retry automatically; Failed items require technical review.
public sealed record OutboxCounts(int Pending, int Failed);
