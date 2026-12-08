using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Basic network/TCP reachability only; OpcUaPublisher performs the actual session check.
public sealed class ConnectivityProbe
{
    public bool IsNetworkAvailable() => NetworkInterface.GetIsNetworkAvailable();

    public async Task<bool> CanConnectToOpcUaAsync(
        string endpointUrl,
        TimeSpan timeout,
        CancellationToken cancellationToken = default)
    {
        if (!Uri.TryCreate(endpointUrl, UriKind.Absolute, out var endpoint) || endpoint.Port <= 0)
        {
            return false;
        }

        using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutSource.CancelAfter(timeout);
        using var client = new TcpClient();
        try
        {
            await client.ConnectAsync(endpoint.Host, endpoint.Port, timeoutSource.Token);
            return client.Connected;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        catch (SocketException)
        {
            return false;
        }
    }
}
