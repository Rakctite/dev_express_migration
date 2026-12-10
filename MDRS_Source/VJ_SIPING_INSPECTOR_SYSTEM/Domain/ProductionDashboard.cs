namespace VJ_SIPING_INSPECTOR_SYSTEM.Domain;

// The dashboard uses the production floor's reporting hours, independent of the counter reset settings.
public sealed record ProductionDashboard(DateOnly Date, IReadOnlyList<ProductionSizeTotals> Sizes)
{
    public static TimeOnly Shift1Start { get; } = new(6, 0);
    public static TimeOnly Shift2Start { get; } = new(14, 0);
    public static TimeOnly Shift2End { get; } = new(22, 0);

    internal static int GetShift(TimeOnly time) => time < Shift1Start || time >= Shift2End ? 0 :
        time < Shift2Start ? 1 : 2;
}

public sealed record ProductionSizeTotals(int Shift, string Model, string Size, int Count, int LeftCount, int RightCount, int Defective,
    IReadOnlyDictionary<int, int> DefectCounts);
