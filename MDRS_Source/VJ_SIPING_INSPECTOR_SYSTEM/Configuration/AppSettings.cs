using VJ_SIPING_INSPECTOR_SYSTEM.Domain;
using System.Text.Json.Serialization;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Configuration;

// System identity and device connections stored in Config/settings.json.
public sealed class AppSettings
{
    public MesSettings Mes { get; set; } = new();
    public const string DefaultSettingsPassword = "1234";
    // Local Settings UI PIN only; keep it as text so leading zeroes are preserved.
    public string SettingsPassword { get; set; } = DefaultSettingsPassword;
    public string WorkstationNumber { get; set; } = "01";
    public string LineNumber { get; set; } = "1";
    public string MachineNumber { get; set; } = "1";
    // Persist the last model selected for this line.
    public string ManualProductionModel { get; set; } = InspectionProtocol.Free3;
    public string ProcessName { get; set; } = "Robotic Siping";
    public string Language { get; set; } = "en";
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

// Display is the button label; Protocol is the stored code before SQL padding normalization.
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

