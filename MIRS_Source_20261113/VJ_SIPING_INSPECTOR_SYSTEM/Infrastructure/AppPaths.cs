namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// All operating data stays under C:\VJ_SYSTEMS\MIRS; MIRS_ROOT overrides it for isolated development.
public static class AppPaths
{
    public const string DefaultRoot = @"C:\VJ_SYSTEMS\MIRS";
    public static string Root { get; } =
        Environment.GetEnvironmentVariable("MIRS_ROOT") is { Length: > 0 } overridePath
            ? Path.GetFullPath(overridePath)
            : Environment.GetEnvironmentVariable("VSIS_ROOT") is { Length: > 0 } legacyPath
                ? Path.GetFullPath(legacyPath)
            : DefaultRoot;

    public static string Config => Path.Combine(Root, "Config");
    public static string Defaults => Path.Combine(Config, "Defaults");
    public static string Logs => Path.Combine(Root, "Logs");
    public static string SystemLogs => Path.Combine(Logs, "System");
    public static string InspectionLogs => Path.Combine(Logs, "Inspection");
    public static string CommunicationLogs => Path.Combine(Logs, "Communication");
    public static string OperatorActionLogs => Path.Combine(Logs, "OperatorActions");
    public static string TimelineLogs => Path.Combine(Logs, "Timeline");
    public static string Outbox => Path.Combine(Root, "Outbox");
    public static string Pending => Path.Combine(Outbox, "Pending");
    public static string Failed => Path.Combine(Outbox, "Failed");
    public static string Sent => Path.Combine(Outbox, "Sent");
    public static string Backup => Path.Combine(Root, "Backup");
    public static string State => Path.Combine(Root, "State");
    public static string Tools => Path.Combine(Root, "Tools");
    public static string Manuals => Path.Combine(Root, "Manuals");
    public static string DefectImages(string root) => Path.Combine(root, "img");
    public static string SettingsFile => Path.Combine(Config, "settings.json");
    public static string InspectionOptionsFile => Path.Combine(Config, "inspection-options.json");
    public static string UiTextsFile => Path.Combine(Config, "ui-texts.json");
    // Legacy paths are used only for migration into inspection-options.json.
    public static string IssueTypesFile => Path.Combine(Config, "issue-types.json");
    public static string ShoeSizesFile => Path.Combine(Config, "shoe-sizes.json");

    public static void EnsureCreated()
    {
        foreach (var directory in new[]
                 {
                     Root, Config, SystemLogs, InspectionLogs, CommunicationLogs, OperatorActionLogs, TimelineLogs,
                     Pending, Failed, Sent, Backup, State, Tools, Manuals
                 })
        {
            Directory.CreateDirectory(directory);
        }
    }

    internal static IReadOnlyList<string> RestoreDefectImages(string directory)
    {
        const string resourcePrefix = "MIRS.DefectImages.";
        var warnings = new List<string>();
        try { Directory.CreateDirectory(directory); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            warnings.Add($"Could not create the defect image folder: {ExceptionText.English(error)}");
            return warnings;
        }

        var assembly = typeof(AppPaths).Assembly;
        foreach (var resource in assembly.GetManifestResourceNames())
        {
            if (!resource.StartsWith(resourcePrefix, StringComparison.Ordinal)) continue;
            var name = resource[resourcePrefix.Length..];
            var path = Path.Combine(directory, name);
            if (File.Exists(path)) continue;

            var temporary = Path.Combine(directory, $".image-{Guid.NewGuid():N}.tmp");
            try
            {
                // Publish a complete copy and preserve a file added by another process in the meantime.
                using var source = assembly.GetManifestResourceStream(resource)
                    ?? throw new IOException("The defect image is missing from this release.");
                using (var destination = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write))
                    source.CopyTo(destination);
                File.Move(temporary, path, overwrite: false);
            }
            catch (IOException) when (File.Exists(path)) { }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                warnings.Add($"Could not add defect image {name}: {ExceptionText.English(error)}");
            }
            finally
            {
                try { File.Delete(temporary); }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
            }
        }
        return warnings;
    }

    internal static IReadOnlyList<string> RestoreOperatingGuides(string directory)
    {
        var warnings = new List<string>();
        foreach (var name in new[] { "MIRS_OPERATING_GUIDE.md", "MIRS_OPERATING_GUIDE.ko.md" })
        {
            var path = Path.Combine(directory, name);
            // Stage beside the destination so an interrupted write never leaves a partial guide.
            var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using var source = typeof(AppPaths).Assembly.GetManifestResourceStream("MIRS.Manuals." + name)
                    ?? throw new IOException("The operating guide is missing from this release.");
                using var buffer = new MemoryStream();
                source.CopyTo(buffer);
                var content = buffer.ToArray();
                if (File.Exists(path) && File.ReadAllBytes(path).AsSpan().SequenceEqual(content)) continue;
                File.WriteAllBytes(temporary, content);
                File.Move(temporary, path, overwrite: true);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                warnings.Add($"Could not update {name}: {ExceptionText.English(error)}");
            }
            finally
            {
                try { File.Delete(temporary); }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
            }
        }
        return warnings;
    }
}
