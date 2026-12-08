namespace VJ_SIPING_INSPECTOR_SYSTEM.Domain;

public sealed record ShiftSchedule(TimeOnly Shift1Start, TimeOnly Shift2Start)
{
    public static ShiftSchedule Default { get; } = new(new TimeOnly(6, 0), new TimeOnly(14, 0));
    // Controls the on-screen count. The production journal always assigns each save to a shift.
    public bool Enabled { get; init; } = true;

    public static bool IsValid(ShiftSchedule? schedule) => schedule is not null &&
        schedule.Shift1Start < schedule.Shift2Start &&
        schedule.Shift1Start.Ticks % TimeSpan.TicksPerMinute == 0 && schedule.Shift2Start.Ticks % TimeSpan.TicksPerMinute == 0;

    public ShiftPeriod GetPeriod(DateTimeOffset localTime)
    {
        var date = DateOnly.FromDateTime(localTime.DateTime);
        var time = TimeOnly.FromDateTime(localTime.DateTime);
        if (time < Shift1Start) return new(date.AddDays(-1), 2);
        return new(date, time < Shift2Start ? 1 : 2);
    }
}

public readonly record struct ShiftPeriod(DateOnly ProductionDate, int Shift);
