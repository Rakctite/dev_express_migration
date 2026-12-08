using Opc.Ua;
using VJ_SIPING_INSPECTOR_SYSTEM.Application;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

public sealed partial class OpcUaPublisher
{
    public async Task<PublishResult> PublishStationStatusAsync(StationStatusWriteRequest request,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        try { request.Validate(); }
        catch (InvalidDataException error) { return new(false, error.Message, PublishFailureKind.Configuration); }

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        var connection = ConnectionSnapshot.From(_settings);
        var writeStarted = false;
        string? writeEndpoint = null;
        try
        {
            var validation = ValidateConnection(connection);
            if (validation is not null)
            {
                if (!connection.Enabled) { ResetSession(); _configurationFingerprint = null; }
                return new(false, connection.Enabled ? validation : "OPC UA is disabled; station status was not sent.",
                    PublishFailureKind.Configuration);
            }
            var session = await EnsureConnectedAsync(connection, cancellationToken).ConfigureAwait(false);
            writeEndpoint = _currentEndpoint;
            // WORD is a scalar UInt16. It must not enter the 16-string inspection payload or Outbox.
            var writes = new WriteValueCollection
            {
                new() { NodeId = NodeId.Parse(request.StatusNodeId), AttributeId = Attributes.Value,
                    Value = new DataValue { WrappedValue = new Variant(request.Status) } },
                new() { NodeId = NodeId.Parse(request.HeartbeatNodeId), AttributeId = Attributes.Value,
                    Value = new DataValue { WrappedValue = new Variant(request.Heartbeat) } }
            };
            writeStarted = true;
            var response = await WriteWithDeadlineAsync(session, writes, cancellationToken).ConfigureAwait(false);
            if (response.Results.Count != 2)
                return new(false, "OPC UA returned an invalid station Write response; two item results are required.");
            var description = $"{DescribeServer(connection, writeEndpoint)}; " +
                $"Node={request.StatusNodeId}, UInt16={request.Status}, Result={FormatStatusCode(response.Results[0])}; " +
                $"Node={request.HeartbeatNodeId}, UInt16={request.Heartbeat}, Result={FormatStatusCode(response.Results[1])}";
            if (response.Results.Any(code => IsConnectionFailure(code.Code))) MarkConnectionLost(connection);
            var bad = response.Results.FirstOrDefault(code => code.Code != StatusCodes.Good);
            // Each item must be exactly Good; a partial or uncertain response is not a successful report.
            return bad.Code == StatusCodes.Good
                ? new(true, description, StatusCode: FormatStatusCode(new StatusCode(StatusCodes.Good)))
                : new(false, description, ClassifyFailure(bad.Code), FormatStatusCode(bad));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested || _recoveryStop.IsCancellationRequested) { throw; }
        catch (Exception error)
        {
            if (writeStarted && IsConnectionFailure(error)) MarkConnectionLost(connection);
            else ResetSession();
            var status = error is ServiceResultException service ? service.StatusCode : (uint?)null;
            return new(false, $"{DescribeServer(connection, writeEndpoint)}; Station status write failed: " +
                Sanitize(ExceptionText.English(error.GetBaseException()), connection.Password),
                status.HasValue ? ClassifyFailure(status.Value) : PublishFailureKind.Transient,
                status.HasValue ? FormatStatusCode(new StatusCode(status.Value)) : null);
        }
        finally { _gate.Release(); }
    }
}
