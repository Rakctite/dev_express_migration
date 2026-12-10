namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// Success means the configuration was durably saved, not that a remote device is online.
public sealed record SettingsApplyResult(bool Success, string Message, bool Warning = false);
