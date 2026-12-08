namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// A large editor centered over its owner can extend behind the taskbar at 125% DPI.
internal static class UiDialogBounds
{
    public static void KeepOnScreen(Form form, Rectangle workingArea)
    {
        if (form.IsDisposed || form.Disposing || workingArea.IsEmpty) return;
        var location = new Point(
            Math.Clamp(form.Left, workingArea.Left, Math.Max(workingArea.Left, workingArea.Right - form.Width)),
            Math.Clamp(form.Top, workingArea.Top, Math.Max(workingArea.Top, workingArea.Bottom - form.Height)));
        if (location != form.Location) form.Location = location;
    }
}
