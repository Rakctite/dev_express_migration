using System.Globalization;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Keep 16 array positions; remove RFID underscore padding only after validating each field.
public static class OpcUaPayloadBuilder
{
    private const string NotAvailable = "NA";

    public static string[] Build(InspectionResult result)
    {
        result = InspectionProtocol.Normalize(result);

        var values = new List<string>(16)
        {
            // RFID SEQ 1-12, followed by Workstation ID (SEQ 13).
            Normalize(result.LastId),
            Normalize(result.Season),
            Normalize(result.Model),
            Normalize(result.Size),
            Normalize(result.Side),
            Normalize(result.LineNumber),
            Normalize(result.MachineNumber),
            Normalize(result.Robot),
            Normalize(result.Count),
            Normalize(result.ColorCode),
            Normalize(result.InDate),
            Normalize(result.OutDate),
            Normalize(result.WorkstationNumber)
        };
        // Two decimal digits for every selected issue: Pass is "00", then "01" through "99".
        values.AddRange(result.IssueCodes.Select(code => code.ToString("D2", CultureInfo.InvariantCulture)));
        // SEQ 14-16 hold up to three issues; unused slots must be NA.
        while (values.Count < 16)
        {
            values.Add(NotAvailable);
        }

        return values.ToArray();
    }

    // Canonicalize an immutable snapshot, including legacy codes, without reading later station settings.
    public static OpcUaWriteRequest NormalizeRequest(OpcUaWriteRequest request, RunMode mode = RunMode.Manual)
    {
        if (request.Payload is null || request.Payload.Length != 16)
            throw new InvalidDataException("An OPC UA inspection must contain exactly 16 items.");
        var payload = request.Payload;
        var issues = new List<int>();
        var unused = false;
        for (var index = 13; index < 16; index++)
        {
            var text = payload[index]?.Trim();
            if (text == NotAvailable && index > 13)
            {
                unused = true;
                continue;
            }
            if (unused || text is null || text.Length is < 1 or > 2 ||
                !int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var code) || code is < 0 or > 99)
                throw new InvalidDataException($"Issue Code {index - 12}: expected a two-digit code followed by unused NA slots.");
            issues.Add(code);
        }
        var normalized = Build(new InspectionResult
        {
            EventId = request.EventId, Mode = mode, LastId = payload[0], Season = payload[1], Model = payload[2],
            Size = payload[3], Side = payload[4], LineNumber = payload[5], MachineNumber = payload[6], Robot = payload[7],
            Count = payload[8], ColorCode = payload[9], InDate = payload[10], OutDate = payload[11],
            WorkstationNumber = payload[12], IssueCodes = issues
        });
        // Missing MANUAL times are allowed in Pending, but never in an actual Write.
        InspectionProtocol.Time(normalized[10], "In Time");
        InspectionProtocol.Time(normalized[11], "Out Time");
        return payload.SequenceEqual(normalized) ? request : request with { Payload = normalized };
    }

    private static string Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? NotAvailable : value.Trim().Replace("_", string.Empty, StringComparison.Ordinal);
}
