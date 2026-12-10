namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Cleanup statistics and bounded warning samples for the System/Timeline audit logs.
public sealed class RetentionCleanupResult
{
    public int LogFilesDeleted { get; internal set; }
    public int BackupFilesDeleted { get; internal set; }
    public long FreedBytes { get; internal set; }
    public int Skipped { get; internal set; }
    public List<string> WarningSamples { get; } = [];

    internal void Warn(string path, string reason)
    {
        Skipped++;
        // Keep a damaged archive from producing an unbounded diagnostic log of its own.
        if (WarningSamples.Count < 20) WarningSamples.Add($"{path}: {reason}");
    }

    public string Describe(int days) =>
        $"RetentionDays={days}; LogsDeleted={LogFilesDeleted}; " +
        $"BackupDeleted={BackupFilesDeleted}; FreedBytes={FreedBytes}; Skipped={Skipped}.";
}

// Only logs and archived backups are eligible for retention cleanup.
public sealed class StorageRetentionCleanup(string root, TimeProvider? timeProvider = null)
{
    private readonly string _root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
    private readonly TimeProvider _time = timeProvider ?? TimeProvider.System;
    private static readonly (string Folder, string Prefix)[] LogFolders =
    [
        ("System", "system"), ("Inspection", "inspection"), ("Communication", "communication"),
        ("OperatorActions", "operator_actions"), ("Timeline", "timeline")
    ];

    public async Task<RetentionCleanupResult> RunAsync(int retentionDays, CancellationToken cancellationToken = default)
    {
        var result = new RetentionCleanupResult();
        var now = _time.GetUtcNow();
        var days = Math.Max(1, retentionDays);
        var cutoff = days >= (now - DateTimeOffset.MinValue).TotalDays
            ? DateTimeOffset.MinValue : now.AddDays(-days);
        var today = _time.GetLocalNow().ToString("yyyy-MM-dd");
        foreach (var (folder, prefix) in LogFolders)
        {
            var scope = Path.Combine(_root, "Logs", folder);
            foreach (var file in GetFiles(scope, "*.csv", result))
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    if (!IsSafePath(file, scope)) { result.Warn(file, "Linked or out-of-scope path preserved."); continue; }
                    var info = new FileInfo(file);
                    // Do not remove a current-day file even if its timestamp was externally changed.
                    if (info.Name.StartsWith($"{prefix}_{today}", StringComparison.OrdinalIgnoreCase) ||
                        info.LastWriteTimeUtc >= cutoff.UtcDateTime) continue;
                    var length = info.Length;
                    File.Delete(file);
                    result.LogFilesDeleted++;
                    result.FreedBytes += length;
                }
                catch (Exception exception) when (IsFileError(exception)) { result.Warn(file, ExceptionText.English(exception)); }
            }
            await Task.Yield();
        }

        var backupScope = Path.Combine(_root, "Backup");
        var folders = new Stack<(string Path, DateTime CreatedAt)>();
        folders.Push((backupScope, DateTime.MinValue));
        while (folders.TryPop(out var folder))
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                if (!Directory.Exists(folder.Path)) continue;
                if (!IsSafePath(folder.Path, backupScope)) { result.Warn(folder.Path, "Linked backup directory preserved."); continue; }
                var createdAt = Later(folder.CreatedAt, Directory.GetCreationTimeUtc(folder.Path));
                foreach (var child in Directory.EnumerateDirectories(folder.Path)) folders.Push((child, createdAt));
                foreach (var file in Directory.EnumerateFiles(folder.Path))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    try
                    {
                        if (!IsSafePath(file, backupScope)) { result.Warn(file, "Linked backup file preserved."); continue; }
                        var info = new FileInfo(file);
                        // Copies/moves can retain an old source modification time. Protect newly created snapshots.
                        var newest = Later(createdAt, Later(info.CreationTimeUtc, info.LastWriteTimeUtc));
                        if (newest >= cutoff.UtcDateTime) continue;
                        var length = info.Length;
                        File.Delete(file);
                        result.BackupFilesDeleted++;
                        result.FreedBytes += length;
                    }
                    catch (Exception exception) when (IsFileError(exception)) { result.Warn(file, ExceptionText.English(exception)); }
                }
            }
            catch (Exception exception) when (IsFileError(exception)) { result.Warn(folder.Path, ExceptionText.English(exception)); }
            await Task.Yield();
        }
        return result;
    }

    private string[] GetFiles(string scope, string pattern, RetentionCleanupResult result)
    {
        try
        {
            if (!Directory.Exists(scope)) return [];
            if (IsSafePath(scope, scope)) return Directory.GetFiles(scope, pattern, SearchOption.TopDirectoryOnly);
            result.Warn(scope, "Linked directory preserved.");
        }
        catch (Exception exception) when (IsFileError(exception)) { result.Warn(scope, ExceptionText.English(exception)); }
        return [];
    }

    private bool IsSafePath(string path, string scope)
    {
        var fullPath = Path.GetFullPath(path);
        var relative = Path.GetRelativePath(Path.GetFullPath(scope), fullPath);
        if (Path.IsPathRooted(relative) || relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar)) return false;
        var fromRoot = Path.GetRelativePath(_root, fullPath);
        if (Path.IsPathRooted(fromRoot) || fromRoot == ".." || fromRoot.StartsWith(".." + Path.DirectorySeparatorChar)) return false;
        // Do not traverse NTFS junctions or symbolic links, including ancestors of the selected scopes.
        for (var current = fullPath; current is not null; current = Path.GetDirectoryName(current))
        {
            if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0) return false;
            if (current.Equals(_root, StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }

    private static DateTime Later(DateTime first, DateTime second) => first > second ? first : second;
    private static bool IsFileError(Exception exception) => exception is IOException or UnauthorizedAccessException or System.Security.SecurityException;
}
