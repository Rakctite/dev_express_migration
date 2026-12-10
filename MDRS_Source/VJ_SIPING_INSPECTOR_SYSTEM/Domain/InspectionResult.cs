namespace VJ_SIPING_INSPECTOR_SYSTEM.Domain;

// Canonical inspection snapshot; missing Manual times are finalized once when transmission starts.
public sealed record InspectionResult
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.Now;
    public required RunMode Mode { get; init; }
    // The configured workstation number is transmitted as Workstation ID (RFID SEQ 13).
    public required string WorkstationNumber { get; init; }
    // AUTO prefers RFID equipment values; MANUAL and unavailable RFID fields use station settings.
    public required string LineNumber { get; init; }
    public required string MachineNumber { get; init; }
    public required string Robot { get; init; }
    public required string Model { get; init; }
    public required string Size { get; init; }
    public required string Side { get; init; }
    public required IReadOnlyList<int> IssueCodes { get; init; }
    // Tag-only information is NA when no value is available, including Manual mode.
    public required string LastId { get; init; }
    public required string Season { get; init; }
    public required string Count { get; init; }
    public required string ColorCode { get; init; }
    // Missing Manual times are filled once at the first transmission attempt, then retained on retry.
    public required string InDate { get; init; }
    public required string OutDate { get; init; }
    public string? RawRfid { get; init; }
}
