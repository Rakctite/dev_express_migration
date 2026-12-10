using System.Globalization;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Configuration;

// Validated settings returned to the UI only after every field passes protocol checks.
public sealed record BasicInformationValues(string ProcessName, string LineNumber, string MachineNumber, string WorkstationId);

// Shared validation for the settings editor and configuration-file loading.
public static class BasicInformationRules
{
    // SW requirements 20260813, p.4: SEQ 6/7 = 1-99 (1-2 digits), SEQ 13 = 1-99 (2 digits).
    public const int NumberMaxLength = 2;
    // Process Name is local display metadata, not an RFID/OPC payload field.
    public const int ProcessNameMaxLength = 64;

    public static bool TryNormalizeProcessName(string value, out string normalized, out string error)
    {
        normalized = value.Trim();
        error = string.Empty;
        if (normalized.Length == 0)
            error = "PROCESS NAME is required.";
        else if (normalized.Length > ProcessNameMaxLength)
            error = $"PROCESS NAME must be {ProcessNameMaxLength} characters or fewer.";
        else if (value.Any(char.IsControl))
            error = "PROCESS NAME must be a single line without control characters.";
        return error.Length == 0;
    }

    public static bool TryNormalizeNumber(string value, string fieldName, bool fixedWidth,
        out string normalized, out string error)
    {
        var text = value.Trim();
        normalized = string.Empty;
        error = string.Empty;
        if (text.Length is < 1 or > NumberMaxLength ||
            text.Any(character => character is < '0' or > '9') ||
            !int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ||
            number is < 1 or > 99)
        {
            error = $"{fieldName}: enter 1-99 using at most 2 digits (no letters, signs, or decimals).";
            return false;
        }

        normalized = number.ToString(fixedWidth ? "00" : "0", CultureInfo.InvariantCulture);
        // Workstation ID is always two digits; Line and Machine retain their normal numeric form.
        return true;
    }

    public static bool TryNormalize(string processName, string lineNumber, string machineNumber, string workstationId,
        out BasicInformationValues? values, out string error)
    {
        values = null;
        if (!TryNormalizeProcessName(processName, out var process, out error) ||
            !TryNormalizeNumber(lineNumber, "LINE NUMBER", false, out var line, out error) ||
            !TryNormalizeNumber(machineNumber, "MACHINE NUMBER", false, out var machine, out error) ||
            !TryNormalizeNumber(workstationId, "WORKSTATION ID", true, out var workstation, out error))
            return false;

        values = new(process, line, machine, workstation);
        return true;
    }
}
