using System.ComponentModel;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// Static RFID keypad/selector layout. Keep device calls and runtime branching outside InitializeComponent.
partial class RfidTouchSettingsForm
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
    private Label _portTitle = null!;
    private TableLayoutPanel _portLayout = null!;
    private TouchButton _port1Button = null!;
    private TouchButton _port2Button = null!;
    private TouchButton _port3Button = null!;
    private TouchButton _port4Button = null!;
    private Label _readModeTitle = null!;
    private TableLayoutPanel _readModeLayout = null!;
    private TouchButton _autoReadButton = null!;
    private TouchButton _commandReadButton = null!;
    private Label _applyHelp = null!;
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
        ComponentResourceManager resources = new ComponentResourceManager(typeof(RfidTouchSettingsForm));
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
        _portTitle = new Label();
        _portLayout = new TableLayoutPanel();
        _port1Button = new TouchButton();
        _port2Button = new TouchButton();
        _port3Button = new TouchButton();
        _port4Button = new TouchButton();
        _readModeTitle = new Label();
        _readModeLayout = new TableLayoutPanel();
        _autoReadButton = new TouchButton();
        _commandReadButton = new TouchButton();
        _applyHelp = new Label();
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
        _keypadLayout.SuspendLayout();
        _optionsPanel.SuspendLayout();
        _optionsLayout.SuspendLayout();
        _portLayout.SuspendLayout();
        _readModeLayout.SuspendLayout();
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
        _rootLayout.Margin = new Padding(0);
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
        _headerLayout.Location = new Point(0, 0);
        _headerLayout.Margin = new Padding(0);
        _headerLayout.Name = "_headerLayout";
        _headerLayout.Padding = new Padding(24, 7, 24, 6);
        _headerLayout.RowCount = 2;
        _headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        _headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        _headerLayout.Size = new Size(900, 73);
        _headerLayout.TabIndex = 0;
        // 
        // _titleLabel
        // 
        _titleLabel.Dock = DockStyle.Fill;
        _titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _titleLabel.ForeColor = Color.White;
        _titleLabel.Location = new Point(27, 7);
        _titleLabel.Name = "_titleLabel";
        _titleLabel.Size = new Size(846, 34);
        _titleLabel.TabIndex = 0;
        _titleLabel.Text = "RFID SETTINGS";
        _titleLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // _subtitleLabel
        // 
        _subtitleLabel.Dock = DockStyle.Fill;
        _subtitleLabel.Font = new Font("Segoe UI", 9.5F);
        _subtitleLabel.ForeColor = Color.FromArgb(190, 201, 222);
        _subtitleLabel.Location = new Point(27, 41);
        _subtitleLabel.Name = "_subtitleLabel";
        _subtitleLabel.Size = new Size(846, 26);
        _subtitleLabel.TabIndex = 1;
        _subtitleLabel.Text = "Touch-friendly address, I/O port, and read-mode setup";
        // 
        // _contentLayout
        // 
        _contentLayout.ColumnCount = 2;
        _contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
        _contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
        _contentLayout.Controls.Add(_ipPanel, 0, 0);
        _contentLayout.Controls.Add(_optionsPanel, 1, 0);
        _contentLayout.Dock = DockStyle.Fill;
        _contentLayout.Location = new Point(0, 73);
        _contentLayout.Margin = new Padding(0);
        _contentLayout.Name = "_contentLayout";
        _contentLayout.Padding = new Padding(16, 15, 16, 9);
        _contentLayout.RowCount = 1;
        _contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _contentLayout.Size = new Size(900, 502);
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
        _ipPanel.Size = new Size(408, 478);
        _ipPanel.TabIndex = 0;
        // 
        // _ipPanelLayout
        // 
        _ipPanelLayout.BackColor = Color.White;
        _ipPanelLayout.ColumnCount = 1;
        _ipPanelLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _ipPanelLayout.Controls.Add(_ipTitle, 0, 0);
        _ipPanelLayout.Controls.Add(_ipLayout, 0, 1);
        _ipPanelLayout.Controls.Add(_validationLabel, 0, 2);
        _ipPanelLayout.Controls.Add(_keypadLayout, 0, 3);
        _ipPanelLayout.Dock = DockStyle.Fill;
        _ipPanelLayout.Location = new Point(1, 1);
        _ipPanelLayout.Name = "_ipPanelLayout";
        _ipPanelLayout.RowCount = 4;
        _ipPanelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
        _ipPanelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
        _ipPanelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
        _ipPanelLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _ipPanelLayout.Size = new Size(406, 476);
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
        _ipTitle.Size = new Size(406, 41);
        _ipTitle.TabIndex = 0;
        _ipTitle.Text = "MASTER IP ADDRESS";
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
        _ipLayout.Size = new Size(400, 63);
        _ipLayout.TabIndex = 1;
        // 
        // _ipOctet1
        // 
        _ipOctet1.AccessibleName = "RFID IP octet 1";
        _ipOctet1.BackColor = Color.White;
        _ipOctet1.BorderStyle = BorderStyle.FixedSingle;
        _ipOctet1.Dock = DockStyle.Fill;
        _ipOctet1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _ipOctet1.Location = new Point(12, 10);
        _ipOctet1.Margin = new Padding(2, 4, 2, 4);
        _ipOctet1.Name = "_ipOctet1";
        _ipOctet1.ReadOnly = true;
        _ipOctet1.ShortcutsEnabled = false;
        _ipOctet1.Size = new Size(77, 43);
        _ipOctet1.TabIndex = 0;
        _ipOctet1.Text = "169";
        _ipOctet1.TextAlign = HorizontalAlignment.Center;
        _ipOctet1.Click += OnOctetClick;
        // 
        // _dot1
        // 
        _dot1.Dock = DockStyle.Fill;
        _dot1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _dot1.ForeColor = Color.FromArgb(74, 96, 128);
        _dot1.Location = new Point(94, 6);
        _dot1.Name = "_dot1";
        _dot1.Size = new Size(12, 53);
        _dot1.TabIndex = 1;
        _dot1.Text = ".";
        _dot1.TextAlign = ContentAlignment.BottomCenter;
        // 
        // _ipOctet2
        // 
        _ipOctet2.AccessibleName = "RFID IP octet 2";
        _ipOctet2.BackColor = Color.White;
        _ipOctet2.BorderStyle = BorderStyle.FixedSingle;
        _ipOctet2.Dock = DockStyle.Fill;
        _ipOctet2.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _ipOctet2.Location = new Point(111, 10);
        _ipOctet2.Margin = new Padding(2, 4, 2, 4);
        _ipOctet2.Name = "_ipOctet2";
        _ipOctet2.ReadOnly = true;
        _ipOctet2.ShortcutsEnabled = false;
        _ipOctet2.Size = new Size(77, 43);
        _ipOctet2.TabIndex = 2;
        _ipOctet2.Text = "254";
        _ipOctet2.TextAlign = HorizontalAlignment.Center;
        _ipOctet2.Click += OnOctetClick;
        // 
        // _dot2
        // 
        _dot2.Dock = DockStyle.Fill;
        _dot2.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _dot2.ForeColor = Color.FromArgb(74, 96, 128);
        _dot2.Location = new Point(193, 6);
        _dot2.Name = "_dot2";
        _dot2.Size = new Size(12, 53);
        _dot2.TabIndex = 3;
        _dot2.Text = ".";
        _dot2.TextAlign = ContentAlignment.BottomCenter;
        // 
        // _ipOctet3
        // 
        _ipOctet3.AccessibleName = "RFID IP octet 3";
        _ipOctet3.BackColor = Color.White;
        _ipOctet3.BorderStyle = BorderStyle.FixedSingle;
        _ipOctet3.Dock = DockStyle.Fill;
        _ipOctet3.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _ipOctet3.Location = new Point(210, 10);
        _ipOctet3.Margin = new Padding(2, 4, 2, 4);
        _ipOctet3.Name = "_ipOctet3";
        _ipOctet3.ReadOnly = true;
        _ipOctet3.ShortcutsEnabled = false;
        _ipOctet3.Size = new Size(77, 43);
        _ipOctet3.TabIndex = 4;
        _ipOctet3.Text = "0";
        _ipOctet3.TextAlign = HorizontalAlignment.Center;
        _ipOctet3.Click += OnOctetClick;
        // 
        // _dot3
        // 
        _dot3.Dock = DockStyle.Fill;
        _dot3.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _dot3.ForeColor = Color.FromArgb(74, 96, 128);
        _dot3.Location = new Point(292, 6);
        _dot3.Name = "_dot3";
        _dot3.Size = new Size(12, 53);
        _dot3.TabIndex = 5;
        _dot3.Text = ".";
        _dot3.TextAlign = ContentAlignment.BottomCenter;
        // 
        // _ipOctet4
        // 
        _ipOctet4.AccessibleName = "RFID IP octet 4";
        _ipOctet4.BackColor = Color.White;
        _ipOctet4.BorderStyle = BorderStyle.FixedSingle;
        _ipOctet4.Dock = DockStyle.Fill;
        _ipOctet4.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _ipOctet4.Location = new Point(309, 10);
        _ipOctet4.Margin = new Padding(2, 4, 2, 4);
        _ipOctet4.Name = "_ipOctet4";
        _ipOctet4.ReadOnly = true;
        _ipOctet4.ShortcutsEnabled = false;
        _ipOctet4.Size = new Size(79, 43);
        _ipOctet4.TabIndex = 6;
        _ipOctet4.Text = "2";
        _ipOctet4.TextAlign = HorizontalAlignment.Center;
        _ipOctet4.Click += OnOctetClick;
        // 
        // _validationLabel
        // 
        _validationLabel.AccessibleName = "RFID touch validation";
        _validationLabel.Dock = DockStyle.Fill;
        _validationLabel.Font = new Font("Segoe UI", 9F);
        _validationLabel.ForeColor = Color.FromArgb(95, 106, 124);
        _validationLabel.Location = new Point(3, 110);
        _validationLabel.Name = "_validationLabel";
        _validationLabel.Padding = new Padding(12, 0, 12, 0);
        _validationLabel.Size = new Size(400, 39);
        _validationLabel.TabIndex = 2;
        _validationLabel.Text = "Touch an IP box, then use the keypad. Values are limited to 0-255.";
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
        _keypadLayout.Size = new Size(400, 321);
        _keypadLayout.TabIndex = 3;
        // 
        // _key1Button
        // 
        _key1Button.AccessibleName = "RFID keypad 1";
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
        _key1Button.Size = new Size(119, 69);
        _key1Button.TabIndex = 0;
        _key1Button.Tag = 1;
        _key1Button.Text = "1";
        _key1Button.UseVisualStyleBackColor = false;
        _key1Button.Click += OnDigitClick;
        // 
        // _key2Button
        // 
        _key2Button.AccessibleName = "RFID keypad 2";
        _key2Button.BackColor = Color.White;
        _key2Button.Dock = DockStyle.Fill;
        _key2Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key2Button.FlatStyle = FlatStyle.Flat;
        _key2Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key2Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key2Button.Location = new Point(139, 8);
        _key2Button.Margin = new Padding(4);
        _key2Button.Name = "_key2Button";
        _key2Button.Required = false;
        _key2Button.Selected = false;
        _key2Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key2Button.Size = new Size(120, 69);
        _key2Button.TabIndex = 1;
        _key2Button.Tag = 2;
        _key2Button.Text = "2";
        _key2Button.UseVisualStyleBackColor = false;
        _key2Button.Click += OnDigitClick;
        // 
        // _key3Button
        // 
        _key3Button.AccessibleName = "RFID keypad 3";
        _key3Button.BackColor = Color.White;
        _key3Button.Dock = DockStyle.Fill;
        _key3Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key3Button.FlatStyle = FlatStyle.Flat;
        _key3Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key3Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key3Button.Location = new Point(267, 8);
        _key3Button.Margin = new Padding(4);
        _key3Button.Name = "_key3Button";
        _key3Button.Required = false;
        _key3Button.Selected = false;
        _key3Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key3Button.Size = new Size(121, 69);
        _key3Button.TabIndex = 2;
        _key3Button.Tag = 3;
        _key3Button.Text = "3";
        _key3Button.UseVisualStyleBackColor = false;
        _key3Button.Click += OnDigitClick;
        // 
        // _key4Button
        // 
        _key4Button.AccessibleName = "RFID keypad 4";
        _key4Button.BackColor = Color.White;
        _key4Button.Dock = DockStyle.Fill;
        _key4Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key4Button.FlatStyle = FlatStyle.Flat;
        _key4Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key4Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key4Button.Location = new Point(12, 85);
        _key4Button.Margin = new Padding(4);
        _key4Button.Name = "_key4Button";
        _key4Button.Required = false;
        _key4Button.Selected = false;
        _key4Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key4Button.Size = new Size(119, 69);
        _key4Button.TabIndex = 3;
        _key4Button.Tag = 4;
        _key4Button.Text = "4";
        _key4Button.UseVisualStyleBackColor = false;
        _key4Button.Click += OnDigitClick;
        // 
        // _key5Button
        // 
        _key5Button.AccessibleName = "RFID keypad 5";
        _key5Button.BackColor = Color.White;
        _key5Button.Dock = DockStyle.Fill;
        _key5Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key5Button.FlatStyle = FlatStyle.Flat;
        _key5Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key5Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key5Button.Location = new Point(139, 85);
        _key5Button.Margin = new Padding(4);
        _key5Button.Name = "_key5Button";
        _key5Button.Required = false;
        _key5Button.Selected = false;
        _key5Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key5Button.Size = new Size(120, 69);
        _key5Button.TabIndex = 4;
        _key5Button.Tag = 5;
        _key5Button.Text = "5";
        _key5Button.UseVisualStyleBackColor = false;
        _key5Button.Click += OnDigitClick;
        // 
        // _key6Button
        // 
        _key6Button.AccessibleName = "RFID keypad 6";
        _key6Button.BackColor = Color.White;
        _key6Button.Dock = DockStyle.Fill;
        _key6Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key6Button.FlatStyle = FlatStyle.Flat;
        _key6Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key6Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key6Button.Location = new Point(267, 85);
        _key6Button.Margin = new Padding(4);
        _key6Button.Name = "_key6Button";
        _key6Button.Required = false;
        _key6Button.Selected = false;
        _key6Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key6Button.Size = new Size(121, 69);
        _key6Button.TabIndex = 5;
        _key6Button.Tag = 6;
        _key6Button.Text = "6";
        _key6Button.UseVisualStyleBackColor = false;
        _key6Button.Click += OnDigitClick;
        // 
        // _key7Button
        // 
        _key7Button.AccessibleName = "RFID keypad 7";
        _key7Button.BackColor = Color.White;
        _key7Button.Dock = DockStyle.Fill;
        _key7Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key7Button.FlatStyle = FlatStyle.Flat;
        _key7Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key7Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key7Button.Location = new Point(12, 162);
        _key7Button.Margin = new Padding(4);
        _key7Button.Name = "_key7Button";
        _key7Button.Required = false;
        _key7Button.Selected = false;
        _key7Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key7Button.Size = new Size(119, 69);
        _key7Button.TabIndex = 6;
        _key7Button.Tag = 7;
        _key7Button.Text = "7";
        _key7Button.UseVisualStyleBackColor = false;
        _key7Button.Click += OnDigitClick;
        // 
        // _key8Button
        // 
        _key8Button.AccessibleName = "RFID keypad 8";
        _key8Button.BackColor = Color.White;
        _key8Button.Dock = DockStyle.Fill;
        _key8Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key8Button.FlatStyle = FlatStyle.Flat;
        _key8Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key8Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key8Button.Location = new Point(139, 162);
        _key8Button.Margin = new Padding(4);
        _key8Button.Name = "_key8Button";
        _key8Button.Required = false;
        _key8Button.Selected = false;
        _key8Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key8Button.Size = new Size(120, 69);
        _key8Button.TabIndex = 7;
        _key8Button.Tag = 8;
        _key8Button.Text = "8";
        _key8Button.UseVisualStyleBackColor = false;
        _key8Button.Click += OnDigitClick;
        // 
        // _key9Button
        // 
        _key9Button.AccessibleName = "RFID keypad 9";
        _key9Button.BackColor = Color.White;
        _key9Button.Dock = DockStyle.Fill;
        _key9Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key9Button.FlatStyle = FlatStyle.Flat;
        _key9Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key9Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key9Button.Location = new Point(267, 162);
        _key9Button.Margin = new Padding(4);
        _key9Button.Name = "_key9Button";
        _key9Button.Required = false;
        _key9Button.Selected = false;
        _key9Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key9Button.Size = new Size(121, 69);
        _key9Button.TabIndex = 8;
        _key9Button.Tag = 9;
        _key9Button.Text = "9";
        _key9Button.UseVisualStyleBackColor = false;
        _key9Button.Click += OnDigitClick;
        // 
        // _clearButton
        // 
        _clearButton.AccessibleName = "RFID keypad CLEAR";
        _clearButton.BackColor = Color.White;
        _clearButton.Dock = DockStyle.Fill;
        _clearButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _clearButton.FlatStyle = FlatStyle.Flat;
        _clearButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _clearButton.ForeColor = Color.FromArgb(29, 39, 58);
        _clearButton.Location = new Point(12, 239);
        _clearButton.Margin = new Padding(4);
        _clearButton.Name = "_clearButton";
        _clearButton.Required = false;
        _clearButton.Selected = false;
        _clearButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _clearButton.Size = new Size(119, 71);
        _clearButton.TabIndex = 9;
        _clearButton.Text = "CLEAR";
        _clearButton.UseVisualStyleBackColor = false;
        _clearButton.Click += OnClearClick;
        // 
        // _key0Button
        // 
        _key0Button.AccessibleName = "RFID keypad 0";
        _key0Button.BackColor = Color.White;
        _key0Button.Dock = DockStyle.Fill;
        _key0Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _key0Button.FlatStyle = FlatStyle.Flat;
        _key0Button.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _key0Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key0Button.Location = new Point(139, 239);
        _key0Button.Margin = new Padding(4);
        _key0Button.Name = "_key0Button";
        _key0Button.Required = false;
        _key0Button.Selected = false;
        _key0Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key0Button.Size = new Size(120, 71);
        _key0Button.TabIndex = 10;
        _key0Button.Tag = 0;
        _key0Button.Text = "0";
        _key0Button.UseVisualStyleBackColor = false;
        _key0Button.Click += OnDigitClick;
        // 
        // _backspaceButton
        // 
        _backspaceButton.AccessibleName = "RFID keypad BACK";
        _backspaceButton.BackColor = Color.White;
        _backspaceButton.Dock = DockStyle.Fill;
        _backspaceButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _backspaceButton.FlatStyle = FlatStyle.Flat;
        _backspaceButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _backspaceButton.ForeColor = Color.FromArgb(29, 39, 58);
        _backspaceButton.Location = new Point(267, 239);
        _backspaceButton.Margin = new Padding(4);
        _backspaceButton.Name = "_backspaceButton";
        _backspaceButton.Required = false;
        _backspaceButton.Selected = false;
        _backspaceButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _backspaceButton.Size = new Size(121, 71);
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
        _optionsPanel.Location = new Point(440, 15);
        _optionsPanel.Margin = new Padding(8, 0, 0, 0);
        _optionsPanel.Name = "_optionsPanel";
        _optionsPanel.Padding = new Padding(1);
        _optionsPanel.Size = new Size(444, 478);
        _optionsPanel.TabIndex = 1;
        // 
        // _optionsLayout
        // 
        _optionsLayout.BackColor = Color.White;
        _optionsLayout.ColumnCount = 1;
        _optionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _optionsLayout.Controls.Add(_portTitle, 0, 0);
        _optionsLayout.Controls.Add(_portLayout, 0, 1);
        _optionsLayout.Controls.Add(_readModeTitle, 0, 2);
        _optionsLayout.Controls.Add(_readModeLayout, 0, 3);
        _optionsLayout.Controls.Add(_applyHelp, 0, 4);
        _optionsLayout.Dock = DockStyle.Fill;
        _optionsLayout.Location = new Point(1, 1);
        _optionsLayout.Name = "_optionsLayout";
        _optionsLayout.RowCount = 5;
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 103F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
        _optionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _optionsLayout.Size = new Size(442, 476);
        _optionsLayout.TabIndex = 0;
        // 
        // _portTitle
        // 
        _portTitle.AccessibleName = "RFID port title";
        _portTitle.BackColor = Color.FromArgb(74, 96, 128);
        _portTitle.Dock = DockStyle.Fill;
        _portTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _portTitle.ForeColor = Color.White;
        _portTitle.Location = new Point(0, 0);
        _portTitle.Margin = new Padding(0);
        _portTitle.Name = "_portTitle";
        _portTitle.Padding = new Padding(14, 0, 0, 0);
        _portTitle.Size = new Size(442, 41);
        _portTitle.TabIndex = 0;
        _portTitle.Text = "I/O PORT  ·  SELECT 1-4";
        _portTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _portLayout
        // 
        _portLayout.AccessibleName = "RFID port choices";
        _portLayout.ColumnCount = 4;
        _portLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _portLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _portLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _portLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _portLayout.Controls.Add(_port1Button, 0, 0);
        _portLayout.Controls.Add(_port2Button, 1, 0);
        _portLayout.Controls.Add(_port3Button, 2, 0);
        _portLayout.Controls.Add(_port4Button, 3, 0);
        _portLayout.Dock = DockStyle.Fill;
        _portLayout.Location = new Point(3, 44);
        _portLayout.Name = "_portLayout";
        _portLayout.Padding = new Padding(10, 7, 10, 7);
        _portLayout.RowCount = 1;
        _portLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _portLayout.Size = new Size(436, 97);
        _portLayout.TabIndex = 1;
        // 
        // _port1Button
        // 
        _port1Button.AccessibleName = "RFID port 1";
        _port1Button.BackColor = Color.White;
        _port1Button.Dock = DockStyle.Fill;
        _port1Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _port1Button.FlatStyle = FlatStyle.Flat;
        _port1Button.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _port1Button.ForeColor = Color.FromArgb(29, 39, 58);
        _port1Button.Location = new Point(14, 11);
        _port1Button.Margin = new Padding(4);
        _port1Button.Name = "_port1Button";
        _port1Button.Required = false;
        _port1Button.Selected = false;
        _port1Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _port1Button.Size = new Size(96, 75);
        _port1Button.TabIndex = 0;
        _port1Button.Tag = 1;
        _port1Button.Text = "1";
        _port1Button.UseVisualStyleBackColor = false;
        _port1Button.Click += OnPortClick;
        // 
        // _port2Button
        // 
        _port2Button.AccessibleName = "RFID port 2";
        _port2Button.BackColor = Color.White;
        _port2Button.Dock = DockStyle.Fill;
        _port2Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _port2Button.FlatStyle = FlatStyle.Flat;
        _port2Button.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _port2Button.ForeColor = Color.FromArgb(29, 39, 58);
        _port2Button.Location = new Point(118, 11);
        _port2Button.Margin = new Padding(4);
        _port2Button.Name = "_port2Button";
        _port2Button.Required = false;
        _port2Button.Selected = true;
        _port2Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _port2Button.Size = new Size(96, 75);
        _port2Button.TabIndex = 1;
        _port2Button.Tag = 2;
        _port2Button.Text = "2";
        _port2Button.UseVisualStyleBackColor = false;
        _port2Button.Click += OnPortClick;
        // 
        // _port3Button
        // 
        _port3Button.AccessibleName = "RFID port 3";
        _port3Button.BackColor = Color.White;
        _port3Button.Dock = DockStyle.Fill;
        _port3Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _port3Button.FlatStyle = FlatStyle.Flat;
        _port3Button.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _port3Button.ForeColor = Color.FromArgb(29, 39, 58);
        _port3Button.Location = new Point(222, 11);
        _port3Button.Margin = new Padding(4);
        _port3Button.Name = "_port3Button";
        _port3Button.Required = false;
        _port3Button.Selected = false;
        _port3Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _port3Button.Size = new Size(96, 75);
        _port3Button.TabIndex = 2;
        _port3Button.Tag = 3;
        _port3Button.Text = "3";
        _port3Button.UseVisualStyleBackColor = false;
        _port3Button.Click += OnPortClick;
        // 
        // _port4Button
        // 
        _port4Button.AccessibleName = "RFID port 4";
        _port4Button.BackColor = Color.White;
        _port4Button.Dock = DockStyle.Fill;
        _port4Button.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _port4Button.FlatStyle = FlatStyle.Flat;
        _port4Button.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _port4Button.ForeColor = Color.FromArgb(29, 39, 58);
        _port4Button.Location = new Point(326, 11);
        _port4Button.Margin = new Padding(4);
        _port4Button.Name = "_port4Button";
        _port4Button.Required = false;
        _port4Button.Selected = false;
        _port4Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _port4Button.Size = new Size(96, 75);
        _port4Button.TabIndex = 3;
        _port4Button.Tag = 4;
        _port4Button.Text = "4";
        _port4Button.UseVisualStyleBackColor = false;
        _port4Button.Click += OnPortClick;
        // 
        // _readModeTitle
        // 
        _readModeTitle.BackColor = Color.FromArgb(74, 96, 128);
        _readModeTitle.Dock = DockStyle.Fill;
        _readModeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _readModeTitle.ForeColor = Color.White;
        _readModeTitle.Location = new Point(0, 144);
        _readModeTitle.Margin = new Padding(0);
        _readModeTitle.Name = "_readModeTitle";
        _readModeTitle.Padding = new Padding(14, 0, 0, 0);
        _readModeTitle.Size = new Size(442, 41);
        _readModeTitle.TabIndex = 2;
        _readModeTitle.Text = "RFID READ MODE";
        _readModeTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _readModeLayout
        // 
        _readModeLayout.ColumnCount = 2;
        _readModeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _readModeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _readModeLayout.Controls.Add(_autoReadButton, 0, 0);
        _readModeLayout.Controls.Add(_commandReadButton, 1, 0);
        _readModeLayout.Dock = DockStyle.Fill;
        _readModeLayout.Location = new Point(3, 188);
        _readModeLayout.Name = "_readModeLayout";
        _readModeLayout.Padding = new Padding(10, 7, 10, 8);
        _readModeLayout.RowCount = 1;
        _readModeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _readModeLayout.Size = new Size(436, 80);
        _readModeLayout.TabIndex = 3;
        // 
        // _autoReadButton
        // 
        _autoReadButton.AccessibleName = "RFID read AUTO";
        _autoReadButton.BackColor = Color.White;
        _autoReadButton.Dock = DockStyle.Fill;
        _autoReadButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _autoReadButton.FlatStyle = FlatStyle.Flat;
        _autoReadButton.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        _autoReadButton.ForeColor = Color.FromArgb(29, 39, 58);
        _autoReadButton.Location = new Point(14, 11);
        _autoReadButton.Margin = new Padding(4);
        _autoReadButton.Name = "_autoReadButton";
        _autoReadButton.Required = false;
        _autoReadButton.Selected = false;
        _autoReadButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _autoReadButton.Size = new Size(200, 57);
        _autoReadButton.TabIndex = 0;
        _autoReadButton.Tag = RfidReadMode.Auto;
        _autoReadButton.Text = "AUTO";
        _autoReadButton.UseVisualStyleBackColor = false;
        _autoReadButton.Click += OnReadModeClick;
        // 
        // _commandReadButton
        // 
        _commandReadButton.AccessibleName = "RFID read COMMAND";
        _commandReadButton.BackColor = Color.White;
        _commandReadButton.Dock = DockStyle.Fill;
        _commandReadButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _commandReadButton.FlatStyle = FlatStyle.Flat;
        _commandReadButton.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        _commandReadButton.ForeColor = Color.FromArgb(29, 39, 58);
        _commandReadButton.Location = new Point(222, 11);
        _commandReadButton.Margin = new Padding(4);
        _commandReadButton.Name = "_commandReadButton";
        _commandReadButton.Required = false;
        _commandReadButton.Selected = false;
        _commandReadButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _commandReadButton.Size = new Size(200, 57);
        _commandReadButton.TabIndex = 1;
        _commandReadButton.Tag = RfidReadMode.Command;
        _commandReadButton.Text = "COMMAND";
        _commandReadButton.UseVisualStyleBackColor = false;
        _commandReadButton.Click += OnReadModeClick;
        // 
        // _applyHelp
        // 
        _applyHelp.Dock = DockStyle.Fill;
        _applyHelp.Font = new Font("Segoe UI", 10F);
        _applyHelp.ForeColor = Color.FromArgb(74, 96, 128);
        _applyHelp.Location = new Point(3, 271);
        _applyHelp.Name = "_applyHelp";
        _applyHelp.Padding = new Padding(18, 17, 18, 17);
        _applyHelp.Size = new Size(436, 205);
        _applyHelp.TabIndex = 4;
        _applyHelp.Text = "APPLY saves all three RFID settings to settings.json.\r\n\r\nAUTO operation reconnects immediately with the new settings.";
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
        _cancelButton.AccessibleName = "RFID touch CANCEL button";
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
        _cancelButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _cancelButton.Size = new Size(203, 52);
        _cancelButton.TabIndex = 1;
        _cancelButton.Text = "CANCEL";
        _cancelButton.UseVisualStyleBackColor = false;
        _cancelButton.Click += OnCancelClick;
        // 
        // _applyButton
        // 
        _applyButton.AccessibleName = "RFID touch APPLY button";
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
        // RfidTouchSettingsForm
        // 
        AcceptButton = _applyButton;
        AutoScaleDimensions = new SizeF(7F, 14F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = _cancelButton;
        ClientSize = new Size(900, 653);
        ControlBox = false;
        Controls.Add(_rootLayout);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        IconOptions.Icon = (Icon)resources.GetObject("RfidTouchSettingsForm.IconOptions.Icon");
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(900, 653);
        Name = "RfidTouchSettingsForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "RFID Touch Settings";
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
        _portLayout.ResumeLayout(false);
        _readModeLayout.ResumeLayout(false);
        _footerLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
}
