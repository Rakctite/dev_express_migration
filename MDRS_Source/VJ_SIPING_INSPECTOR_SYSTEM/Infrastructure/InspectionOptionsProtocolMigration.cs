using System.Text.Json;
using System.Text.Json.Nodes;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Upgrade only known choice/protocol fields; retain customer labels, ordering and extension sections.
internal static class InspectionOptionsProtocolMigration
{
    public static string UpgradeOptions(string json)
    {
        var original = ParseObject(json);
        var root = new JsonObject();
        var changed = false;
        foreach (var item in original)
        {
            var name = item.Key.Equals("Robots", StringComparison.OrdinalIgnoreCase) ? "RobotMappings"
                : item.Key.Equals("Sides", StringComparison.OrdinalIgnoreCase) ? "SideMappings" : null;
            if (name is null) { root.Add(item.Key, item.Value?.DeepClone()); continue; }
            changed = true;
            // Explicit mappings are authoritative when an old file also carries its obsolete string list.
            if (Key(original, name) is not null) continue;
            if (item.Value is not JsonArray values) throw new InvalidDataException($"inspection-options.json: '{item.Key}' must be an array.");
            var mappings = new JsonArray();
            var canonicalize = name == "RobotMappings" ? (Func<string?, string>)InspectionProtocol.RobotAlias : InspectionProtocol.SideAlias;
            foreach (var value in values)
            {
                if (value is JsonObject mapping) { mappings.Add(mapping.DeepClone()); continue; }
                if (value is not JsonValue scalar || !scalar.TryGetValue<string>(out var text) || text is null)
                    throw new InvalidDataException($"inspection-options.json: '{item.Key}' must contain strings or Display/Protocol objects.");
                var protocol = canonicalize(text);
                var display = text.Trim();
                if (protocol.Length == 2 && protocol.EndsWith('_') && display.Equals(protocol, StringComparison.OrdinalIgnoreCase))
                    display = protocol[..1];
                mappings.Add(new JsonObject { ["Display"] = display, ["Protocol"] = protocol });
            }
            root.Add(name, mappings);
        }
        foreach (var (name, canonicalize) in new (string, Func<string?, string>)[]
                 { ("RobotMappings", InspectionProtocol.RobotAlias), ("ModelMappings", InspectionProtocol.ModelAlias),
                   ("SizeMappings", InspectionProtocol.SizeAlias), ("SideMappings", InspectionProtocol.SideAlias) })
        {
            if (Key(root, name) is not { } key || root[key] is not JsonArray mappings) continue;
            foreach (var mapping in mappings.OfType<JsonObject>()) changed |= Normalize(mapping, "Protocol", canonicalize);
        }
        if (Key(root, "IssueTypes") is { } issuesKey && root[issuesKey] is JsonArray issues)
            foreach (var issue in issues.OfType<JsonObject>()) changed |= Normalize(issue, "Model", InspectionProtocol.ModelAlias);
        return changed ? root.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) : json;
    }

    public static string UpgradeSettings(string json)
    {
        var root = ParseObject(json);
        return Normalize(root, "ManualProductionModel", InspectionProtocol.ModelAlias)
            ? root.ToJsonString(new JsonSerializerOptions { WriteIndented = true }) : json;
    }

    private static JsonObject ParseObject(string json) => JsonNode.Parse(json) as JsonObject
        ?? throw new InvalidDataException("Configuration JSON must contain an object.");

    private static string? Key(JsonObject value, string name) => value.Select(item => item.Key)
        .FirstOrDefault(key => key.Equals(name, StringComparison.OrdinalIgnoreCase));

    private static bool Normalize(JsonObject value, string name, Func<string?, string> canonicalize)
    {
        if (Key(value, name) is not { } key || value[key] is not JsonValue scalar ||
            !scalar.TryGetValue<string>(out var current) || current is null) return false;
        var protocol = canonicalize(current);
        if (protocol.Equals(current.Trim(), StringComparison.Ordinal)) return false;
        value[key] = protocol;
        return true;
    }
}
