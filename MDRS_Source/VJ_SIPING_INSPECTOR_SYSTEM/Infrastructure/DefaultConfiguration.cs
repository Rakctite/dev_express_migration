using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Release-owned originals, never customer settings. Embedded copies are the integrity authority.
public static class DefaultConfiguration
{
    public static IReadOnlyList<string> FileNames { get; } = ["settings.json", "inspection-options.json", "ui-texts.json"];
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static AppSettings CreateSettings(string? root = null)
    {
        var settings = JsonSerializer.Deserialize<AppSettings>(ReadTrustedText("settings.json", root), JsonOptions)
                       ?? throw new InvalidDataException("The packaged default settings are invalid.");
        settings.InspectionOptions = CreateInspectionOptions(root);
        return settings;
    }

    public static InspectionOptions CreateInspectionOptions(string? root = null) =>
        InspectionOptionsFileStore.ParseText(ReadTrustedText("inspection-options.json", root));

    public static string ReadTrustedText(string fileName, string? root = null)
    {
        var original = ReadPackagedBytes(fileName);
        var path = Path.Combine(Path.GetFullPath(root ?? AppPaths.Root), "Config", "Defaults", fileName);
        try
        {
            var candidate = File.ReadAllBytes(path);
            if (CryptographicOperations.FixedTimeEquals(SHA256.HashData(original), SHA256.HashData(candidate)))
                return Encoding.UTF8.GetString(candidate);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        return Encoding.UTF8.GetString(original);
    }

    public static IReadOnlyList<string> EnsureFiles(string root)
    {
        // Update release-owned originals only; never reset the customer's active Config files.
        var notices = new List<string>();
        var dataRoot = Path.GetFullPath(root);
        var folder = Path.Combine(dataRoot, "Config", "Defaults");
        foreach (var name in FileNames)
        {
            var path = Path.Combine(folder, name);
            var original = ReadPackagedBytes(name);
            try
            {
                Directory.CreateDirectory(folder);
                if (!File.Exists(path))
                    File.WriteAllBytes(path, original);
                else if (!CryptographicOperations.FixedTimeEquals(SHA256.HashData(original), SHA256.HashData(File.ReadAllBytes(path))))
                {
                    var backup = ReplaceDefaultFile(dataRoot, path, original);
                    notices.Add($"Config/Defaults/{name} updated to the embedded original. Previous file: {backup}.");
                }
                var attributes = File.GetAttributes(path);
                if ((attributes & FileAttributes.ReadOnly) == 0)
                    File.SetAttributes(path, attributes | FileAttributes.ReadOnly);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                notices.Add($"Config/Defaults/{name} could not be synchronized/protected; the embedded original is used. " +
                    $"Error: {error.GetType().Name}.");
            }
        }
        return notices;
    }

    private static string ReplaceDefaultFile(string root, string path, byte[] original)
    {
        var attributes = File.GetAttributes(path);
        if ((attributes & FileAttributes.ReparsePoint) != 0)
            throw new IOException("A linked default file cannot be replaced.");
        var archive = Path.Combine(root, "Backup", "DefaultsUpdate",
            DateTime.Now.ToString("yyyyMMdd_HHmmssfff") + "_" + Guid.NewGuid().ToString("N"));
        var backup = Path.Combine(archive, Path.GetFileName(path));
        Directory.CreateDirectory(archive);
        // Preserve the previous original before changing any file attributes or contents.
        File.Copy(path, backup);
        // Backups follow normal retention rules, not the release-original read-only policy.
        var backupAttributes = File.GetAttributes(backup);
        if ((backupAttributes & FileAttributes.ReadOnly) != 0)
            File.SetAttributes(backup, backupAttributes & ~FileAttributes.ReadOnly);
        var temporary = path + ".update_" + Guid.NewGuid().ToString("N") + ".tmp";
        var restoreReadOnly = false;
        try
        {
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                       4096, FileOptions.WriteThrough))
            {
                stream.Write(original);
                stream.Flush(flushToDisk: true);
            }
            if ((attributes & FileAttributes.ReadOnly) != 0)
            {
                File.SetAttributes(path, attributes & ~FileAttributes.ReadOnly);
                restoreReadOnly = true;
            }
            // Atomic replacement retains the destination ACL. Never weaken installed permissions.
            File.Replace(temporary, path, destinationBackupFileName: null);
            File.SetAttributes(path, attributes | FileAttributes.ReadOnly);
            restoreReadOnly = false;
            return backup;
        }
        finally
        {
            if (restoreReadOnly)
            {
                try { File.SetAttributes(path, attributes | FileAttributes.ReadOnly); }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
            }
            try { if (File.Exists(temporary)) File.Delete(temporary); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        }
    }

    private static byte[] ReadPackagedBytes(string fileName)
    {
        if (!FileNames.Contains(fileName, StringComparer.Ordinal))
            throw new ArgumentException("Unknown default configuration file.", nameof(fileName));
        using var stream = typeof(DefaultConfiguration).Assembly.GetManifestResourceStream("MIRS.Defaults." + fileName)
                           ?? throw new InvalidDataException("A packaged default configuration file is missing.");
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    }
}
