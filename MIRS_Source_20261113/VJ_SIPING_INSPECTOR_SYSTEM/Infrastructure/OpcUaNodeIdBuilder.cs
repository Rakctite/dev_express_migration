using System.Globalization;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

// Build the fixed server address format: ns=2;s=RS01.MC01.A.
public static class OpcUaNodeIdBuilder
{
    public static string Build(string lineNumber, string machineNumber, string robot)
    {
        var machineNode = BuildMachineNode(lineNumber, machineNumber);
        var normalizedRobot = robot.Trim().ToUpperInvariant().TrimEnd('_');
        // Line/Machine are formatted with leading zeros; Robot is the selected tag name.
        if (normalizedRobot.Length == 0)
        {
            throw new ArgumentException("Robot is required to build an OPC UA Node ID.", nameof(robot));
        }

        return $"{machineNode}.{normalizedRobot}";
    }

    public static string BuildLoadingStop(string lineNumber, string machineNumber) =>
        $"{BuildMachineNode(lineNumber, machineNumber)}.LOADING_STOP";

    public static string BuildTeamCall(string lineNumber, string machineNumber) =>
        $"{BuildMachineNode(lineNumber, machineNumber)}.CALL_TEAM";

    private static string BuildMachineNode(string lineNumber, string machineNumber) =>
        $"ns=2;s=RS{NormalizeNumber(lineNumber, nameof(lineNumber))}.MC{NormalizeNumber(machineNumber, nameof(machineNumber))}";

    private static string NormalizeNumber(string value, string parameterName)
    {
        if (!int.TryParse(value.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ||
            number < 0)
        {
            throw new ArgumentException(
                "Line and Machine must be non-negative numbers to build an OPC UA Node ID.",
                parameterName);
        }

        return number.ToString("00", CultureInfo.InvariantCulture);
    }
}
