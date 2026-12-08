using System.Globalization;
using System.Text.RegularExpressions;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Domain;

// Shared field rules. Saved configuration/Outbox aliases remain readable; RFID enforces its fixed layout.
public static class InspectionProtocol
{
    public const string NotAvailable = "NA";
    public const string Free3 = "FREE30____";
    public const string Free5 = "FREE50____";
    public const int RfidDataLength = 48;
    public static ReadOnlySpan<int> RfidFieldWidths => [4, 4, 10, 4, 2, 2, 2, 2, 4, 2, 6, 6];
    private static readonly Regex SizeCode = new(@"^M?(?<number>[0-9]{1,2})(?<suffix>T|_)?$", RegexOptions.CultureInvariant);

    public static bool IsUnavailable(string? value) => string.IsNullOrWhiteSpace(value) ||
        value.Trim().Equals("NA", StringComparison.OrdinalIgnoreCase) || value.Trim().Equals("N/A", StringComparison.OrdinalIgnoreCase);

    public static string Number(string? value, string field, int width, int maximum, bool allowUnavailable = false)
    {
        if (allowUnavailable && IsUnavailable(value)) return NotAvailable;
        var text = value?.Trim() ?? string.Empty;
        if (text.Length is < 1 || text.Length > width || text.Any(c => c is < '0' or > '9') ||
            !int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var number) || number < 1 || number > maximum)
            throw new InvalidDataException($"{field}: enter 1-{maximum} using at most {width} ASCII digits.");
        return number.ToString("D" + width, CultureInfo.InvariantCulture);
    }

    public static string Model(string? value) => value?.Trim().ToUpperInvariant() switch
    {
        Free3 or "FREE30___" or "FREE30" or "FREE30000" or "FREE3.0" => Free3,
        Free5 or "FREE50___" or "FREE50" or "FREE50000" or "FREE5.0" => Free5,
        _ => throw new InvalidDataException("Model: expected FREE30____ or FREE50____.")
    };

    public static string ModelAlias(string? value)
    {
        try { return Model(value); }
        catch (InvalidDataException) { return value?.Trim() ?? string.Empty; }
    }

    public static string Robot(string? value) => value?.Trim().ToUpperInvariant() switch
    {
        "A" or "A_" => "A", "B" or "B_" => "B",
        _ => throw new InvalidDataException("Robot: expected A_ or B_.")
    };

    public static string Side(string? value) => value?.Trim().ToUpperInvariant() switch
    {
        "L" or "L_" => "L", "R" or "R_" => "R",
        _ => throw new InvalidDataException("L/R: expected L_ or R_.")
    };

    public static string RobotAlias(string? value)
    {
        try { return Robot(value) + "_"; }
        catch (InvalidDataException) { return value?.Trim() ?? string.Empty; }
    }

    public static string SideAlias(string? value)
    {
        try { return Side(value) + "_"; }
        catch (InvalidDataException) { return value?.Trim() ?? string.Empty; }
    }

    public static string Size(string? value)
    {
        var match = SizeCode.Match(value?.Trim().ToUpperInvariant() ?? string.Empty);
        if (match.Success && int.TryParse(match.Groups["number"].Value, out var number))
        {
            var half = match.Groups["suffix"].Value == "T";
            if (half ? number is >= 3 and <= 12 : number is >= 4 and <= 15)
                return "M" + number.ToString("D2", CultureInfo.InvariantCulture) + (half ? "T" : "_");
        }
        throw new InvalidDataException("Size: expected M03T, M04_/M04T through M12_/M12T, or M13_/M14_/M15_.");
    }

    public static string SizeAlias(string? value)
    {
        try { return Size(value); }
        catch (InvalidDataException) { return value?.Trim() ?? string.Empty; }
    }

    public static string Season(string? value, bool allowUnavailable = false)
    {
        if (allowUnavailable && IsUnavailable(value)) return NotAvailable;
        var text = value?.Trim().ToUpperInvariant() ?? string.Empty;
        if (text.Length == 4 && (text[..2] is "SP" or "SU" or "FA" or "HO") &&
            text[2..].All(c => c is >= '0' and <= '9')) return text;
        throw new InvalidDataException("Season: expected SP/SU/FA/HO followed by two year digits (for example SU27).");
    }

    public static string Choice(string? value, string field, params string[] choices)
    {
        var text = value?.Trim().ToUpperInvariant() ?? string.Empty;
        if (choices.Contains(text, StringComparer.Ordinal)) return text;
        throw new InvalidDataException($"{field}: expected {string.Join(" or ", choices)}.");
    }

    public static string Color(string? value, bool allowUnavailable = false) =>
        allowUnavailable && IsUnavailable(value) ? NotAvailable : Choice(value, "Color Code", "W0", "B0", "V0", "V1", "V2");

    public static string Time(string? value, string field, bool allowUnavailable = false)
    {
        if (allowUnavailable && IsUnavailable(value)) return NotAvailable;
        var text = value?.Trim() ?? string.Empty;
        if (text.Length == 6 && text.All(c => c is >= '0' and <= '9') &&
            TimeOnly.TryParseExact(text, "HHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)) return text;
        throw new InvalidDataException($"{field}: expected a valid 24-hour HHmmss value (for example 081902).");
    }

    public static InspectionResult Normalize(InspectionResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        var manual = result.Mode == RunMode.Manual;
        if (result.IssueCodes is null || result.IssueCodes.Count is < 1 or > 3 ||
            result.IssueCodes.Any(code => code is < 0 or > 99) ||
            result.IssueCodes.Distinct().Count() != result.IssueCodes.Count ||
            result.IssueCodes.Contains(0) && result.IssueCodes.Count != 1)
            throw new InvalidDataException("Issue Codes: select PASS (00) alone or up to three distinct defects (01-99).");
        return result with
        {
            LastId = Number(result.LastId, "Last ID", 4, 9999, manual),
            Season = Season(result.Season, manual),
            Model = Model(result.Model), Size = Size(result.Size),
            Side = Side(result.Side),
            LineNumber = Number(result.LineNumber, "Line Number", 2, 99),
            MachineNumber = Number(result.MachineNumber, "Machine Number", 2, 99),
            Robot = Robot(result.Robot),
            Count = Number(result.Count, "Count", 4, 9999, manual),
            ColorCode = Color(result.ColorCode, manual),
            InDate = Time(result.InDate, "In Time", manual),
            OutDate = Time(result.OutDate, "Out Time", manual),
            WorkstationNumber = Number(result.WorkstationNumber, "Workstation ID", 2, 99),
            IssueCodes = result.IssueCodes.Order().ToArray()
        };
    }
}
