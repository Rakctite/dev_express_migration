using VJ_SIPING_INSPECTOR_SYSTEM.Domain;
using System.Text.Json.Serialization;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Configuration;

// System identity and device connections stored in Config/settings.json.
public sealed class AppSettings
{
    public const string DefaultSettingsPassword = "1234";
    // Local Settings UI PIN only; keep it as text so leading zeroes are preserved.
    public string SettingsPassword { get; set; } = DefaultSettingsPassword;
    public RunMode RunMode { get; set; } = RunMode.Manual;
    public string WorkstationNumber { get; set; } = "01";
    public string LineNumber { get; set; } = "1";
    public string MachineNumber { get; set; } = "1";
    // MANUAL-only line assignment. AUTO always uses the RFID model instead.
    public string ManualProductionModel { get; set; } = InspectionProtocol.Free3;
    public string ProcessName { get; set; } = "Robotic Siping";
    public string Language { get; set; } = "en";
    public bool ShowEmergencyStopButton { get; set; }
    public bool ShowMaintenanceCallButton { get; set; } = true;
    public ShiftSchedule ShiftSchedule { get; set; } = ShiftSchedule.Default;
    public int LogRetentionDays { get; set; } = 31;
    public List<string> Workstations { get; set; } = ["01"];
    // Operator choices are loaded separately from inspection-options.json, not duplicated here.
    [JsonIgnore]
    public InspectionOptions InspectionOptions { get; set; } = new();
    [JsonIgnore]
    public List<string> Robots { get => InspectionOptions.Robots; set => InspectionOptions.Robots = value; }
    [JsonIgnore]
    public List<ProtocolValueMapping> RobotMappings { get => InspectionOptions.RobotMappings; set => InspectionOptions.RobotMappings = value; }
    [JsonIgnore]
    public List<ProtocolValueMapping> ModelMappings { get => InspectionOptions.ModelMappings; set => InspectionOptions.ModelMappings = value; }
    [JsonIgnore]
    public List<ProtocolValueMapping> SizeMappings { get => InspectionOptions.SizeMappings; set => InspectionOptions.SizeMappings = value; }
    [JsonIgnore]
    public List<string> Sides { get => InspectionOptions.Sides; set => InspectionOptions.Sides = value; }
    [JsonIgnore]
    public List<ProtocolValueMapping> SideMappings { get => InspectionOptions.SideMappings; set => InspectionOptions.SideMappings = value; }

    [JsonIgnore]
    public IReadOnlyList<string> Models =>
        ModelMappings.Select(mapping => mapping.Display).ToArray();

    [JsonIgnore]
    public IReadOnlyList<string> ShoeSizes =>
        SizeMappings.Select(mapping => mapping.Display).ToArray();

    public RfidSettings Rfid { get; set; } = new();
    public OpcUaSettings OpcUa { get; set; } = new();

    public static bool IsValidSettingsPassword(string? value) =>
        value is { Length: 4 } && value.All(character => character is >= '0' and <= '9');

    public string ResolveModelProtocolValue(string value) =>
        ResolveProtocolValue(ModelMappings, value, InspectionProtocol.ModelAlias);

    public string ResolveSizeProtocolValue(string value) =>
        ResolveProtocolValue(SizeMappings, value, InspectionProtocol.SizeAlias);

    public string ResolveRobotProtocolValue(string value) =>
        ResolveProtocolValue(RobotMappings, value, InspectionProtocol.RobotAlias);

    public string ResolveSideProtocolValue(string value) =>
        ResolveProtocolValue(SideMappings, value, InspectionProtocol.SideAlias);

    public string ResolveRobotDisplayValue(string value) =>
        ResolveDisplayValue(RobotMappings, value, InspectionProtocol.RobotAlias);

    public string ResolveSideDisplayValue(string value) =>
        ResolveDisplayValue(SideMappings, value, InspectionProtocol.SideAlias);

    public string ResolveModelDisplayValue(string value) =>
        ResolveDisplayValue(ModelMappings, value, InspectionProtocol.ModelAlias);

    public ProtocolValueMapping? FindModelMapping(string? value) => string.IsNullOrWhiteSpace(value) ? null :
        ModelMappings.FirstOrDefault(item => string.Equals(item.Display.Trim(), value.Trim(), StringComparison.OrdinalIgnoreCase) ||
                                            string.Equals(InspectionProtocol.ModelAlias(item.Protocol), InspectionProtocol.ModelAlias(value), StringComparison.OrdinalIgnoreCase));

    public string ResolveSizeDisplayValue(string value) =>
        ResolveDisplayValue(SizeMappings, value, InspectionProtocol.SizeAlias);

    private static string ResolveProtocolValue(
        IEnumerable<ProtocolValueMapping> mappings,
        string value, Func<string?, string> canonicalize)
    {
        // Explicit lookup only: preserve unknown values instead of guessing a protocol code.
        var normalized = value.Trim();
        var mapping = mappings.FirstOrDefault(item => string.Equals(item.Display.Trim(), normalized, StringComparison.OrdinalIgnoreCase))
            ?? mappings.FirstOrDefault(item => string.Equals(canonicalize(item.Protocol), canonicalize(normalized), StringComparison.OrdinalIgnoreCase));
        return canonicalize(mapping?.Protocol ?? normalized);
    }

    private static string ResolveDisplayValue(
        IEnumerable<ProtocolValueMapping> mappings,
        string value, Func<string?, string> canonicalize)
    {
        var normalized = value.Trim();
        var mapping = mappings.FirstOrDefault(item => string.Equals(canonicalize(item.Protocol), canonicalize(normalized), StringComparison.OrdinalIgnoreCase))
            ?? mappings.FirstOrDefault(item => string.Equals(item.Display.Trim(), normalized, StringComparison.OrdinalIgnoreCase));
        return mapping?.Display.Trim() ?? normalized;
    }
}

// Display is the button label; Protocol is the canonical RFID value. OPC removes underscore padding.
public sealed class ProtocolValueMapping
{
    public ProtocolValueMapping()
    {
    }

    public ProtocolValueMapping(string display, string protocol)
    {
        Display = display;
        Protocol = protocol;
    }

    public string Display { get; set; } = string.Empty;
    public string Protocol { get; set; } = string.Empty;
}

// ifm master address, physical I/O port, read mode, polling and reconnection timing.
public sealed class RfidSettings
{
    public string DeviceModel { get; set; } = "DTI513";
    public string MasterBaseUrl { get; set; } = "http://169.254.0.2";
    public int Port { get; set; } = 2;
    public int PollIntervalMilliseconds { get; set; } = 100;
    public int[] RetryDelaysSeconds { get; set; } = [3];
    public RfidReadMode ReadMode { get; set; } = RfidReadMode.Auto;
    public bool Enabled { get; set; } = true;

    public TimeSpan RetryDelay(int consecutiveFailures)
    {
        // Once all configured steps are used, repeat the last delay until recovery.
        var delays = RetryDelaysSeconds is { Length: > 0 } ? RetryDelaysSeconds : [3];
        var index = consecutiveFailures <= 1 ? 0 : Math.Min(consecutiveFailures - 1, delays.Length - 1);
        return TimeSpan.FromSeconds(Math.Clamp(delays[index], 1, 3600));
    }
}

// Auto uses the reader's Auto Read trigger; Command sends read commands from MIRS.
public enum RfidReadMode
{
    Auto,
    Command
}

// Server connection and background delivery timing; Anonymous is the initial authentication mode.
public sealed class OpcUaSettings
{
    public int SendIntervalMilliseconds { get; set; } = 2000;
    public int[] RetryDelaysSeconds { get; set; } = [5, 10, 30, 60];
    // EndpointUrl remains the Active key for compatibility with existing settings files.
    public string EndpointUrl { get; set; } = "opc.tcp://192.168.100.6:49320";
    public string StandbyEndpointUrl { get; set; } = "opc.tcp://192.168.100.7:49320";
    public OpcUaAuthenticationMode AuthenticationMode { get; set; } = OpcUaAuthenticationMode.Anonymous;
    public string UserId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;

    public static string? ValidateEndpoints(string? active, string? standby)
    {
        static bool Valid(string? value) => Uri.TryCreate(value?.Trim(), UriKind.Absolute, out var uri) &&
            uri.Scheme.Equals("opc.tcp", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(uri.Host) &&
            uri.Port is > 0 and <= 65535 && uri.UserInfo.Length == 0 && uri.Query.Length == 0 && uri.Fragment.Length == 0;
        if (!Valid(active)) return "Enter a valid Active OPC UA address (opc.tcp://host:port).";
        if (string.IsNullOrWhiteSpace(standby)) return null; // Empty preserves single-server installations.
        if (!Valid(standby)) return "Enter a valid Standby OPC UA address (opc.tcp://host:port), or leave it empty.";
        return string.Equals(new Uri(active!.Trim()).AbsoluteUri.TrimEnd('/'),
            new Uri(standby.Trim()).AbsoluteUri.TrimEnd('/'), StringComparison.OrdinalIgnoreCase)
            ? "Active and Standby must use different server addresses." : null;
    }

    [JsonIgnore]
    public TimeSpan SendInterval => TimeSpan.FromMilliseconds(Math.Clamp(SendIntervalMilliseconds, 100, 60000));

    public TimeSpan RetryDelay(int attempts)
    {
        // Retry backoff repeats its final step; queued inspections are not discarded.
        var delays = RetryDelaysSeconds is { Length: > 0 } ? RetryDelaysSeconds : [5, 10, 30, 60];
        return TimeSpan.FromSeconds(Math.Clamp(delays[Math.Clamp(attempts - 1, 0, delays.Length - 1)], 1, 3600));
    }
}

// SecurityPolicy None supports either anonymous identity or the configured login.
public enum OpcUaAuthenticationMode
{
    Anonymous,
    UserNamePassword
}
