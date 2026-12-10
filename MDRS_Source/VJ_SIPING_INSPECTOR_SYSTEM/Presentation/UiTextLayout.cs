using System.Runtime.CompilerServices;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// Fit display captions without changing translations, input values, protocol IDs or touch-target bounds.
internal static class UiTextLayout
{
    private static readonly ConditionalWeakTable<Control, Caption> Captions = new();

    private sealed class Caption(Control control, bool singleLine, float minimumFontScale, IReadOnlyList<TouchButton>? fontGroup)
    {
        private Font _original = control.Font;
        private bool _applying;
        private bool _pending;
        private Font? _fittedFont;
        public Font OriginalFont => _original;
        public float MinimumFontSize => GetMinimumFontSize(_original, minimumFontScale);
        public bool ApplyingFont => _applying;

        public void SetBaseFont(Font font)
        {
            // The caller owns the supplied font; discard only this caption's previous fitted copy.
            var previous = _fittedFont;
            _fittedFont = null;
            _original = font;
            _applying = true;
            try { control.Font = font; }
            finally { _applying = false; }
            if (!ReferenceEquals(previous, font)) previous?.Dispose();
            Schedule();
        }

        public void FontChanged(object? sender, EventArgs args)
        {
            if (_applying) return;
            _original = control.Font;
            Schedule();
        }

        public void Changed(object? sender, EventArgs args) => Schedule();

        public void Schedule()
        {
            if (_pending || _applying || control.IsDisposed || control.Disposing || !control.IsHandleCreated) return;
            _pending = true;
            // A font change inside TableLayoutPanel.SetBounds can otherwise overwrite the final docked size.
            control.BeginInvoke(new Action(() => { _pending = false; Fit(); }));
        }

        public void Fit()
        {
            if (_applying || control.IsDisposed || control.Disposing || !control.IsHandleCreated || !control.Visible ||
                string.IsNullOrEmpty(control.Text) || control.ClientSize.Width < 8 || control.ClientSize.Height < 8) return;
            _applying = true;
            try
            {
                var inset = control is ButtonBase ? 8 : 2;
                var verticalPadding = control is TouchButton { Subtitle.Length: > 0 } ? control.Padding.Top : control.Padding.Vertical;
                var available = new Size(Math.Max(1, control.ClientSize.Width - control.Padding.Horizontal - inset),
                    Math.Max(1, control.ClientSize.Height - verticalPadding - inset));
                var flags = (singleLine ? TextFormatFlags.SingleLine : TextFormatFlags.WordBreak) | TextFormatFlags.NoPrefix;
                using var graphics = control.CreateGraphics();
                if (control is TouchButton { HasPhoto: true } photoButton)
                {
                    available = photoButton.GetPhotoCaptionSpace(graphics, _original);
                    flags = TouchButton.PhotoCaptionFlags;
                }
                var minimum = MinimumFontSize;
                var size = _original.Size;
                while (size > minimum)
                {
                    using var font = new Font(_original.FontFamily, size, _original.Style, _original.Unit);
                    // Equally sized call buttons use the largest font that fits every pair of captions.
                    var fits = fontGroup is null ? Fits(graphics, control, font, available, flags) :
                        fontGroup.All(button => Fits(graphics, button, font, available, flags));
                    if (fits) break;
                    size = Math.Max(minimum, size - 0.25F);
                }
                if (Math.Abs(control.Font.Size - size) > 0.05F || control.Font.FontFamily.Name != _original.FontFamily.Name)
                {
                    var previous = _fittedFont;
                    _fittedFont = new Font(_original.FontFamily, size, _original.Style, _original.Unit);
                    control.Font = _fittedFont;
                    previous?.Dispose();
                }
                // Accessibility clients retain the complete text; do not insert ellipses or abbreviate it.
                control.AccessibleDescription = control is TouchButton { Subtitle.Length: > 0 } button
                    ? $"{control.Text} {button.Subtitle}" : control.Text;
            }
            finally { _applying = false; }
        }

        public void Disposed(object? sender, EventArgs args) => _fittedFont?.Dispose();
    }

    public static void Attach(Control control, bool singleLine = false, float minimumFontScale = 0.8F,
        IReadOnlyList<TouchButton>? fontGroup = null)
    {
        if (control is not Label and not ButtonBase || Captions.TryGetValue(control, out _)) return;
        var caption = new Caption(control, singleLine, minimumFontScale, fontGroup);
        Captions.Add(control, caption);
        if (control is Label label) { label.AutoEllipsis = false; label.UseMnemonic = false; }
        if (control is ButtonBase button) { button.AutoEllipsis = false; button.UseMnemonic = false; }
        control.TextChanged += caption.Changed;
        control.SizeChanged += caption.Changed;
        control.FontChanged += caption.FontChanged;
        control.HandleCreated += caption.Changed;
        control.VisibleChanged += caption.Changed;
        control.Disposed += caption.Disposed;
        caption.Schedule();
    }

    public static void Refresh(Control control)
    {
        if (Captions.TryGetValue(control, out var caption)) caption.Schedule();
        foreach (Control child in control.Controls) Refresh(child);
    }

    public static void SetBaseFont(Control control, Font font)
    {
        if (Captions.TryGetValue(control, out var caption)) caption.SetBaseFont(font);
        else control.Font = font;
    }

    public static bool ApplyingFont(Control control) => Captions.TryGetValue(control, out var caption) && caption.ApplyingFont;

    public static Size MeasureSingleLine(Control control, Font? font = null, string? text = null)
    {
        if (!control.IsHandleCreated)
            return TextRenderer.MeasureText(text ?? control.Text, font ?? control.Font, Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        using var graphics = control.CreateGraphics();
        return TextRenderer.MeasureText(graphics, text ?? control.Text, font ?? control.Font, Size.Empty,
            TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
    }

    public static Font CreateMinimumFont(Control control)
    {
        Captions.TryGetValue(control, out var caption);
        var original = caption?.OriginalFont ?? control.Font;
        return new Font(original.FontFamily, caption?.MinimumFontSize ?? GetMinimumFontSize(original, 0.8F), original.Style, original.Unit);
    }

    private static float GetMinimumFontSize(Font font, float scale) => Math.Min(font.Size, Math.Max(8F, font.Size * scale));

    internal static Font GetOriginalFont(Control control) =>
        Captions.TryGetValue(control, out var caption) ? caption.OriginalFont : control.Font;

    public static Font CreateOriginalFont(Control control)
    {
        var original = GetOriginalFont(control);
        return new Font(original.FontFamily, original.Size, original.Style, original.Unit);
    }

    private static bool Fits(IDeviceContext graphics, Control control, Font font, Size available, TextFormatFlags flags)
    {
        var measured = TextRenderer.MeasureText(graphics, control.Text, font, new Size(available.Width, int.MaxValue), flags);
        if (measured.Width > available.Width || measured.Height > available.Height) return false;
        if (control is not TouchButton { Subtitle.Length: > 0 } button) return true;
        // Reserve the second line for the candidate font, since both lines use the fitted size.
        return measured.Height + button.GetSubtitleSpace(font) <= available.Height &&
            TextRenderer.MeasureText(graphics, button.Subtitle, font, Size.Empty,
            TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width <= available.Width;
    }
}
