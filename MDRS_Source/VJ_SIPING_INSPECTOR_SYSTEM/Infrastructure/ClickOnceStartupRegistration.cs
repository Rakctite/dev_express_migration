using Microsoft.Win32;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Launch through the ClickOnce shortcut so Windows checks for updates at sign-in.
public sealed class ClickOnceStartupRegistration(
    string? applicationShortcut, string startupShortcut, Func<bool> hasLegacyInstall, Action rememberChoice)
    : IWindowsStartupRegistration
{
    private const string RegistryPath = @"Software\VJ Siping\MDRS\ClickOnce";
    private const string StartupInitialized = "StartupInitialized";

    internal static bool IsDeployed => string.Equals(Environment.GetEnvironmentVariable("ClickOnce_IsNetworkDeployed"),
        "true", StringComparison.OrdinalIgnoreCase);

    internal static ClickOnceStartupRegistration ForCurrentUser() => new(
        FindApplicationShortcut(Environment.GetEnvironmentVariable("ClickOnce_UpdateLocation"),
            WindowsStartupRegistration.StartupFolder(Environment.SpecialFolder.Programs),
            WindowsStartupRegistration.StartupFolder(Environment.SpecialFolder.DesktopDirectory)),
        Path.Combine(WindowsStartupRegistration.StartupFolder(Environment.SpecialFolder.Startup), "MDRS ClickOnce.lnk"),
        () => File.Exists(WindowsStartupRegistration.InstalledExecutable),
        () =>
        {
            using var key = Registry.CurrentUser.CreateSubKey(RegistryPath);
            key.SetValue(StartupInitialized, 1, RegistryValueKind.DWord);
        });

    public static string? FindApplicationShortcut(string? updateLocation, params string[] shortcutFolders)
    {
        if (!Uri.TryCreate(updateLocation, UriKind.Absolute, out var deployment)) return null;

        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.ReparsePoint
        };
        // The publisher folder and shortcut name come from the installed deployment profile.
        foreach (var folder in shortcutFolders.Where(Directory.Exists))
        {
            foreach (var shortcut in Directory.EnumerateFiles(folder, "*.appref-ms", options))
            {
                string reference;
                try { reference = File.ReadAllText(shortcut); }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException) { continue; }

                var parts = reference.Trim().Split('#', 2);
                if (parts.Length == 2 && Uri.TryCreate(parts[0], UriKind.Absolute, out var location) &&
                    deployment.Equals(location) &&
                    string.Equals(parts[1].Split(',', 2)[0].Trim(), "MDRS.application", StringComparison.OrdinalIgnoreCase))
                    return shortcut;
            }
        }
        return null;
    }

    internal static void InitializeCurrentUser()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RegistryPath);
        if (key?.GetValue(StartupInitialized) is not null) return;
        var registration = ForCurrentUser();
        if (registration.Read().CanChange)
            registration.SetRegisteredAsync(true).GetAwaiter().GetResult();
    }

    public WindowsStartupState Read()
    {
        if (hasLegacyInstall())
            return new(false, false, "Uninstall the previous MDRS installer version before enabling ClickOnce startup.");
        if (applicationShortcut is null || !File.Exists(applicationShortcut))
            return new(false, false, "The installed MDRS ClickOnce shortcut could not be found.");
        var registered = File.Exists(startupShortcut);
        if (registered && !WindowsStartupRegistration.MatchesShortcut(startupShortcut, applicationShortcut))
            return new(false, false, "Conflicting ClickOnce startup shortcut. Ask an administrator to check it.");
        return new(registered, true, $"{(registered ? "ON" : "OFF")} - At Windows sign-in for this user.");
    }

    public Task<WindowsStartupState> SetRegisteredAsync(bool registered)
    {
        var state = Read();
        if (!state.CanChange || applicationShortcut is null) throw new InvalidOperationException(state.Message);
        if (state.Registered != registered)
            WindowsStartupRegistration.WriteShortcut(registered, applicationShortcut, startupShortcut);
        rememberChoice();
        return Task.FromResult(Read());
    }
}
