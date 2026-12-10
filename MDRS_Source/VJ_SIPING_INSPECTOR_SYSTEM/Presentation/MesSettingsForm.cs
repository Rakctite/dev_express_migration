using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

internal sealed class MesSettingsForm : Form
{
    private readonly TextBox _server = new() { MaxLength = 255 };
    private readonly NumericUpDown _port = new() { Minimum = 1, Maximum = 65535 };
    private readonly TextBox _database = new() { MaxLength = 128 };
    private readonly TextBox _userId = new() { MaxLength = 128 };
    private readonly TextBox _password = new() { MaxLength = 128, UseSystemPasswordChar = true };
    private readonly CheckBox _trustCertificate = new() { Name = "_trustCertificate", AutoSize = true, Text = "Trust server certificate" };
    private readonly Label _status = new() { Name = "_status", AutoSize = true };
    private readonly TouchButton _test = new() { Name = "_test", Text = "TEST CONNECTION", AutoSize = true };
    private readonly TouchButton _apply = new() { Name = "_apply", Text = "APPLY", AutoSize = true };
    private bool _checking;

    public MesSettingsForm(MesSettings settings)
    {
        Text = "MDRS DB Server Connection";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = MaximizeBox = false;
        ShowInTaskbar = false;
        AutoScaleMode = AutoScaleMode.Font;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        ClientSize = new Size(570, 375);
        Font = new Font("Segoe UI", 11F);

        _server.Text = settings.Server;
        _port.Value = Math.Clamp(settings.Port, (int)_port.Minimum, (int)_port.Maximum);
        _database.Text = settings.Database;
        _userId.Text = settings.UserId;
        _password.Text = settings.Password;
        _trustCertificate.Checked = settings.TrustServerCertificate;

        var inputs = new TableLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 2,
            MinimumSize = new Size(570, 0)
        };
        inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        AddField(inputs, "SQL server", "_serverLabel", _server, 0);
        AddField(inputs, "Port", "_portLabel", _port, 1);
        AddField(inputs, "Database", "_databaseLabel", _database, 2);
        AddField(inputs, "User ID", "_userIdLabel", _userId, 3);
        AddField(inputs, "Password", "_passwordLabel", _password, 4);
        inputs.Controls.Add(_trustCertificate, 1, 5);
        inputs.Controls.Add(_status, 0, 6);
        inputs.SetColumnSpan(_status, 2);

        var cancel = new TouchButton { Name = "_cancel", Text = "CANCEL", AutoSize = true, DialogResult = DialogResult.Cancel };
        var buttons = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(0, 8, 0, 0)
        };
        foreach (var button in new[] { _apply, cancel, _test })
        {
            button.MinimumSize = new Size(90, 42);
            button.Padding = new Padding(8, 0, 8, 0);
            buttons.Controls.Add(button);
        }
        inputs.Controls.Add(buttons, 0, 7);
        inputs.SetColumnSpan(buttons, 2);
        Controls.Add(inputs);

        AcceptButton = _apply;
        CancelButton = cancel;
        _test.Click += async (_, _) => await CheckConnectionAsync(inputs);
        _apply.Click += (_, _) =>
        {
            if (ReadSettings() is not { } draft) return;
            RequestedSettings = draft;
            DialogResult = DialogResult.OK;
            Close();
        };
        FormClosing += (_, args) => args.Cancel = _checking;
        UiLocalization.Attach(this);
    }

    public MesSettings? RequestedSettings { get; private set; }

    private static void AddField(TableLayoutPanel layout, string caption, string labelName, Control input, int row)
    {
        input.Dock = DockStyle.Fill;
        input.Margin = new Padding(4, 5, 0, 5);
        input.AccessibleName = caption;
        layout.Controls.Add(new Label
        {
            Name = labelName,
            Text = caption,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(74, 96, 128)
        }, 0, row);
        layout.Controls.Add(input, 1, row);
    }

    private MesSettings? ReadSettings()
    {
        if (string.IsNullOrWhiteSpace(_server.Text) || string.IsNullOrWhiteSpace(_database.Text) ||
            string.IsNullOrWhiteSpace(_userId.Text) || string.IsNullOrEmpty(_password.Text))
        {
            ShowStatus("Enter a server, database, user ID, and password.", Color.Firebrick);
            return null;
        }

        return new MesSettings
        {
            Server = _server.Text.Trim(),
            Port = (int)_port.Value,
            Database = _database.Text.Trim(),
            UserId = _userId.Text.Trim(),
            Password = _password.Text,
            TrustServerCertificate = _trustCertificate.Checked
        };
    }

    private async Task CheckConnectionAsync(Control inputs)
    {
        if (_checking || ReadSettings() is not { } draft) return;
        _checking = true;
        inputs.Enabled = false;
        ShowStatus("Checking connection…", Color.DarkGoldenrod);
        try
        {
            await MesDefectStore.CheckConnectionAsync(draft);
            ShowStatus("DB Server connection succeeded.", Color.SeaGreen);
        }
        catch (Exception)
        {
            ShowStatus("DB Server connection failed. Check the connection settings.", Color.Firebrick);
        }
        finally
        {
            inputs.Enabled = true;
            _checking = false;
        }
    }

    private void ShowStatus(string text, Color color)
    {
        _status.Text = text;
        _status.ForeColor = color;
    }
}
