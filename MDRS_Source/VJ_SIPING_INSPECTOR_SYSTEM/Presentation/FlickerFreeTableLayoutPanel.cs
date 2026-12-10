namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// Double-buffered container keeps the header stable while status and clock labels refresh.
public sealed class FlickerFreeTableLayoutPanel : TableLayoutPanel
{
    public FlickerFreeTableLayoutPanel()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
        UpdateStyles();
    }
}
