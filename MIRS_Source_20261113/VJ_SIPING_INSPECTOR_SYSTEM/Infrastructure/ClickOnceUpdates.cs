using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Linq;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Read the published version; Windows still performs the actual ClickOnce installation.
internal sealed class ClickOnceUpdates(Uri deploymentUrl, Version installedVersion)
{
    private const int ManifestLimit = 256 * 1024;
    private const string AssemblyV1 = "urn:schemas-microsoft-com:asm.v1";
    private const string AssemblyV2 = "urn:schemas-microsoft-com:asm.v2";

    internal Uri DeploymentUrl { get; } = deploymentUrl;

    internal static ClickOnceUpdates? ForCurrentDeployment()
    {
        if (!ClickOnceStartupRegistration.IsDeployed ||
            !Version.TryParse(Environment.GetEnvironmentVariable("ClickOnce_CurrentVersion"), out var version) || version.Revision < 0 ||
            !Uri.TryCreate(Environment.GetEnvironmentVariable("ClickOnce_UpdateLocation"), UriKind.Absolute, out var url) ||
            url.Scheme is not ("http" or "https") || url.UserInfo.Length != 0 || url.Fragment.Length != 0 ||
            !url.AbsolutePath.EndsWith("/MIRS.application", StringComparison.OrdinalIgnoreCase)) return null;

        return new(url, version);
    }

    internal async Task<Version?> CheckAsync(CancellationToken cancellationToken)
    {
        using var client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(4),
            MaxResponseContentBufferSize = ManifestLimit
        };
        using var request = new HttpRequestMessage(HttpMethod.Get, DeploymentUrl);
        request.Headers.CacheControl = new CacheControlHeaderValue { NoCache = true };
        using var response = await client.SendAsync(request, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        using var reader = XmlReader.Create(stream, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            MaxCharactersInDocument = ManifestLimit
        });
        var root = XDocument.Load(reader).Root;
        if (root is null || root.Name.LocalName != "assembly" || !IsAssemblyNamespace(root.Name.NamespaceName)) return null;
        if (!root.Elements().Any(element => IsAssemblyElement(element, "deployment") &&
                (string?)element.Attribute("install") is "true" or "1"))
            return null;
        var identity = root.Elements().FirstOrDefault(element => IsAssemblyElement(element, "assemblyIdentity"));
        if (!string.Equals((string?)identity?.Attribute("name"), "MIRS.application", StringComparison.OrdinalIgnoreCase) ||
            !Version.TryParse((string?)identity?.Attribute("version"), out var latest) || latest.Revision < 0) return null;

        return latest > installedVersion ? latest : null;
    }

    internal static void Launch(Uri deploymentUrl) => Marshal.ThrowExceptionForHR(LaunchApplication(deploymentUrl.AbsoluteUri, IntPtr.Zero, 0));

    private static bool IsAssemblyNamespace(string value) => value is AssemblyV1 or AssemblyV2;
    private static bool IsAssemblyElement(XElement element, string name) =>
        element.Name.LocalName == name && IsAssemblyNamespace(element.Name.NamespaceName);

    [DllImport("dfshim.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static extern int LaunchApplication(string deploymentUrl, IntPtr data, uint flags);
}
