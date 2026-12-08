namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// Double-buffered label used for frequently refreshed status/clock text.
public sealed class FlickerFreeLabel : Label
{
    public FlickerFreeLabel()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer,
            true);
        UpdateStyles();
    }
}
