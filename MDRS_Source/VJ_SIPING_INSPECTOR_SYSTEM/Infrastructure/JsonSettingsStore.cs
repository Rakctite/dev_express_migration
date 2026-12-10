using System.Text.Json;
using System.Text.Json.Serialization;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Load active settings/options, migrate older formats and recover damaged files from backups.
public sealed class JsonSettingsStore
{
    private readonly string _root;
    public string Root => _root;
    private readonly List<string> _defaultFileNotices = [];
    private readonly List<string> _recoveryNotices = [];
    private string? _protocolMigrationArchive;
    // Default-file integrity issues do not change active settings and are logged without a popup.
    public IReadOnlyList<string> DefaultFileNotices => _defaultFileNotices.AsReadOnly();
    public IReadOnlyList<string> RecoveryNotices => _recoveryNotices.AsReadOnly();
    private string SettingsFile => Path.Combine(_root, "Config", "settings.json");
    private string OptionsFile => Path.Combine(_root, "Config", "inspection-options.json");
    private string LegacyIssueTypesFile => Path.Combine(_root, "Config", "issue-types.json");
    private string LegacyShoeSizesFile => Path.Combine(_root, "Config", "shoe-sizes.json");

    public JsonSettingsStore(string? root = null) => _root = Path.GetFullPath(root ?? AppPaths.Root);

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<AppSettings> LoadSettingsAsync(CancellationToken cancellationToken = default)
    {
        // Synchronize release defaults first, then load the independent operating configuration.
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)!);
        _defaultFileNotices.Clear();
        _recoveryNotices.Clear();
        _protocolMigrationArchive = null;
        _defaultFileNotices.AddRange(DefaultConfiguration.EnsureFiles(_root));
        var settings = DefaultConfiguration.CreateSettings(_root);
        var requiresRewrite = !File.Exists(SettingsFile);
        var loadedSettingsFile = false;
        if (File.Exists(SettingsFile))
        {
            try
            {
                (settings, requiresRewrite) = await ReadSettingsFileAsync(SettingsFile, cancellationToken);
                loadedSettingsFile = true;
            }
            catch (Exception exception) when (IsUnreadableConfiguration(exception))
            {
                settings = await RecoverSettingsAsync(cancellationToken);
                // Recovery writes without replacing a known-good .backup with the damaged file.
                requiresRewrite = false;
            }
        }
        else if (File.Exists(SettingsFile + ".backup"))
        {
            settings = await RecoverSettingsAsync(cancellationToken);
            requiresRewrite = false;
        }

        var createOptions = !File.Exists(OptionsFile) && !File.Exists(OptionsFile + ".backup");
        if (createOptions)
        {
            try
            {
                if (File.Exists(LegacyShoeSizesFile))
                    settings.SizeMappings = await ReadJsonAsync<List<ProtocolValueMapping>>(LegacyShoeSizesFile, cancellationToken);
                if (File.Exists(LegacyIssueTypesFile))
                {
                    settings.InspectionOptions.IssueTypes = await ReadJsonAsync<List<IssueTypeDefinition>>(LegacyIssueTypesFile, cancellationToken);
                }
                settings.InspectionOptions.Validate();
            }
            catch (Exception error) when (IsInvalidConfiguration(error))
            {
                settings.InspectionOptions = DefaultConfiguration.CreateInspectionOptions(_root);
                _recoveryNotices.Add("Legacy inspection choices were invalid. Default inspection options are used; original files are archived during migration.");
            }
        }
        else
        {
            try
            {
                settings.InspectionOptions = File.Exists(OptionsFile)
                    ? await ReadInspectionOptionsAsync(cancellationToken)
                    : await RecoverInspectionOptionsAsync(cancellationToken);
            }
            catch (Exception error) when (IsUnreadableConfiguration(error))
            {
                settings.InspectionOptions = await RecoverInspectionOptionsAsync(cancellationToken);
            }
        }
        // Validate all input before changing any of the existing configuration files.
        settings.InspectionOptions.Validate();
        var legacyFiles = new[] { LegacyIssueTypesFile, LegacyShoeSizesFile,
            LegacyIssueTypesFile + ".backup", LegacyShoeSizesFile + ".backup" }.Where(File.Exists).ToArray();
        string? archive = null;
        if (legacyFiles.Length > 0 || ((createOptions || requiresRewrite) && File.Exists(SettingsFile)))
        {
            archive = Path.Combine(_root, "Backup", "InspectionOptionsMigration",
                DateTime.Now.ToString("yyyyMMdd_HHmmssfff") + "_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(archive);
            if (File.Exists(SettingsFile)) File.Copy(SettingsFile, Path.Combine(archive, "settings.json"));
            if (File.Exists(SettingsFile + ".backup")) File.Copy(SettingsFile + ".backup", Path.Combine(archive, "settings.json.backup"));
        }
        if (createOptions)
            await WriteAtomicAsync(OptionsFile, settings.InspectionOptions, cancellationToken);
        if (requiresRewrite)
            await SaveSettingsAsync(settings, cancellationToken);
        else if (loadedSettingsFile)
        {
            // Failed recovery may leave a damaged/locked original on disk; migrate only a valid active file.
            try
            {
                var original = await File.ReadAllTextAsync(SettingsFile, cancellationToken);
                await TryPersistConfigurationUpgradeAsync(SettingsFile, original,
                    InspectionOptionsProtocolMigration.UpgradeSettings(original), cancellationToken);
            }
            catch (Exception error) when (IsUnreadableConfiguration(error))
            {
                _defaultFileNotices.Add($"settings.json protocol upgrade could not be saved. {ExceptionText.English(error)}");
            }
        }
        foreach (var legacyFile in legacyFiles)
            File.Move(legacyFile, Path.Combine(archive!, Path.GetFileName(legacyFile)));

        return settings;
    }

    private static bool IsInvalidConfiguration(Exception error) => error is JsonException or InvalidDataException;
    private static bool IsUnreadableConfiguration(Exception error) =>
        IsInvalidConfiguration(error) || error is IOException or UnauthorizedAccessException;

    private async Task<AppSettings> RecoverSettingsAsync(CancellationToken cancellationToken)
    {
        // Prefer the last valid backup; trusted defaults are the final recovery source.
        var recovered = DefaultConfiguration.CreateSettings(_root);
        var source = "Config/Defaults/settings.json";
        if (File.Exists(SettingsFile + ".backup"))
        {
            try
            {
                (recovered, _) = await ReadSettingsFileAsync(SettingsFile + ".backup", cancellationToken);
                source = "settings.json.backup";
            }
            catch (Exception error) when (IsUnreadableConfiguration(error)) { }
        }
        await PreserveAndRepairAsync(SettingsFile, JsonSerializer.Serialize(recovered, _jsonOptions), source, cancellationToken);
        return recovered;
    }

    private async Task<InspectionOptions> RecoverInspectionOptionsAsync(CancellationToken cancellationToken)
    {
        var json = DefaultConfiguration.ReadTrustedText("inspection-options.json", _root);
        var recovered = InspectionOptionsFileStore.ParseText(json);
        var source = "Config/Defaults/inspection-options.json";
        if (File.Exists(OptionsFile + ".backup"))
        {
            try
            {
                var backup = await File.ReadAllTextAsync(OptionsFile + ".backup", cancellationToken);
                var options = InspectionOptionsFileStore.ParseText(backup);
                json = backup; // Preserve any customer extension sections in a valid backup.
                recovered = options;
                source = "inspection-options.json.backup";
            }
            catch (Exception error) when (IsUnreadableConfiguration(error)) { }
        }
        json = InspectionOptionsFileStore.UpgradeProtocolText(json);
        recovered = InspectionOptionsFileStore.ParseText(json);
        await PreserveAndRepairAsync(OptionsFile, json, source, cancellationToken);
        return recovered;
    }

    private async Task PreserveAndRepairAsync(string path, string json, string source, CancellationToken cancellationToken)
    {
        var name = Path.GetFileName(path);
        var archive = Path.Combine(_root, "Backup", "ConfigurationRecovery",
            DateTime.Now.ToString("yyyyMMdd_HHmmssfff") + "_" + Guid.NewGuid().ToString("N"));
        var temporary = path + ".recovery_" + Guid.NewGuid().ToString("N") + ".tmp";
        var preserved = false;
        try
        {
            Directory.CreateDirectory(archive);
            if (File.Exists(path)) File.Copy(path, Path.Combine(archive, name));
            if (File.Exists(path + ".backup"))
                File.Copy(path + ".backup", Path.Combine(archive, name + ".backup"));
            preserved = true;
            await using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                             4096, FileOptions.Asynchronous | FileOptions.WriteThrough))
            {
                await stream.WriteAsync(System.Text.Encoding.UTF8.GetBytes(json), cancellationToken);
                await stream.FlushAsync(cancellationToken);
                stream.Flush(flushToDisk: true);
            }
            File.Move(temporary, path, overwrite: true);
            _recoveryNotices.Add($"{name} recovered from {source}. Original files: {archive}. Check the settings before operation.");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // Never replace damaged data if its recoverable original could not be archived.
            _recoveryNotices.Add($"{name}: using {source} in memory; the file could not be repaired. " +
                (preserved ? $"Original files: {archive}." : "The original file was left unchanged.") + " Check file access/free disk space.");
        }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        }
    }

    public Task SaveSettingsAsync(AppSettings settings, CancellationToken cancellationToken = default) =>
        WriteAtomicAsync(SettingsFile, settings, cancellationToken);

    private async Task<InspectionOptions> ReadInspectionOptionsAsync(CancellationToken cancellationToken)
    {
        var json = await File.ReadAllTextAsync(OptionsFile, cancellationToken);
        var protocol = InspectionOptionsFileStore.UpgradeProtocolText(json);
        var options = InspectionOptionsFileStore.ParseText(protocol);
        await TryPersistConfigurationUpgradeAsync(OptionsFile, json, protocol, cancellationToken);
        return options;
    }

    private async Task TryPersistConfigurationUpgradeAsync(string path, string original, string upgraded, CancellationToken token)
    {
        if (original == upgraded) return;
        var temporary = path + ".upgrade_" + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            string ArchivePath(string folder) => Path.Combine(_root, "Backup", folder,
                DateTime.Now.ToString("yyyyMMdd_HHmmssfff") + "_" + Guid.NewGuid().ToString("N"));
            var archive = (_protocolMigrationArchive ??= ArchivePath("InspectionOptionsProtocolMigration"));
            Directory.CreateDirectory(archive);
            if (await File.ReadAllTextAsync(path, token) != original) throw new IOException("The configuration changed during migration.");
            File.Copy(path, Path.Combine(archive, Path.GetFileName(path)));
            if (File.Exists(path + ".backup"))
                File.Copy(path + ".backup", Path.Combine(archive, Path.GetFileName(path) + ".backup"));
            await using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                             4096, FileOptions.Asynchronous | FileOptions.WriteThrough))
            {
                await stream.WriteAsync(System.Text.Encoding.UTF8.GetBytes(upgraded), token);
                await stream.FlushAsync(token); stream.Flush(flushToDisk: true);
            }
            if (await File.ReadAllTextAsync(path, token) != original) throw new IOException("The configuration changed during migration.");
            File.Replace(temporary, path, path + ".backup");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // A locked valid file still supplies upgraded values in memory; never treat it as damaged data.
            const string kind = "protocol mappings";
            _defaultFileNotices.Add($"{Path.GetFileName(path)} {kind} are upgraded in memory; the file could not be updated. {ExceptionText.English(error)}");
        }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        }
    }

    private async Task<T> ReadJsonAsync<T>(string path, CancellationToken cancellationToken) =>
        JsonSerializer.Deserialize<T>(await File.ReadAllTextAsync(path, cancellationToken), _jsonOptions)
        ?? throw new InvalidDataException($"{Path.GetFileName(path)} contains no data.");

    private async Task<(AppSettings Settings, bool RequiresRewrite)> ReadSettingsFileAsync(
        string path,
        CancellationToken cancellationToken)
    {
        var json = await File.ReadAllTextAsync(path, cancellationToken);
        var settings = JsonSerializer.Deserialize<AppSettings>(json, _jsonOptions)
                       ?? throw new InvalidDataException("settings.json contains no data.");
        if (!ShiftSchedule.IsValid(settings.ShiftSchedule))
        {
            settings.ShiftSchedule = ShiftSchedule.Default with { Enabled = settings.ShiftSchedule?.Enabled ?? true };
            _defaultFileNotices.Add("Invalid shift start times. The default shift schedule is used.");
        }
        // Explicit blank/removed assignments require setup; older files without the key inherit FREE3.0.
        settings.ManualProductionModel = InspectionProtocol.ModelAlias(settings.ManualProductionModel);
        if (settings.Mes is null || settings.Workstations is null) throw new InvalidDataException("settings.json contains invalid DB Server or workstation settings.");
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        var hasSettingsPassword = TryGetProperty(root, nameof(AppSettings.SettingsPassword), out _);
        var hasManualProductionModel = TryGetProperty(root, nameof(AppSettings.ManualProductionModel), out _);

        var hasLineNumber = TryGetProperty(root, nameof(AppSettings.LineNumber), out _);
        var hasMachineNumber = TryGetProperty(root, nameof(AppSettings.MachineNumber), out _);
        var hasLegacyLineNumbers = TryGetProperty(root, "LineNumbers", out var legacyLineNumbers);
        var hasLegacyMachineNumbers = TryGetProperty(root, "MachineNumbers", out var legacyMachineNumbers);
        var hasModelMappings = TryGetProperty(root, nameof(AppSettings.ModelMappings), out var embeddedModelMappings);
        var hasRobots = TryGetProperty(root, nameof(AppSettings.Robots), out var embeddedRobots);
        var hasSides = TryGetProperty(root, nameof(AppSettings.Sides), out var embeddedSides);
        var hasRobotMappings = TryGetProperty(root, nameof(AppSettings.RobotMappings), out var embeddedRobotMappings);
        var hasSideMappings = TryGetProperty(root, nameof(AppSettings.SideMappings), out var embeddedSideMappings);
        var hasSizeMappings = TryGetProperty(root, nameof(AppSettings.SizeMappings), out var embeddedSizeMappings);
        var hasLegacyModels = TryGetProperty(root, "Models", out var legacyModels);
        var hasLegacyShoeSizes = TryGetProperty(root, "ShoeSizes", out var legacyShoeSizes);
        settings.LineNumber = ResolveFixedValue(
            hasLineNumber ? settings.LineNumber : null,
            hasLegacyLineNumbers ? FirstArrayValue(legacyLineNumbers) : null,
            "1");
        settings.MachineNumber = ResolveFixedValue(
            hasMachineNumber ? settings.MachineNumber : null,
            hasLegacyMachineNumbers ? FirstArrayValue(legacyMachineNumbers) : null,
            "1");
        if (string.IsNullOrWhiteSpace(settings.ProcessName) || string.IsNullOrWhiteSpace(settings.WorkstationNumber) ||
            settings.Workstations.Count == 0 || settings.Workstations.Any(string.IsNullOrWhiteSpace) ||
            !BasicInformationRules.TryNormalize(settings.ProcessName, settings.LineNumber, settings.MachineNumber,
                settings.WorkstationNumber, out _, out _) || string.IsNullOrWhiteSpace(settings.Language))
            throw new InvalidDataException("settings.json contains invalid basic information.");
        settings.WorkstationNumber = InspectionProtocol.Number(settings.WorkstationNumber, "Workstation ID", 2, 99);
        settings.Workstations = settings.Workstations.Select(value => InspectionProtocol.Number(value, "Workstation ID", 2, 99)).Distinct().ToList();

        if (!File.Exists(OptionsFile))
        {
            var defaults = DefaultConfiguration.CreateSettings(_root);
            if (hasRobotMappings) settings.RobotMappings = embeddedRobotMappings.Deserialize<List<ProtocolValueMapping>>(_jsonOptions)!;
            else if (hasRobots) settings.Robots = embeddedRobots.Deserialize<List<string>>(_jsonOptions)!;
            if (hasSideMappings) settings.SideMappings = embeddedSideMappings.Deserialize<List<ProtocolValueMapping>>(_jsonOptions)!;
            else if (hasSides) settings.Sides = embeddedSides.Deserialize<List<string>>(_jsonOptions)!;
            settings.ModelMappings = hasModelMappings
                ? embeddedModelMappings.Deserialize<List<ProtocolValueMapping>>(_jsonOptions)!
                : ResolveLegacyMappings(hasLegacyModels ? StringArrayValues(legacyModels) : null, defaults.ModelMappings);
            settings.SizeMappings = hasSizeMappings
                ? embeddedSizeMappings.Deserialize<List<ProtocolValueMapping>>(_jsonOptions)!
                : ResolveLegacyMappings(hasLegacyShoeSizes ? StringArrayValues(legacyShoeSizes) : null, defaults.SizeMappings);
        }

        return (
            settings,
            !hasSettingsPassword || !hasManualProductionModel || !hasLineNumber || !hasMachineNumber || hasLegacyLineNumbers || hasLegacyMachineNumbers ||
            hasRobots || hasSides || hasRobotMappings || hasSideMappings || hasModelMappings || hasSizeMappings || hasLegacyModels || hasLegacyShoeSizes);
    }

    private static string ResolveFixedValue(string? currentValue, string? legacyValue, string fallback) =>
        !string.IsNullOrWhiteSpace(currentValue)
            ? currentValue.Trim()
            : !string.IsNullOrWhiteSpace(legacyValue)
                ? legacyValue.Trim()
                : fallback;

    private static string? FirstArrayValue(JsonElement array) =>
        array.ValueKind == JsonValueKind.Array
            ? array.EnumerateArray()
                .Where(element => element.ValueKind == JsonValueKind.String)
                .Select(element => element.GetString())
                .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))
            : null;

    private static IReadOnlyList<string> StringArrayValues(JsonElement array) =>
        array.ValueKind == JsonValueKind.Array
            ? array.EnumerateArray()
                .Where(element => element.ValueKind == JsonValueKind.String)
                .Select(element => element.GetString()?.Trim())
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => value!)
                .ToArray()
            : [];

    private static List<ProtocolValueMapping> ResolveLegacyMappings(
        IReadOnlyList<string>? legacyDisplayValues,
        IReadOnlyList<ProtocolValueMapping> defaults)
    {
        if (legacyDisplayValues is { Count: > 0 })
        {
            return legacyDisplayValues
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(display =>
                {
                    var defaultMapping = defaults.FirstOrDefault(mapping =>
                        string.Equals(mapping.Display, display, StringComparison.OrdinalIgnoreCase));
                    return new ProtocolValueMapping(display, defaultMapping?.Protocol ?? display);
                })
                .ToList();
        }

        return defaults
            .Select(mapping => new ProtocolValueMapping(mapping.Display, mapping.Protocol))
            .ToList();
    }

    private static bool TryGetProperty(JsonElement element, string name, out JsonElement value)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            value = default;
            return false;
        }
        foreach (var property in element.EnumerateObject())
        {
            if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }

        value = default;
        return false;
    }

    public async Task<IReadOnlyList<IssueTypeDefinition>> LoadIssueTypesAsync(
        CancellationToken cancellationToken = default)
    {
        var settings = await LoadSettingsAsync(cancellationToken);
        return settings.InspectionOptions.GetActiveIssueTypes();
    }

    private async Task WriteAtomicAsync<T>(string path, T value, CancellationToken cancellationToken)
    {
        // Stage and flush new data before replacing the active file and keeping its previous version.
        var temporaryPath = path + ".tmp";
        var backupPath = path + ".backup";

        await using (var stream = new FileStream(
                         temporaryPath,
                         FileMode.Create,
                         FileAccess.Write,
                         FileShare.None,
                         4096,
                         FileOptions.Asynchronous | FileOptions.WriteThrough))
        {
            await JsonSerializer.SerializeAsync(stream, value, _jsonOptions, cancellationToken);
            await stream.FlushAsync(cancellationToken);
        }

        if (File.Exists(path))
        {
            File.Copy(path, backupPath, true);
        }

        File.Move(temporaryPath, path, true);
    }
}
