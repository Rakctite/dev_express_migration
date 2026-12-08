using DevExpress.XtraEditors;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

[System.ComponentModel.DesignerCategory("Form")]
// Touch editor for fixed station information; the owner saves the validated draft.
public sealed partial class BasicInformationTouchSettingsForm : XtraForm
{
    private static readonly Color Red = Color.FromArgb(224, 67, 67);
    private Func<bool>? _confirmReset;
    public event Action<string>? ActionRecorded;

    public BasicInformationTouchSettingsForm()
    {
        InitializeComponent();
        UiLocalization.Attach(this);
    }

    public BasicInformationTouchSettingsForm(AppSettings settings, Func<bool>? confirmReset = null) : this()
    {
        _confirmReset = confirmReset;
        _processNameInput.Text = settings.ProcessName;
        _lineNumberInput.Text = settings.LineNumber;
        _machineNumberInput.Text = settings.MachineNumber;
        _workstationIdInput.Text = settings.WorkstationNumber;
        ConfigureEquipmentNumberEditing(settings.RunMode != RunMode.Auto);
    }

    public string? RequestedProcessName { get; private set; }
    public string? RequestedLineNumber { get; private set; }
    public string? RequestedMachineNumber { get; private set; }
    public string? RequestedWorkstationId { get; private set; }

    private void ConfigureEquipmentNumberEditing(bool editable)
    {
        // AUTO gets equipment numbers from RFID; keep the saved MANUAL values visible but locked.
        foreach (var input in new[] { _lineNumberInput, _machineNumberInput })
        {
            input.Enabled = editable;
            input.TabStop = editable;
            input.BackColor = editable ? Color.White : Color.FromArgb(214, 219, 227);
            input.ForeColor = editable ? Color.FromArgb(29, 39, 58) : Color.FromArgb(112, 121, 136);
            input.Cursor = editable ? Cursors.Hand : Cursors.No;
            input.AccessibleDescription = editable ? "Tap to edit." : "Locked in AUTO mode; equipment numbers come from RFID.";
        }
        foreach (var label in new[] { _lineNumberLabel, _machineNumberLabel })
        {
            label.BackColor = editable ? Color.FromArgb(238, 242, 247) : Color.FromArgb(234, 237, 242);
            label.ForeColor = editable ? Color.FromArgb(74, 96, 128) : Color.FromArgb(112, 121, 136);
        }
    }

    private void OnResetDefaultsClick(object? sender, EventArgs eventArgs)
    {
        // RESET changes this draft only; APPLY is still required to save it.
        SettingsResetConfirmation.Record(ActionRecorded, "RESET DEFAULTS CLICK");
        if (!(_confirmReset?.Invoke() ?? SettingsResetConfirmation.Request(this, "BASIC INFORMATION")))
        {
            SettingsResetConfirmation.Record(ActionRecorded, "RESET DEFAULTS CANCELLED");
            return;
        }
        var defaults = DefaultConfiguration.CreateSettings();
        _processNameInput.Text = defaults.ProcessName;
        // Reset only editable fields so AUTO cannot overwrite the locked MANUAL equipment values.
        if (_lineNumberInput.Enabled) _lineNumberInput.Text = defaults.LineNumber;
        if (_machineNumberInput.Enabled) _machineNumberInput.Text = defaults.MachineNumber;
        _workstationIdInput.Text = defaults.WorkstationNumber;
        SetValidation("Defaults loaded. Press APPLY to save.", error: false);
        SettingsResetConfirmation.Record(ActionRecorded, "RESET DEFAULTS STAGED");
    }

    private void OnProcessNameClick(object? sender, EventArgs eventArgs) =>
        EditValue(_processNameInput, "PROCESS NAME (MAX 64 CHARACTERS)", numeric: false);

    private void OnLineNumberClick(object? sender, EventArgs eventArgs) =>
        EditValue(_lineNumberInput, "LINE NUMBER (1-99)", numeric: true);

    private void OnMachineNumberClick(object? sender, EventArgs eventArgs) =>
        EditValue(_machineNumberInput, "MACHINE NUMBER (1-99)", numeric: true);

    private void OnWorkstationIdClick(object? sender, EventArgs eventArgs) =>
        EditValue(_workstationIdInput, "WORKSTATION ID (01-99)", numeric: true);

    private void EditValue(TextBox input, string title, bool numeric)
    {
        if (!input.Enabled) return;
        var fieldName = input == _lineNumberInput ? "LINE NUMBER" :
            input == _machineNumberInput ? "MACHINE NUMBER" : "WORKSTATION ID";
        string? Validate(string value)
        {
            var valid = numeric
                ? BasicInformationRules.TryNormalizeNumber(value, fieldName, input == _workstationIdInput, out _, out var error)
                : BasicInformationRules.TryNormalizeProcessName(value, out _, out error);
            return valid ? null : error;
        }

        using var keyboard = new TouchKeyboardForm(title, input.Text, password: false,
            maxLength: numeric ? BasicInformationRules.NumberMaxLength : BasicInformationRules.ProcessNameMaxLength,
            digitsOnly: numeric, validate: Validate,
            inputHint: input == _workstationIdInput ? "Required: 1-99. Saved as two digits (1 -> 01)." :
                numeric ? "Required: 1-99. Maximum 2 digits." : "Required: 1-64 characters.");
        if (keyboard.ShowDialog(this) == DialogResult.OK)
        {
            input.Text = keyboard.EnteredText;
            SetValidation("LINE / MACHINE: 1-99 | WORKSTATION ID: 01-99 | PROCESS NAME: max 64 characters.", error: false);
        }
    }

    private void OnApplyClick(object? sender, EventArgs eventArgs)
    {
        // Use the same protocol validation as file loading before returning requested values.
        if (!BasicInformationRules.TryNormalize(_processNameInput.Text, _lineNumberInput.Text,
                _machineNumberInput.Text, _workstationIdInput.Text, out var values, out var error))
        {
            SetValidation(error, error: true);
            return;
        }

        RequestedProcessName = values!.ProcessName;
        RequestedLineNumber = values.LineNumber;
        RequestedMachineNumber = values.MachineNumber;
        RequestedWorkstationId = values.WorkstationId;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void OnCancelClick(object? sender, EventArgs eventArgs)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void SetValidation(string message, bool error)
    {
        _validationLabel.Text = message;
        _validationLabel.ForeColor = error ? Red : Color.FromArgb(95, 106, 124);
    }
}
