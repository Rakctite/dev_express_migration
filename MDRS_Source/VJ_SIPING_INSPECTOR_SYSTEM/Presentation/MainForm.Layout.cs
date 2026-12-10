namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// Keep scalable layout calculations outside the Designer and independent of inspection/device state.
public sealed partial class MainForm
{
    private float _preferredSummaryHeight;
    private float _preferredHeaderHeight;
    private float _preferredFooterHeight;
    private bool _fittingMainScreen;

    private float MainLayoutScale => (_preferredSummaryHeight > 0 ? _preferredSummaryHeight : _productLayout.RowStyles[0].Height) / 52F;

    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        // Scale the saved preferences, not the already compacted rows, when moving between monitors.
        var ratio = (float)e.DeviceDpiNew / e.DeviceDpiOld;
        _preferredSummaryHeight *= ratio;
        _preferredHeaderHeight *= ratio;
        _preferredFooterHeight *= ratio;
        base.OnDpiChanged(e);
        ScheduleSummaryTitleFit();
    }

    private void FitMainScreenLayout()
    {
        if (_fittingMainScreen || IsDisposed || Disposing || !IsHandleCreated || _productLayout.Height < 100) return;
        _fittingMainScreen = true;
        try
        {
            if (_preferredSummaryHeight <= 0)
            {
                _preferredSummaryHeight = _productLayout.RowStyles[0].Height;
                _preferredHeaderHeight = _rootLayout.RowStyles[0].Height;
                _preferredFooterHeight = _rootLayout.RowStyles[2].Height;
            }
            var density = Math.Min(1F, ClientSize.Height / (1000F * MainLayoutScale));
            FitMainSpacing(MainLayoutScale * density);
            FitMainHeaderColumns();
            var headerMinimum = _headerLayout.Controls.Cast<Control>()
                .Where(control => control is Label or ButtonBase)
                .Max(control => MinimumCaptionHeight(control) + control.Margin.Vertical) + _headerLayout.Padding.Vertical + 10;
            SetRowHeight(_rootLayout, 0, Math.Max(_preferredHeaderHeight * density, headerMinimum));
            _rootLayout.PerformLayout();

            FitSummaryTitles();
            var summaryMinimum = new[] { _processValue, _workstationValue, _lineFixedValue, _machineFixedValue,
                    _lastIdValue, _seasonValue, _colorCodeValue, _progressValue }
                .Max(control => MinimumCaptionHeight(control, singleLine: control != _processValue));
            using var countGraphics = _totalCountTitle.CreateGraphics();
            var countTitleHeight = TextRenderer.MeasureText(countGraphics, _totalCountTitle.Text, _totalCountTitle.Font,
                Size.Empty, TextFormatFlags.NoPrefix).Height + _totalCountTitle.Padding.Vertical;
            var summaryHeight = Math.Max(_preferredSummaryHeight * density,
                Math.Max(summaryMinimum, countTitleHeight) + _summaryLayout.Margin.Vertical + 4);
            SetRowHeight(_productLayout, 0, summaryHeight);
            SetRowHeight(_productLayout, 1, summaryHeight);
            FitFooterHeight(density);
            _rootLayout.PerformLayout();
            UiTextLayout.Refresh(this);
        }
        finally { _fittingMainScreen = false; }
    }

    private void FitFooterHeight(float density)
    {
        using var font = UiTextLayout.CreateMinimumFont(_feedback);
        using var graphics = _feedback.CreateGraphics();
        var minimum = TextRenderer.MeasureText(graphics, "Ag\r\nAg", font, Size.Empty,
            TextFormatFlags.NoPrefix).Height + _feedback.Padding.Vertical + _footerLayout.Padding.Vertical + 4;
        SetRowHeight(_rootLayout, 2, Math.Max(_preferredFooterHeight * density, minimum));
    }

    private void FitMainSpacing(float scale)
    {
        // Reduce empty vertical space when large DPI fonts share a fixed physical screen height.
        static void PaddingY(Control control, int top, int bottom)
        {
            var padding = control.Padding;
            control.Padding = new Padding(padding.Left, top, padding.Right, bottom);
        }
        static void MarginY(Control control, int top, int bottom)
        {
            var margin = control.Margin;
            control.Margin = new Padding(margin.Left, top, margin.Right, bottom);
        }
        int Pixels(float value) => (int)Math.Round(value * scale);
        PaddingY(_headerLayout, Pixels(12), Pixels(12));
        PaddingY(_footerLayout, Pixels(4), Pixels(8));
        PaddingY(_contentLayout, Pixels(16), Pixels(6));
        PaddingY(_issueOuter, Pixels(9), Pixels(9));
        foreach (var control in new Control[] { _summaryLayout, _tagInfoLayout,
                     _modelBorder, _sizeBorder, _sideBorder, _issueBorder })
            MarginY(control, control.Margin.Top, Pixels(8));
        foreach (var group in new[] { _modelGroup, _sideGroup })
            PaddingY(group, Pixels(8), Pixels(8));
        foreach (var status in new[] { _modelStatus, _sizeStatus, _sideStatus })
            MarginY(status, Pixels(2), Pixels(2));
        foreach (var choices in new[] { _modelChoices, _sideChoices })
            foreach (Control button in choices.Controls) MarginY(button, Pixels(2), Pixels(2));
        foreach (Control button in _sizeChoices.Controls) MarginY(button, Pixels(5), Pixels(5));
        PaddingY(_sizeGroup, Pixels(4), Pixels(8));
        var sizeHeadingMinimum = Math.Max(MinimumCaptionHeight(_sizeTitle),
            MinimumCaptionHeight(_sizeStatus) + _sizeStatus.Margin.Vertical) + 2;
        SetRowHeight(_sizeGroup, 0, Math.Max(30F * scale, sizeHeadingMinimum));
    }

    private void FitMainHeaderColumns()
    {
        // Measure both clock lines with the original font; fixed character widths are unsafe at 125% DPI.
        using var clockFont = UiTextLayout.CreateOriginalFont(_clockLabel);
        using var graphics = _clockLabel.CreateGraphics();
        var clockWidth = new[] { "2099-12-31", "23:59:59" }.Max(text => TextRenderer.MeasureText(graphics, text, clockFont,
            Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width);
        SetColumnWidth(_headerLayout, 7, clockWidth + _clockLabel.Padding.Horizontal + _clockLabel.Margin.Horizontal + 8);
        SetColumnWidth(_headerLayout, 6, Math.Max(96F, 96F * MainLayoutScale));
        _headerLayout.PerformLayout();
    }

    private float MinimumCaptionHeight(Control control, bool singleLine = false)
    {
        if (string.IsNullOrEmpty(control.Text)) return 0;
        using var font = UiTextLayout.CreateMinimumFont(control);
        using var graphics = control.CreateGraphics();
        var width = Math.Max(1, control.ClientSize.Width - control.Padding.Horizontal - (control is ButtonBase ? 8 : 2));
        var height = TextRenderer.MeasureText(graphics, control.Text, font, new Size(width, int.MaxValue),
            (singleLine ? TextFormatFlags.SingleLine : TextFormatFlags.WordBreak) | TextFormatFlags.NoPrefix).Height;
        return height + control.Padding.Vertical + (control is ButtonBase ? 8 : 2);
    }

    private static void SetRowHeight(TableLayoutPanel layout, int index, float height)
    {
        if (Math.Abs(layout.RowStyles[index].Height - height) > 0.5F) layout.RowStyles[index].Height = height;
    }
}

