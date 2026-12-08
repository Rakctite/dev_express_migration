namespace VJ_SIPING_INSPECTOR_SYSTEM.Domain;

// Fixed-width RFID SEQ 1-12 (48 ASCII bytes); keep the received spelling for diagnostics.
public sealed record RfidTagData
{
    public required string LastId { get; init; }
    public required string Season { get; init; }
    public required string Model { get; init; }
    public required string Size { get; init; }
    public required string Side { get; init; }
    public required string LineNumber { get; init; }
    public required string MachineNumber { get; init; }
    public required string Robot { get; init; }
    public required string Count { get; init; }
    public required string ColorCode { get; init; }
    public required string InDate { get; init; }
    public required string OutDate { get; init; }
    public required string RawText { get; init; }

    public static bool TryParse(string rawText, out RfidTagData? tag, out string error)
    {
        tag = null;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(rawText))
        {
            error = "RFID data is empty.";
            return false;
        }

        if (rawText.Length != InspectionProtocol.RfidDataLength)
        {
            error = $"RFID data requires exactly 48 fixed-width ASCII bytes (SEQ 1-12); received {rawText.Length} characters.";
            return false;
        }
        var normalized = rawText;
        if (normalized.Any(character => character is < ' ' or > '~'))
        {
            error = "RFID data must contain printable ASCII characters in its 48-byte record.";
            return false;
        }
        if (normalized.Contains(',') || normalized.Contains('/'))
        {
            error = "RFID data must use the 48-byte fixed-width layout without comma/slash separators.";
            return false;
        }
        var fields = new string[12];
        var offset = 0;
        for (var index = 0; index < fields.Length; index++)
        {
            var width = InspectionProtocol.RfidFieldWidths[index];
            fields[index] = normalized.Substring(offset, width);
            offset += width;
        }

        try
        {
            tag = new RfidTagData
            {
                LastId = Canonical(fields[0], InspectionProtocol.Number(fields[0], "Last ID", 4, 9999), "Last ID"),
                Season = Canonical(fields[1], InspectionProtocol.Season(fields[1]), "Season"),
                Model = Canonical(fields[2], InspectionProtocol.Model(fields[2]), "Model"),
                Size = Canonical(fields[3], InspectionProtocol.Size(fields[3]), "Size"),
                Side = Canonical(fields[4], InspectionProtocol.Side(fields[4]), "L/R"),
                LineNumber = Canonical(fields[5], InspectionProtocol.Number(fields[5], "Line Number", 2, 99), "Line Number"),
                MachineNumber = Canonical(fields[6], InspectionProtocol.Number(fields[6], "Machine Number", 2, 99), "Machine Number"),
                Robot = Canonical(fields[7], InspectionProtocol.Robot(fields[7]), "Robot"),
                Count = Canonical(fields[8], InspectionProtocol.Number(fields[8], "Count", 4, 9999), "Count"),
                ColorCode = Canonical(fields[9], InspectionProtocol.Color(fields[9]), "Color Code"),
                InDate = Canonical(fields[10], InspectionProtocol.Time(fields[10], "In Time"), "In Time"),
                OutDate = Canonical(fields[11], InspectionProtocol.Time(fields[11], "Out Time"), "Out Time"),
                RawText = normalized
            };
            return true;
        }
        catch (InvalidDataException failure)
        {
            error = failure.Message;
            return false;
        }
    }

    private static string Canonical(string received, string value, string field)
    {
        var expected = value.PadRight(received.Length, '_');
        if (!received.Equals(expected, StringComparison.Ordinal))
            throw new InvalidDataException($"{field}: expected the fixed-width value '{expected}', received '{received}'.");
        return value;
    }
}
