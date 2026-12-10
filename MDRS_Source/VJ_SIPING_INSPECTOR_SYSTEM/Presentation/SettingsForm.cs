using System.Diagnostics;
using System.Globalization;
using DevExpress.XtraEditors;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

[System.ComponentModel.DesignerCategory("Form")]
// Settings overview: child editors return drafts, while owner callbacks persist confirmed changes.
public sealed partial class SettingsForm : XtraForm
{
    private static readonly Color Blue = Color.FromArgb(44, 107, 237);
    private static readonly Color Amber = Color.FromArgb(241, 160, 45);
    private AppSettings _appSettings = new();
    private Func<string, Task>? _actionLogger;
    private IWindowsStartupRegistration? _startupRegistration;
    private bool _startupBusy;
    private bool _startupRegistered;
    private bool _optionsEditorOpen;
    private bool _settingsEditBusy;
    private bool _basicTitlesFitPending;
    private Func<Form, DialogResult>? _showSettingsEditor;
    private Func<BasicInformationValues, Task<SettingsApplyResult>>? _applyBasicInformation;
    private Func<MesSettings, Task<SettingsApplyResult>>? _applyMes;
    private Func<ShiftSchedule, Task<SettingsApplyResult>>? _applyShiftSchedule;
    private Action<string> _openFolder = path => Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
    private Func<InspectionOptionsFileEditorForm, DialogResult>? _showInspectionOptionsEditor;
    private Action<InspectionOptions>? _inspectionOptionsSaved;

    public SettingsForm()
    {
        InitializeComponent();
        foreach (var caption in new[] { _shift1StartButton, _shift2StartButton, _shiftTimesEnabledButton })
            UiTextLayout.Attach(caption, singleLine: true);
        UiLocalization.Attach(this);
        foreach (var summary in new[] { _basicSettingsSummary, _mesSummaryValue })
            UiTextLayout.Attach(summary);
        _basicValues.SizeChanged += (_, _) => ScheduleBasicTitleFit();
        Shown += (_, _) => ScheduleBasicTitleFit();
        foreach (var title in _basicValues.Controls.OfType<Label>().Where(label => label.Name.EndsWith("Title")))
            title.TextChanged += (_, _) => ScheduleBasicTitleFit();
    }

    private void ScheduleBasicTitleFit()
    {
        if (_basicTitlesFitPending || !IsHandleCreated || IsDisposed || Disposing) return;
        _basicTitlesFitPending = true;
        BeginInvoke(new Action(() =>
        {
            _basicTitlesFitPending = false;
            if (IsDisposed || Disposing) return;
            var titles = _basicValues.Controls.OfType<Label>().Where(label => _basicValues.GetColumn(label) is 0 or 2).ToArray();
            var scale = _rootLayout.RowStyles[0].Height / 70F;
            var needed = titles.Max(label => UiTextLayout.MeasureSingleLine(label).Width + label.Padding.Horizontal + label.Margin.Horizontal + 4);
            var width = Math.Min(_basicValues.Width * 0.25F, Math.Max(130F * scale, needed));
            if (Math.Abs(_basicValues.ColumnStyles[0].Width - width) > 0.1F) _basicValues.ColumnStyles[0].Width = width;
            if (Math.Abs(_basicValues.ColumnStyles[2].Width - width) > 0.1F) _basicValues.ColumnStyles[2].Width = width;
        }));
    }

    public SettingsForm(AppSettings settings, Func<string, Task>? actionLogger = null,
        Action<string>? openFolder = null,
        Func<InspectionOptionsFileEditorForm, DialogResult>? showInspectionOptionsEditor = null,
        IWindowsStartupRegistration? startupRegistration = null,
        Action<InspectionOptions>? inspectionOptionsSaved = null,
        Func<BasicInformationValues, Task<SettingsApplyResult>>? applyBasicInformation = null,
        Func<Form, DialogResult>? showSettingsEditor = null,
        Func<ShiftSchedule, Task<SettingsApplyResult>>? applyShiftSchedule = null,
        Func<MesSettings, Task<SettingsApplyResult>>? applyMes = null) : this()
    {
        _appSettings = settings;
        _actionLogger = actionLogger;
        if (openFolder is not null) _openFolder = openFolder;
        _showInspectionOptionsEditor = showInspectionOptionsEditor;
        _inspectionOptionsSaved = inspectionOptionsSaved;
        _applyBasicInformation = applyBasicInformation;
        _applyShiftSchedule = applyShiftSchedule;
        _applyMes = applyMes;
        _showSettingsEditor = showSettingsEditor;
        _rootValue.Text = AppPaths.Root;
        _languageValue.Text = settings.Language.ToUpperInvariant();
        RefreshSettingsSummaries();
        _startupRegistration = startupRegistration ?? WindowsStartupRegistration.ForCurrentApplication();
        RefreshStartupState();
    }

    private async void OnShift1StartClick(object? sender, EventArgs eventArgs) => await EditShiftStartAsync(firstShift: true);

    private async void OnShift2StartClick(object? sender, EventArgs eventArgs) => await EditShiftStartAsync(firstShift: false);

    private async void OnShiftTimesEnabledClick(object? sender, EventArgs eventArgs)
    {
        var schedule = _appSettings.ShiftSchedule;
        await EditSettingsAsync("SHIFT TIMES", async () => await ApplySettingsAsync("SHIFT TIMES",
            () => _applyShiftSchedule?.Invoke(schedule with { Enabled = !schedule.Enabled })));
    }

    private Task EditShiftStartAsync(bool firstShift) => EditSettingsAsync("SHIFT TIMES", async () =>
    {
        var schedule = _appSettings.ShiftSchedule;
        var current = firstShift ? schedule.Shift1Start : schedule.Shift2Start;
        ShiftSchedule WithStart(TimeOnly time) => firstShift ? schedule with { Shift1Start = time } : schedule with { Shift2Start = time };
        static bool TryReadTime(string text, out TimeOnly time) =>
            TimeOnly.TryParseExact(text, "HHmm", CultureInfo.InvariantCulture, DateTimeStyles.None, out time);

        using var keypad = new TouchKeyboardForm(firstShift ? "SHIFT 1 START" : "SHIFT 2 START",
            current.ToString("HHmm", CultureInfo.InvariantCulture), password: false, maxLength: 4, digitsOnly: true,
            validate: text => !TryReadTime(text, out var time) ? "Enter a valid time in HHMM format." :
                ShiftSchedule.IsValid(WithStart(time)) ? null : "SHIFT 1 must start before SHIFT 2.",
            inputHint: "Enter four digits in 24-hour time (HHMM).", allowPhysicalKeyboard: true);
        if ((_showSettingsEditor?.Invoke(keypad) ?? keypad.ShowDialog(this)) != DialogResult.OK ||
            !TryReadTime(keypad.EnteredText, out var requested)) return null;
        return await ApplySettingsAsync("SHIFT TIMES", () => _applyShiftSchedule?.Invoke(WithStart(requested)));
    });

    private void RefreshShiftTimes()
    {
        var schedule = _appSettings.ShiftSchedule;
        var canEdit = !_settingsEditBusy && _applyShiftSchedule is not null;
        _shift1StartButton.Text = $"SHIFT 1 START · {schedule.Shift1Start.ToString("HH:mm", CultureInfo.InvariantCulture)}";
        _shift2StartButton.Text = $"SHIFT 2 START · {schedule.Shift2Start.ToString("HH:mm", CultureInfo.InvariantCulture)}";
        _shift1StartButton.Enabled = _shift2StartButton.Enabled = canEdit && schedule.Enabled;
        _shiftTimesEnabledButton.Text = schedule.Enabled ? "TOTAL COUNT RESET · ON" : "TOTAL COUNT RESET · OFF";
        _shiftTimesEnabledButton.Selected = schedule.Enabled;
        _shiftTimesEnabledButton.Enabled = canEdit;
    }

    private async void OnEditBasicInformationClick(object? sender, EventArgs eventArgs)
    {
        await EditSettingsAsync("BASIC INFORMATION", async () =>
        {
            using var editor = new BasicInformationTouchSettingsForm(_appSettings);
            editor.ActionRecorded += action => _ = LogActionAsync($"BASIC INFORMATION {action}");
            if ((_showSettingsEditor?.Invoke(editor) ?? editor.ShowDialog(this)) != DialogResult.OK) return null;
            var values = new BasicInformationValues(editor.RequestedProcessName!, editor.RequestedLineNumber!,
                editor.RequestedMachineNumber!, editor.RequestedWorkstationId!);
            return await ApplySettingsAsync("BASIC INFORMATION", () => _applyBasicInformation?.Invoke(values));
        });
    }

    private async void OnEditMesClick(object? sender, EventArgs eventArgs)
    {
        await EditSettingsAsync("DB Server", async () =>
        {
            using var editor = new MesSettingsForm(_appSettings.Mes);
            if ((_showSettingsEditor?.Invoke(editor) ?? editor.ShowDialog(this)) != DialogResult.OK ||
                editor.RequestedSettings is not { } settings) return null;
            return await ApplySettingsAsync("DB Server", () => _applyMes?.Invoke(settings));
        });
    }

    private async Task EditSettingsAsync(string section, Func<Task<SettingsApplyResult?>> edit)
    {
        // Keep the overview open after APPLY and block overlapping edits until persistence finishes.
        if (_settingsEditBusy || _optionsEditorOpen || _startupBusy) return;
        SetEditBusy(true);
        try
        {
            await LogActionAsync($"{section} EDIT");
            var result = await edit();
            if (result is null) { await LogActionAsync($"{section} EDIT CANCEL"); return; }
            RefreshSettingsSummaries();
            SetApplyStatus(result.Message, result.Success ? (result.Warning ? Amber : Blue) : Color.FromArgb(224, 67, 67));
            await LogActionAsync($"{section} {(result.Success ? "SAVED" : "APPLY FAILED")}");
        }
        catch (Exception error)
        {
            RefreshSettingsSummaries();
            SetApplyStatus($"{section} could not be applied. {ExceptionText.English(error)}", Color.FromArgb(224, 67, 67));
            await LogActionAsync($"{section} APPLY FAILED");
        }
        finally { SetEditBusy(false); }
    }

    private async Task<SettingsApplyResult> ApplySettingsAsync(string section, Func<Task<SettingsApplyResult>?> apply)
    {
        SetApplyStatus($"Applying {section}...", Amber);
        await LogActionAsync($"{section} APPLY");
        return await (apply() ?? Task.FromResult(new SettingsApplyResult(false, "No apply handler is configured. No changes were saved.")));
    }

    private void RefreshSettingsSummaries()
    {
        RefreshShiftTimes();
        _processValue.Text = _appSettings.ProcessName;
        _workstationValue.Text = _appSettings.WorkstationNumber;
        _lineValue.Text = _appSettings.LineNumber;
        _machineValue.Text = "NA";
        var mes = _appSettings.Mes;
        _mesValue.Text = $"{mes.Server}:{mes.Port}  |  {mes.Database}";
        _mesSummaryValue.Text = _mesValue.Text;
        UpdateBasicInformationSummary(_appSettings);
    }

    private void SetApplyStatus(string message, Color color)
    {
        _applyStatusLabel.Text = message;
        _applyStatusLabel.ForeColor = color;
        _applyStatusLabel.AccessibleDescription = message;
    }

    private void SetEditBusy(bool busy)
    {
        _settingsEditBusy = busy;
        if (IsDisposed) return;
        foreach (var control in new Control[] { _editBasicButton, _editMesButton,
                     _openInspectionOptionsButton, _openConfigFolderButton, _openLogsFolderButton,
                     _closeButton }) control.Enabled = !busy;
        RefreshShiftTimes();
        if (_startupRegistration is not null) RefreshStartupState();
    }

    private void OnSettingsFormClosing(object? sender, FormClosingEventArgs eventArgs)
    {
        if (_settingsEditBusy || _startupBusy) { eventArgs.Cancel = true; DialogResult = DialogResult.None; }
    }

    protected override bool ProcessCmdKey(ref Message message, Keys keyData)
    {
        if ((_settingsEditBusy || _startupBusy) && keyData == Keys.Escape) return true;
        return base.ProcessCmdKey(ref message, keyData);
    }

    private async void OnOpenInspectionOptionsClick(object? sender, EventArgs eventArgs)
    {
        // Choice definitions have their own JSON editor and save/apply independently of system settings.
        if (_optionsEditorOpen || _settingsEditBusy || _startupBusy) return;
        _optionsEditorOpen = true;
        _openInspectionOptionsButton.Enabled = false;
        try
        {
            await LogActionAsync("INSPECTION OPTIONS OPEN");
            using var editor = new InspectionOptionsFileEditorForm(new InspectionOptionsFileStore());
            editor.ActionRecorded += action => _ = LogActionAsync($"INSPECTION OPTIONS {action}");
            var result = _showInspectionOptionsEditor?.Invoke(editor) ?? editor.ShowDialog(this);
            if (result != DialogResult.OK || editor.SavedOptions is not { } options)
            {
                await LogActionAsync("INSPECTION OPTIONS CANCEL");
                return;
            }
            try
            {
                _inspectionOptionsSaved?.Invoke(options);
                _appSettings.InspectionOptions = options;
                await LogActionAsync($"INSPECTION OPTIONS SAVED AND APPLIED: {editor.FilePath}");
            }
            catch (Exception error)
            {
                await LogActionAsync($"INSPECTION OPTIONS APPLY FAILED: {ExceptionText.English(error)}");
                UiLocalization.ShowMessage(this,
                    $"The file was saved, but the screen could not be updated. Restart MDRS to load it.\r\n{ExceptionText.English(error)}",
                    "MDRS Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        finally
        {
            _optionsEditorOpen = false;
            if (!IsDisposed) _openInspectionOptionsButton.Enabled = true;
        }
    }

    private async void OnOpenConfigFolderClick(object? sender, EventArgs eventArgs) =>
        await OpenFolderAsync(AppPaths.Config, "SETTING FOLDER OPEN", "settings");

    private async void OnOpenLogsFolderClick(object? sender, EventArgs eventArgs) =>
        await OpenFolderAsync(AppPaths.Logs, "LOG FOLDER OPEN", "logs");

    private void RefreshStartupState()
    {
        try
        {
            var state = _startupRegistration!.Read();
            _startupRegistered = state.Registered;
            _startupButton.Selected = state.Registered;
            _startupButton.Text = state.CanChange ? (state.Registered ? "ON" : "OFF") : "UNAVAILABLE";
            _startupButton.Enabled = state.CanChange && !_startupBusy && !_settingsEditBusy;
            _startupSummary.Text = state.Message;
            _startupSummary.ForeColor = state.CanChange ? Color.FromArgb(29, 39, 58) : Color.FromArgb(224, 67, 67);
        }
        catch (Exception error)
        {
            _startupButton.Enabled = false;
            _startupButton.Text = "UNAVAILABLE";
            _startupSummary.Text = $"Unable to read Windows startup registration: {ExceptionText.English(error)}";
            _startupSummary.ForeColor = Color.FromArgb(224, 67, 67);
        }
    }

    private async void OnStartupClick(object? sender, EventArgs eventArgs)
    {
        if (_startupBusy || _settingsEditBusy || _optionsEditorOpen || _startupRegistration is null) return;
        _startupBusy = true;
        _startupButton.Enabled = false;
        _settingsLayout.Enabled = false;
        _closeButton.Enabled = false;
        var requested = !_startupRegistered;
        try
        {
            await LogActionAsync($"WINDOWS STARTUP {(requested ? "ON" : "OFF")} CLICK");
            await _startupRegistration.SetRegisteredAsync(requested);
            RefreshStartupState();
            await LogActionAsync($"WINDOWS STARTUP {(requested ? "ON" : "OFF")} SUCCESS");
        }
        catch (OperationCanceledException)
        {
            RefreshStartupState();
            _startupSummary.Text = "Administrator approval canceled. Windows startup was not changed.";
            await LogActionAsync("WINDOWS STARTUP CANCELED");
        }
        catch (Exception error)
        {
            RefreshStartupState();
            _startupSummary.Text = $"Startup update failed: {ExceptionText.English(error)}";
            _startupSummary.ForeColor = Color.FromArgb(224, 67, 67);
            await LogActionAsync($"WINDOWS STARTUP FAILED: {ExceptionText.English(error)}");
        }
        finally
        {
            _startupBusy = false;
            if (!IsDisposed) { _settingsLayout.Enabled = true; _closeButton.Enabled = true; }
            if (!IsDisposed && _startupButton.Text != "UNAVAILABLE") _startupButton.Enabled = true;
        }
    }

    private async Task OpenFolderAsync(string path, string actionName, string folderDescription)
    {
        await LogActionAsync(actionName);
        try
        {
            Directory.CreateDirectory(path);
            _openFolder(path);
        }
        catch (Exception exception)
        {
            UiLocalization.ShowMessage(
                this,
                $"Unable to open the {folderDescription} folder.\r\n{path}\r\n\r\n{ExceptionText.English(exception)}",
                "MDRS Settings",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void UpdateBasicInformationSummary(AppSettings settings) =>
        _basicSettingsSummary.Text =
            $"{settings.ProcessName}  |  LINE {settings.LineNumber}  |  MACHINE NA  |  WORKSTATION ID {settings.WorkstationNumber}";

    private async Task LogActionAsync(string actionName)
    {
        if (_actionLogger is null)
        {
            return;
        }

        try
        {
            await _actionLogger(actionName);
        }
        catch
        {
            // A logging failure must not block settings operation.
        }
    }
}
