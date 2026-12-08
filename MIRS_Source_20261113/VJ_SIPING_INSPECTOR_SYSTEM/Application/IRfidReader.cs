using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Application;

// Connection state shown by the RFID indicator; it is separate from tag presence.
public enum RfidReaderState
{
    Off,
    Connecting,
    Ready,
    Faulted

}

public sealed record RfidStatusChangedEventArgs(RfidReaderState State, string Message);

// Optional diagnostic stream, emitted before protocol validation so malformed tag data stays visible.
public interface IRfidRawDataSource
{
    event EventHandler<string>? RawDataReceived;
}

public sealed record RfidTagRejectedEventArgs(string RawText, string Reason);

// Protocol failures are separate from communication failures and never represent an accepted inspection.
public interface IRfidTagValidationSource
{
    event EventHandler<RfidTagRejectedEventArgs>? TagRejected;
}

// Device adapter contract; subscribers must marshal background events to the UI thread.
public interface IRfidReader : IAsyncDisposable
{
    event EventHandler<RfidTagData>? TagRead;
    event EventHandler? TagRemoved;
    event EventHandler<RfidStatusChangedEventArgs>? StatusChanged;
    Task StartAsync(CancellationToken cancellationToken = default);
    Task StopAsync(CancellationToken cancellationToken = default);
}
