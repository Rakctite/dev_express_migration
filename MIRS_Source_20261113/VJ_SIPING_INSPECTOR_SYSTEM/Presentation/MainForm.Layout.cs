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
            ApplyWaitingValueStyles();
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
            FitWaitingValueFonts();
            UiTextLayout.Refresh(this);
        }
        finally { _fittingMainScreen = false; }
    }

    private void FitFooterHeight(float density)
    {
        // Reserve the same space in both modes for two feedback lines plus RFID and OPC status.
        var feedbackHeight = MeasureFooterLines(_feedback, "Ag\r\nAg");
        var rawHeight = MeasureFooterLines(_rfidRawValue, "Ag");
        var statusHeight = MeasureFooterLines(_outboxStatus, "Ag");
        var minimum = feedbackHeight + rawHeight + statusHeight + _footerLayout.Padding.Vertical + _footerLayout.Margin.Vertical;
        SetRowHeight(_rootLayout, 2, Math.Max(_preferredFooterHeight * density, minimum));
        SetRowHeight(_feedbackLayout, 1, _rawPreviewLayoutVisible == true ? rawHeight : 0);
        SetRowHeight(_feedbackLayout, 2, statusHeight);
    }

    private static int MeasureFooterLines(Control control, string sample)
    {
        using var font = UiTextLayout.CreateMinimumFont(control);
        using var graphics = control.CreateGraphics();
        return TextRenderer.MeasureText(graphics, sample, font, Size.Empty, TextFormatFlags.NoPrefix).Height +
            control.Padding.Vertical + 4;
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
                     _robotBorder, _modelBorder, _sizeBorder, _sideBorder, _issueBorder })
            MarginY(control, control.Margin.Top, Pixels(8));
        foreach (var group in new[] { _robotGroup, _modelGroup, _sideGroup })
            PaddingY(group, Pixels(8), Pixels(8));
        foreach (var status in new[] { _robotStatus, _modelStatus, _sizeStatus, _sideStatus })
            MarginY(status, Pixels(2), Pixels(2));
        foreach (var choices in new[] { _robotChoices, _modelChoices, _sideChoices })
            foreach (Control button in choices.Controls) MarginY(button, Pixels(2), Pixels(2));
        foreach (Control button in _sizeChoices.Controls) MarginY(button, Pixels(5), Pixels(5));
        PaddingY(_sizeGroup, Pixels(4), Pixels(8));
        var sizeHeadingMinimum = Math.Max(MinimumCaptionHeight(_sizeTitle),
            MinimumCaptionHeight(_sizeStatus) + _sizeStatus.Margin.Vertical) + 2;
        SetRowHeight(_sizeGroup, 0, Math.Max(30F * scale, sizeHeadingMinimum));
        SetRowHeight(_issueOuter, 1, 122F * scale);
    }

    private void FitMainHeaderColumns()
    {
        // Measure both clock lines with the original font; fixed character widths are unsafe at 125% DPI.
        using var clockFont = UiTextLayout.CreateOriginalFont(_clockLabel);
        using var graphics = _clockLabel.CreateGraphics();
        var clockWidth = new[] { "2099-12-31", "23:59:59" }.Max(text => TextRenderer.MeasureText(graphics, text, clockFont,
            Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width);
        SetColumnWidth(_headerLayout, 10, clockWidth + _clockLabel.Padding.Horizontal + _clockLabel.Margin.Horizontal + 8);
        var headerFlexible = _headerLayout.ClientSize.Width - _headerLayout.Padding.Horizontal -
            new[] { 2, 6, 8, 10 }.Sum(index => _headerLayout.ColumnStyles[index].Width);
        var minimum = Math.Max(96F, 96F * MainLayoutScale);
        var fixedLanguages = headerFlexible * 7F / 90F < minimum;
        var languageType = fixedLanguages ? SizeType.Absolute : SizeType.Percent;
        if (_headerLayout.ColumnStyles[9].SizeType != languageType) _headerLayout.ColumnStyles[9].SizeType = languageType;
        SetColumnWidth(_headerLayout, 9, fixedLanguages ? minimum : 7F);
        _headerLayout.PerformLayout();
    }

    private void AlignFooterWithIssuePanel()
    {
        // Use the laid-out border position so the edges match even when translations widen the product column.
        var width = Math.Max(1, _footerLayout.ClientSize.Width - _footerLayout.Padding.Horizontal);
        var issueLeft = _contentLayout.Left + _issueBorder.Left - _footerLayout.Left;
        var leading = Math.Clamp(issueLeft - _footerLayout.Padding.Left - _maintenanceCallGroup.Margin.Left -
            _teamCall1Button.Margin.Left, 0, width - 1);
        var sideRight = _contentLayout.Left + _productLayout.Left + _sideBorder.Right - _footerLayout.Left - _footerLayout.Padding.Left;
        var stopMargin = _emergencyStopButton.Margin;
        stopMargin.Right = Math.Max(0, leading - sideRight);
        var stopCaption = UiLocalization.Text(this, "MainForm._emergencyStopButton", LoadingStopCaption);
        using var stopFont = UiTextLayout.CreateOriginalFont(_emergencyStopButton);
        using var stopGraphics = _emergencyStopButton.CreateGraphics();
        var stopWidth = TextRenderer.MeasureText(stopGraphics, stopCaption, stopFont, Size.Empty,
            TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width +
            _emergencyStopButton.Padding.Horizontal + stopMargin.Left * 2 + 8;
        // Reserve most of the left side for inspection feedback and the RFID preview.
        var stopColumnWidth = _settings.ShowEmergencyStopButton ? Math.Min(stopWidth + stopMargin.Horizontal, leading / 3) : 0;
        if (stopColumnWidth > 0 && _rawPreviewLayoutVisible == true)
        {
            using var rawFont = UiTextLayout.CreateMinimumFont(_rfidRawValue);
            var rawWidth = UiTextLayout.MeasureSingleLine(_rfidRawValue, rawFont).Width +
                _rfidRawValue.Padding.Horizontal + _feedbackLayout.Margin.Horizontal + 12;
            var minimumStopWidth = Math.Max(stopMargin.Left * 7, MeasureLongestWordAtMinimumFont(_emergencyStopButton, stopCaption) + 10) +
                _emergencyStopButton.Padding.Horizontal + stopMargin.Horizontal;
            stopColumnWidth = Math.Min(stopColumnWidth, Math.Max(minimumStopWidth, leading - rawWidth));
        }
        var actionWidth = width - leading;
        // Keep CANCEL and SAVE at their preferred widths until the shared right-hand area gets narrower.
        var trailingShare = Math.Min(14F * width / actionWidth, 14F * 100F / 48F);
        var callCount = _maintenanceCallButtons.Length;
        var minimumTouchWidth = LogicalToDeviceUnits(60);
        var minimumCallWidth = callCount * _maintenanceCallButtons.Max(button =>
        {
            using var font = UiTextLayout.CreateMinimumFont(button);
            return Math.Max(minimumTouchWidth, MeasureTeamCallCaption(button, font) + button.Padding.Horizontal + 10) +
                button.Margin.Horizontal;
        });
        var minimumCallShare = Math.Min(72F, (minimumCallWidth + _maintenanceCallGroup.Margin.Horizontal + callCount - 1) * 100F / actionWidth);
        trailingShare = Math.Min(trailingShare, (100F - minimumCallShare) / 2F);
        var callShare = 100F - 2F * trailingShare;
        var preferredCallWidth = callCount * _maintenanceCallButtons.Max(button =>
        {
            using var font = UiTextLayout.CreateOriginalFont(button);
            return Math.Max(minimumTouchWidth, MeasureTeamCallCaption(button, font) + button.Padding.Horizontal + 22) +
                button.Margin.Horizontal;
        });
        _footerLayout.SuspendLayout();
        try
        {
            _footerLayout.ColumnStyles[0].SizeType = SizeType.Absolute;
            _footerLayout.ColumnStyles[1].SizeType = SizeType.Absolute;
            SetColumnWidth(_footerLayout, 0, leading - stopColumnWidth);
            SetColumnWidth(_footerLayout, 1, stopColumnWidth);
            if (_emergencyStopButton.Margin != stopMargin) _emergencyStopButton.Margin = stopMargin;
            SetColumnWidth(_footerLayout, 2, callShare);
            SetColumnWidth(_footerLayout, 3, trailingShare);
            SetColumnWidth(_footerLayout, 4, trailingShare);
        }
        finally { _footerLayout.ResumeLayout(performLayout: true); }
        // Use the actual cell after percentage rounding so each button gets the same number of pixels.
        var availableCallWidth = _footerLayout.GetColumnWidths()[2] - _maintenanceCallGroup.Margin.Horizontal;
        _maintenanceCallGroup.Width = Math.Max(callCount, Math.Min(preferredCallWidth, availableCallWidth) / callCount * callCount);
    }

    private static int MeasureTeamCallCaption(TouchButton button, Font font) =>
        Math.Max(UiTextLayout.MeasureSingleLine(button, font).Width,
            UiTextLayout.MeasureSingleLine(button, font, button.Subtitle).Width);

    private static int MeasureLongestWordAtMinimumFont(Control control, string? text = null)
    {
        using var font = UiTextLayout.CreateMinimumFont(control);
        using var graphics = control.CreateGraphics();
        return (text ?? control.Text).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(word => TextRenderer.MeasureText(graphics, word, font, Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width).DefaultIfEmpty(0).Max();
    }

    private float MinimumCaptionHeight(Control control, bool singleLine = false)
    {
        if (string.IsNullOrEmpty(control.Text)) return 0;
        using var font = CreateSummaryValueMinimumFont(control);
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
