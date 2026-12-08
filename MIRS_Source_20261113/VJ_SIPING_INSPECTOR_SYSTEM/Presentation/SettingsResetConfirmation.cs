using DevExpress.XtraEditors;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// Shared reset confirmation and audit helper; editors stage defaults without saving immediately.
internal static class SettingsResetConfirmation
{
    public static string BuildMessage(string section, string scope = "") =>
        ($"Reset {section} to defaults?\r\n{scope}").TrimEnd();

    public static bool Request(IWin32Window owner, string section, string scope = "") =>
        // No is the default button to avoid accidental resets on a touch screen.
        UiLocalization.ShowMessage(owner, BuildMessage(section, scope),
            "MIRS - Reset Defaults", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    public static void Record(Action<string>? record, string action)
    {
        try { record?.Invoke(action); }
        catch { /* Logging must not block setting edits. */ }
    }
}
