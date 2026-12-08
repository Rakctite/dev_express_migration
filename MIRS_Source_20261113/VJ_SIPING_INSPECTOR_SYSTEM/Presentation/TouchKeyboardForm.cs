using DevExpress.XtraEditors;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

[System.ComponentModel.DesignerCategory("Form")]
// Shared touch keyboard/keypad; callers supply validation, length limits and password masking.
public sealed partial class TouchKeyboardForm : XtraForm
{
    private static readonly string[] NumberKeys = ["1", "2", "3", "4", "5", "6", "7", "8", "9", "0"];
    private static readonly string[] SymbolKeys = ["!", "@", "#", "$", "%", "^", "&", "*", "(", ")"];
    private readonly TouchButton[] _characterButtons;
    private bool _uppercase = true;
    private bool _symbols;
    private bool _digitsOnly;
    private bool _clearOnValidationFailure;
    private bool _allowPhysicalKeyboard;
    private Func<string, string?>? _validate;
    private string _inputHint = string.Empty;
    private Size _numericPreferredClientSize;
    private float _numericContentScale = 1F;
    private bool _fittingNumericKeyboard;

    public TouchKeyboardForm()
    {
        InitializeComponent();
        UiLocalization.Attach(this);
        _characterButtons =
        [
            _key1Button, _key2Button, _key3Button, _key4Button, _key5Button, _key6Button, _key7Button, _key8Button, _key9Button, _key0Button,
            _keyQButton, _keyWButton, _keyEButton, _keyRButton, _keyTButton, _keyYButton, _keyUButton, _keyIButton, _keyOButton, _keyPButton,
            _keyAButton, _keySButton, _keyDButton, _keyFButton, _keyGButton, _keyHButton, _keyJButton, _keyKButton, _keyLButton, _keyAtButton,
            _keyZButton, _keyXButton, _keyCButton, _keyVButton, _keyBButton, _keyNButton, _keyMButton, _keyDotButton, _keyUnderscoreButton, _keyDashButton
        ];
        UpdateKeyboardState();
    }

    public TouchKeyboardForm(string title, string initialText, bool password,
        int maxLength = 128, bool digitsOnly = false, Func<string, string?>? validate = null,
        string? inputHint = null, bool clearOnValidationFailure = false, bool allowPhysicalKeyboard = false) : this()
    {
        if (maxLength < 1) throw new ArgumentOutOfRangeException(nameof(maxLength));
        _digitsOnly = digitsOnly;
        _clearOnValidationFailure = clearOnValidationFailure;
        _allowPhysicalKeyboard = allowPhysicalKeyboard;
        _validate = validate;
        _inputHint = inputHint ?? string.Empty;
        _titleLabel.Text = title;
        _input.UseSystemPasswordChar = password;
        _input.MaxLength = maxLength;
        // Show an invalid existing value intact; never silently truncate a saved identifier.
        _input.Text = initialText;
        if (digitsOnly) ConfigureNumericKeyboard();
        SetValidation(_inputHint, error: false);
    }

    public string EnteredText { get; private set; } = string.Empty;

    // Runtime-only numeric variant; keep the persisted designer layout declarative.
    private void ConfigureNumericKeyboard()
    {
        SuspendLayout();
        // InitializeComponent may already have scaled the fixed rows and padding for this monitor.
        // Resizing only the window to unscaled pixels would squeeze the four numeric rows.
        var widthScale = _rootLayout.Padding.Left / 14F;
        var heightScale = _rootLayout.RowStyles[0].Height / 56F;
        _numericPreferredClientSize = new Size((int)Math.Round(780 * widthScale), (int)Math.Round(610 * heightScale));
        MinimumSize = Size.Empty;
        _keyboardLayout.SuspendLayout();
        // Retain hidden keys in the control tree so normal form disposal owns them.
        foreach (var button in _characterButtons.Skip(10)) button.Visible = false;
        foreach (var button in _characterButtons.Take(10)) _keyboardLayout.Controls.Remove(button);
        _keyboardLayout.ColumnStyles.Clear();
        _keyboardLayout.ColumnCount = 3;
        for (var column = 0; column < 3; column++)
            _keyboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 3));
        for (var index = 0; index < 10; index++)
        {
            var button = _characterButtons[index];
            button.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            _keyboardLayout.Controls.Add(button, index == 9 ? 1 : index % 3, index / 3);
        }
        _keyboardLayout.ResumeLayout(true);

        _shiftButton.Visible = _symbolsButton.Visible = _spaceButton.Visible = false;
        _footerLayout.SuspendLayout();
        foreach (var button in new[] { _backspaceButton, _clearButton, _cancelButton, _enterButton })
            _footerLayout.Controls.Remove(button);
        _footerLayout.ColumnStyles.Clear();
        _footerLayout.ColumnCount = 4;
        for (var column = 0; column < 4; column++)
            _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _footerLayout.Controls.Add(_backspaceButton, 0, 0);
        _footerLayout.Controls.Add(_clearButton, 1, 0);
        _footerLayout.Controls.Add(_cancelButton, 2, 0);
        _footerLayout.Controls.Add(_enterButton, 3, 0);
        _footerLayout.ResumeLayout(true);
        ResumeLayout(true);
        FitNumericKeyboard(Screen.FromControl(this).WorkingArea);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (_digitsOnly) FitNumericKeyboard(Screen.FromControl(this).WorkingArea);
    }

    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        if (_digitsOnly)
        {
            var ratio = (float)e.DeviceDpiNew / e.DeviceDpiOld;
            _numericPreferredClientSize = Size.Round(new SizeF(
                _numericPreferredClientSize.Width * ratio, _numericPreferredClientSize.Height * ratio));
        }
        base.OnDpiChanged(e);
        // Refit after WinForms finishes moving/scaling a dialog between monitors.
        if (_digitsOnly && IsHandleCreated)
            BeginInvoke(() => { if (!IsDisposed && Visible) FitNumericKeyboard(Screen.FromControl(this).WorkingArea); });
    }

    private void FitNumericKeyboard(Rectangle workingArea)
    {
        if (!_digitsOnly || _fittingNumericKeyboard || _numericPreferredClientSize.IsEmpty) return;
        _fittingNumericKeyboard = true;
        SuspendLayout();
        try
        {
            const int edgeGap = 12;
            var frame = SizeFromClientSize(Size.Empty);
            var available = new Size(Math.Max(1, workingArea.Width - frame.Width - edgeGap * 2),
                Math.Max(1, workingArea.Height - frame.Height - edgeGap * 2));
            var fit = Math.Min(1F, Math.Min((float)available.Width / _numericPreferredClientSize.Width,
                (float)available.Height / _numericPreferredClientSize.Height));
            var relativeScale = fit / _numericContentScale;
            MinimumSize = Size.Empty;
            if (Math.Abs(relativeScale - 1F) > 0.001F)
            {
                var textControls = _characterButtons.Take(10).Cast<Control>().Concat(
                    new Control[] { _titleLabel, _input, _validationLabel, _backspaceButton, _clearButton, _cancelButton, _enterButton });
                var fonts = textControls.Select(control => (Control: control, Font: control.Font)).ToArray();
                Scale(new SizeF(relativeScale, relativeScale));
                // Scale geometry and text together; shrinking only button bounds clips their digits.
                foreach (var (control, font) in fonts)
                    control.Font = new Font(font.FontFamily, Math.Max(1F, font.Size * relativeScale), font.Style, font.Unit);
            }
            _numericContentScale = fit;
            ClientSize = new Size((int)Math.Round(_numericPreferredClientSize.Width * fit),
                (int)Math.Round(_numericPreferredClientSize.Height * fit));
            MinimumSize = Size;
            Location = new Point(Math.Clamp(Left, workingArea.Left, Math.Max(workingArea.Left, workingArea.Right - Width)),
                Math.Clamp(Top, workingArea.Top, Math.Max(workingArea.Top, workingArea.Bottom - Height)));
        }
        finally { ResumeLayout(true); _fittingNumericKeyboard = false; }
    }

    private void OnCharacterClick(object? sender, EventArgs eventArgs)
    {
        if (sender is not Button { Text.Length: > 0 } button)
        {
            return;
        }

        AppendText(button.Text);
    }

    private void OnShiftClick(object? sender, EventArgs eventArgs)
    {
        if (_digitsOnly) return;
        _uppercase = !_uppercase;
        UpdateKeyboardState();
    }

    private void OnSymbolsClick(object? sender, EventArgs eventArgs)
    {
        if (_digitsOnly) return;
        _symbols = !_symbols;
        UpdateKeyboardState();
    }

    private void OnSpaceClick(object? sender, EventArgs eventArgs)
    {
        if (!_digitsOnly) AppendText(" ");
    }

    private void OnBackspaceClick(object? sender, EventArgs eventArgs)
    {
        if (_input.TextLength > 0)
        {
            _input.Text = _input.Text[..^1];
        }
        SetValidation(_inputHint, error: false);
    }

    private void OnClearClick(object? sender, EventArgs eventArgs)
    {
        _input.Clear();
        SetValidation(_inputHint, error: false);
    }

    private void OnCancelClick(object? sender, EventArgs eventArgs)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void OnEnterClick(object? sender, EventArgs eventArgs)
    {
        if (_input.TextLength > _input.MaxLength ||
            (_digitsOnly && _input.Text.Any(character => character is < '0' or > '9')))
        {
            SetValidation(_digitsOnly ? $"Enter at most {_input.MaxLength} digits (0-9)." :
                $"Enter at most {_input.MaxLength} characters.", error: true);
            return;
        }
        if (_validate?.Invoke(_input.Text) is { } error)
        {
            if (_clearOnValidationFailure) _input.Clear();
            SetValidation(error, error: true);
            return;
        }
        EnteredText = _input.Text;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void AppendText(string text)
    {
        if (_digitsOnly && text.Any(character => character is < '0' or > '9')) return;
        if (_input.TextLength + text.Length > _input.MaxLength)
        {
            SetValidation($"Maximum {_input.MaxLength} {(_digitsOnly ? "digits" : "characters")}.", error: true);
            return;
        }
        _input.AppendText(text);
        SetValidation(_inputHint, error: false);
    }

    protected override bool ProcessCmdKey(ref Message message, Keys keyData)
    {
        if (_allowPhysicalKeyboard && _digitsOnly && (keyData & Keys.Modifiers) == Keys.None)
        {
            if (keyData is >= Keys.D0 and <= Keys.D9)
            {
                AppendText(((int)keyData - (int)Keys.D0).ToString());
                return true;
            }
            if (keyData is >= Keys.NumPad0 and <= Keys.NumPad9)
            {
                AppendText(((int)keyData - (int)Keys.NumPad0).ToString());
                return true;
            }
            switch (keyData)
            {
                case Keys.Back: OnBackspaceClick(this, EventArgs.Empty); return true;
                case Keys.Delete: OnClearClick(this, EventArgs.Empty); return true;
                case Keys.Enter: OnEnterClick(this, EventArgs.Empty); return true;
                case Keys.Escape: OnCancelClick(this, EventArgs.Empty); return true;
            }
        }
        return base.ProcessCmdKey(ref message, keyData);
    }

    private void SetValidation(string message, bool error)
    {
        _validationLabel.Text = message;
        _validationLabel.ForeColor = error ? Color.FromArgb(224, 67, 67) : Color.FromArgb(95, 106, 124);
    }

    private void UpdateKeyboardState()
    {
        var leadingKeys = _symbols ? SymbolKeys : NumberKeys;
        for (var index = 0; index < leadingKeys.Length; index++)
        {
            _characterButtons[index].Text = leadingKeys[index];
        }

        foreach (var button in _characterButtons.Skip(10))
        {
            if (button.Tag is string baseCharacter &&
                baseCharacter.Length == 1 &&
                char.IsLetter(baseCharacter[0]))
            {
                button.Text = _uppercase
                    ? baseCharacter.ToUpperInvariant()
                    : baseCharacter.ToLowerInvariant();
            }
        }

        _shiftButton.Selected = _uppercase;
        _symbolsButton.Selected = _symbols;
        _symbolsButton.Text = _symbols ? "123" : "!@#$";
    }
}
