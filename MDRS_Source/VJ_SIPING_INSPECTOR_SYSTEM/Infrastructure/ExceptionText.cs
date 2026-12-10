using System.ComponentModel;
using System.Globalization;
using System.Net.Http;
using System.Net.Sockets;
using System.Text.Json;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Windows native error messages follow the OS language, even when the application UI is English.
// Format known system errors by code; keep application validation text and diagnostic context intact.
public static class ExceptionText
{
    public static void UseEnglishSystemMessages()
    {
        var english = CultureInfo.GetCultureInfo("en-US");
        CultureInfo.DefaultThreadCurrentUICulture = english;
        CultureInfo.CurrentUICulture = english;
        // CurrentCulture controls dates/numbers and is deliberately left unchanged. EN/VI uses UiTextCatalog.
    }

    public static string English(Exception error) => error switch
    {
        SocketException socket => SocketMessage(socket),
        HttpRequestException http => HttpMessage(http),
        Win32Exception native => WindowsMessage(native.NativeErrorCode),
        OperationCanceledException => "The operation was canceled or the request timed out.",
        TimeoutException => "The operation timed out.",
        JsonException json => $"Invalid JSON data. Path={json.Path ?? "$"}, Line={json.LineNumber}, BytePosition={json.BytePositionInLine}.",
        IOException io when IsWindowsError(io) => WindowsMessage(io.HResult & 0xFFFF),
        UnauthorizedAccessException access when IsWindowsError(access) => WindowsMessage(access.HResult & 0xFFFF),
        AggregateException aggregate => string.Join(" ", aggregate.InnerExceptions.Select(English).Distinct()),
        _ => error.Message
    };

    private static string HttpMessage(HttpRequestException error)
    {
        for (var inner = error.InnerException; inner is not null; inner = inner.InnerException)
            if (inner is SocketException socket) return SocketMessage(socket);
        if (error.StatusCode is { } status) return $"HTTP {(int)status} ({status}).";
        var message = error.HttpRequestError switch
        {
            HttpRequestError.NameResolutionError => "The server name could not be resolved.",
            HttpRequestError.ConnectionError => "The connection to the server failed.",
            HttpRequestError.SecureConnectionError => "The secure connection could not be established.",
            HttpRequestError.UserAuthenticationError => "Server authentication failed.",
            HttpRequestError.ProxyTunnelError => "The proxy connection failed.",
            HttpRequestError.InvalidResponse => "The server returned an invalid HTTP response.",
            HttpRequestError.ResponseEnded => "The server closed the HTTP response unexpectedly.",
            _ => "The HTTP request failed."
        };
        return $"{message} HttpRequestError={error.HttpRequestError}.";
    }

    private static string SocketMessage(SocketException error)
    {
        var message = error.SocketErrorCode switch
        {
            SocketError.NetworkUnreachable => "The network is unreachable.",
            SocketError.HostUnreachable => "The remote host is unreachable.",
            SocketError.NetworkDown => "The network is unavailable.",
            SocketError.ConnectionRefused => "The remote host refused the connection.",
            SocketError.ConnectionReset => "The connection was reset by the remote host.",
            SocketError.ConnectionAborted => "The connection was aborted.",
            SocketError.NetworkReset => "The network connection was reset.",
            SocketError.TimedOut => "The connection timed out.",
            SocketError.HostNotFound or SocketError.NoData or SocketError.TryAgain => "The server name could not be resolved.",
            SocketError.AccessDenied => "Network access was denied.",
            SocketError.AddressNotAvailable => "The local network address is unavailable.",
            SocketError.AddressAlreadyInUse => "The network address is already in use.",
            SocketError.NotConnected => "The socket is not connected.",
            SocketError.OperationAborted or SocketError.Interrupted => "The network operation was canceled.",
            _ => "A network socket error occurred."
        };
        return $"{message} SocketError={error.SocketErrorCode}, NativeError={error.NativeErrorCode}.";
    }

    private static bool IsWindowsError(Exception error) => ((uint)error.HResult & 0xFFFF0000U) == 0x80070000U;

    private static string WindowsMessage(int code)
    {
        var message = code switch
        {
            2 => "The file was not found.",
            3 => "The directory was not found.",
            5 => "Access was denied.",
            15 => "The drive was not found.",
            21 => "The device is not ready.",
            32 or 33 => "The file is being used by another process.",
            53 => "The network path was not found.",
            64 => "The network connection was lost.",
            67 => "The network name was not found.",
            80 or 183 => "The file already exists.",
            87 => "A system parameter is invalid.",
            112 => "The disk is full.",
            121 or 1460 => "The operation timed out.",
            123 => "The file or directory name is invalid.",
            206 => "The file path is too long.",
            995 or 1223 => "The operation was canceled.",
            1225 => "The remote host refused the connection.",
            1231 => "The network is unreachable.",
            1232 => "The remote host is unreachable.",
            _ => "A Windows system error occurred."
        };
        return $"{message} NativeError={code}.";
    }
}
