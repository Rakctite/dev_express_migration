using System.Text.Json.Serialization;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Domain;

// Null Model means shared. Translated names affect display only; Code remains the protocol identity.
public sealed record IssueTypeDefinition(
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] int Code,
    string Name,
    bool IsPass,
    bool IsActive = true,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Model = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? NameVi = null)
{
    public string GetDisplayName(string? language) =>
        (language?.StartsWith("vi", StringComparison.OrdinalIgnoreCase) == true ||
         string.Equals(language, "vn", StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrWhiteSpace(NameVi)
            ? NameVi.Trim() : Name.Trim();
}
