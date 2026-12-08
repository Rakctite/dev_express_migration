using System.ComponentModel;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// Static OPC editor layout. Authentication locking and validation belong in OpcUaTouchSettingsForm.cs.
partial class OpcUaTouchSettingsForm
{
    private IContainer components = null!;
    private TableLayoutPanel _rootLayout = null!;
    private TableLayoutPanel _headerLayout = null!;
    private Label _titleLabel = null!;
    private Label _subtitleLabel = null!;
    private TableLayoutPanel _contentLayout = null!;
    private Panel _ipPanel = null!;
    private TableLayoutPanel _ipPanelLayout = null!;
    private Label _ipTitle = null!;
    private TableLayoutPanel _ipLayout = null!;
    private TextBox _ipOctet1 = null!;
    private TextBox _ipOctet2 = null!;
    private TextBox _ipOctet3 = null!;
    private TextBox _ipOctet4 = null!;
    private Label _dot1 = null!;
    private Label _dot2 = null!;
    private Label _dot3 = null!;
    private Label _standbyIpTitle = null!;
    private TableLayoutPanel _standbyIpLayout = null!;
    private TextBox _standbyIpOctet1 = null!;
    private TextBox _standbyIpOctet2 = null!;
    private TextBox _standbyIpOctet3 = null!;
    private TextBox _standbyIpOctet4 = null!;
    private Label _standbyDot1 = null!;
    private Label _standbyDot2 = null!;
    private Label _standbyDot3 = null!;
    private Label _standbyPortTitle = null!;
    private TextBox _standbyPortInput = null!;
    private Label _validationLabel = null!;
    private TableLayoutPanel _keypadLayout = null!;
    private TouchButton _key1Button = null!;
    private TouchButton _key2Button = null!;
    private TouchButton _key3Button = null!;
    private TouchButton _key4Button = null!;
    private TouchButton _key5Button = null!;
    private TouchButton _key6Button = null!;
    private TouchButton _key7Button = null!;
    private TouchButton _key8Button = null!;
    private TouchButton _key9Button = null!;
    private TouchButton _key0Button = null!;
    private TouchButton _clearButton = null!;
    private TouchButton _backspaceButton = null!;
    private Panel _optionsPanel = null!;
    private TableLayoutPanel _optionsLayout = null!;
    private Label _serverPortTitle = null!;
    private TextBox _serverPortInput = null!;
    private Label _credentialsTitle = null!;
    private TableLayoutPanel _authenticationLayout = null!;
    private TouchButton _anonymousButton = null!;
    private TouchButton _userNamePasswordButton = null!;
    private Label _credentialsStateLabel = null!;
    private TableLayoutPanel _credentialsLayout = null!;
    private Label _userIdLabel = null!;
    private TextBox _userIdInput = null!;
    private Label _passwordLabel = null!;
    private TextBox _passwordInput = null!;
    private TouchButton _showPasswordButton = null!;
    private Label _enabledTitle = null!;
    private TableLayoutPanel _enabledLayout = null!;
    private TouchButton _enabledButton = null!;
    private TouchButton _disabledButton = null!;
    private Label _derivedNodeIdHelp = null!;
    private TableLayoutPanel _footerLayout = null!;
    private TouchButton _cancelButton = null!;
    private TouchButton _resetDefaultsButton = null!;
    private TouchButton _applyButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        ComponentResourceManager resources = new ComponentResourceManager(typeof(OpcUaTouchSettingsForm));
        _rootLayout = new TableLayoutPanel();
        _headerLayout = new TableLayoutPanel();
        _titleLabel = new Label();
        _subtitleLabel = new Label();
        _contentLayout = new TableLayoutPanel();
        _ipPanel = new Panel();
        _ipPanelLayout = new TableLayoutPanel();
        _ipTitle = new Label();
        _ipLayout = new TableLayoutPanel();
        _ipOctet1 = new TextBox();
        _dot1 = new Label();
        _ipOctet2 = new TextBox();
        _dot2 = new Label();
        _ipOctet3 = new TextBox();
        _dot3 = new Label();
        _ipOctet4 = new TextBox();
        _standbyIpTitle = new Label();
        _standbyIpLayout = new TableLayoutPanel();
        _standbyIpOctet1 = new TextBox();
        _standbyIpOctet2 = new TextBox();
        _standbyIpOctet3 = new TextBox();
        _standbyIpOctet4 = new TextBox();
        _standbyDot1 = new Label();
        _standbyDot2 = new Label();
        _standbyDot3 = new Label();
        _standbyPortTitle = new Label();
        _standbyPortInput = new TextBox();
        _validationLabel = new Label();
        _keypadLayout = new TableLayoutPanel();
        _key1Button = new TouchButton();
        _key2Button = new TouchButton();
        _key3Button = new TouchButton();
        _key4Button = new TouchButton();
        _key5Button = new TouchButton();
        _key6Button = new TouchButton();
        _key7Button = new TouchButton();
        _key8Button = new TouchButton();
        _key9Button = new TouchButton();
        _clearButton = new TouchButton();
        _key0Button = new TouchButton();
        _backspaceButton = new TouchButton();
        _optionsPanel = new Panel();
        _optionsLayout = new TableLayoutPanel();
        _serverPortTitle = new Label();
        _serverPortInput = new TextBox();
        _credentialsTitle = new Label();
        _authenticationLayout = new TableLayoutPanel();
        _anonymousButton = new TouchButton();
        _userNamePasswordButton = new TouchButton();
        _credentialsStateLabel = new Label();
        _credentialsLayout = new TableLayoutPanel();
        _userIdLabel = new Label();
        _userIdInput = new TextBox();
        _passwordLabel = new Label();
        _passwordInput = new TextBox();
        _showPasswordButton = new TouchButton();
        _enabledTitle = new Label();
        _enabledLayout = new TableLayoutPanel();
        _enabledButton = new TouchButton();
        _disabledButton = new TouchButton();
        _derivedNodeIdHelp = new Label();
        _footerLayout = new TableLayoutPanel();
        _resetDefaultsButton = new TouchButton();
        _cancelButton = new TouchButton();
        _applyButton = new TouchButton();
        _rootLayout.SuspendLayout();
        _headerLayout.SuspendLayout();
        _contentLayout.SuspendLayout();
        _ipPanel.SuspendLayout();
        _ipPanelLayout.SuspendLayout();
        _ipLayout.SuspendLayout();
        _standbyIpLayout.SuspendLayout();
        _keypadLayout.SuspendLayout();
        _optionsPanel.SuspendLayout();
        _optionsLayout.SuspendLayout();
        _authenticationLayout.SuspendLayout();
        _credentialsLayout.SuspendLayout();
        _enabledLayout.SuspendLayout();
        _footerLayout.SuspendLayout();
        SuspendLayout();
        // 
        // _rootLayout
        // 
        _rootLayout.ColumnCount = 1;
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _rootLayout.Controls.Add(_headerLayout, 0, 0);
        _rootLayout.Controls.Add(_contentLayout, 0, 1);
        _rootLayout.Controls.Add(_footerLayout, 0, 2);
        _rootLayout.Dock = DockStyle.Fill;
        _rootLayout.Location = new Point(0, 0);
        _rootLayout.Name = "_rootLayout";
        _rootLayout.RowCount = 3;
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 73F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        _rootLayout.Size = new Size(900, 653);
        _rootLayout.TabIndex = 0;
        // 
        // _headerLayout
        // 
        _headerLayout.BackColor = Color.FromArgb(24, 34, 57);
        _headerLayout.ColumnCount = 1;
        _headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _headerLayout.Controls.Add(_titleLabel, 0, 0);
        _headerLayout.Controls.Add(_subtitleLabel, 0, 1);
        _headerLayout.Dock = DockStyle.Fill;
        _headerLayout.Location = new Point(3, 3);
        _headerLayout.Name = "_headerLayout";
        _headerLayout.Padding = new Padding(24, 7, 24, 6);
        _headerLayout.RowCount = 2;
        _headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        _headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        _headerLayout.Size = new Size(894, 67);
        _headerLayout.TabIndex = 0;
        // 
        // _titleLabel
        // 
        _titleLabel.Dock = DockStyle.Fill;
        _titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _titleLabel.ForeColor = Color.White;
        _titleLabel.Location = new Point(27, 7);
        _titleLabel.Name = "_titleLabel";
        _titleLabel.Size = new Size(840, 31);
        _titleLabel.TabIndex = 0;
        _titleLabel.Text = "OPC UA SETTINGS";
        _titleLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // _subtitleLabel
        // 
        _subtitleLabel.Dock = DockStyle.Fill;
        _subtitleLabel.Font = new Font("Segoe UI", 9.5F);
        _subtitleLabel.ForeColor = Color.FromArgb(190, 201, 222);
        _subtitleLabel.Location = new Point(27, 38);
        _subtitleLabel.Name = "_subtitleLabel";
        _subtitleLabel.Size = new Size(840, 23);
        _subtitleLabel.TabIndex = 1;
        _subtitleLabel.Text = "Touch-friendly endpoint and connection setup";
        // 
        // _contentLayout
        // 
        _contentLayout.ColumnCount = 2;
        _contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
        _contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
        _contentLayout.Controls.Add(_ipPanel, 0, 0);
        _contentLayout.Controls.Add(_optionsPanel, 1, 0);
        _contentLayout.Dock = DockStyle.Fill;
        _contentLayout.Location = new Point(3, 76);
        _contentLayout.Name = "_contentLayout";
        _contentLayout.Padding = new Padding(16, 15, 16, 9);
        _contentLayout.RowCount = 1;
        _contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _contentLayout.Size = new Size(894, 496);
        _contentLayout.TabIndex = 1;
        // 
        // _ipPanel
        // 
        _ipPanel.BackColor = Color.FromArgb(203, 211, 224);
        _ipPanel.Controls.Add(_ipPanelLayout);
        _ipPanel.Dock = DockStyle.Fill;
        _ipPanel.Location = new Point(16, 15);
        _ipPanel.Margin = new Padding(0, 0, 8, 0);
        _ipPanel.Name = "_ipPanel";
        _ipPanel.Padding = new Padding(1);
        _ipPanel.Size = new Size(405, 472);
        _ipPanel.TabIndex = 0;
        // 
        // _ipPanelLayout
        // 
        _ipPanelLayout.BackColor = Color.White;
        _ipPanelLayout.ColumnCount = 1;
        _ipPanelLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _ipPanelLayout.Controls.Add(_ipTitle, 0, 0);
        _ipPanelLayout.Controls.Add(_ipLayout, 0, 1);
        _ipPanelLayout.Controls.Add(_standbyIpTitle, 0, 2);
        _ipPanelLayout.Controls.Add(_standbyIpLayout, 0, 3);
        _ipPanelLayout.Controls.Add(_validationLabel, 0, 4);
        _ipPanelLayout.Controls.Add(_keypadLayout, 0, 5);
        _ipPanelLayout.Dock = DockStyle.Fill;
        _ipPanelLayout.Location = new Point(1, 1);
        _ipPanelLayout.Name = "_ipPanelLayout";
        _ipPanelLayout.RowCount = 6;
        // Match the first four rows in _optionsLayout so each server IP and port share a baseline.
        _ipPanelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        _ipPanelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        _ipPanelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        _ipPanelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        _ipPanelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
        _ipPanelLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _ipPanelLayout.Size = new Size(403, 470);
        _ipPanelLayout.TabIndex = 0;
        // 
        // _ipTitle
        // 
        _ipTitle.BackColor = Color.FromArgb(74, 96, 128);
        _ipTitle.Dock = DockStyle.Fill;
        _ipTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _ipTitle.ForeColor = Color.White;
        _ipTitle.Location = new Point(0, 0);
        _ipTitle.Margin = new Padding(0);
        _ipTitle.Name = "_ipTitle";
        _ipTitle.Padding = new Padding(14, 0, 0, 0);
        _ipTitle.Size = new Size(403, 41);
        _ipTitle.TabIndex = 0;
        _ipTitle.Text = "ACTIVE SERVER IP";
        _ipTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _ipLayout
        // 
        _ipLayout.ColumnCount = 7;
        _ipLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _ipLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
        _ipLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _ipLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
        _ipLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _ipLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
        _ipLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _ipLayout.Controls.Add(_ipOctet1, 0, 0);
        _ipLayout.Controls.Add(_dot1, 1, 0);
        _ipLayout.Controls.Add(_ipOctet2, 2, 0);
        _ipLayout.Controls.Add(_dot2, 3, 0);
        _ipLayout.Controls.Add(_ipOctet3, 4, 0);
        _ipLayout.Controls.Add(_dot3, 5, 0);
        _ipLayout.Controls.Add(_ipOctet4, 6, 0);
        _ipLayout.Dock = DockStyle.Fill;
        _ipLayout.Location = new Point(3, 44);
        _ipLayout.Name = "_ipLayout";
        _ipLayout.Padding = new Padding(10, 6, 10, 4);
        _ipLayout.RowCount = 1;
        _ipLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _ipLayout.Size = new Size(397, 63);
        _ipLayout.TabIndex = 1;
        // 
        // _ipOctet1
        // 
        _ipOctet1.AccessibleName = "OPC UA IP octet 1";
        _ipOctet1.BackColor = Color.White;
        _ipOctet1.BorderStyle = BorderStyle.FixedSingle;
        _ipOctet1.Dock = DockStyle.Fill;
        _ipOctet1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _ipOctet1.Location = new Point(12, 10);
        _ipOctet1.Margin = new Padding(2, 4, 2, 4);
        _ipOctet1.Name = "_ipOctet1";
        _ipOctet1.ReadOnly = true;
        _ipOctet1.ShortcutsEnabled = false;
        _ipOctet1.Size = new Size(76, 43);
        _ipOctet1.TabIndex = 0;
        _ipOctet1.Text = "192";
        _ipOctet1.TextAlign = HorizontalAlignment.Center;
        _ipOctet1.Click += OnOctetClick;
        // 
        // _dot1
        // 
        _dot1.Dock = DockStyle.Fill;
        _dot1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _dot1.ForeColor = Color.FromArgb(74, 96, 128);
        _dot1.Location = new Point(93, 6);
        _dot1.Name = "_dot1";
        _dot1.Size = new Size(12, 53);
        _dot1.TabIndex = 1;
        _dot1.Text = ".";
        _dot1.TextAlign = ContentAlignment.BottomCenter;
        // 
        // _ipOctet2
        // 
        _ipOctet2.AccessibleName = "OPC UA IP octet 2";
        _ipOctet2.BackColor = Color.White;
        _ipOctet2.BorderStyle = BorderStyle.FixedSingle;
        _ipOctet2.Dock = DockStyle.Fill;
        _ipOctet2.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _ipOctet2.Location = new Point(110, 10);
        _ipOctet2.Margin = new Padding(2, 4, 2, 4);
        _ipOctet2.Name = "_ipOctet2";
        _ipOctet2.ReadOnly = true;
        _ipOctet2.ShortcutsEnabled = false;
        _ipOctet2.Size = new Size(76, 43);
        _ipOctet2.TabIndex = 2;
        _ipOctet2.Text = "168";
        _ipOctet2.TextAlign = HorizontalAlignment.Center;
        _ipOctet2.Click += OnOctetClick;
        // 
        // _dot2
        // 
        _dot2.Dock = DockStyle.Fill;
        _dot2.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _dot2.ForeColor = Color.FromArgb(74, 96, 128);
        _dot2.Location = new Point(191, 6);
        _dot2.Name = "_dot2";
        _dot2.Size = new Size(12, 53);
        _dot2.TabIndex = 3;
        _dot2.Text = ".";
        _dot2.TextAlign = ContentAlignment.BottomCenter;
        // 
        // _ipOctet3
        // 
        _ipOctet3.AccessibleName = "OPC UA IP octet 3";
        _ipOctet3.BackColor = Color.White;
        _ipOctet3.BorderStyle = BorderStyle.FixedSingle;
        _ipOctet3.Dock = DockStyle.Fill;
        _ipOctet3.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _ipOctet3.Location = new Point(208, 10);
        _ipOctet3.Margin = new Padding(2, 4, 2, 4);
        _ipOctet3.Name = "_ipOctet3";
        _ipOctet3.ReadOnly = true;
        _ipOctet3.ShortcutsEnabled = false;
        _ipOctet3.Size = new Size(76, 43);
        _ipOctet3.TabIndex = 4;
        _ipOctet3.Text = "100";
        _ipOctet3.TextAlign = HorizontalAlignment.Center;
        _ipOctet3.Click += OnOctetClick;
        // 
        // _dot3
        // 
        _dot3.Dock = DockStyle.Fill;
        _dot3.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _dot3.ForeColor = Color.FromArgb(74, 96, 128);
        _dot3.Location = new Point(289, 6);
        _dot3.Name = "_dot3";
        _dot3.Size = new Size(12, 53);
        _dot3.TabIndex = 5;
        _dot3.Text = ".";
        _dot3.TextAlign = ContentAlignment.BottomCenter;
        // 
        // _ipOctet4
        // 
        _ipOctet4.AccessibleName = "OPC UA IP octet 4";
        _ipOctet4.BackColor = Color.White;
        _ipOctet4.BorderStyle = BorderStyle.FixedSingle;
        _ipOctet4.Dock = DockStyle.Fill;
        _ipOctet4.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _ipOctet4.Location = new Point(306, 10);
        _ipOctet4.Margin = new Padding(2, 4, 2, 4);
        _ipOctet4.Name = "_ipOctet4";
        _ipOctet4.ReadOnly = true;
        _ipOctet4.ShortcutsEnabled = false;
        _ipOctet4.Size = new Size(79, 43);
        _ipOctet4.TabIndex = 6;
        _ipOctet4.Text = "6";
        _ipOctet4.TextAlign = HorizontalAlignment.Center;
        _ipOctet4.Click += OnOctetClick;
        // 
        // _validationLabel
        // 
        _validationLabel.AccessibleName = "OPC UA touch validation";
        _validationLabel.Dock = DockStyle.Fill;
        _validationLabel.Font = new Font("Segoe UI", 9F);
        _validationLabel.ForeColor = Color.FromArgb(95, 106, 124);
        _validationLabel.Location = new Point(3, 110);
        _validationLabel.Name = "_validationLabel";
        _validationLabel.Padding = new Padding(12, 0, 12, 0);
        _validationLabel.Size = new Size(397, 39);
        _validationLabel.TabIndex = 2;
        _validationLabel.Text = "";
        _validationLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _keypadLayout
        // 
        _keypadLayout.ColumnCount = 3;
        _keypadLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        _keypadLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334F));
        _keypadLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        _keypadLayout.Controls.Add(_key1Button, 0, 0);
        _keypadLayout.Controls.Add(_key2Button, 1, 0);
        _keypadLayout.Controls.Add(_key3Button, 2, 0);
        _keypadLayout.Controls.Add(_key4Button, 0, 1);
        _keypadLayout.Controls.Add(_key5Button, 1, 1);
        _keypadLayout.Controls.Add(_key6Button, 2, 1);
        _keypadLayout.Controls.Add(_key7Button, 0, 2);
        _keypadLayout.Controls.Add(_key8Button, 1, 2);
        _keypadLayout.Controls.Add(_key9Button, 2, 2);
        _keypadLayout.Controls.Add(_clearButton, 0, 3);
        _keypadLayout.Controls.Add(_key0Button, 1, 3);
        _keypadLayout.Controls.Add(_backspaceButton, 2, 3);
        _keypadLayout.Dock = DockStyle.Fill;
        _keypadLayout.Location = new Point(3, 152);
        _keypadLayout.Name = "_keypadLayout";
        _keypadLayout.Padding = new Padding(8, 4, 8, 7);
        _keypadLayout.RowCount = 4;
        _keypadLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _keypadLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _keypadLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _keypadLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _keypadLayout.Size = new Size(397, 315);
        _keypadLayout.TabIndex = 3;
        // 
        // _key1Button
        // 
        _key1Button.AccessibleName = "OPC UA keypad 1";
        _key1Button.BackColor = Color.White;
        _key1Button.Dock = DockStyle.Fill;
        _key1Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key1Button.FlatStyle = FlatStyle.Flat;
        _key1Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key1Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key1Button.Location = new Point(12, 8);
        _key1Button.Margin = new Padding(4);
        _key1Button.Name = "_key1Button";
        _key1Button.Required = false;
        _key1Button.Selected = false;
        _key1Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key1Button.Size = new Size(118, 68);
        _key1Button.TabIndex = 0;
        _key1Button.Tag = 1;
        _key1Button.Text = "1";
        _key1Button.UseVisualStyleBackColor = false;
        _key1Button.Click += OnDigitClick;
        // 
        // _key2Button
        // 
        _key2Button.AccessibleName = "OPC UA keypad 2";
        _key2Button.BackColor = Color.White;
        _key2Button.Dock = DockStyle.Fill;
        _key2Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key2Button.FlatStyle = FlatStyle.Flat;
        _key2Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key2Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key2Button.Location = new Point(138, 8);
        _key2Button.Margin = new Padding(4);
        _key2Button.Name = "_key2Button";
        _key2Button.Required = false;
        _key2Button.Selected = false;
        _key2Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key2Button.Size = new Size(119, 68);
        _key2Button.TabIndex = 1;
        _key2Button.Tag = 2;
        _key2Button.Text = "2";
        _key2Button.UseVisualStyleBackColor = false;
        _key2Button.Click += OnDigitClick;
        // 
        // _key3Button
        // 
        _key3Button.AccessibleName = "OPC UA keypad 3";
        _key3Button.BackColor = Color.White;
        _key3Button.Dock = DockStyle.Fill;
        _key3Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key3Button.FlatStyle = FlatStyle.Flat;
        _key3Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key3Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key3Button.Location = new Point(265, 8);
        _key3Button.Margin = new Padding(4);
        _key3Button.Name = "_key3Button";
        _key3Button.Required = false;
        _key3Button.Selected = false;
        _key3Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key3Button.Size = new Size(120, 68);
        _key3Button.TabIndex = 2;
        _key3Button.Tag = 3;
        _key3Button.Text = "3";
        _key3Button.UseVisualStyleBackColor = false;
        _key3Button.Click += OnDigitClick;
        // 
        // _key4Button
        // 
        _key4Button.AccessibleName = "OPC UA keypad 4";
        _key4Button.BackColor = Color.White;
        _key4Button.Dock = DockStyle.Fill;
        _key4Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key4Button.FlatStyle = FlatStyle.Flat;
        _key4Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key4Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key4Button.Location = new Point(12, 84);
        _key4Button.Margin = new Padding(4);
        _key4Button.Name = "_key4Button";
        _key4Button.Required = false;
        _key4Button.Selected = false;
        _key4Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key4Button.Size = new Size(118, 68);
        _key4Button.TabIndex = 3;
        _key4Button.Tag = 4;
        _key4Button.Text = "4";
        _key4Button.UseVisualStyleBackColor = false;
        _key4Button.Click += OnDigitClick;
        // 
        // _key5Button
        // 
        _key5Button.AccessibleName = "OPC UA keypad 5";
        _key5Button.BackColor = Color.White;
        _key5Button.Dock = DockStyle.Fill;
        _key5Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key5Button.FlatStyle = FlatStyle.Flat;
        _key5Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key5Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key5Button.Location = new Point(138, 84);
        _key5Button.Margin = new Padding(4);
        _key5Button.Name = "_key5Button";
        _key5Button.Required = false;
        _key5Button.Selected = false;
        _key5Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key5Button.Size = new Size(119, 68);
        _key5Button.TabIndex = 4;
        _key5Button.Tag = 5;
        _key5Button.Text = "5";
        _key5Button.UseVisualStyleBackColor = false;
        _key5Button.Click += OnDigitClick;
        // 
        // _key6Button
        // 
        _key6Button.AccessibleName = "OPC UA keypad 6";
        _key6Button.BackColor = Color.White;
        _key6Button.Dock = DockStyle.Fill;
        _key6Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key6Button.FlatStyle = FlatStyle.Flat;
        _key6Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key6Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key6Button.Location = new Point(265, 84);
        _key6Button.Margin = new Padding(4);
        _key6Button.Name = "_key6Button";
        _key6Button.Required = false;
        _key6Button.Selected = false;
        _key6Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key6Button.Size = new Size(120, 68);
        _key6Button.TabIndex = 5;
        _key6Button.Tag = 6;
        _key6Button.Text = "6";
        _key6Button.UseVisualStyleBackColor = false;
        _key6Button.Click += OnDigitClick;
        // 
        // _key7Button
        // 
        _key7Button.AccessibleName = "OPC UA keypad 7";
        _key7Button.BackColor = Color.White;
        _key7Button.Dock = DockStyle.Fill;
        _key7Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key7Button.FlatStyle = FlatStyle.Flat;
        _key7Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key7Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key7Button.Location = new Point(12, 160);
        _key7Button.Margin = new Padding(4);
        _key7Button.Name = "_key7Button";
        _key7Button.Required = false;
        _key7Button.Selected = false;
        _key7Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key7Button.Size = new Size(118, 68);
        _key7Button.TabIndex = 6;
        _key7Button.Tag = 7;
        _key7Button.Text = "7";
        _key7Button.UseVisualStyleBackColor = false;
        _key7Button.Click += OnDigitClick;
        // 
        // _key8Button
        // 
        _key8Button.AccessibleName = "OPC UA keypad 8";
        _key8Button.BackColor = Color.White;
        _key8Button.Dock = DockStyle.Fill;
        _key8Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key8Button.FlatStyle = FlatStyle.Flat;
        _key8Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key8Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key8Button.Location = new Point(138, 160);
        _key8Button.Margin = new Padding(4);
        _key8Button.Name = "_key8Button";
        _key8Button.Required = false;
        _key8Button.Selected = false;
        _key8Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key8Button.Size = new Size(119, 68);
        _key8Button.TabIndex = 7;
        _key8Button.Tag = 8;
        _key8Button.Text = "8";
        _key8Button.UseVisualStyleBackColor = false;
        _key8Button.Click += OnDigitClick;
        // 
        // _key9Button
        // 
        _key9Button.AccessibleName = "OPC UA keypad 9";
        _key9Button.BackColor = Color.White;
        _key9Button.Dock = DockStyle.Fill;
        _key9Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key9Button.FlatStyle = FlatStyle.Flat;
        _key9Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key9Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key9Button.Location = new Point(265, 160);
        _key9Button.Margin = new Padding(4);
        _key9Button.Name = "_key9Button";
        _key9Button.Required = false;
        _key9Button.Selected = false;
        _key9Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key9Button.Size = new Size(120, 68);
        _key9Button.TabIndex = 8;
        _key9Button.Tag = 9;
        _key9Button.Text = "9";
        _key9Button.UseVisualStyleBackColor = false;
        _key9Button.Click += OnDigitClick;
        // 
        // _clearButton
        // 
        _clearButton.AccessibleName = "OPC UA keypad CLEAR";
        _clearButton.BackColor = Color.White;
        _clearButton.Dock = DockStyle.Fill;
        _clearButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _clearButton.FlatStyle = FlatStyle.Flat;
        _clearButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _clearButton.ForeColor = Color.FromArgb(29, 39, 58);
        _clearButton.Location = new Point(12, 236);
        _clearButton.Margin = new Padding(4);
        _clearButton.Name = "_clearButton";
        _clearButton.Required = false;
        _clearButton.Selected = false;
        _clearButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _clearButton.Size = new Size(118, 68);
        _clearButton.TabIndex = 9;
        _clearButton.Text = "CLEAR";
        _clearButton.UseVisualStyleBackColor = false;
        _clearButton.Click += OnClearClick;
        // 
        // _key0Button
        // 
        _key0Button.AccessibleName = "OPC UA keypad 0";
        _key0Button.BackColor = Color.White;
        _key0Button.Dock = DockStyle.Fill;
        _key0Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key0Button.FlatStyle = FlatStyle.Flat;
        _key0Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key0Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key0Button.Location = new Point(138, 236);
        _key0Button.Margin = new Padding(4);
        _key0Button.Name = "_key0Button";
        _key0Button.Required = false;
        _key0Button.Selected = false;
        _key0Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key0Button.Size = new Size(119, 68);
        _key0Button.TabIndex = 10;
        _key0Button.Tag = 0;
        _key0Button.Text = "0";
        _key0Button.UseVisualStyleBackColor = false;
        _key0Button.Click += OnDigitClick;
        // 
        // _backspaceButton
        // 
        _backspaceButton.AccessibleName = "OPC UA keypad BACK";
        _backspaceButton.BackColor = Color.White;
        _backspaceButton.Dock = DockStyle.Fill;
        _backspaceButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _backspaceButton.FlatStyle = FlatStyle.Flat;
        _backspaceButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _backspaceButton.ForeColor = Color.FromArgb(29, 39, 58);
        _backspaceButton.Location = new Point(265, 236);
        _backspaceButton.Margin = new Padding(4);
        _backspaceButton.Name = "_backspaceButton";
        _backspaceButton.Required = false;
        _backspaceButton.Selected = false;
        _backspaceButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _backspaceButton.Size = new Size(120, 68);
        _backspaceButton.TabIndex = 11;
        _backspaceButton.Text = "BACK";
        _backspaceButton.UseVisualStyleBackColor = false;
        _backspaceButton.Click += OnBackspaceClick;
        // 
        // _optionsPanel
        // 
        _optionsPanel.BackColor = Color.FromArgb(203, 211, 224);
        _optionsPanel.Controls.Add(_optionsLayout);
        _optionsPanel.Dock = DockStyle.Fill;
        _optionsPanel.Location = new Point(437, 15);
        _optionsPanel.Margin = new Padding(8, 0, 0, 0);
        _optionsPanel.Name = "_optionsPanel";
        _optionsPanel.Padding = new Padding(1);
        _optionsPanel.Size = new Size(441, 472);
        _optionsPanel.TabIndex = 1;
        // 
        // _optionsLayout
        // 
        _optionsLayout.BackColor = Color.White;
        _optionsLayout.ColumnCount = 1;
        _optionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _optionsLayout.Controls.Add(_serverPortTitle, 0, 0);
        _optionsLayout.Controls.Add(_serverPortInput, 0, 1);
        _optionsLayout.Controls.Add(_standbyPortTitle, 0, 2);
        _optionsLayout.Controls.Add(_standbyPortInput, 0, 3);
        _optionsLayout.Controls.Add(_credentialsTitle, 0, 4);
        _optionsLayout.Controls.Add(_authenticationLayout, 0, 5);
        _optionsLayout.Controls.Add(_credentialsStateLabel, 0, 6);
        _optionsLayout.Controls.Add(_credentialsLayout, 0, 7);
        _optionsLayout.Controls.Add(_enabledTitle, 0, 8);
        _optionsLayout.Controls.Add(_enabledLayout, 0, 9);
        _optionsLayout.Controls.Add(_derivedNodeIdHelp, 0, 10);
        _optionsLayout.Dock = DockStyle.Fill;
        _optionsLayout.Location = new Point(1, 1);
        _optionsLayout.Name = "_optionsLayout";
        _optionsLayout.RowCount = 11;
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 101F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _optionsLayout.Size = new Size(439, 470);
        _optionsLayout.TabIndex = 0;
        // 
        // _serverPortTitle
        // 
        _serverPortTitle.BackColor = Color.FromArgb(74, 96, 128);
        _serverPortTitle.Dock = DockStyle.Fill;
        _serverPortTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _serverPortTitle.ForeColor = Color.White;
        _serverPortTitle.Location = new Point(0, 0);
        _serverPortTitle.Margin = new Padding(0);
        _serverPortTitle.Name = "_serverPortTitle";
        _serverPortTitle.Padding = new Padding(14, 0, 0, 0);
        _serverPortTitle.Size = new Size(439, 35);
        _serverPortTitle.TabIndex = 0;
        _serverPortTitle.Text = "ACTIVE TCP PORT  ·  1-65535";
        _serverPortTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _serverPortInput
        // 
        _serverPortInput.AccessibleName = "OPC UA server port input";
        _serverPortInput.BackColor = Color.White;
        _serverPortInput.BorderStyle = BorderStyle.FixedSingle;
        _serverPortInput.Dock = DockStyle.Fill;
        _serverPortInput.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _serverPortInput.Location = new Point(80, 44);
        _serverPortInput.Margin = new Padding(15, 13, 15, 8);
        _serverPortInput.Name = "_serverPortInput";
        _serverPortInput.ReadOnly = true;
        _serverPortInput.ShortcutsEnabled = false;
        _serverPortInput.Size = new Size(279, 45);
        _serverPortInput.TabIndex = 1;
        _serverPortInput.Text = "49320";
        _serverPortInput.TextAlign = HorizontalAlignment.Center;
        _serverPortInput.Click += OnServerPortClick;
        // 
        // _credentialsTitle
        // 
        _credentialsTitle.BackColor = Color.FromArgb(74, 96, 128);
        _credentialsTitle.Dock = DockStyle.Fill;
        _credentialsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _credentialsTitle.ForeColor = Color.White;
        _credentialsTitle.Location = new Point(0, 89);
        _credentialsTitle.Margin = new Padding(0);
        _credentialsTitle.Name = "_credentialsTitle";
        _credentialsTitle.Padding = new Padding(14, 0, 0, 0);
        _credentialsTitle.Size = new Size(439, 35);
        _credentialsTitle.TabIndex = 2;
        _credentialsTitle.Text = "AUTHENTICATION";
        _credentialsTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _authenticationLayout
        // 
        _authenticationLayout.ColumnCount = 2;
        _authenticationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
        _authenticationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
        _authenticationLayout.Controls.Add(_anonymousButton, 0, 0);
        _authenticationLayout.Controls.Add(_userNamePasswordButton, 1, 0);
        _authenticationLayout.Dock = DockStyle.Fill;
        _authenticationLayout.Location = new Point(3, 127);
        _authenticationLayout.Name = "_authenticationLayout";
        _authenticationLayout.Padding = new Padding(10, 6, 10, 6);
        _authenticationLayout.RowCount = 1;
        _authenticationLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _authenticationLayout.Size = new Size(433, 56);
        _authenticationLayout.TabIndex = 3;
        // 
        // _anonymousButton
        // 
        _anonymousButton.AccessibleName = "OPC UA authentication ANONYMOUS";
        _anonymousButton.BackColor = Color.FromArgb(44, 107, 237);
        _anonymousButton.Dock = DockStyle.Fill;
        _anonymousButton.FlatAppearance.BorderColor = Color.FromArgb(44, 107, 237);
        _anonymousButton.FlatStyle = FlatStyle.Flat;
        _anonymousButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _anonymousButton.ForeColor = Color.White;
        _anonymousButton.Location = new Point(14, 10);
        _anonymousButton.Margin = new Padding(4);
        _anonymousButton.Name = "_anonymousButton";
        _anonymousButton.Required = false;
        _anonymousButton.Selected = true;
        _anonymousButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _anonymousButton.Size = new Size(173, 36);
        _anonymousButton.TabIndex = 0;
        _anonymousButton.Tag = OpcUaAuthenticationMode.Anonymous;
        _anonymousButton.Text = "ANONYMOUS";
        _anonymousButton.UseVisualStyleBackColor = false;
        _anonymousButton.Click += OnAuthenticationClick;
        // 
        // _userNamePasswordButton
        // 
        _userNamePasswordButton.AccessibleName = "OPC UA authentication ID PASSWORD";
        _userNamePasswordButton.BackColor = Color.White;
        _userNamePasswordButton.Dock = DockStyle.Fill;
        _userNamePasswordButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _userNamePasswordButton.FlatStyle = FlatStyle.Flat;
        _userNamePasswordButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _userNamePasswordButton.ForeColor = Color.FromArgb(29, 39, 58);
        _userNamePasswordButton.Location = new Point(195, 10);
        _userNamePasswordButton.Margin = new Padding(4);
        _userNamePasswordButton.Name = "_userNamePasswordButton";
        _userNamePasswordButton.Required = false;
        _userNamePasswordButton.Selected = false;
        _userNamePasswordButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _userNamePasswordButton.Size = new Size(224, 36);
        _userNamePasswordButton.TabIndex = 1;
        _userNamePasswordButton.Tag = OpcUaAuthenticationMode.UserNamePassword;
        _userNamePasswordButton.Text = "ID / PASSWORD";
        _userNamePasswordButton.UseVisualStyleBackColor = false;
        _userNamePasswordButton.Click += OnAuthenticationClick;
        // 
        // _credentialsStateLabel
        // 
        _credentialsStateLabel.AccessibleName = "OPC UA credential input status";
        _credentialsStateLabel.BackColor = Color.FromArgb(105, 116, 131);
        _credentialsStateLabel.Dock = DockStyle.Fill;
        _credentialsStateLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _credentialsStateLabel.ForeColor = Color.White;
        _credentialsStateLabel.Location = new Point(14, 186);
        _credentialsStateLabel.Margin = new Padding(14, 0, 14, 0);
        _credentialsStateLabel.Name = "_credentialsStateLabel";
        _credentialsStateLabel.Padding = new Padding(8, 0, 0, 0);
        _credentialsStateLabel.Size = new Size(411, 30);
        _credentialsStateLabel.TabIndex = 4;
        _credentialsStateLabel.Text = "LOCKED  ·  ANONYMOUS / NO LOGIN REQUIRED";
        _credentialsStateLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _credentialsLayout
        // 
        _credentialsLayout.BackColor = Color.FromArgb(234, 237, 242);
        _credentialsLayout.ColumnCount = 3;
        _credentialsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
        _credentialsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _credentialsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        _credentialsLayout.Controls.Add(_userIdLabel, 0, 0);
        _credentialsLayout.Controls.Add(_userIdInput, 1, 0);
        _credentialsLayout.Controls.Add(_passwordLabel, 0, 1);
        _credentialsLayout.Controls.Add(_passwordInput, 1, 1);
        _credentialsLayout.Controls.Add(_showPasswordButton, 2, 1);
        _credentialsLayout.Dock = DockStyle.Fill;
        _credentialsLayout.Location = new Point(3, 219);
        _credentialsLayout.Name = "_credentialsLayout";
        _credentialsLayout.Padding = new Padding(10, 6, 10, 6);
        _credentialsLayout.RowCount = 2;
        _credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        _credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        _credentialsLayout.Size = new Size(433, 95);
        _credentialsLayout.TabIndex = 5;
        // 
        // _userIdLabel
        // 
        _userIdLabel.Dock = DockStyle.Fill;
        _userIdLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _userIdLabel.ForeColor = Color.FromArgb(74, 96, 128);
        _userIdLabel.Location = new Point(12, 8);
        _userIdLabel.Margin = new Padding(2);
        _userIdLabel.Name = "_userIdLabel";
        _userIdLabel.Size = new Size(84, 37);
        _userIdLabel.TabIndex = 0;
        _userIdLabel.Text = "LOGIN ID";
        _userIdLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _userIdInput
        // 
        _userIdInput.AccessibleName = "OPC UA login ID input";
        _userIdInput.BackColor = Color.FromArgb(214, 219, 227);
        _userIdInput.BorderStyle = BorderStyle.FixedSingle;
        _credentialsLayout.SetColumnSpan(_userIdInput, 2);
        _userIdInput.Dock = DockStyle.Fill;
        _userIdInput.Enabled = false;
        _userIdInput.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _userIdInput.Location = new Point(102, 10);
        _userIdInput.Margin = new Padding(4);
        _userIdInput.MaxLength = 128;
        _userIdInput.Name = "_userIdInput";
        _userIdInput.ReadOnly = true;
        _userIdInput.ShortcutsEnabled = false;
        _userIdInput.Size = new Size(317, 32);
        _userIdInput.TabIndex = 1;
        _userIdInput.TabStop = false;
        _userIdInput.Click += OnUserIdClick;
        // 
        // _passwordLabel
        // 
        _passwordLabel.Dock = DockStyle.Fill;
        _passwordLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _passwordLabel.ForeColor = Color.FromArgb(74, 96, 128);
        _passwordLabel.Location = new Point(12, 49);
        _passwordLabel.Margin = new Padding(2);
        _passwordLabel.Name = "_passwordLabel";
        _passwordLabel.Size = new Size(84, 38);
        _passwordLabel.TabIndex = 2;
        _passwordLabel.Text = "PASSWORD";
        _passwordLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _passwordInput
        // 
        _passwordInput.AccessibleName = "OPC UA password input";
        _passwordInput.BackColor = Color.FromArgb(214, 219, 227);
        _passwordInput.BorderStyle = BorderStyle.FixedSingle;
        _passwordInput.Dock = DockStyle.Fill;
        _passwordInput.Enabled = false;
        _passwordInput.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _passwordInput.Location = new Point(102, 51);
        _passwordInput.Margin = new Padding(4);
        _passwordInput.MaxLength = 128;
        _passwordInput.Name = "_passwordInput";
        _passwordInput.ReadOnly = true;
        _passwordInput.ShortcutsEnabled = false;
        _passwordInput.Size = new Size(241, 32);
        _passwordInput.TabIndex = 3;
        _passwordInput.TabStop = false;
        _passwordInput.UseSystemPasswordChar = true;
        _passwordInput.Click += OnPasswordClick;
        // 
        // _showPasswordButton
        // 
        _showPasswordButton.AccessibleName = "OPC UA password SHOW button";
        _showPasswordButton.BackColor = Color.White;
        _showPasswordButton.Dock = DockStyle.Fill;
        _showPasswordButton.Enabled = false;
        _showPasswordButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _showPasswordButton.FlatStyle = FlatStyle.Flat;
        _showPasswordButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        _showPasswordButton.ForeColor = Color.FromArgb(29, 39, 58);
        _showPasswordButton.Location = new Point(351, 51);
        _showPasswordButton.Margin = new Padding(4);
        _showPasswordButton.Name = "_showPasswordButton";
        _showPasswordButton.Required = false;
        _showPasswordButton.Selected = false;
        _showPasswordButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _showPasswordButton.Size = new Size(68, 34);
        _showPasswordButton.TabIndex = 4;
        _showPasswordButton.TabStop = false;
        _showPasswordButton.Text = "LOCKED";
        _showPasswordButton.UseVisualStyleBackColor = false;
        _showPasswordButton.Click += OnShowPasswordClick;
        // 
        // _enabledTitle
        // 
        _enabledTitle.BackColor = Color.FromArgb(74, 96, 128);
        _enabledTitle.Dock = DockStyle.Fill;
        _enabledTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _enabledTitle.ForeColor = Color.White;
        _enabledTitle.Location = new Point(0, 317);
        _enabledTitle.Margin = new Padding(0);
        _enabledTitle.Name = "_enabledTitle";
        _enabledTitle.Padding = new Padding(14, 0, 0, 0);
        _enabledTitle.Size = new Size(439, 35);
        _enabledTitle.TabIndex = 6;
        _enabledTitle.Text = "OPC UA CONNECTION";
        _enabledTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _enabledLayout
        // 
        _enabledLayout.ColumnCount = 2;
        _enabledLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _enabledLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _enabledLayout.Controls.Add(_enabledButton, 0, 0);
        _enabledLayout.Controls.Add(_disabledButton, 1, 0);
        _enabledLayout.Dock = DockStyle.Fill;
        _enabledLayout.Location = new Point(3, 355);
        _enabledLayout.Name = "_enabledLayout";
        _enabledLayout.Padding = new Padding(10, 7, 10, 8);
        _enabledLayout.RowCount = 1;
        _enabledLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _enabledLayout.Size = new Size(433, 57);
        _enabledLayout.TabIndex = 7;
        // 
        // _enabledButton
        // 
        _enabledButton.AccessibleName = "OPC UA ENABLED";
        _enabledButton.BackColor = Color.White;
        _enabledButton.Dock = DockStyle.Fill;
        _enabledButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _enabledButton.FlatStyle = FlatStyle.Flat;
        _enabledButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _enabledButton.ForeColor = Color.FromArgb(29, 39, 58);
        _enabledButton.Location = new Point(14, 11);
        _enabledButton.Margin = new Padding(4);
        _enabledButton.Name = "_enabledButton";
        _enabledButton.Required = false;
        _enabledButton.Selected = true;
        _enabledButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _enabledButton.Size = new Size(198, 34);
        _enabledButton.TabIndex = 0;
        _enabledButton.Tag = true;
        _enabledButton.Text = "ENABLED";
        _enabledButton.UseVisualStyleBackColor = false;
        _enabledButton.Click += OnEnabledClick;
        // 
        // _disabledButton
        // 
        _disabledButton.AccessibleName = "OPC UA DISABLED";
        _disabledButton.BackColor = Color.White;
        _disabledButton.Dock = DockStyle.Fill;
        _disabledButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _disabledButton.FlatStyle = FlatStyle.Flat;
        _disabledButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _disabledButton.ForeColor = Color.FromArgb(29, 39, 58);
        _disabledButton.Location = new Point(220, 11);
        _disabledButton.Margin = new Padding(4);
        _disabledButton.Name = "_disabledButton";
        _disabledButton.Required = false;
        _disabledButton.Selected = false;
        _disabledButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _disabledButton.Size = new Size(199, 34);
        _disabledButton.TabIndex = 1;
        _disabledButton.Tag = false;
        _disabledButton.Text = "DISABLED";
        _disabledButton.UseVisualStyleBackColor = false;
        _disabledButton.Click += OnEnabledClick;
        // 
        // _derivedNodeIdHelp
        // 
        _derivedNodeIdHelp.AccessibleName = "OPC UA derived Node ID help";
        _derivedNodeIdHelp.Dock = DockStyle.Fill;
        _derivedNodeIdHelp.Font = new Font("Segoe UI", 10F);
        _derivedNodeIdHelp.ForeColor = Color.FromArgb(74, 96, 128);
        _derivedNodeIdHelp.Location = new Point(3, 415);
        _derivedNodeIdHelp.Name = "_derivedNodeIdHelp";
        _derivedNodeIdHelp.Padding = new Padding(18, 6, 18, 4);
        _derivedNodeIdHelp.Size = new Size(433, 55);
        _derivedNodeIdHelp.TabIndex = 8;
        _derivedNodeIdHelp.Text = "Node ID is generated from LINE + MACHINE + ROBOT.\r\nExample: ns=2;s=RS01.MC01.A";
        // 
        // _footerLayout
        // 
        _footerLayout.BackColor = Color.White;
        _footerLayout.ColumnCount = 4;
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _footerLayout.Controls.Add(_resetDefaultsButton, 0, 0);
        _footerLayout.Controls.Add(_cancelButton, 2, 0);
        _footerLayout.Controls.Add(_applyButton, 3, 0);
        _footerLayout.Dock = DockStyle.Fill;
        _footerLayout.Location = new Point(3, 578);
        _footerLayout.Name = "_footerLayout";
        _footerLayout.Padding = new Padding(16, 9, 16, 11);
        _footerLayout.RowCount = 1;
        _footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _footerLayout.Size = new Size(894, 72);
        _footerLayout.TabIndex = 2;
        // 
        // _resetDefaultsButton
        // 
        _resetDefaultsButton.AccessibleDescription = "Load initial values for this popup only. APPLY or SAVE FILE is required to persist them.";
        _resetDefaultsButton.AccessibleName = "Reset defaults button";
        _resetDefaultsButton.BackColor = Color.FromArgb(44, 107, 237);
        _resetDefaultsButton.Dock = DockStyle.Fill;
        _resetDefaultsButton.FlatAppearance.BorderColor = Color.FromArgb(44, 107, 237);
        _resetDefaultsButton.FlatStyle = FlatStyle.Flat;
        _resetDefaultsButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _resetDefaultsButton.ForeColor = Color.White;
        _resetDefaultsButton.Location = new Point(16, 9);
        _resetDefaultsButton.Margin = new Padding(0, 0, 6, 0);
        _resetDefaultsButton.Name = "_resetDefaultsButton";
        _resetDefaultsButton.Required = false;
        _resetDefaultsButton.Selected = true;
        _resetDefaultsButton.SelectedBackColor = Color.FromArgb(74, 96, 128);
        _resetDefaultsButton.Size = new Size(209, 52);
        _resetDefaultsButton.TabIndex = 0;
        _resetDefaultsButton.Text = "RESET DEFAULTS";
        _resetDefaultsButton.UseVisualStyleBackColor = false;
        _resetDefaultsButton.Click += OnResetDefaultsClick;
        // 
        // _cancelButton
        // 
        _cancelButton.AccessibleName = "OPC UA touch CANCEL button";
        _cancelButton.BackColor = Color.White;
        _cancelButton.Dock = DockStyle.Fill;
        _cancelButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _cancelButton.FlatStyle = FlatStyle.Flat;
        _cancelButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _cancelButton.ForeColor = Color.FromArgb(29, 39, 58);
        _cancelButton.Location = new Point(452, 9);
        _cancelButton.Margin = new Padding(6, 0, 6, 0);
        _cancelButton.Name = "_cancelButton";
        _cancelButton.Required = false;
        _cancelButton.Selected = false;
        _cancelButton.SelectedBackColor = Color.FromArgb(91, 68, 218);
        _cancelButton.Size = new Size(203, 52);
        _cancelButton.TabIndex = 1;
        _cancelButton.Text = "CANCEL";
        _cancelButton.UseVisualStyleBackColor = false;
        _cancelButton.Click += OnCancelClick;
        // 
        // _applyButton
        // 
        _applyButton.AccessibleName = "OPC UA touch APPLY button";
        _applyButton.BackColor = Color.FromArgb(44, 107, 237);
        _applyButton.Dock = DockStyle.Fill;
        _applyButton.FlatAppearance.BorderColor = Color.FromArgb(44, 107, 237);
        _applyButton.FlatStyle = FlatStyle.Flat;
        _applyButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _applyButton.ForeColor = Color.White;
        _applyButton.Location = new Point(667, 9);
        _applyButton.Margin = new Padding(6, 0, 0, 0);
        _applyButton.Name = "_applyButton";
        _applyButton.Required = false;
        _applyButton.Selected = true;
        _applyButton.SelectedBackColor = Color.FromArgb(91, 68, 218);
        _applyButton.Size = new Size(211, 52);
        _applyButton.TabIndex = 2;
        _applyButton.Text = "APPLY";
        _applyButton.UseVisualStyleBackColor = false;
        _applyButton.Click += OnApplyClick;
        // 
        // OpcUaTouchSettingsForm
        // 
        AcceptButton = _applyButton;
        AutoScaleDimensions = new SizeF(7F, 14F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = _cancelButton;
        _standbyIpTitle.Name = "_standbyIpTitle";
        _standbyIpTitle.Text = "STANDBY SERVER IP  ·  OPTIONAL";
        _standbyIpTitle.Dock = DockStyle.Fill;
        _standbyIpTitle.Margin = new Padding(0);
        _standbyIpTitle.Padding = new Padding(14, 0, 0, 0);
        _standbyIpTitle.BackColor = Color.FromArgb(74, 96, 128);
        _standbyIpTitle.ForeColor = Color.White;
        _standbyIpTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _standbyIpTitle.TextAlign = ContentAlignment.MiddleLeft;
        _standbyIpLayout.Name = "_standbyIpLayout";
        _standbyIpLayout.Dock = DockStyle.Fill;
        _standbyIpLayout.Padding = new Padding(10, 6, 10, 4);
        _standbyIpLayout.ColumnCount = 7;
        _standbyIpLayout.RowCount = 1;
        _standbyIpLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _standbyIpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _standbyIpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
        _standbyIpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _standbyIpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
        _standbyIpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _standbyIpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
        _standbyIpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _standbyIpOctet1.Name = "_standbyIpOctet1";
        _standbyIpOctet1.AccessibleName = "OPC UA Standby IP octet 1";
        _standbyIpOctet1.Dock = DockStyle.Fill;
        _standbyIpOctet1.Margin = new Padding(2, 4, 2, 4);
        _standbyIpOctet1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _standbyIpOctet1.BorderStyle = BorderStyle.FixedSingle;
        _standbyIpOctet1.ReadOnly = true;
        _standbyIpOctet1.ShortcutsEnabled = false;
        _standbyIpOctet1.TextAlign = HorizontalAlignment.Center;
        _standbyIpOctet1.Text = "192";
        _standbyIpOctet1.Click += OnOctetClick;
        _standbyIpLayout.Controls.Add(_standbyIpOctet1, 0, 0);
        _standbyDot1.Name = "_standbyDot1";
        _standbyDot1.Text = ".";
        _standbyDot1.Dock = DockStyle.Fill;
        _standbyDot1.TextAlign = ContentAlignment.BottomCenter;
        _standbyDot1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _standbyIpLayout.Controls.Add(_standbyDot1, 1, 0);
        _standbyIpOctet2.Name = "_standbyIpOctet2";
        _standbyIpOctet2.AccessibleName = "OPC UA Standby IP octet 2";
        _standbyIpOctet2.Dock = DockStyle.Fill;
        _standbyIpOctet2.Margin = new Padding(2, 4, 2, 4);
        _standbyIpOctet2.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _standbyIpOctet2.BorderStyle = BorderStyle.FixedSingle;
        _standbyIpOctet2.ReadOnly = true;
        _standbyIpOctet2.ShortcutsEnabled = false;
        _standbyIpOctet2.TextAlign = HorizontalAlignment.Center;
        _standbyIpOctet2.Text = "168";
        _standbyIpOctet2.Click += OnOctetClick;
        _standbyIpLayout.Controls.Add(_standbyIpOctet2, 2, 0);
        _standbyDot2.Name = "_standbyDot2";
        _standbyDot2.Text = ".";
        _standbyDot2.Dock = DockStyle.Fill;
        _standbyDot2.TextAlign = ContentAlignment.BottomCenter;
        _standbyDot2.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _standbyIpLayout.Controls.Add(_standbyDot2, 3, 0);
        _standbyIpOctet3.Name = "_standbyIpOctet3";
        _standbyIpOctet3.AccessibleName = "OPC UA Standby IP octet 3";
        _standbyIpOctet3.Dock = DockStyle.Fill;
        _standbyIpOctet3.Margin = new Padding(2, 4, 2, 4);
        _standbyIpOctet3.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _standbyIpOctet3.BorderStyle = BorderStyle.FixedSingle;
        _standbyIpOctet3.ReadOnly = true;
        _standbyIpOctet3.ShortcutsEnabled = false;
        _standbyIpOctet3.TextAlign = HorizontalAlignment.Center;
        _standbyIpOctet3.Text = "100";
        _standbyIpOctet3.Click += OnOctetClick;
        _standbyIpLayout.Controls.Add(_standbyIpOctet3, 4, 0);
        _standbyDot3.Name = "_standbyDot3";
        _standbyDot3.Text = ".";
        _standbyDot3.Dock = DockStyle.Fill;
        _standbyDot3.TextAlign = ContentAlignment.BottomCenter;
        _standbyDot3.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _standbyIpLayout.Controls.Add(_standbyDot3, 5, 0);
        _standbyIpOctet4.Name = "_standbyIpOctet4";
        _standbyIpOctet4.AccessibleName = "OPC UA Standby IP octet 4";
        _standbyIpOctet4.Dock = DockStyle.Fill;
        _standbyIpOctet4.Margin = new Padding(2, 4, 2, 4);
        _standbyIpOctet4.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _standbyIpOctet4.BorderStyle = BorderStyle.FixedSingle;
        _standbyIpOctet4.ReadOnly = true;
        _standbyIpOctet4.ShortcutsEnabled = false;
        _standbyIpOctet4.TextAlign = HorizontalAlignment.Center;
        _standbyIpOctet4.Text = "7";
        _standbyIpOctet4.Click += OnOctetClick;
        _standbyIpLayout.Controls.Add(_standbyIpOctet4, 6, 0);
        _standbyPortTitle.Name = "_standbyPortTitle";
        _standbyPortTitle.Text = "STANDBY TCP PORT  ·  1-65535";
        _standbyPortTitle.Dock = DockStyle.Fill;
        _standbyPortTitle.Margin = new Padding(0);
        _standbyPortTitle.Padding = new Padding(14, 0, 0, 0);
        _standbyPortTitle.BackColor = Color.FromArgb(74, 96, 128);
        _standbyPortTitle.ForeColor = Color.White;
        _standbyPortTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _standbyPortTitle.TextAlign = ContentAlignment.MiddleLeft;
        _standbyPortInput.Name = "_standbyPortInput";
        _standbyPortInput.AccessibleName = "OPC UA Standby TCP port";
        _standbyPortInput.Dock = DockStyle.Fill;
        _standbyPortInput.Margin = new Padding(15, 13, 15, 8);
        _standbyPortInput.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _standbyPortInput.BorderStyle = BorderStyle.FixedSingle;
        _standbyPortInput.ReadOnly = true;
        _standbyPortInput.ShortcutsEnabled = false;
        _standbyPortInput.Text = "49320";
        _standbyPortInput.TextAlign = HorizontalAlignment.Center;
        _standbyPortInput.Click += OnServerPortClick;
        _standbyIpLayout.ResumeLayout(false);
        _standbyIpLayout.PerformLayout();
        ClientSize = new Size(900, 760);
        ControlBox = false;
        Controls.Add(_rootLayout);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        IconOptions.Icon = (Icon)resources.GetObject("OpcUaTouchSettingsForm.IconOptions.Icon");
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(900, 760);
        Name = "OpcUaTouchSettingsForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "OPC UA Touch Settings";
        _rootLayout.ResumeLayout(false);
        _headerLayout.ResumeLayout(false);
        _contentLayout.ResumeLayout(false);
        _ipPanel.ResumeLayout(false);
        _ipPanelLayout.ResumeLayout(false);
        _ipLayout.ResumeLayout(false);
        _ipLayout.PerformLayout();
        _keypadLayout.ResumeLayout(false);
        _optionsPanel.ResumeLayout(false);
        _optionsLayout.ResumeLayout(false);
        _optionsLayout.PerformLayout();
        _authenticationLayout.ResumeLayout(false);
        _credentialsLayout.ResumeLayout(false);
        _credentialsLayout.PerformLayout();
        _enabledLayout.ResumeLayout(false);
        _footerLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
}
