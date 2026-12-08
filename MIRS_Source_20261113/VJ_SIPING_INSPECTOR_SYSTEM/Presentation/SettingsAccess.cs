using DevExpress.XtraEditors;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// Configurable local PIN gate for Settings only; not an OS/file-access security boundary.
public static class SettingsAccess
{
    public static TouchKeyboardForm CreatePrompt(string configuredPassword, Action? denied = null)
    {
        if (!AppSettings.IsValidSettingsPassword(configuredPassword))
            throw new ArgumentException("SettingsPassword must contain four digits.", nameof(configuredPassword));
        return new(
            "SETTINGS PASSWORD", string.Empty, password: true,
            maxLength: 4, digitsOnly: true,
            validate: value =>
            {
                if (string.Equals(value, configuredPassword, StringComparison.Ordinal)) return null;
                denied?.Invoke();
                return "Incorrect password. Please try again.";
            },
            inputHint: "Enter password to access system settings.",
            clearOnValidationFailure: true, allowPhysicalKeyboard: true);
    }

    public static bool Request(IWin32Window owner, string configuredPassword, Action<string>? audit = null)
    {
        // An explicit invalid/empty value must not silently fall back to the well-known default.
        if (!AppSettings.IsValidSettingsPassword(configuredPassword))
        {
            audit?.Invoke("ACCESS UNAVAILABLE");
            UiLocalization.ShowMessage(owner, "Invalid SettingsPassword. Set four digits in Config/settings.json and restart MIRS.",
                "MIRS Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        using var prompt = CreatePrompt(configuredPassword, () => audit?.Invoke("ACCESS DENIED"));
        var granted = prompt.ShowDialog(owner) == DialogResult.OK &&
                      string.Equals(prompt.EnteredText, configuredPassword, StringComparison.Ordinal);
        audit?.Invoke(granted ? "ACCESS GRANTED" : "ACCESS CANCELLED");
        return granted;
    }
}
