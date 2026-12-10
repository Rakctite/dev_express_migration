using System.Text;
using System.Text.Json;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Saves the original JSON text so customer-defined extra sections are preserved.
public sealed class InspectionOptionsFileStore
{
    public string FilePath { get; }
    public bool IsReadOnlyDefault => string.Equals(new DirectoryInfo(Path.GetDirectoryName(FilePath)!).Name,
        "Defaults", StringComparison.OrdinalIgnoreCase);

    public InspectionOptionsFileStore(string? path = null) =>
        FilePath = Path.GetFullPath(path ?? AppPaths.InspectionOptionsFile);

    public string ReadText() => File.ReadAllText(FilePath, Encoding.UTF8);

    public static InspectionOptions ParseText(string json)
    {
        json = UpgradeProtocolText(json);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("inspection-options.json: the root must be an object.");
        ValidatePropertyNames(root);
        foreach (var name in new[] { "RobotMappings", "ModelMappings", "SizeMappings", "SideMappings", "IssueTypes" })
        {
            var section = root.EnumerateObject().FirstOrDefault(property =>
                property.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (section.Value.ValueKind != JsonValueKind.Array)
                throw new InvalidDataException($"inspection-options.json: '{name}' must be an array.");
        }
        var options = JsonSerializer.Deserialize<InspectionOptions>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("inspection-options.json contains no data.");
        options.Validate();
        return options;
    }

    public static string UpgradeProtocolText(string json)
    {
        using var document = ParseOptionsDocument(ref json);
        ValidatePropertyNames(document.RootElement);
        return InspectionOptionsProtocolMigration.UpgradeOptions(json);
    }

    private static JsonDocument ParseOptionsDocument(ref string json)
    {
        try { return JsonDocument.Parse(json); }
        catch (JsonException)
        {
            json = QuotePaddedIssueCodes(json);
            return JsonDocument.Parse(json);
        }
    }

    private static string QuotePaddedIssueCodes(string json)
    {
        var bytes = Encoding.UTF8.GetBytes(json);
        var reader = new Utf8JsonReader(bytes);
        var offsets = new List<int>();
        var issueTypesProperty = false;
        var inIssueTypes = false;
        while (reader.Read())
        {
            if (reader.CurrentDepth == 1)
            {
                if (reader.TokenType == JsonTokenType.PropertyName)
                    issueTypesProperty = string.Equals(reader.GetString(), nameof(InspectionOptions.IssueTypes), StringComparison.OrdinalIgnoreCase);
                else
                    inIssueTypes = issueTypesProperty && reader.TokenType == JsonTokenType.StartArray;
            }
            if (!inIssueTypes || reader.CurrentDepth != 3 || reader.TokenType != JsonTokenType.PropertyName ||
                !string.Equals(reader.GetString(), nameof(IssueTypeDefinition.Code), StringComparison.OrdinalIgnoreCase)) continue;

            var start = (int)reader.BytesConsumed;
            while (start < bytes.Length && IsJsonWhitespace(bytes[start])) start++;
            if (start + 2 >= bytes.Length || bytes[start] != (byte)'0' ||
                bytes[start + 1] is < (byte)'0' or > (byte)'9' ||
                !(IsJsonWhitespace(bytes[start + 2]) || bytes[start + 2] is (byte)',' or (byte)'}')) continue;

            // Keep offsets stable while the strict reader checks the rest of the file.
            bytes[start] = (byte)' ';
            offsets.Add(start);
        }

        using var output = new MemoryStream();
        var copied = 0;
        foreach (var offset in offsets)
        {
            output.Write(bytes.AsSpan(copied, offset - copied));
            output.Write("\"0"u8);
            output.WriteByte(bytes[offset + 1]);
            output.WriteByte((byte)'"');
            copied = offset + 2;
        }
        output.Write(bytes.AsSpan(copied));
        return Encoding.UTF8.GetString(output.GetBuffer(), 0, (int)output.Length);
    }

    private static bool IsJsonWhitespace(byte value) =>
        value is (byte)' ' or (byte)'\t' or (byte)'\r' or (byte)'\n';

    public InspectionOptions SaveText(string json, string expectedText)
    {
        // Validate the draft and reject external edits before committing the original JSON text.
        if (IsReadOnlyDefault)
            throw new UnauthorizedAccessException("Default configuration files are read-only. Edit Config/inspection-options.json instead.");
        json = UpgradeProtocolText(json);
        var options = ParseText(json);
        CheckUnchanged(expectedText);
        var temporary = FilePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write,
                       FileShare.None, 4096, FileOptions.WriteThrough))
            {
                stream.Write(new UTF8Encoding(false).GetBytes(json));
                stream.Flush(flushToDisk: true);
            }
            CheckUnchanged(expectedText);
            // Atomic replacement retains a recoverable previous file; a failed write leaves it intact.
            File.Replace(temporary, FilePath, FilePath + ".backup");
            return options;
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    private void CheckUnchanged(string expectedText)
    {
        if (!string.Equals(ReadText(), expectedText, StringComparison.Ordinal))
            throw new IOException("The file changed outside this editor. Close and reopen INSPECTION OPTIONS before saving.");
    }

    private static void ValidatePropertyNames(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in value.EnumerateObject())
            {
                if (!names.Add(property.Name))
                    throw new InvalidDataException($"inspection-options.json: duplicate property '{property.Name}'.");
                ValidatePropertyNames(property.Value);
            }
        }
        else if (value.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in value.EnumerateArray()) ValidatePropertyNames(item);
        }
    }
}
