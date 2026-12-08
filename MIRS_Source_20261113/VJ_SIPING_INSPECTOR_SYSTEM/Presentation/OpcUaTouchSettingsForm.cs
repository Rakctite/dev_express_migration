using System.Net;
using System.Net.Sockets;
using DevExpress.XtraEditors;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

[System.ComponentModel.DesignerCategory("Form")]
// Touch editor for OPC endpoint, identity and ON/OFF; connection work stays in OpcUaPublisher.
public sealed partial class OpcUaTouchSettingsForm : XtraForm
{
    private static readonly Color Red = Color.FromArgb(224, 67, 67);
    private readonly TextBox[] _octetInputs;
    private readonly TextBox[] _standbyOctetInputs;
    private TextBox _activeNumericInput;
    private int _activeOctetIndex;
    private bool _editingServerPort;
    private bool _editingStandby;
    private bool _replaceOnNextDigit = true;
    private bool _selectedEnabled = true;
    private OpcUaAuthenticationMode _selectedAuthenticationMode = OpcUaAuthenticationMode.Anonymous;
    private Func<bool>? _confirmReset;
    public event Action<string>? ActionRecorded;

    public OpcUaTouchSettingsForm()
    {
        InitializeComponent();
        UiLocalization.Attach(this);
        _octetInputs = [_ipOctet1, _ipOctet2, _ipOctet3, _ipOctet4];
        _standbyOctetInputs = [_standbyIpOctet1, _standbyIpOctet2, _standbyIpOctet3, _standbyIpOctet4];
        _activeNumericInput = _ipOctet1;
        SelectOctet(0);
        UpdateAuthenticationSelection();
        UpdateEnabledSelection();
    }

    public OpcUaTouchSettingsForm(OpcUaSettings settings, Func<bool>? confirmReset = null) : this()
    {
        _confirmReset = confirmReset;
        LoadSettings(settings);
    }

    public string? RequestedEndpointUrl { get; private set; }
    public string? RequestedStandbyEndpointUrl { get; private set; }
    public OpcUaAuthenticationMode RequestedAuthenticationMode { get; private set; }
    public string? RequestedUserId { get; private set; }
    public string? RequestedPassword { get; private set; }
    public bool RequestedEnabled { get; private set; }

    private void OnResetDefaultsClick(object? sender, EventArgs eventArgs)
    {
        // Stage Anonymous/OPC ON and cleared credentials; APPLY is required to persist the reset.
        SettingsResetConfirmation.Record(ActionRecorded, "RESET DEFAULTS CLICK");
        if (!(_confirmReset?.Invoke() ?? SettingsResetConfirmation.Request(this, "OPC UA",
                "Credentials cleared; OPC UA enabled.")))
        {
            SettingsResetConfirmation.Record(ActionRecorded, "RESET DEFAULTS CANCELLED");
            return;
        }
        LoadSettings(DefaultConfiguration.CreateSettings().OpcUa);
        _passwordInput.UseSystemPasswordChar = true;
        UpdateAuthenticationSelection();
        SetValidation("Defaults loaded. Press APPLY to save.", error: false);
        SettingsResetConfirmation.Record(ActionRecorded, "RESET DEFAULTS STAGED");
    }

    private void LoadSettings(OpcUaSettings settings)
    {
        LoadEndpoint(settings.EndpointUrl, _octetInputs, _serverPortInput);
        LoadEndpoint(settings.StandbyEndpointUrl, _standbyOctetInputs, _standbyPortInput);
        _selectedEnabled = settings.Enabled;
        _selectedAuthenticationMode = settings.AuthenticationMode;
        _userIdInput.Text = settings.UserId;
        _passwordInput.Text = settings.Password;
        SelectOctet(0);
        UpdateAuthenticationSelection();
        UpdateEnabledSelection();
    }

    private void LoadEndpoint(string endpointUrl, TextBox[] inputs, TextBox portInput)
    {
        foreach (var input in inputs) input.Clear();
        portInput.Text = "49320";
        if (Uri.TryCreate(endpointUrl, UriKind.Absolute, out var endpoint))
        {
            if (IPAddress.TryParse(endpoint.Host, out var address) &&
                address.AddressFamily == AddressFamily.InterNetwork)
            {
                var octets = address.GetAddressBytes();
                for (var index = 0; index < inputs.Length; index++)
                {
                    inputs[index].Text = octets[index].ToString();
                }
            }
            else
            {
                SetValidation("The saved OPC UA address is not IPv4. Enter four IPv4 numbers.", error: true);
            }

            portInput.Text = endpoint.Port is > 0 and <= 65535
                ? endpoint.Port.ToString()
                : "49320";
        }

    }

    private void OnOctetClick(object? sender, EventArgs eventArgs)
    {
        var index = Array.IndexOf(_octetInputs, sender);
        if (index >= 0)
        {
            SelectOctet(index);
        }
        else
        {
            index = Array.IndexOf(_standbyOctetInputs, sender);
            if (index >= 0) SelectOctet(index, standby: true);
        }
    }

    private void OnServerPortClick(object? sender, EventArgs eventArgs)
    {
        _editingStandby = ReferenceEquals(sender, _standbyPortInput);
        _activeNumericInput = _editingStandby ? _standbyPortInput : _serverPortInput;
        _editingServerPort = true;
        _replaceOnNextDigit = true;
        UpdateNumericInputSelection();
    }

    private void OnDigitClick(object? sender, EventArgs eventArgs)
    {
        if (sender is not Button { Tag: int digit })
        {
            return;
        }

        var current = _replaceOnNextDigit ? string.Empty : _activeNumericInput.Text;
        var candidate = current + digit;
        var maximum = _editingServerPort ? 65535 : 255;
        if (!int.TryParse(candidate, out var value) || value > maximum)
        {
            SetValidation(
                _editingServerPort
                    ? "The OPC UA TCP port must be between 1 and 65535."
                    : "Each IP number must be between 0 and 255.",
                error: true);
            return;
        }

        _activeNumericInput.Text = candidate;
        _replaceOnNextDigit = false;
        SetValidation("Touch an IP box or TCP PORT, then use the numeric keypad.", error: false);
        if (!_editingServerPort && candidate.Length == 3 && _activeOctetIndex < _octetInputs.Length - 1)
        {
            SelectOctet(_activeOctetIndex + 1, _editingStandby);
        }
    }

    private void OnBackspaceClick(object? sender, EventArgs eventArgs)
    {
        if (_activeNumericInput.Text.Length > 0)
        {
            _activeNumericInput.Text = _activeNumericInput.Text[..^1];
        }

        _replaceOnNextDigit = false;
    }

    private void OnClearClick(object? sender, EventArgs eventArgs)
    {
        _activeNumericInput.Clear();
        _replaceOnNextDigit = false;
    }

    private void OnEnabledClick(object? sender, EventArgs eventArgs)
    {
        if (sender is Button { Tag: bool enabled })
        {
            _selectedEnabled = enabled;
            UpdateEnabledSelection();
        }
    }

    private void OnAuthenticationClick(object? sender, EventArgs eventArgs)
    {
        if (sender is Button { Tag: OpcUaAuthenticationMode authenticationMode })
        {
            _selectedAuthenticationMode = authenticationMode;
            UpdateAuthenticationSelection();
            SetValidation(
                authenticationMode == OpcUaAuthenticationMode.Anonymous
                    ? "ANONYMOUS selected. Login ID and password are not sent."
                    : "Tap LOGIN ID or PASSWORD to open the touch keyboard.",
                error: false);
        }
    }

    private void OnShowPasswordClick(object? sender, EventArgs eventArgs)
    {
        if (_selectedAuthenticationMode != OpcUaAuthenticationMode.UserNamePassword) return;
        _passwordInput.UseSystemPasswordChar = !_passwordInput.UseSystemPasswordChar;
        _showPasswordButton.Text = _passwordInput.UseSystemPasswordChar ? "SHOW" : "HIDE";
        _passwordInput.Focus();
        _passwordInput.SelectionStart = _passwordInput.TextLength;
    }

    private void OnUserIdClick(object? sender, EventArgs eventArgs) =>
        EditCredential(_userIdInput, "ENTER OPC UA LOGIN ID", password: false);

    private void OnPasswordClick(object? sender, EventArgs eventArgs) =>
        EditCredential(_passwordInput, "ENTER OPC UA PASSWORD", password: true);

    private void EditCredential(TextBox target, string title, bool password)
    {
        if (_selectedAuthenticationMode != OpcUaAuthenticationMode.UserNamePassword || !target.Enabled) return;
        using var keyboard = new TouchKeyboardForm(title, target.Text, password);
        if (keyboard.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        target.Text = keyboard.EnteredText;
        SetValidation("Tap LOGIN ID or PASSWORD to open the touch keyboard.", error: false);
    }

    private void OnApplyClick(object? sender, EventArgs eventArgs)
    {
        if (!TryBuildEndpoint(standby: false, out var active) || !TryBuildEndpoint(standby: true, out var standby)) return;
        var endpointError = OpcUaSettings.ValidateEndpoints(active, standby);
        if (endpointError is not null) { SetValidation(endpointError, error: true); return; }

        var userId = _userIdInput.Text.Trim();
        var password = _passwordInput.Text;
        var credentialsRequired =
            _selectedEnabled &&
            _selectedAuthenticationMode == OpcUaAuthenticationMode.UserNamePassword;
        if (credentialsRequired && string.IsNullOrWhiteSpace(userId))
        {
            _userIdInput.Focus();
            SetValidation("Enter the OPC UA login ID.", error: true);
            return;
        }

        if (credentialsRequired && string.IsNullOrEmpty(password))
        {
            _passwordInput.Focus();
            SetValidation("Enter the OPC UA password.", error: true);
            return;
        }

        RequestedEndpointUrl = active;
        RequestedStandbyEndpointUrl = standby;
        RequestedAuthenticationMode = _selectedAuthenticationMode;
        RequestedUserId = userId;
        RequestedPassword = password;
        RequestedEnabled = _selectedEnabled;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void OnCancelClick(object? sender, EventArgs eventArgs)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private bool TryBuildEndpoint(bool standby, out string endpoint)
    {
        endpoint = string.Empty;
        var inputs = standby ? _standbyOctetInputs : _octetInputs;
        var portInput = standby ? _standbyPortInput : _serverPortInput;
        if (standby && inputs.All(input => string.IsNullOrWhiteSpace(input.Text))) return true;
        var octets = new int[inputs.Length];
        for (var i = 0; i < inputs.Length; i++)
        {
            if (int.TryParse(inputs[i].Text, out octets[i]) && octets[i] is >= 0 and <= 255) continue;
            SelectOctet(i, standby);
            SetValidation($"Complete all four {(standby ? "Standby" : "Active")} IP boxes (0-255).", error: true);
            return false;
        }
        if (!int.TryParse(portInput.Text, out var port) || port is < 1 or > 65535)
        {
            OnServerPortClick(portInput, EventArgs.Empty);
            SetValidation($"Enter a {(standby ? "Standby" : "Active")} TCP port from 1 to 65535.", error: true);
            return false;
        }
        endpoint = $"opc.tcp://{string.Join('.', octets)}:{port}";
        return true;
    }

    private void SelectOctet(int index, bool standby = false)
    {
        _editingStandby = standby;
        _activeOctetIndex = Math.Clamp(index, 0, _octetInputs.Length - 1);
        _activeNumericInput = (standby ? _standbyOctetInputs : _octetInputs)[_activeOctetIndex];
        _editingServerPort = false;
        _replaceOnNextDigit = true;
        UpdateNumericInputSelection();
    }

    private void UpdateNumericInputSelection()
    {
        foreach (var input in _octetInputs.Concat(_standbyOctetInputs).Append(_serverPortInput).Append(_standbyPortInput))
        {
            input.BackColor = ReferenceEquals(input, _activeNumericInput)
                ? Color.FromArgb(226, 236, 255)
                : Color.White;
        }

    }

    private void UpdateEnabledSelection()
    {
        _enabledButton.Selected = _selectedEnabled;
        _disabledButton.Selected = !_selectedEnabled;
    }

    private void UpdateAuthenticationSelection()
    {
        // Anonymous retains saved credentials but locks input/reveal and always masks the password.
        var useCredentials =
            _selectedAuthenticationMode == OpcUaAuthenticationMode.UserNamePassword;
        _anonymousButton.Selected = !useCredentials;
        _userNamePasswordButton.Selected = useCredentials;
        _userIdInput.Enabled = useCredentials;
        _passwordInput.Enabled = useCredentials;
        _showPasswordButton.Enabled = useCredentials;
        _userIdInput.TabStop = useCredentials;
        _passwordInput.TabStop = useCredentials;
        _showPasswordButton.TabStop = useCredentials;
        _credentialsLayout.BackColor = useCredentials ? Color.White : Color.FromArgb(234, 237, 242);
        _credentialsLayout.Cursor = useCredentials ? Cursors.Default : Cursors.No;
        var inputBackground = useCredentials ? Color.White : Color.FromArgb(214, 219, 227);
        var textColor = useCredentials ? Color.FromArgb(29, 39, 58) : Color.FromArgb(112, 121, 136);
        _userIdInput.BackColor = inputBackground;
        _passwordInput.BackColor = inputBackground;
        _userIdInput.ForeColor = textColor;
        _passwordInput.ForeColor = textColor;
        _userIdLabel.ForeColor = useCredentials ? Color.FromArgb(74, 96, 128) : textColor;
        _passwordLabel.ForeColor = useCredentials ? Color.FromArgb(74, 96, 128) : textColor;
        _userIdInput.Cursor = useCredentials ? Cursors.Hand : Cursors.No;
        _passwordInput.Cursor = useCredentials ? Cursors.Hand : Cursors.No;
        _userIdInput.AccessibleDescription = useCredentials ? "Tap to enter the login ID." : "Locked in Anonymous mode; login ID is not sent.";
        _passwordInput.AccessibleDescription = useCredentials ? "Tap to enter the password." : "Locked in Anonymous mode; password is not sent.";
        _credentialsStateLabel.Text = useCredentials
            ? "EDITABLE  ·  TAP LOGIN ID / PASSWORD"
            : "LOCKED  ·  ANONYMOUS / NO LOGIN REQUIRED";
        _credentialsStateLabel.BackColor = useCredentials ? Color.FromArgb(226, 236, 255) : Color.FromArgb(105, 116, 131);
        _credentialsStateLabel.ForeColor = useCredentials ? Color.FromArgb(30, 85, 196) : Color.White;
        if (!useCredentials) _passwordInput.UseSystemPasswordChar = true;
        _showPasswordButton.Text = useCredentials ? (_passwordInput.UseSystemPasswordChar ? "SHOW" : "HIDE") : "LOCKED";
    }

    private void SetValidation(string message, bool error)
    {
        _validationLabel.Text = message;
        _validationLabel.ForeColor = error ? Red : Color.FromArgb(95, 106, 124);
    }
}
