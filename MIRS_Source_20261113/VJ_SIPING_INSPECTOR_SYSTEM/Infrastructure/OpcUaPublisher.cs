using System.Security.Cryptography;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using Opc.Ua;
using Opc.Ua.Client;
using VJ_SIPING_INSPECTOR_SYSTEM.Application;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;
using OpcApplicationConfiguration = Opc.Ua.ApplicationConfiguration;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// OPC UA session adapter using SecurityPolicy None and one serialized Write/check at a time.
public sealed partial class OpcUaPublisher : IStationStatusPublisher, IDisposable
{
    private const int DiscoveryTimeoutMilliseconds = 5_000;
    private const uint SessionTimeoutMilliseconds = 30_000;
    private static readonly TimeSpan TcpConnectionTimeout = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan ConnectionAttemptTimeout = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan WriteTimeout = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan ActiveRecoveryInterval = TimeSpan.FromSeconds(30);
    private static readonly string[] PayloadItemNames =
    [
        "LastId", "Season", "Model", "Size", "Side", "LineNumber", "MachineNumber", "Robot",
        "Count", "ColorCode", "InDate", "OutDate", "WorkstationId", "IssueCode1", "IssueCode2", "IssueCode3"
    ];
    private readonly OpcUaSettings _settings;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly ITelemetryContext _telemetry;
    private readonly ISessionFactory _sessionFactory;
    private readonly CsvLogService? _logger;
    private readonly Func<OpcUaSettings, CancellationToken, Task<ISession>>? _sessionConnector;
    private readonly TimeProvider _time;
    private readonly CancellationTokenSource _recoveryStop = new();
    private readonly Dictionary<string, string> _connectionErrors = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _connectionAttemptsLock = new();
    private readonly Dictionary<string, ConnectionAttempt> _connectionAttempts = new(StringComparer.OrdinalIgnoreCase);
    private OpcApplicationConfiguration? _configuration;
    private ISession? _session;
    private string? _configurationFingerprint;
    private string? _currentEndpoint;
    private string? _lastConnectedEndpoint;
    private string? _preferredEndpoint;
    private Task? _activeRecoveryTask;
    private CancellationTokenSource? _activeRecoveryCancellation;
    private long _lastActiveRecoveryTimestamp;
    private string? _activeRecoveryError;
    private volatile bool _sessionUnhealthy;
    private bool _disposed;

    // The optional connector supports isolated transport tests without connecting to field servers.
    public OpcUaPublisher(OpcUaSettings settings, CsvLogService? logger = null,
        Func<OpcUaSettings, CancellationToken, Task<ISession>>? sessionConnector = null,
        TimeProvider? timeProvider = null)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _telemetry = DefaultTelemetry.Create(_ => { });
        _sessionFactory = new DefaultSessionFactory(_telemetry);
        _logger = logger;
        _sessionConnector = sessionConnector;
        _time = timeProvider ?? TimeProvider.System;
    }

    public string? CurrentEndpointUrl => Volatile.Read(ref _currentEndpoint);

    public Task<PublishResult> PublishAsync(InspectionResult result, CancellationToken cancellationToken = default) =>
        PublishAsync(new OpcUaWriteRequest(result.EventId,
            OpcUaNodeIdBuilder.Build(result.LineNumber, result.MachineNumber, result.Robot),
            OpcUaPayloadBuilder.Build(result)), cancellationToken);

    public async Task<PublishResult> PublishAsync(
        OpcUaWriteRequest request,
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var connection = ConnectionSnapshot.From(_settings);
        var validationMessage = ValidateConnection(connection);
        if (validationMessage is not null)
            return new(false, validationMessage, PublishFailureKind.Configuration);

        try
        {
            NodeId.Parse(request.NodeId);
            if (request.Payload is null || request.Payload.Length != 16)
                throw new InvalidDataException("An OPC UA inspection must contain exactly 16 items.");
            request = OpcUaPayloadBuilder.NormalizeRequest(request);
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidDataException or ServiceResultException)
        {
            return new(false, ExceptionText.English(exception), PublishFailureKind.Permanent);
        }

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        var writeStarted = false;
        string? writeEndpoint = null;
        try
        {
            // A queued call must not use a stale pair/identity after SETTINGS APPLY or OPC OFF.
            connection = ConnectionSnapshot.From(_settings);
            validationMessage = ValidateConnection(connection);
            if (validationMessage is not null)
            {
                if (!connection.Enabled) { ResetSession(); _configurationFingerprint = null; }
                return new(false, validationMessage, PublishFailureKind.Configuration);
            }
            var session = await EnsureConnectedAsync(connection, cancellationToken).ConfigureAwait(false);
            writeEndpoint = _currentEndpoint;
            writeStarted = true;
            var (result, connectionLost) = await WriteAsync(session, request.NodeId, request.Payload, cancellationToken).ConfigureAwait(false);
            if (connectionLost) MarkConnectionLost(connection);
            // No immediate second Write: an unconfirmed response may already have been applied remotely.
            return result with { Message = $"{DescribeServer(connection, writeEndpoint)}; {result.Message}" };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested || _recoveryStop.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            if (writeStarted && IsConnectionFailure(exception)) MarkConnectionLost(connection);
            else ResetSession();
            var status = exception is ServiceResultException serviceException ? serviceException.StatusCode : (uint?)null;
            return new(false,
                $"{DescribeServer(connection, writeEndpoint)}; OPC UA write failed. {Describe(request)}, " +
                $"Error={Sanitize(ExceptionText.English(exception.GetBaseException()), connection.Password)}",
                status.HasValue ? ClassifyFailure(status.Value, inspectionWrite: writeStarted) : PublishFailureKind.Transient,
                status.HasValue ? FormatStatusCode(new StatusCode(status.Value)) : null)
            {
                NodeAddressRejected = writeStarted && IsNodeAddressRejection(status)
            };
        }
        finally { _gate.Release(); }
    }

    public static string Describe(OpcUaWriteRequest request) =>
        $"Node={request.NodeId}, Items={request.Payload.Length}, Payload={FormatPayload(request.Payload)}";

    private static bool IsNodeAddressRejection(uint? status) =>
        status is StatusCodes.BadNodeIdInvalid or StatusCodes.BadNodeIdUnknown;

    private static PublishFailureKind ClassifyFailure(uint status, bool inspectionWrite = false) => status switch
    {
        // An access denial during login is a connection setting problem. During Write it rejects the inspection.
        StatusCodes.BadUserAccessDenied or StatusCodes.BadIndexRangeDataMismatch or
        StatusCodes.BadDataEncodingUnsupported or StatusCodes.BadLocaleNotSupported when inspectionWrite
            => PublishFailureKind.Permanent,
        StatusCodes.BadNodeIdInvalid or StatusCodes.BadNodeIdUnknown or StatusCodes.BadAttributeIdInvalid or
        StatusCodes.BadTypeMismatch or StatusCodes.BadOutOfRange or StatusCodes.BadWriteNotSupported or
        StatusCodes.BadNotWritable or StatusCodes.BadIndexRangeInvalid or StatusCodes.BadIndexRangeNoData
            => PublishFailureKind.Permanent,
        StatusCodes.BadUserAccessDenied or StatusCodes.BadIdentityTokenInvalid or StatusCodes.BadIdentityTokenRejected
            => PublishFailureKind.Configuration,
        _ => PublishFailureKind.Transient
    };

    public async Task<PublishResult> CheckConnectionAsync(
        CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var connection = ConnectionSnapshot.From(_settings);
        var validationMessage = ValidateConnection(connection);

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            connection = ConnectionSnapshot.From(_settings);
            validationMessage = ValidateConnection(connection);
            if (validationMessage is not null)
            {
                if (!connection.Enabled)
                {
                    ResetSession();
                    _configurationFingerprint = null;
                }

                return new PublishResult(false, validationMessage);
            }

            try
            {
                var session = await EnsureConnectedAsync(connection, cancellationToken).ConfigureAwait(false);
                return session.Connected
                    ? new PublishResult(
                        true,
                        $"{DescribeServer(connection, _currentEndpoint)}; connected with {FormatAuthenticationMode(connection.AuthenticationMode)} authentication.")
                    : new PublishResult(false, "OPC UA session is not connected.");
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested || _recoveryStop.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                ResetSession();
                return new PublishResult(
                    false,
                    $"OPC UA connection failed: {Sanitize(ExceptionText.English(exception.GetBaseException()), connection.Password)}");
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        // Cancel and join the background connection probe before disposing its shared gate.
        _recoveryStop.Cancel();
        Task? recovery;
        _gate.Wait();
        try
        {
            _disposed = true;
            ResetSession();
            recovery = _activeRecoveryTask;
        }
        finally
        {
            _gate.Release();
        }
        try { recovery?.GetAwaiter().GetResult(); }
        finally { _gate.Dispose(); _recoveryStop.Dispose(); }
    }

    private async Task<ISession> EnsureConnectedAsync(
        ConnectionSnapshot connection,
        CancellationToken cancellationToken)
    {
        var fingerprint = CreateFingerprint(connection);
        if (!string.Equals(_configurationFingerprint, fingerprint, StringComparison.Ordinal))
        {
            ResetSession();
            _configurationFingerprint = fingerprint;
            _preferredEndpoint = connection.EndpointUrl;
            _lastConnectedEndpoint = null;
            _connectionErrors.Clear();
            _activeRecoveryError = null;
        }
        if (_session is { Connected: true } && !_sessionUnhealthy && !_session.KeepAliveStopped)
        {
            StartActiveRecovery(connection);
            return _session;
        }
        if (_session is not null) MarkConnectionLost(connection);

        var endpoints = string.IsNullOrWhiteSpace(connection.StandbyEndpointUrl)
            ? new[] { connection.EndpointUrl }
            : new[] { connection.EndpointUrl, connection.StandbyEndpointUrl };
        if (endpoints.Length == 2 && string.Equals(_preferredEndpoint, endpoints[1], StringComparison.OrdinalIgnoreCase))
            Array.Reverse(endpoints);
        Exception? lastError = null;
        foreach (var endpoint in endpoints)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                var selected = connection with { EndpointUrl = endpoint };
                var session = await OpenSessionAsync(selected, cancellationToken).ConfigureAwait(false);
                _session = session;
                _currentEndpoint = endpoint;
                _sessionUnhealthy = false;
                session.KeepAliveInterval = 1000;
                session.KeepAlive += OnKeepAlive;
                if (!session.Connected) throw new ServiceResultException(StatusCodes.BadServerNotConnected);
                _preferredEndpoint = endpoint;
                _lastActiveRecoveryTimestamp = _time.GetTimestamp();
                _connectionErrors.Remove(endpoint);
                var switched = _lastConnectedEndpoint is not null &&
                    !string.Equals(_lastConnectedEndpoint, endpoint, StringComparison.OrdinalIgnoreCase);
                await LogConnectionAsync(switched || endpoint == connection.StandbyEndpointUrl ? "Failover" : "Connect", "Success",
                    $"{DescribeServer(connection, endpoint)}; Previous={_lastConnectedEndpoint ?? "none"}.").ConfigureAwait(false);
                _lastConnectedEndpoint = endpoint;
                return session;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested || _recoveryStop.IsCancellationRequested) { ResetSession(); throw; }
            catch (Exception exception)
            {
                ResetSession();
                lastError = exception;
                var error = Sanitize(ExceptionText.English(exception.GetBaseException()), connection.Password);
                if (!_connectionErrors.TryGetValue(endpoint, out var previous) || previous != error)
                {
                    _connectionErrors[endpoint] = error;
                    await LogConnectionAsync("Connect", "Failed", $"{DescribeServer(connection, endpoint)}; Error={error}").ConfigureAwait(false);
                }
                // Authentication, certificate and configuration errors must not be hidden by switching servers.
                if (!IsConnectionFailure(exception)) throw;
            }
        }
        throw new ServiceResultException(StatusCodes.BadServerNotConnected,
            "No configured OPC UA server is reachable. " + Sanitize((lastError is null ? "Connection failed." : ExceptionText.English(lastError.GetBaseException())), connection.Password));
    }

    private async Task<ISession> OpenSessionAsync(ConnectionSnapshot connection, CancellationToken cancellationToken)
    {
        ConnectionAttempt attempt;
        lock (_connectionAttemptsLock)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _recoveryStop.Token.ThrowIfCancellationRequested();
            // An SDK call that ignores cancellation may finish late; never accumulate parallel retries for that endpoint.
            if (_connectionAttempts.ContainsKey(connection.EndpointUrl))
                throw new TimeoutException("An earlier OPC UA connection is still closing. Endpoint=" + connection.EndpointUrl);
            var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _recoveryStop.Token);
            stop.CancelAfter(ConnectionAttemptTimeout);
            attempt = new ConnectionAttempt(connection.EndpointUrl, stop);
            _connectionAttempts.Add(connection.EndpointUrl, attempt);
            // Keep synchronous SDK setup off the UI thread and include it in the complete connection budget.
            attempt.OpenTask = Task.Run(() => OpenUnboundedSessionAsync(connection, stop.Token));
        }
        try
        {
            var session = await attempt.OpenTask.WaitAsync(ConnectionAttemptTimeout, attempt.Stop.Token).ConfigureAwait(false);
            attempt.Stop.Token.ThrowIfCancellationRequested();
            CompleteConnectionAttempt(attempt);
            return session;
        }
        catch (Exception error)
        {
            var timedOut = error is TimeoutException ||
                error is OperationCanceledException && attempt.Stop.IsCancellationRequested;
            if (attempt.OpenTask.IsCompleted && !attempt.OpenTask.IsCompletedSuccessfully)
            {
                _ = attempt.OpenTask.Exception; // Observe faults even when cancellation won the race.
                CompleteConnectionAttempt(attempt);
            }
            else
            {
                // Do not wait for an uncooperative SDK call or its socket cleanup on the UI/Write gate.
                _ = Task.Run(() => RetireConnectionAttemptAsync(attempt));
            }
            if (!cancellationToken.IsCancellationRequested && !_recoveryStop.IsCancellationRequested &&
                timedOut)
                throw new TimeoutException("OPC UA connection timed out (5-second limit). Endpoint=" + connection.EndpointUrl, error);
            throw;
        }
    }

    private Task<ISession> OpenUnboundedSessionAsync(ConnectionSnapshot connection, CancellationToken cancellationToken) =>
        _sessionConnector is null
            ? ConnectSessionAsync(connection, cancellationToken)
            : _sessionConnector(new OpcUaSettings
            {
                EndpointUrl = connection.EndpointUrl, StandbyEndpointUrl = string.Empty, Enabled = connection.Enabled,
                AuthenticationMode = connection.AuthenticationMode, UserId = connection.UserId, Password = connection.Password
            }, cancellationToken);

    private async Task RetireConnectionAttemptAsync(ConnectionAttempt attempt)
    {
        try { await attempt.Stop.CancelAsync().ConfigureAwait(false); }
        catch { /* Cancellation callbacks must not prevent observing/disposing a late session. */ }
        try { CloseSession(await attempt.OpenTask.ConfigureAwait(false)); }
        catch { /* A failed abandoned connection has no session to adopt or retry immediately. */ }
        finally { CompleteConnectionAttempt(attempt); }
    }

    private void CompleteConnectionAttempt(ConnectionAttempt attempt)
    {
        lock (_connectionAttemptsLock)
        {
            if (_connectionAttempts.TryGetValue(attempt.Endpoint, out var current) && ReferenceEquals(current, attempt))
                _connectionAttempts.Remove(attempt.Endpoint);
        }
        attempt.Stop.Dispose();
    }

    // Called under _gate. Opening Active runs separately so a timeout cannot stall healthy Standby writes.
    private void StartActiveRecovery(ConnectionSnapshot connection)
    {
        if (_recoveryStop.IsCancellationRequested || _activeRecoveryTask is { IsCompleted: false } ||
            string.IsNullOrWhiteSpace(connection.StandbyEndpointUrl) ||
            !string.Equals(_currentEndpoint, connection.StandbyEndpointUrl, StringComparison.OrdinalIgnoreCase) ||
            _time.GetElapsedTime(_lastActiveRecoveryTimestamp) < ActiveRecoveryInterval) return;

        _lastActiveRecoveryTimestamp = _time.GetTimestamp();
        var standby = _session!;
        var stop = CancellationTokenSource.CreateLinkedTokenSource(_recoveryStop.Token);
        _activeRecoveryCancellation = stop;
        _activeRecoveryTask = Task.Run(() => RecoverActiveAsync(connection, standby, stop));
    }

    private bool IsCurrentRecovery(ConnectionSnapshot connection, ISession standby) =>
        !_disposed && ReferenceEquals(_session, standby) &&
        string.Equals(_currentEndpoint, connection.StandbyEndpointUrl, StringComparison.OrdinalIgnoreCase) &&
        ConnectionSnapshot.From(_settings) is { Enabled: true } current &&
        string.Equals(CreateFingerprint(current), CreateFingerprint(connection), StringComparison.Ordinal);

    private async Task RecoverActiveAsync(ConnectionSnapshot connection, ISession standby, CancellationTokenSource stop)
    {
        ISession? candidate = null;
        var token = stop.Token;
        try
        {
            // Establish a real authenticated OPC session, but never write an inspection during probing.
            token.ThrowIfCancellationRequested();
            candidate = await OpenSessionAsync(connection, token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            await _gate.WaitAsync(token).ConfigureAwait(false);
            try
            {
                token.ThrowIfCancellationRequested();
                if (!IsCurrentRecovery(connection, standby)) return;
                if (!candidate.Connected || candidate.KeepAliveStopped)
                    throw new ServiceResultException(StatusCodes.BadServerNotConnected);
                candidate.KeepAliveInterval = 1000;
                candidate.KeepAlive += OnKeepAlive;
                // This gate also owns Write: the old in-flight Write has completed before switching.
                _sessionUnhealthy = false;
                _session = candidate;
                candidate = null;
                _currentEndpoint = connection.EndpointUrl;
                _preferredEndpoint = connection.EndpointUrl;
                _lastConnectedEndpoint = connection.EndpointUrl;
                _activeRecoveryError = null;
                _connectionErrors.Remove(connection.EndpointUrl);
                CloseSession(standby);
                await LogConnectionAsync("Failback", "Success",
                    $"{DescribeServer(connection, connection.EndpointUrl)}; Previous={connection.StandbyEndpointUrl}; Active connection recovered.").ConfigureAwait(false);
            }
            finally { _gate.Release(); }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception exception)
        {
            // Any failed recovery probe leaves the current Standby session and Outbox untouched.
            await _gate.WaitAsync().ConfigureAwait(false);
            try
            {
                if (!token.IsCancellationRequested && IsCurrentRecovery(connection, standby))
                {
                    var error = Sanitize(ExceptionText.English(exception.GetBaseException()), connection.Password);
                    if (_activeRecoveryError != error)
                    {
                        _activeRecoveryError = error;
                        await LogConnectionAsync("ActiveRecovery", "Failed",
                            $"{DescribeServer(connection, connection.EndpointUrl)}; Standby retained; RetrySeconds=30; Error={error}").ConfigureAwait(false);
                    }
                }
            }
            finally { _gate.Release(); }
        }
        finally
        {
            CloseSession(candidate);
            await _gate.WaitAsync().ConfigureAwait(false);
            try
            {
                if (IsCurrentRecovery(connection, standby))
                    _lastActiveRecoveryTimestamp = _time.GetTimestamp();
                if (ReferenceEquals(_activeRecoveryCancellation, stop)) _activeRecoveryCancellation = null;
            }
            finally { _gate.Release(); stop.Dispose(); }
        }
    }

    private async Task<ISession> ConnectSessionAsync(ConnectionSnapshot connection, CancellationToken cancellationToken)
    {
        // Reject an unreachable TCP endpoint before the SDK falls back to a long OS connection timeout.
        var reachable = await new ConnectivityProbe().CanConnectToOpcUaAsync(
            connection.EndpointUrl, TcpConnectionTimeout, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        if (!reachable) throw new ServiceResultException(StatusCodes.BadServerNotConnected,
            "TCP endpoint is unavailable (2-second connection limit). Endpoint=" + connection.EndpointUrl);
        _configuration ??= await CreateConfigurationAsync().ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        var selectedEndpoint = await CoreClientUtils.SelectEndpointAsync(
            _configuration,
            connection.EndpointUrl,
            useSecurity: false,
            DiscoveryTimeoutMilliseconds,
            _telemetry,
            cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        var endpoint = new ConfiguredEndpoint(
            null,
            selectedEndpoint,
            EndpointConfiguration.Create(_configuration));
        var identity = connection.AuthenticationMode switch
        {
            OpcUaAuthenticationMode.Anonymous => new UserIdentity(),
            OpcUaAuthenticationMode.UserNamePassword => new UserIdentity(
                connection.UserId,
                Encoding.UTF8.GetBytes(connection.Password)),
            _ => throw new InvalidOperationException("Unsupported OPC UA authentication mode.")
        };
        var session = await _sessionFactory.CreateAsync(
            _configuration,
            endpoint,
            updateBeforeConnect: false,
            checkDomain: false,
            sessionName: "MIRS OPC UA Client",
            SessionTimeoutMilliseconds,
            identity,
            preferredLocales: null,
            cancellationToken).ConfigureAwait(false);
        if (cancellationToken.IsCancellationRequested)
        {
            CloseSession(session);
            cancellationToken.ThrowIfCancellationRequested();
        }
        return session;
    }

    private static async Task<(PublishResult Result, bool ConnectionLost)> WriteAsync(
        ISession session,
        string nodeId,
        string[] payload,
        CancellationToken cancellationToken)
    {
        var writes = new WriteValueCollection
        {
            new()
            {
                NodeId = NodeId.Parse(nodeId),
                AttributeId = Attributes.Value,
                Value = new DataValue
                {
                    WrappedValue = new Variant(payload)
                }
            }
        };
        var response = await WriteWithDeadlineAsync(session, writes, cancellationToken).ConfigureAwait(false);
        if (response.Results.Count != 1)
        {
            return (new PublishResult(
                false,
                $"OPC UA returned an invalid Write response. Node={nodeId}, Items={payload.Length}, " +
                $"Payload={FormatPayload(payload)}"), false);
        }

        var statusCode = response.Results[0];
        // Only the individual result Good (0x00000000) confirms delivery; this is not a business ACK.
        var result = statusCode.Code == StatusCodes.Good
            ? new PublishResult(
                true,
                $"OPC UA write succeeded. Node={nodeId}, Items={payload.Length}, " +
                $"Status={FormatStatusCode(statusCode)}, Payload={FormatPayload(payload)}",
                StatusCode: FormatStatusCode(statusCode))
            : new PublishResult(
                false,
                $"OPC UA write rejected. Node={nodeId}, Items={payload.Length}, " +
                $"Status={FormatStatusCode(statusCode)}, Payload={FormatPayload(payload)}",
                ClassifyFailure(statusCode.Code, inspectionWrite: true), FormatStatusCode(statusCode))
            {
                NodeAddressRejected = IsNodeAddressRejection(statusCode.Code)
            };
        return (result, IsConnectionFailure(statusCode.Code));
    }

    private static async Task<WriteResponse> WriteWithDeadlineAsync(ISession session, WriteValueCollection writes,
        CancellationToken cancellationToken)
    {
        using var writeStop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        writeStop.CancelAfter(WriteTimeout);
        var write = session.WriteAsync(null, writes, writeStop.Token);
        try { return await write.WaitAsync(writeStop.Token).ConfigureAwait(false); }
        catch (OperationCanceledException)
        {
            // A late reply cannot change this attempt's result. Observe any eventual SDK fault.
            _ = write.ContinueWith(task => _ = task.Exception, CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            cancellationToken.ThrowIfCancellationRequested();
            throw new TimeoutException("OPC UA Write timed out (5-second limit).");
        }
    }

    private async Task<OpcApplicationConfiguration> CreateConfigurationAsync()
    {
        // SDK certificate-store configuration is local; no customer certificate login is requested.
        var pkiRoot = Path.Combine(AppPaths.Config, "OpcUaPki");
        var configuration = new OpcApplicationConfiguration(_telemetry)
        {
            ApplicationName = "MIRS OPC UA Client",
            ApplicationUri = $"urn:{Utils.GetHostName()}:MIRS:OpcUaClient",
            ApplicationType = ApplicationType.Client,
            SecurityConfiguration = new SecurityConfiguration
            {
                ApplicationCertificate = new CertificateIdentifier
                {
                    StoreType = CertificateStoreType.Directory,
                    StorePath = Path.Combine(pkiRoot, "own"),
                    SubjectName = "CN=MIRS OPC UA Client"
                },
                TrustedPeerCertificates = CreateTrustList(pkiRoot, "trusted"),
                TrustedIssuerCertificates = CreateTrustList(pkiRoot, "issuers"),
                RejectedCertificateStore = CreateTrustList(pkiRoot, "rejected"),
                AutoAcceptUntrustedCertificates = true,
                AddAppCertToTrustedStore = false,
                RejectSHA1SignedCertificates = false,
                MinimumCertificateKeySize = 1024
            },
            TransportConfigurations = [],
            TransportQuotas = new TransportQuotas
            {
                OperationTimeout = 5_000,
                MaxStringLength = 1_048_576,
                MaxByteStringLength = 1_048_576,
                MaxArrayLength = 65_535,
                MaxMessageSize = 4_194_304,
                MaxBufferSize = 65_535,
                ChannelLifetime = 30_000,
                SecurityTokenLifetime = 3_600_000
            },
            ClientConfiguration = new ClientConfiguration
            {
                DefaultSessionTimeout = (int)SessionTimeoutMilliseconds,
                MinSubscriptionLifetime = 10_000
            },
            TraceConfiguration = new TraceConfiguration()
        };
        await configuration.ValidateAsync(ApplicationType.Client).ConfigureAwait(false);
        configuration.CertificateValidator.CertificateValidation += (_, eventArgs) => eventArgs.Accept = true;
        return configuration;
    }

    private static CertificateTrustList CreateTrustList(string root, string folder) => new()
    {
        StoreType = CertificateStoreType.Directory,
        StorePath = Path.Combine(root, folder)
    };

    private static string? ValidateConnection(ConnectionSnapshot connection)
    {
        if (!connection.Enabled)
        {
            return "OPC UA is disabled. The result remains in Outbox.";
        }

        var endpointError = OpcUaSettings.ValidateEndpoints(connection.EndpointUrl, connection.StandbyEndpointUrl);
        if (endpointError is not null) return endpointError;

        if (!Enum.IsDefined(connection.AuthenticationMode))
        {
            return "OPC UA authentication mode is invalid.";
        }

        if (connection.AuthenticationMode == OpcUaAuthenticationMode.Anonymous)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(connection.UserId))
        {
            return "OPC UA login ID is empty.";
        }

        return string.IsNullOrEmpty(connection.Password)
            ? "OPC UA password is empty."
            : null;
    }

    private void ResetSession()
    {
        _activeRecoveryCancellation?.Cancel();
        var previous = _session;
        _session = null;
        _currentEndpoint = null;
        _sessionUnhealthy = false;
        CloseSession(previous);
    }

    private void CloseSession(ISession? session)
    {
        if (session is null) return;
        try { session.KeepAlive -= OnKeepAlive; }
        catch { /* Broken event cleanup must not interrupt a confirmed Write or server switch. */ }
        try { session.Dispose(); }
        catch { /* A broken transport must not block failover or change a confirmed Write result. */ }
    }

    private void OnKeepAlive(ISession session, KeepAliveEventArgs args)
    {
        if (ReferenceEquals(session, _session) && ServiceResult.IsBad(args.Status)) _sessionUnhealthy = true;
    }

    private void MarkConnectionLost(ConnectionSnapshot connection)
    {
        var failed = _currentEndpoint;
        ResetSession();
        _preferredEndpoint = !string.IsNullOrWhiteSpace(connection.StandbyEndpointUrl) &&
            string.Equals(failed, connection.EndpointUrl, StringComparison.OrdinalIgnoreCase)
            ? connection.StandbyEndpointUrl : connection.EndpointUrl;
    }

    private static bool IsConnectionFailure(Exception error) =>
        error is IOException or SocketException or TimeoutException or OperationCanceledException ||
        error is ServiceResultException service && IsConnectionFailure(service.StatusCode) ||
        error.InnerException is not null && IsConnectionFailure(error.InnerException);

    private static bool IsConnectionFailure(uint status) => status is
        StatusCodes.BadCommunicationError or StatusCodes.BadConnectionClosed or StatusCodes.BadServerNotConnected or
        StatusCodes.BadSessionClosed or StatusCodes.BadSessionIdInvalid or StatusCodes.BadSecureChannelClosed or
        StatusCodes.BadSecureChannelIdInvalid or StatusCodes.BadTimeout or StatusCodes.BadNoCommunication or
        StatusCodes.BadNotConnected or StatusCodes.BadServerHalted or StatusCodes.BadShutdown;

    private static string DescribeServer(ConnectionSnapshot connection, string? endpoint) =>
        $"Server={(string.Equals(endpoint, connection.StandbyEndpointUrl, StringComparison.OrdinalIgnoreCase) ? "STANDBY" : "ACTIVE")}, " +
        $"Endpoint={endpoint ?? connection.EndpointUrl}";

    private async Task LogConnectionAsync(string action, string result, string message)
    {
        if (_logger is null) return;
        try { await _logger.WriteCommunicationAsync("OPC UA", action, result, message).ConfigureAwait(false); }
        catch { /* Diagnostic logging cannot repeat a Write or interrupt server switching. */ }
    }

    private static string CreateFingerprint(ConnectionSnapshot connection)
    {
        var bytes = Encoding.UTF8.GetBytes(
            $"{connection.EndpointUrl}\0{connection.StandbyEndpointUrl}\0{connection.AuthenticationMode}\0{connection.UserId}\0{connection.Password}");
        return Convert.ToHexString(SHA256.HashData(bytes));
    }

    private static string FormatAuthenticationMode(OpcUaAuthenticationMode authenticationMode) =>
        authenticationMode == OpcUaAuthenticationMode.Anonymous
            ? "Anonymous"
            : "ID / Password";

    private static string FormatStatusCode(StatusCode statusCode) =>
        $"{statusCode} [0x{statusCode.Code:X8}]";

    private static string FormatPayload(IReadOnlyList<string> payload) =>
        string.Join(
            ", ",
            payload.Select((value, index) =>
                $"[{index}] {(index < PayloadItemNames.Length ? PayloadItemNames[index] : $"Item{index}")}=" +
                JsonSerializer.Serialize(value)));

    private static string Sanitize(string message, string password) =>
        string.IsNullOrEmpty(password)
            ? message
            : message.Replace(password, "***", StringComparison.Ordinal);

    private sealed class ConnectionAttempt(string endpoint, CancellationTokenSource stop)
    {
        public string Endpoint { get; } = endpoint;
        public CancellationTokenSource Stop { get; } = stop;
        public Task<ISession> OpenTask { get; set; } = null!;
    }

    private sealed record ConnectionSnapshot(
        string EndpointUrl,
        string StandbyEndpointUrl,
        OpcUaAuthenticationMode AuthenticationMode,
        string UserId,
        string Password,
        bool Enabled)
    {
        public static ConnectionSnapshot From(OpcUaSettings settings)
        {
            lock (settings)
                return new(settings.EndpointUrl?.Trim() ?? string.Empty, settings.StandbyEndpointUrl?.Trim() ?? string.Empty,
                    settings.AuthenticationMode, settings.UserId?.Trim() ?? string.Empty, settings.Password ?? string.Empty, settings.Enabled);
        }
    }
}
