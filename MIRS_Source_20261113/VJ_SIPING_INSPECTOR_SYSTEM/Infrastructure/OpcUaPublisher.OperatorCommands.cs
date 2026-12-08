using System.Globalization;
using Opc.Ua;
using VJ_SIPING_INSPECTOR_SYSTEM.Application;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

public sealed partial class OpcUaPublisher
{
    public Task<PublishResult> PublishLoadingStopAsync(string lineNumber, string machineNumber, string workstationId,
        CancellationToken cancellationToken = default) =>
        PublishMachineCommandAsync(lineNumber, machineNumber, workstationId, null, cancellationToken);

    public Task<PublishResult> PublishTeamCallAsync(string lineNumber, string machineNumber, string workstationId, int teamCode,
        CancellationToken cancellationToken = default) =>
        PublishMachineCommandAsync(lineNumber, machineNumber, workstationId, teamCode, cancellationToken);

    private async Task<PublishResult> PublishMachineCommandAsync(string lineNumber, string machineNumber, string workstationId,
        int? teamCode, CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        string nodeId;
        string value;
        string details;
        try
        {
            var line = InspectionProtocol.Number(lineNumber, "Line Number", 2, 99);
            var machine = InspectionProtocol.Number(machineNumber, "Machine Number", 2, 99);
            var workstation = InspectionProtocol.Number(workstationId, "Workstation ID", 2, 99);
            if (teamCode is { } team)
            {
                if (team is < 1 or > 3) return new(false, "Team call code must be 01–03.", PublishFailureKind.Configuration);
                nodeId = OpcUaNodeIdBuilder.BuildTeamCall(line, machine);
                value = workstation + team.ToString("D2", CultureInfo.InvariantCulture);
                details = $"Node={nodeId}, Value={value}";
            }
            else
            {
                nodeId = OpcUaNodeIdBuilder.BuildLoadingStop(line, machine);
                value = workstation;
                details = $"Node={nodeId}, WorkstationId={value}";
            }
        }
        catch (InvalidDataException error) { return new(false, error.Message, PublishFailureKind.Configuration); }

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        var connection = ConnectionSnapshot.From(_settings);
        string? endpoint = null;
        try
        {
            if (!connection.Enabled)
                return new(false, $"{details}; OPC UA is disabled.", PublishFailureKind.Configuration);
            var validation = ValidateConnection(connection);
            if (validation is not null) return new(false, $"{details}; {validation}", PublishFailureKind.Configuration);
            var session = await EnsureConnectedAsync(connection, cancellationToken).ConfigureAwait(false);
            endpoint = _currentEndpoint;
            var writes = new WriteValueCollection
            {
                new() { NodeId = NodeId.Parse(nodeId), AttributeId = Attributes.Value,
                    Value = new DataValue { WrappedValue = new Variant(value) } }
            };
            // Send once on the selected connection. A lost reply must not replay an operator command.
            var response = await WriteWithDeadlineAsync(session, writes, cancellationToken).ConfigureAwait(false);
            var destination = $"{DescribeServer(connection, endpoint)}; {details}";
            if (response.Results.Count != 1)
                return new(false, $"{destination}; OPC UA returned an invalid Write response.");
            var status = response.Results[0];
            if (IsConnectionFailure(status.Code)) MarkConnectionLost(connection);
            var statusText = FormatStatusCode(status);
            return new(status.Code == StatusCodes.Good, $"{destination}; Result={statusText}",
                ClassifyFailure(status.Code, inspectionWrite: true), statusText);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested || _recoveryStop.IsCancellationRequested) { throw; }
        catch (Exception error)
        {
            if (endpoint is not null && IsConnectionFailure(error)) MarkConnectionLost(connection);
            else if (endpoint is null) ResetSession();
            var status = error is ServiceResultException service ? service.StatusCode : (uint?)null;
            return new(false, $"{DescribeServer(connection, endpoint)}; {details}; Error=" +
                Sanitize(ExceptionText.English(error.GetBaseException()), connection.Password),
                status.HasValue ? ClassifyFailure(status.Value, inspectionWrite: endpoint is not null) : PublishFailureKind.Transient,
                status.HasValue ? FormatStatusCode(new StatusCode(status.Value)) : null);
        }
        finally { _gate.Release(); }
    }
}
