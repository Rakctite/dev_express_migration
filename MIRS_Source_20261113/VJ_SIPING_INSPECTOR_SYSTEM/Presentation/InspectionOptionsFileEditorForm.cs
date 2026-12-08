using DevExpress.XtraEditors;
using System.Text.Json;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

[System.ComponentModel.DesignerCategory("Form")]
// Edit choice JSON as text so extra customer fields survive validation and atomic saving.
public sealed partial class InspectionOptionsFileEditorForm : XtraForm
{
    private InspectionOptionsFileStore? _store;
    private Func<string, string, InspectionOptions>? _save;
    private string? _original;
    private string? _initialEditorText;
    private Func<bool>? _confirmReset;

    public InspectionOptionsFileEditorForm()
    {
        InitializeComponent();
        UiLocalization.Attach(this);
    }

    public InspectionOptionsFileEditorForm(InspectionOptionsFileStore store,
        Func<string, string, InspectionOptions>? save = null, Func<bool>? confirmReset = null) : this()
    {
        _store = store;
        _save = save ?? store.SaveText;
        _confirmReset = confirmReset;
        _pathInput.Text = store.FilePath;
        try
        {
            _original = store.ReadText();
            // Native multiline WinForms text boxes need CRLF, even when the source file uses LF.
            _initialEditorText = _original.ReplaceLineEndings("\r\n");
            _jsonInput.Text = _initialEditorText;
        }
        catch (Exception error)
        {
            SetError($"Unable to read the file. {ExceptionText.English(error)}");
            _jsonInput.ReadOnly = true;
        }
        _saveButton.Enabled = false;
        _resetDefaultsButton.Enabled = _original is not null && !store.IsReadOnlyDefault;
        if (store.IsReadOnlyDefault)
        {
            _jsonInput.ReadOnly = true;
            SetError("Default configuration is read-only. Edit Config/inspection-options.json instead.");
        }
    }

    public string FilePath => _store?.FilePath ?? string.Empty;
    public InspectionOptions? SavedOptions { get; private set; }
    public event Action<string>? ActionRecorded;

    private void OnResetDefaultsClick(object? sender, EventArgs eventArgs)
    {
        // Replacing the editor text does not modify the file until SAVE FILE is confirmed.
        if (_original is null || _jsonInput.ReadOnly) return;
        RecordAction("RESET DEFAULTS CLICK");
        if (!(_confirmReset?.Invoke() ?? SettingsResetConfirmation.Request(this, "INSPECTION OPTIONS",
                "Custom JSON will be replaced.")))
        {
            RecordAction("RESET DEFAULTS CANCELLED");
            return;
        }
        _jsonInput.Text = JsonSerializer.Serialize(DefaultConfiguration.CreateInspectionOptions(),
            new JsonSerializerOptions { WriteIndented = true }).ReplaceLineEndings("\r\n");
        _statusLabel.Text = "Defaults loaded. Press SAVE FILE to apply.";
        _statusLabel.ForeColor = Color.FromArgb(74, 96, 128);
        RecordAction("RESET DEFAULTS STAGED");
    }

    private void OnJsonTextChanged(object? sender, EventArgs eventArgs) =>
        _saveButton.Enabled = !_jsonInput.ReadOnly && _original is not null && _jsonInput.Text != _initialEditorText;

    private void OnSaveFileClick(object? sender, EventArgs eventArgs)
    {
        // Return new options only after a successful save; the owner refreshes inspection choices.
        if (!_saveButton.Enabled || _original is null || _save is null) return;
        RecordAction("SAVE FILE CLICK");
        try
        {
            InspectionOptionsFileStore.ParseText(_jsonInput.Text);
            SavedOptions = _save(_jsonInput.Text, _original);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception error)
        {
            RecordAction($"SAVE FILE FAILED: {ExceptionText.English(error)}");
            SetError($"Unable to save the file. {ExceptionText.English(error)}");
            _jsonInput.Focus();
        }
    }

    private void OnEditorShown(object? sender, EventArgs eventArgs)
    {
        _jsonInput.Focus();
        _jsonInput.Select(0, 0);
        _jsonInput.ScrollToCaret();
    }

    private void SetError(string message)
    {
        _statusLabel.Text = message;
        _statusLabel.ForeColor = Color.FromArgb(224, 67, 67);
    }

    private void RecordAction(string action)
    {
        try { ActionRecorded?.Invoke(action); }
        catch { /* Audit failures must not block configuration editing. */ }
    }

    protected override bool ProcessCmdKey(ref Message message, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.S))
        {
            OnSaveFileClick(this, EventArgs.Empty);
            return true;
        }
        return base.ProcessCmdKey(ref message, keyData);
    }
}
