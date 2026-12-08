namespace VJ_SIPING_INSPECTOR_SYSTEM.Domain;

// Only the configured Workstation ID identifies station telemetry, even while AUTO has no RFID tag.
public sealed record StationStatusWriteRequest(string WorkstationId, ushort Status, ushort Heartbeat)
{
    public const ushort MaintenanceCallStatus = 4;

    public string TagPrefix => $"MIRS.W{InspectionProtocol.Number(WorkstationId, "Workstation ID", 2, 99)}";
    public string StatusNodeId => $"ns=2;s={TagPrefix}.STATUS";
    public string HeartbeatNodeId => $"ns=2;s={TagPrefix}.HEARTBEAT";

    public void Validate()
    {
        _ = TagPrefix;
        if (Status is not (1 or 3 or MaintenanceCallStatus))
            throw new InvalidDataException("Station STATUS must be 1 (normal), 3 (error), or 4 (maintenance call).");
        if (Heartbeat > 1) throw new InvalidDataException("Station HEARTBEAT must be 0 or 1.");
    }
}
