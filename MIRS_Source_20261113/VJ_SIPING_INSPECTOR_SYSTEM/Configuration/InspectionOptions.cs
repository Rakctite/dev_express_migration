using VJ_SIPING_INSPECTOR_SYSTEM.Domain;
using System.Text.Json.Serialization;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Configuration;

// Operator choices only. System identity and connection settings belong to AppSettings.
public sealed class InspectionOptions
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool BypassDefaultsApplied { get; set; } = true;
    public List<ProtocolValueMapping> RobotMappings { get; set; } = [new("A", "A_"), new("B", "B_")];
    public List<ProtocolValueMapping> ModelMappings { get; set; } =
    [
        new("FREE3.0", "FREE30____"), new("FREE5.0", "FREE50____")
    ];
    public List<ProtocolValueMapping> SizeMappings { get; set; } =
    [
        new("3T", "M03T"), new("4", "M04_"), new("4T", "M04T"), new("5", "M05_"),
        new("5T", "M05T"), new("6", "M06_"), new("6T", "M06T"), new("7", "M07_"),
        new("7T", "M07T"), new("8", "M08_"), new("8T", "M08T"), new("9", "M09_"),
        new("9T", "M09T"), new("10", "M10_"), new("10T", "M10T"), new("11", "M11_"),
        new("11T", "M11T"), new("12", "M12_"), new("12T", "M12T"), new("13", "M13_"),
        new("14", "M14_"), new("15", "M15_")
    ];
    public List<ProtocolValueMapping> SideMappings { get; set; } = [new("L", "L_"), new("R", "R_")];
    // Legacy code-facing accessors expose button labels; JSON stores explicit protocol mappings.
    [JsonIgnore]
    public List<string> Robots
    {
        get => RobotMappings?.Select(value => value.Display).ToList()!;
        set => RobotMappings = value?.Select(item => new ProtocolValueMapping(item, InspectionProtocol.RobotAlias(item))).ToList()!;
    }
    [JsonIgnore]
    public List<string> Sides
    {
        get => SideMappings?.Select(value => value.Display).ToList()!;
        set => SideMappings = value?.Select(item => new ProtocolValueMapping(item, InspectionProtocol.SideAlias(item))).ToList()!;
    }
    public List<IssueTypeDefinition> IssueTypes { get; set; } =
    [
        new(0, "Pass", true, NameVi: "Đạt"),
        new(1, "Uneven lines", false, Model: "FREE30____", NameVi: "Đường cắt không đều"),
        new(2, "Ragged cut(Cutting residue)", false, Model: "FREE30____", NameVi: "Vết cắt xơ (còn vật liệu thừa)"),
        new(3, "Incomplete V-cut", false, Model: "FREE30____", NameVi: "Cắt chữ V chưa hoàn chỉnh"),
        new(4, "Serrated Cut", false, Model: "FREE30____", NameVi: "Vết cắt răng cưa"),
        new(5, "Overcut", false, Model: "FREE30____", NameVi: "Cắt quá mức"),
        new(6, "Knit fraying", false, Model: "FREE30____", NameVi: "Vải dệt kim bị tưa"),
        new(7, "Knit surface roughness", false, Model: "FREE30____", NameVi: "Bề mặt vải dệt kim sần sùi"),
        new(8, "Rat hole", false, Model: "FREE30____", NameVi: "Lỗ thủng"),
        new(9, "Positioning", false, false, "FREE30____", NameVi: "Sai vị trí"),
        new(10, "Cut height", false, false, "FREE30____", NameVi: "Sai chiều cao vết cắt"),
        new(11, "Bypass", false, Model: "FREE30____", NameVi: "Bypass"),
        new(1, "Uneven lines", false, Model: "FREE50____", NameVi: "Đường cắt không đều"),
        new(2, "Serrated edge", false, Model: "FREE50____", NameVi: "Mép cắt răng cưa"),
        new(3, "Burr", false, Model: "FREE50____", NameVi: "Ba via"),
        new(4, "Line wavy on outsole", false, Model: "FREE50____", NameVi: "Đường cắt gợn sóng trên đế ngoài"),
        new(5, "Positioning", false, false, "FREE50____", NameVi: "Sai vị trí"),
        new(6, "Cut height", false, false, "FREE50____", NameVi: "Sai chiều cao vết cắt"),
        new(7, "Expose uncut issue", false, Model: "FREE50____", NameVi: "Lộ phần chưa cắt"),
        new(8, "Bypass", false, Model: "FREE50____", NameVi: "Bypass")
    ];

    public IReadOnlyList<IssueTypeDefinition> GetActiveIssueTypes() =>
        IssueTypes.Where(item => item.IsActive).OrderBy(item => item.Code).ToArray();

    public IReadOnlyList<IssueTypeDefinition> GetActiveIssueTypes(string? model) => FilterIssueTypes(IssueTypes, model);

    // A protocol-valid tag must also belong to the operator choices currently registered on this station.
    public bool TryValidateTag(RfidTagData tag, out string error)
    {
        error = !RobotMappings.Any(value => InspectionProtocol.RobotAlias(value.Protocol).Equals(InspectionProtocol.RobotAlias(tag.Robot), StringComparison.OrdinalIgnoreCase))
            ? $"ROBOT '{tag.Robot}' is not registered in inspection-options.json."
            : !ModelMappings.Any(value => InspectionProtocol.ModelAlias(value.Protocol).Equals(tag.Model, StringComparison.OrdinalIgnoreCase))
                ? $"MODEL '{tag.Model}' is not registered in inspection-options.json."
            : !SizeMappings.Any(value => InspectionProtocol.SizeAlias(value.Protocol).Equals(tag.Size, StringComparison.OrdinalIgnoreCase))
                ? $"SIZE '{tag.Size}' is not registered in inspection-options.json."
            : !SideMappings.Any(value => InspectionProtocol.SideAlias(value.Protocol).Equals(InspectionProtocol.SideAlias(tag.Side), StringComparison.OrdinalIgnoreCase))
                ? $"L/R '{tag.Side}' is not registered in inspection-options.json."
            : string.Empty;
        return error.Length == 0;
    }

    public IReadOnlyList<IssueTypeDefinition> FilterIssueTypes(IEnumerable<IssueTypeDefinition> source, string? model)
    {
        var protocol = ResolveIssueModel(model);
        return source.Where(item => item.IsActive && (string.IsNullOrWhiteSpace(item.Model) ||
                protocol is not null && string.Equals(ResolveIssueModel(item.Model), protocol, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(item => item.Code).ToArray();
    }

    private string? ResolveIssueModel(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var normalized = InspectionProtocol.ModelAlias(value);
        var mapping = ModelMappings.FirstOrDefault(item =>
            string.Equals(item.Display.Trim(), normalized, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(InspectionProtocol.ModelAlias(item.Protocol), normalized, StringComparison.OrdinalIgnoreCase));
        return InspectionProtocol.ModelAlias(mapping?.Protocol ?? normalized);
    }

    public void Validate()
    {
        // Legacy shared lists remain valid; scoped codes must be unique within each model.
        ValidateMappings(RobotMappings, nameof(RobotMappings));
        ValidateMappings(SideMappings, nameof(SideMappings));
        ValidateMappings(ModelMappings, nameof(ModelMappings));
        ValidateMappings(SizeMappings, nameof(SizeMappings));
        if (IssueTypes is null || IssueTypes.Count == 0 ||
            IssueTypes.Any(item => item is null || string.IsNullOrWhiteSpace(item.Name) ||
                                   item.Code is < 0 or > 99 || item.IsPass != (item.Code == 0)) ||
            !IssueTypes.Any(item => item.IsPass && item.IsActive))
        {
            throw new InvalidDataException("inspection-options.json: IssueTypes require codes 0-99 and an active shared Pass (Code=0, IsPass=true).");
        }
        var issues = IssueTypes.Select(issue => issue with
        {
            Name = issue.Name.Trim(), Model = ResolveIssueModel(issue.Model),
            NameVi = string.IsNullOrWhiteSpace(issue.NameVi) ? null : issue.NameVi.Trim()
        }).ToList();
        if (issues.Any(issue => issue.IsPass && issue.Model is not null) ||
            issues.GroupBy(issue => issue.Model ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .Any(group => group.Select(issue => issue.Code).Distinct().Count() != group.Count()))
            throw new InvalidDataException("inspection-options.json: codes must be unique per model; Pass must be shared by all models.");
        var sharedCodes = issues.Where(issue => issue.Model is null).Select(issue => issue.Code).ToHashSet();
        if (issues.Any(issue => issue.Model is not null && sharedCodes.Contains(issue.Code)))
            throw new InvalidDataException("inspection-options.json: shared and model-specific issue codes must not overlap.");
        // Validate before mutating; effective UI choices and both mapping directions share trimmed values.
        foreach (var mapping in RobotMappings.Concat(ModelMappings).Concat(SizeMappings).Concat(SideMappings))
        {
            mapping.Display = mapping.Display.Trim();
            mapping.Protocol = mapping.Protocol.Trim();
        }
        // Canonical aliases also cover choices supplied directly by older callers.
        foreach (var mapping in ModelMappings) mapping.Protocol = InspectionProtocol.ModelAlias(mapping.Protocol);
        foreach (var mapping in SizeMappings) mapping.Protocol = InspectionProtocol.SizeAlias(mapping.Protocol);
        foreach (var mapping in RobotMappings) mapping.Protocol = InspectionProtocol.RobotAlias(mapping.Protocol);
        foreach (var mapping in SideMappings) mapping.Protocol = InspectionProtocol.SideAlias(mapping.Protocol);
        ValidateMappings(RobotMappings, nameof(RobotMappings));
        ValidateMappings(SideMappings, nameof(SideMappings));
        ValidateMappings(ModelMappings, nameof(ModelMappings));
        ValidateMappings(SizeMappings, nameof(SizeMappings));
        IssueTypes = issues;
    }

    private static void ValidateMappings(List<ProtocolValueMapping>? mappings, string name)
    {
        if (mappings is null || mappings.Any(item => item is null))
            throw new InvalidDataException($"inspection-options.json: {name} must contain Display/Protocol mappings.");
        ValidateValues(mappings.Select(item => item.Display).ToList(), name + ".Display");
        ValidateValues(mappings.Select(item => item.Protocol).ToList(), name + ".Protocol");
    }

    private static void ValidateValues(List<string>? values, string name)
    {
        if (values is null || values.Count == 0 || values.Any(string.IsNullOrWhiteSpace) ||
            values.Select(value => value.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() != values.Count)
            throw new InvalidDataException($"inspection-options.json: {name} must contain non-empty, unique values.");
    }
}
