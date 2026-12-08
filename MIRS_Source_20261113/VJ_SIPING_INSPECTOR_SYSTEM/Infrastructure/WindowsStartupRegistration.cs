using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.Win32;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

public sealed record WindowsStartupState(bool Registered, bool CanChange, string Message);

public interface IWindowsStartupRegistration
{
    WindowsStartupState Read();
    Task<WindowsStartupState> SetRegisteredAsync(bool registered);
}

// Setup and Settings share one all-users Startup shortcut, not settings.json or HKCU Run.
public sealed class WindowsStartupRegistration : IWindowsStartupRegistration
{
    public const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    public const string HelperArgument = "--windows-startup";
    public const string CleanupArgument = "--cleanup-user-startup";
    public static string InstalledExecutable => Path.Combine(AppPaths.DefaultRoot, "App", "MIRS.exe");
    public static string ShortcutPath => Path.Combine(StartupFolder(Environment.SpecialFolder.CommonStartup), "MIRS.lnk");
    private readonly string _executable;
    private readonly string _shortcut;
    private readonly Func<bool, Task> _apply;

    // Injectable paths keep tests away from the PC's real startup settings.
    public WindowsStartupRegistration(string executable, string shortcut, Func<bool, Task> apply)
    {
        _executable = executable; _shortcut = shortcut; _apply = apply;
    }

    public static IWindowsStartupRegistration ForCurrentApplication() => ClickOnceStartupRegistration.IsDeployed
        ? ClickOnceStartupRegistration.ForCurrentUser()
        : new WindowsStartupRegistration(InstalledExecutable, ShortcutPath, RunElevatedAsync);

    public WindowsStartupState Read()
    {
        if (File.Exists(_shortcut) && !MatchesShortcut(_shortcut, _executable))
            return new(false, false, "Conflicting MIRS startup shortcut. Ask an administrator to check it.");
        var registered = File.Exists(_shortcut);
        var available = File.Exists(_executable);
        return new(registered, available, !available ? "Install MIRS before changing Windows startup." :
            $"{(registered ? "ON" : "OFF")} - All users at Windows sign-in. Changes require administrator approval.");
    }

    public async Task<WindowsStartupState> SetRegisteredAsync(bool registered)
    {
        var status = Read();
        if (!status.CanChange) throw new InvalidOperationException(status.Message);
        if (status.Registered == registered) return status;
        await _apply(registered);
        var result = Read();
        if (!result.CanChange || result.Registered != registered)
            throw new IOException("Windows startup was not changed. Update the installed MIRS and try again.");
        return result;
    }

    private static async Task RunElevatedAsync(bool enabled)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo(InstalledExecutable)
            {
                UseShellExecute = true, Verb = "runas", WindowStyle = ProcessWindowStyle.Hidden,
                WorkingDirectory = Path.GetDirectoryName(InstalledExecutable)!,
                Arguments = HelperArgument + (enabled ? " enable" : " disable")
            }) ?? throw new IOException("Could not open Windows administrator approval.");
            await process.WaitForExitAsync();
            if (process.ExitCode != 0) throw new IOException("Could not change Windows startup. Check permissions and update MIRS.");
        }
        catch (Win32Exception error) when (error.NativeErrorCode == 1223)
        {
            throw new OperationCanceledException("Windows administrator approval was canceled.", error);
        }
    }

    public static bool TryHandleSetup(string[] args, out int exitCode)
    {
        exitCode = 2;
        if (args.Length == 0 || args[0] is not (HelperArgument or CleanupArgument or "--configure-startup")) return false;
        // Retire the former per-user enable command. Helpers never launch UI or device services.
        if (!string.Equals(Environment.ProcessPath, InstalledExecutable, StringComparison.OrdinalIgnoreCase)) return true;
        try
        {
            if (args is [CleanupArgument])
                CleanupLegacyUserStartup(); // Setup invokes this as its original user, not an alternate UAC admin.
            else if (args.Length == 2 && args[0] == HelperArgument && args[1] is "enable" or "disable")
            {
                using var identity = WindowsIdentity.GetCurrent();
                if (!new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator)) return true;
                WriteShortcut(args[1] == "enable", InstalledExecutable, ShortcutPath);
            }
            else return true;
            exitCode = 0;
        }
        catch { exitCode = 1; }
        return true;
    }

    // Remove only exact product-owned commands; unrelated Run values and offline profiles are untouched.
    public static void RemoveKnownRunEntries(Func<string, string?> read, Action<string, string?> write)
    {
        var previous = new Dictionary<string, string?> { ["MIRS"] = read("MIRS"), ["VSIS"] = read("VSIS") };
        foreach (var (name, command) in previous)
        {
            var expected = name == "MIRS" ? InstalledExecutable : @"C:\VSIS\App\VSIS.exe";
            if (command is not null && !string.Equals(command.Trim(), expected, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(command.Trim(), $"\"{expected}\"", StringComparison.OrdinalIgnoreCase))
                throw new IOException($"A different {name} startup path is registered. The original was preserved.");
        }
        try
        {
            foreach (var (name, command) in previous)
                if (command is not null)
                {
                    write(name, null);
                    if (read(name) is not null) throw new IOException($"Cannot retire the {name} startup registration.");
                }
        }
        catch
        {
            foreach (var (name, command) in previous)
                if (command is not null) write(name, command);
            throw;
        }
    }

    public static void CleanupLegacyUserStartup()
    {
        var startup = StartupFolder(Environment.SpecialFolder.Startup);
        var shortcuts = new[] { (Path.Combine(startup, "MIRS.lnk"), InstalledExecutable),
            (Path.Combine(startup, "VSIS.lnk"), @"C:\VSIS\App\VSIS.exe") };
        foreach (var (path, target) in shortcuts)
            if (File.Exists(path) && !MatchesShortcut(path, target))
                throw new IOException("An unrelated per-user startup shortcut was preserved. Ask an administrator to check it.");
        RemoveKnownRunEntries(name => { using var key = Registry.CurrentUser.OpenSubKey(RunKey); return key?.GetValue(name) as string; },
            (name, value) =>
            {
                using var key = Registry.CurrentUser.CreateSubKey(RunKey, writable: true);
                if (value is null) key.DeleteValue(name, throwOnMissingValue: false);
                else key.SetValue(name, value, RegistryValueKind.String);
            });
        foreach (var (path, _) in shortcuts)
            if (File.Exists(path)) File.Delete(path);
    }

    public static bool MatchesShortcut(string shortcutPath, string executable)
    {
        object? shell = null, shortcut = null;
        try
        {
            shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", throwOnError: true)!);
            shortcut = shell!.GetType().InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, [shortcutPath])!;
            string Get(string property) => Convert.ToString(shortcut.GetType().InvokeMember(property, BindingFlags.GetProperty, null, shortcut, null)) ?? "";
            return string.Equals(Get("TargetPath"), Path.GetFullPath(executable), StringComparison.OrdinalIgnoreCase) &&
                string.IsNullOrWhiteSpace(Get("Arguments"));
        }
        finally { Release(shortcut); Release(shell); }
    }

    public static void WriteShortcut(bool enabled, string executable, string shortcutPath)
    {
        if (File.Exists(shortcutPath) && !MatchesShortcut(shortcutPath, executable))
            throw new IOException("Conflicting startup shortcut. The original was preserved.");
        if (!enabled) { File.Delete(shortcutPath); return; }
        if (!File.Exists(executable)) throw new FileNotFoundException("MIRS executable is missing.", executable);
        var directory = Path.GetDirectoryName(Path.GetFullPath(shortcutPath))!;
        Directory.CreateDirectory(directory);
        var temporary = Path.Combine(directory, ".mirs-startup-" + Guid.NewGuid().ToString("N") + ".lnk");
        object? shell = null, shortcut = null;
        try
        {
            shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", throwOnError: true)!);
            shortcut = shell!.GetType().InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, [temporary])!;
            void Set(string property, object value) => shortcut.GetType().InvokeMember(property, BindingFlags.SetProperty, null, shortcut, [value]);
            Set("TargetPath", Path.GetFullPath(executable));
            Set("WorkingDirectory", Path.GetDirectoryName(Path.GetFullPath(executable))!);
            Set("Description", "MIRS - Machine Issue Reporting System");
            shortcut.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
            File.Move(temporary, shortcutPath, overwrite: true);
        }
        finally
        {
            Release(shortcut); Release(shell);
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    private static void Release(object? value)
    {
        if (value is not null && Marshal.IsComObject(value)) Marshal.FinalReleaseComObject(value);
    }

    internal static string StartupFolder(Environment.SpecialFolder folder)
    {
        // A fresh profile may not have its Startup directory yet. Never fall back to a relative path.
        var path = Environment.GetFolderPath(folder, Environment.SpecialFolderOption.DoNotVerify);
        if (!Path.IsPathFullyQualified(path)) throw new IOException("Windows Startup folder could not be located.");
        return path;
    }
}
