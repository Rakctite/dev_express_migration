using System.Net;
using System.Net.Sockets;
using DevExpress.XtraEditors;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

[System.ComponentModel.DesignerCategory("Form")]
// Touch-friendly IPv4, I/O port 1-4 and Auto/Command editor; no device calls occur in this form.
public sealed partial class RfidTouchSettingsForm : XtraForm
{
    private static readonly Color Blue = Color.FromArgb(44, 107, 237);
    private static readonly Color Red = Color.FromArgb(224, 67, 67);
    private readonly TextBox[] _octetInputs;
    private readonly TouchButton[] _portButtons;
    private int _activeOctetIndex;
    private bool _replaceOctetOnNextDigit = true;
    private int _selectedPort = 2;
    private RfidReadMode _selectedReadMode = RfidReadMode.Auto;
    private string _scheme = Uri.UriSchemeHttp;
    private int _masterHttpPort = -1;
    private Func<bool>? _confirmReset;
    public event Action<string>? ActionRecorded;

    public RfidTouchSettingsForm()
    {
        InitializeComponent();
        UiLocalization.Attach(this);
        _octetInputs = [_ipOctet1, _ipOctet2, _ipOctet3, _ipOctet4];
        _portButtons =
        [
            _port1Button, _port2Button, _port3Button, _port4Button
        ];
        SelectOctet(0);
        UpdateSelections();
    }

    public RfidTouchSettingsForm(RfidSettings settings, Func<bool>? confirmReset = null) : this()
    {
        _confirmReset = confirmReset;
        LoadSettings(settings);
    }

    public string? RequestedRfidBaseUrl { get; private set; }
    public int RequestedRfidPort { get; private set; }
    public RfidReadMode RequestedRfidReadMode { get; private set; }

    private void OnResetDefaultsClick(object? sender, EventArgs eventArgs)
    {
        // Load default address/port/read mode into the draft without resetting retry settings.
        SettingsResetConfirmation.Record(ActionRecorded, "RESET DEFAULTS CLICK");
        if (!(_confirmReset?.Invoke() ?? SettingsResetConfirmation.Request(this, "RFID")))
        {
            SettingsResetConfirmation.Record(ActionRecorded, "RESET DEFAULTS CANCELLED");
            return;
        }
        LoadSettings(DefaultConfiguration.CreateSettings().Rfid);
        SetValidation("Defaults loaded. Press APPLY to save.", error: false);
        SettingsResetConfirmation.Record(ActionRecorded, "RESET DEFAULTS STAGED");
    }

    private void LoadSettings(RfidSettings settings)
    {
        if (Uri.TryCreate(settings.MasterBaseUrl, UriKind.Absolute, out var uri))
        {
            _scheme = string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) ||
                      string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
                ? uri.Scheme
                : Uri.UriSchemeHttp;
            _masterHttpPort = uri.IsDefaultPort ? -1 : uri.Port;
            if (IPAddress.TryParse(uri.Host, out var address) &&
                address.AddressFamily == AddressFamily.InterNetwork)
            {
                var octets = address.GetAddressBytes();
                for (var index = 0; index < _octetInputs.Length; index++)
                {
                    _octetInputs[index].Text = octets[index].ToString();
                }
            }
            else
            {
                foreach (var input in _octetInputs)
                {
                    input.Clear();
                }

                SetValidation("The saved RFID address is not IPv4. Enter four IPv4 numbers.", error: true);
            }
        }

        _selectedPort = settings.Port is >= 1 and <= 4 ? settings.Port : new RfidSettings().Port;
        _selectedReadMode = settings.ReadMode;
        SelectOctet(0);
        UpdateSelections();
    }

    private void OnOctetClick(object? sender, EventArgs eventArgs)
    {
        var index = Array.IndexOf(_octetInputs, sender);
        if (index >= 0)
        {
            SelectOctet(index);
        }
    }

    private void OnDigitClick(object? sender, EventArgs eventArgs)
    {
        if (sender is not Button { Tag: int digit })
        {
            return;
        }

        var input = _octetInputs[_activeOctetIndex];
        var current = _replaceOctetOnNextDigit ? string.Empty : input.Text;
        var candidate = current + digit;
        if (!int.TryParse(candidate, out var value) || value > 255)
        {
            SetValidation("Each IP number must be between 0 and 255.", error: true);
            return;
        }

        input.Text = candidate;
        _replaceOctetOnNextDigit = false;
        SetValidation("Touch an IP box, then use the keypad. Values are limited to 0-255.", error: false);
        if (candidate.Length == 3 && _activeOctetIndex < _octetInputs.Length - 1)
        {
            SelectOctet(_activeOctetIndex + 1);
        }
    }

    private void OnBackspaceClick(object? sender, EventArgs eventArgs)
    {
        var input = _octetInputs[_activeOctetIndex];
        if (input.Text.Length > 0)
        {
            input.Text = input.Text[..^1];
        }

        _replaceOctetOnNextDigit = false;
    }

    private void OnClearClick(object? sender, EventArgs eventArgs)
    {
        _octetInputs[_activeOctetIndex].Clear();
        _replaceOctetOnNextDigit = false;
    }

    private void OnPortClick(object? sender, EventArgs eventArgs)
    {
        if (sender is Button { Tag: int port })
        {
            _selectedPort = port;
            UpdateSelections();
        }
    }

    private void OnReadModeClick(object? sender, EventArgs eventArgs)
    {
        if (sender is Button { Tag: RfidReadMode readMode })
        {
            _selectedReadMode = readMode;
            UpdateSelections();
        }
    }

    private void OnApplyClick(object? sender, EventArgs eventArgs)
    {
        // Return validated connection values; the owner persists them and restarts RFID if needed.
        var octets = new int[_octetInputs.Length];
        for (var index = 0; index < _octetInputs.Length; index++)
        {
            if (!int.TryParse(_octetInputs[index].Text, out octets[index]) ||
                octets[index] is < 0 or > 255)
            {
                SelectOctet(index);
                SetValidation("Complete all four IP boxes with values from 0 to 255.", error: true);
                return;
            }
        }

        var host = string.Join('.', octets);
        RequestedRfidBaseUrl = new UriBuilder(_scheme, host, _masterHttpPort)
            .Uri
            .GetLeftPart(UriPartial.Authority);
        RequestedRfidPort = _selectedPort;
        RequestedRfidReadMode = _selectedReadMode;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void OnCancelClick(object? sender, EventArgs eventArgs)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void SelectOctet(int index)
    {
        _activeOctetIndex = Math.Clamp(index, 0, _octetInputs.Length - 1);
        _replaceOctetOnNextDigit = true;
        for (var inputIndex = 0; inputIndex < _octetInputs.Length; inputIndex++)
        {
            _octetInputs[inputIndex].BackColor = inputIndex == _activeOctetIndex
                ? Color.FromArgb(226, 236, 255)
                : Color.White;
        }
    }

    private void UpdateSelections()
    {
        foreach (var button in _portButtons)
        {
            button.Selected = button.Tag is int port && port == _selectedPort;
        }

        _autoReadButton.Selected = _selectedReadMode == RfidReadMode.Auto;
        _commandReadButton.Selected = _selectedReadMode == RfidReadMode.Command;
    }

    private void SetValidation(string message, bool error)
    {
        _validationLabel.Text = message;
        _validationLabel.ForeColor = error ? Red : Color.FromArgb(95, 106, 124);
    }
}
