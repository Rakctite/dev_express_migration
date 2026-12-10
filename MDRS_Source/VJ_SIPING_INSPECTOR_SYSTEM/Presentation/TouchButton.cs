namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// Shared touch-button styling for selected, required and locked states; no workflow logic here.
public sealed class TouchButton : Button
{
    private bool _selected;
    private bool _required;
    private readonly Bitmap? _photo;
    private string _subtitle = string.Empty;

    public TouchButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 1;
        FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        BackColor = Color.White;
        ForeColor = Color.FromArgb(29, 39, 58);
        Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        Margin = new Padding(6);
        Cursor = Cursors.Hand;
        UseVisualStyleBackColor = false;
    }

    internal TouchButton(Bitmap? photo) : this()
    {
        _photo = photo;
        if (photo is null) return;

        TextAlign = ContentAlignment.TopCenter;
        UseCompatibleTextRendering = false;
        Padding = new Padding(6, 5, 6, 5);
        SetStyle(ControlStyles.ResizeRedraw, true);
    }

    public bool Selected
    {
        get => _selected;
        set
        {
            _selected = value;
            ApplyVisualState();
        }
    }

    public Color SelectedBackColor { get; set; } = Color.FromArgb(44, 107, 237);
    public Color SelectedForeColor { get; set; } = Color.White;

    [System.ComponentModel.DefaultValue("")]
    public string Subtitle
    {
        get => _subtitle;
        set
        {
            _subtitle = value ?? string.Empty;
            ReserveSubtitleSpace();
            Invalidate();
        }
    }

    internal int GetSubtitleSpace(Font font) => (int)Math.Ceiling(font.GetHeight(DeviceDpi)) + LogicalToDeviceUnits(3);

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        if (!string.IsNullOrEmpty(_subtitle)) ReserveSubtitleSpace();
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        if (!string.IsNullOrEmpty(_subtitle)) ReserveSubtitleSpace();
    }

    private void ReserveSubtitleSpace()
    {
        var height = string.IsNullOrEmpty(_subtitle) ? 0 : GetSubtitleSpace(Font);
        if (Padding.Bottom != height) Padding = new Padding(Padding.Left, Padding.Top, Padding.Right, height);
    }

    internal bool HasPhoto => _photo is not null;
    internal const TextFormatFlags PhotoCaptionFlags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;
    // Match the WinForms flat button: each side has a border, 2 px padding and 2 px text inset.
    private int PhotoCaptionWidth => Math.Max(1, ClientSize.Width - Padding.Horizontal - 2 * (FlatAppearance.BorderSize + 4));

    private int PhotoCaptionHeightLimit
    {
        get
        {
            var height = ClientSize.Height - Padding.Top - LogicalToDeviceUnits(17);
            // Stacked names can use more vertical space, while reserving room below for the photo.
            return Math.Max(1, Text.Contains('\n') ? height * 3 / 5 : height * 2 / 5);
        }
    }

    internal Size GetPhotoCaptionSpace(IDeviceContext graphics, Font originalFont)
    {
        var height = PhotoCaptionHeightLimit;
        // Prefer one row per language. Long captions can still wrap at the minimum font size.
        if (Text.Contains('\n')) height = Math.Min(height, 2 * MeasureCaptionLine(graphics, originalFont));
        return new Size(PhotoCaptionWidth, height);
    }

    private static int MeasureCaptionLine(IDeviceContext graphics, Font font) =>
        TextRenderer.MeasureText(graphics, "Ag", font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Height;

    public bool Required
    {
        get => _required;
        set
        {
            _required = value;
            ApplyVisualState();
        }
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        ApplyVisualState();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (!string.IsNullOrEmpty(_subtitle))
        {
            var titleHeight = (int)Math.Ceiling(Font.GetHeight(DeviceDpi));
            var subtitleTop = (ClientSize.Height + Padding.Top - Padding.Bottom + titleHeight) / 2 + LogicalToDeviceUnits(3);
            var subtitleBounds = new Rectangle(Padding.Left, subtitleTop, Math.Max(0, ClientSize.Width - Padding.Horizontal),
                titleHeight);
            TextRenderer.DrawText(e.Graphics, _subtitle, Font, subtitleBounds, Enabled ? ForeColor : SystemColors.GrayText,
                TextFormatFlags.SingleLine | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
        if (_photo is null) return;

        // The button paints its normal state and caption. Leave a colored rim visible around the photo.
        var inset = LogicalToDeviceUnits(8);
        var area = Rectangle.Inflate(ClientRectangle, -inset, -inset);
        if (area.Width <= 0 || area.Height <= 0) return;
        var measuredHeight = TextRenderer.MeasureText(e.Graphics, Text, Font, new Size(PhotoCaptionWidth, int.MaxValue), PhotoCaptionFlags).Height;
        var lineHeight = Math.Max(1, MeasureCaptionLine(e.Graphics, Font));
        var lineCount = (measuredHeight + lineHeight / 2) / lineHeight;
        var originalLineHeight = MeasureCaptionLine(e.Graphics, UiTextLayout.GetOriginalFont(this));
        // Use the original line height so captions with the same row count leave equal photo space.
        var reservedHeight = Math.Min(PhotoCaptionHeightLimit, lineCount * originalLineHeight);
        var top = Math.Max(area.Top, Padding.Top + Math.Max(measuredHeight, reservedHeight) + LogicalToDeviceUnits(9));
        if (top >= area.Bottom) return;
        area = Rectangle.FromLTRB(area.Left, top, area.Right, area.Bottom);

        var scale = Math.Min(area.Width / (double)_photo.Width, area.Height / (double)_photo.Height);
        var width = Math.Max(1, (int)(_photo.Width * scale));
        var height = Math.Max(1, (int)(_photo.Height * scale));
        var bounds = new Rectangle(area.Left + (area.Width - width) / 2, area.Top + (area.Height - height) / 2, width, height);
        e.Graphics.DrawImage(_photo, bounds);
        if (!Enabled)
        {
            using var veil = new SolidBrush(Color.FromArgb(110, BackColor));
            e.Graphics.FillRectangle(veil, bounds);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !IsDisposed) _photo?.Dispose();
        base.Dispose(disposing);
    }

    private void ApplyVisualState()
    {
        if (!Enabled)
        {
            FlatAppearance.BorderSize = 1;
            FlatAppearance.BorderColor = Color.FromArgb(183, 190, 202);
            BackColor = _selected ? Color.FromArgb(142, 169, 228) : Color.FromArgb(234, 237, 242);
            ForeColor = _selected ? Color.White : Color.FromArgb(143, 151, 165);
            return;
        }

        if (_selected)
        {
            FlatAppearance.BorderSize = 1;
            FlatAppearance.BorderColor = SelectedBackColor;
            BackColor = SelectedBackColor;
            ForeColor = SelectedForeColor;
            return;
        }

        if (_required)
        {
            FlatAppearance.BorderSize = 2;
            FlatAppearance.BorderColor = Color.FromArgb(44, 107, 237);
            BackColor = Color.FromArgb(239, 245, 255);
            ForeColor = Color.FromArgb(30, 85, 196);
            return;
        }

        FlatAppearance.BorderSize = 1;
        FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        BackColor = Color.White;
        ForeColor = Color.FromArgb(29, 39, 58);
    }
}
