using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

public sealed partial class MainForm
{
    private readonly Dictionary<Label, WaitingValueStyle> _waitingValueStyles = [];
    private readonly Dictionary<Label, Font> _valueStyleFonts = [];
    private readonly Dictionary<Label, float> _lastValueFontSizes = [];
    private bool? _waitingValueStyleActive;
    private bool _settingValueStyleFont;

    private sealed record WaitingValueStyle(string Family, float Size, FontStyle Style, GraphicsUnit Unit,
        Padding Padding, Padding Margin, ContentAlignment Alignment, Color Color, Color Background, float Scale);

    private void InitializeWaitingValueStyles()
    {
        foreach (var value in new[] { _lineFixedValue, _machineFixedValue, _lastIdValue, _seasonValue, _colorCodeValue })
        {
            _waitingValueStyles.Add(value, new(value.Font.FontFamily.Name, value.Font.Size, value.Font.Style, value.Font.Unit,
                value.Padding, value.Margin, value.TextAlign, value.ForeColor, value.BackColor, MainLayoutScale));
            _lastValueFontSizes.Add(value, value.Font.Size);
            value.FontChanged += (_, _) =>
            {
                var previous = _lastValueFontSizes[value];
                // Track framework/DPI font changes, excluding our styling and the individual caption fitter.
                if (!_settingValueStyleFont && !UiTextLayout.ApplyingFont(value) && previous > 0)
                {
                    var original = _waitingValueStyles[value];
                    _waitingValueStyles[value] = original with { Size = original.Size * value.Font.Size / previous };
                }
                _lastValueFontSizes[value] = value.Font.Size;
            };
            value.TextChanged += (_, _) => ScheduleSummaryTitleFit();
            value.SizeChanged += (_, _) => ScheduleSummaryTitleFit();
        }
        Disposed += (_, _) =>
        {
            foreach (var font in _valueStyleFonts.Values) font.Dispose();
            _valueStyleFonts.Clear();
        };
    }

    private bool WaitingForTag => _settings.RunMode == RunMode.Auto && _currentTag is null;

    private void ApplyWaitingValueStyles()
    {
        if (_waitingValueStyles.Count == 0 || _waitingValueStyleActive == WaitingForTag) return;
        _waitingValueStyleActive = WaitingForTag;
        var common = _waitingValueStyles[_lastIdValue];
        var commonSize = _waitingValueStyles.Values.Min(style => style.Size);
        foreach (var (value, style) in _waitingValueStyles)
        {
            var ratio = MainLayoutScale / style.Scale;
            value.TextAlign = WaitingForTag ? ContentAlignment.MiddleCenter : style.Alignment;
            value.Padding = WaitingForTag ? Padding.Empty : ScalePadding(style.Padding, ratio);
            value.Margin = WaitingForTag ? Padding.Empty : ScalePadding(style.Margin, ratio);
            value.ForeColor = WaitingForTag ? common.Color : style.Color;
            value.BackColor = WaitingForTag ? common.Background : style.Background;
            SetValueStyleFont(value, WaitingForTag ? common : style, WaitingForTag ? commonSize : style.Size);
        }
    }

    private void FitWaitingValueFonts()
    {
        if (_waitingValueStyles.Count == 0 || !WaitingForTag || !IsHandleCreated) return;
        var common = _waitingValueStyles[_lastIdValue];
        var size = _waitingValueStyles.Values.Min(style => style.Size);
        var minimum = Math.Min(size, Math.Max(8F, size * 8F / 15F));
        bool FitsAll(float candidate)
        {
            using var font = new Font(common.Family, candidate, common.Style, common.Unit);
            return _waitingValueStyles.Keys.All(value =>
            {
                using var graphics = value.CreateGraphics();
                var glyphs = TextRenderer.MeasureText(graphics, value.Text, font, Size.Empty,
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                return glyphs.Width <= value.ClientSize.Width - 2 && glyphs.Height <= value.ClientSize.Height - 2;
            });
        }
        // Fit the narrowest waiting cell once, then apply that exact font to every WAIT value.
        while (size > minimum && !FitsAll(size)) size = Math.Max(minimum, size - 0.25F);
        foreach (var value in _waitingValueStyles.Keys) SetValueStyleFont(value, common, size);
    }

    private Font CreateSummaryValueMinimumFont(Control value)
    {
        // Reserve columns using a stable lower bound, independent of the last shared fitted size.
        if (_waitingValueStyleActive == true && value is Label label && _waitingValueStyles.ContainsKey(label))
        {
            var common = _waitingValueStyles[_lastIdValue];
            var preferred = _waitingValueStyles.Values.Min(style => style.Size);
            return new Font(common.Family, Math.Min(preferred, Math.Max(8F, preferred * 8F / 15F)), common.Style, common.Unit);
        }
        return UiTextLayout.CreateMinimumFont(value);
    }

    private void SetValueStyleFont(Label value, WaitingValueStyle style, float size)
    {
        using var baseline = UiTextLayout.CreateOriginalFont(value);
        if (Math.Abs(value.Font.Size - size) < 0.01F && Math.Abs(baseline.Size - size) < 0.01F &&
            value.Font.FontFamily.Name == style.Family && value.Font.Style == style.Style) return;
        var font = new Font(style.Family, size, style.Style, style.Unit);
        _valueStyleFonts.Remove(value, out var previous);
        _valueStyleFonts.Add(value, font);
        _settingValueStyleFont = true;
        try { UiTextLayout.SetBaseFont(value, font); }
        finally { _settingValueStyleFont = false; }
        previous?.Dispose();
    }

    private static Padding ScalePadding(Padding padding, float scale) => new(
        (int)Math.Round(padding.Left * scale), (int)Math.Round(padding.Top * scale),
        (int)Math.Round(padding.Right * scale), (int)Math.Round(padding.Bottom * scale));
}
