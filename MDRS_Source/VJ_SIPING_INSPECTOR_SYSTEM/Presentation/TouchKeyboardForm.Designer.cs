using System.ComponentModel;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// Designer-visible full keyboard. The runtime numeric variant is configured in TouchKeyboardForm.cs.
partial class TouchKeyboardForm
{
    private IContainer components = null!;
    private TableLayoutPanel _rootLayout = null!;
    private Label _titleLabel = null!;
    private TextBox _input = null!;
    private Label _validationLabel = null!;
    private TableLayoutPanel _keyboardLayout = null!;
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
    private TouchButton _keyQButton = null!;
    private TouchButton _keyWButton = null!;
    private TouchButton _keyEButton = null!;
    private TouchButton _keyRButton = null!;
    private TouchButton _keyTButton = null!;
    private TouchButton _keyYButton = null!;
    private TouchButton _keyUButton = null!;
    private TouchButton _keyIButton = null!;
    private TouchButton _keyOButton = null!;
    private TouchButton _keyPButton = null!;
    private TouchButton _keyAButton = null!;
    private TouchButton _keySButton = null!;
    private TouchButton _keyDButton = null!;
    private TouchButton _keyFButton = null!;
    private TouchButton _keyGButton = null!;
    private TouchButton _keyHButton = null!;
    private TouchButton _keyJButton = null!;
    private TouchButton _keyKButton = null!;
    private TouchButton _keyLButton = null!;
    private TouchButton _keyAtButton = null!;
    private TouchButton _keyZButton = null!;
    private TouchButton _keyXButton = null!;
    private TouchButton _keyCButton = null!;
    private TouchButton _keyVButton = null!;
    private TouchButton _keyBButton = null!;
    private TouchButton _keyNButton = null!;
    private TouchButton _keyMButton = null!;
    private TouchButton _keyDotButton = null!;
    private TouchButton _keyUnderscoreButton = null!;
    private TouchButton _keyDashButton = null!;
    private TableLayoutPanel _footerLayout = null!;
    private TouchButton _shiftButton = null!;
    private TouchButton _symbolsButton = null!;
    private TouchButton _spaceButton = null!;
    private TouchButton _backspaceButton = null!;
    private TouchButton _clearButton = null!;
    private TouchButton _cancelButton = null!;
    private TouchButton _enterButton = null!;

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
        ComponentResourceManager resources = new ComponentResourceManager(typeof(TouchKeyboardForm));
        _rootLayout = new TableLayoutPanel();
        _titleLabel = new Label();
        _input = new TextBox();
        _validationLabel = new Label();
        _keyboardLayout = new TableLayoutPanel();
        _key1Button = new TouchButton();
        _key2Button = new TouchButton();
        _key3Button = new TouchButton();
        _key4Button = new TouchButton();
        _key5Button = new TouchButton();
        _key6Button = new TouchButton();
        _key7Button = new TouchButton();
        _key8Button = new TouchButton();
        _key9Button = new TouchButton();
        _key0Button = new TouchButton();
        _keyQButton = new TouchButton();
        _keyWButton = new TouchButton();
        _keyEButton = new TouchButton();
        _keyRButton = new TouchButton();
        _keyTButton = new TouchButton();
        _keyYButton = new TouchButton();
        _keyUButton = new TouchButton();
        _keyIButton = new TouchButton();
        _keyOButton = new TouchButton();
        _keyPButton = new TouchButton();
        _keyAButton = new TouchButton();
        _keySButton = new TouchButton();
        _keyDButton = new TouchButton();
        _keyFButton = new TouchButton();
        _keyGButton = new TouchButton();
        _keyHButton = new TouchButton();
        _keyJButton = new TouchButton();
        _keyKButton = new TouchButton();
        _keyLButton = new TouchButton();
        _keyAtButton = new TouchButton();
        _keyZButton = new TouchButton();
        _keyXButton = new TouchButton();
        _keyCButton = new TouchButton();
        _keyVButton = new TouchButton();
        _keyBButton = new TouchButton();
        _keyNButton = new TouchButton();
        _keyMButton = new TouchButton();
        _keyDotButton = new TouchButton();
        _keyUnderscoreButton = new TouchButton();
        _keyDashButton = new TouchButton();
        _footerLayout = new TableLayoutPanel();
        _shiftButton = new TouchButton();
        _symbolsButton = new TouchButton();
        _spaceButton = new TouchButton();
        _backspaceButton = new TouchButton();
        _clearButton = new TouchButton();
        _cancelButton = new TouchButton();
        _enterButton = new TouchButton();
        _rootLayout.SuspendLayout();
        _keyboardLayout.SuspendLayout();
        _footerLayout.SuspendLayout();
        SuspendLayout();
        // 
        // _rootLayout
        // 
        _rootLayout.ColumnCount = 1;
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _rootLayout.Controls.Add(_titleLabel, 0, 0);
        _rootLayout.Controls.Add(_input, 0, 1);
        _rootLayout.Controls.Add(_validationLabel, 0, 2);
        _rootLayout.Controls.Add(_keyboardLayout, 0, 3);
        _rootLayout.Controls.Add(_footerLayout, 0, 4);
        _rootLayout.Dock = DockStyle.Fill;
        _rootLayout.Location = new Point(0, 0);
        _rootLayout.Name = "_rootLayout";
        _rootLayout.Padding = new Padding(14, 13, 14, 13);
        _rootLayout.RowCount = 5;
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 77F));
        _rootLayout.Size = new Size(1050, 569);
        _rootLayout.TabIndex = 0;
        // 
        // _titleLabel
        // 
        _titleLabel.BackColor = Color.FromArgb(24, 34, 57);
        _titleLabel.Dock = DockStyle.Fill;
        _titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _titleLabel.ForeColor = Color.White;
        _titleLabel.Location = new Point(14, 13);
        _titleLabel.Margin = new Padding(0);
        _titleLabel.Name = "_titleLabel";
        _titleLabel.Padding = new Padding(18, 0, 0, 0);
        _titleLabel.Size = new Size(1022, 56);
        _titleLabel.TabIndex = 0;
        _titleLabel.Text = "ENTER TEXT";
        _titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _input
        // 
        _input.AccessibleName = "Touch keyboard input";
        _input.BackColor = Color.White;
        _input.BorderStyle = BorderStyle.FixedSingle;
        _input.Dock = DockStyle.Fill;
        _input.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        _input.Location = new Point(14, 78);
        _input.Margin = new Padding(0, 9, 0, 7);
        _input.MaxLength = 128;
        _input.Name = "_input";
        _input.ReadOnly = true;
        _input.ShortcutsEnabled = false;
        _input.Size = new Size(1022, 47);
        _input.TabIndex = 1;
        // 
        // _validationLabel
        // 
        _validationLabel.AccessibleName = "Touch keyboard validation";
        _validationLabel.Dock = DockStyle.Fill;
        _validationLabel.Font = new Font("Segoe UI", 9.5F);
        _validationLabel.Location = new Point(17, 138);
        _validationLabel.Name = "_validationLabel";
        _validationLabel.Size = new Size(1016, 37);
        _validationLabel.TabIndex = 2;
        _validationLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _keyboardLayout
        // 
        _keyboardLayout.ColumnCount = 10;
        _keyboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
        _keyboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
        _keyboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
        _keyboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
        _keyboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
        _keyboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
        _keyboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
        _keyboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
        _keyboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
        _keyboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
        _keyboardLayout.Controls.Add(_key1Button, 0, 0);
        _keyboardLayout.Controls.Add(_key2Button, 1, 0);
        _keyboardLayout.Controls.Add(_key3Button, 2, 0);
        _keyboardLayout.Controls.Add(_key4Button, 3, 0);
        _keyboardLayout.Controls.Add(_key5Button, 4, 0);
        _keyboardLayout.Controls.Add(_key6Button, 5, 0);
        _keyboardLayout.Controls.Add(_key7Button, 6, 0);
        _keyboardLayout.Controls.Add(_key8Button, 7, 0);
        _keyboardLayout.Controls.Add(_key9Button, 8, 0);
        _keyboardLayout.Controls.Add(_key0Button, 9, 0);
        _keyboardLayout.Controls.Add(_keyQButton, 0, 1);
        _keyboardLayout.Controls.Add(_keyWButton, 1, 1);
        _keyboardLayout.Controls.Add(_keyEButton, 2, 1);
        _keyboardLayout.Controls.Add(_keyRButton, 3, 1);
        _keyboardLayout.Controls.Add(_keyTButton, 4, 1);
        _keyboardLayout.Controls.Add(_keyYButton, 5, 1);
        _keyboardLayout.Controls.Add(_keyUButton, 6, 1);
        _keyboardLayout.Controls.Add(_keyIButton, 7, 1);
        _keyboardLayout.Controls.Add(_keyOButton, 8, 1);
        _keyboardLayout.Controls.Add(_keyPButton, 9, 1);
        _keyboardLayout.Controls.Add(_keyAButton, 0, 2);
        _keyboardLayout.Controls.Add(_keySButton, 1, 2);
        _keyboardLayout.Controls.Add(_keyDButton, 2, 2);
        _keyboardLayout.Controls.Add(_keyFButton, 3, 2);
        _keyboardLayout.Controls.Add(_keyGButton, 4, 2);
        _keyboardLayout.Controls.Add(_keyHButton, 5, 2);
        _keyboardLayout.Controls.Add(_keyJButton, 6, 2);
        _keyboardLayout.Controls.Add(_keyKButton, 7, 2);
        _keyboardLayout.Controls.Add(_keyLButton, 8, 2);
        _keyboardLayout.Controls.Add(_keyAtButton, 9, 2);
        _keyboardLayout.Controls.Add(_keyZButton, 0, 3);
        _keyboardLayout.Controls.Add(_keyXButton, 1, 3);
        _keyboardLayout.Controls.Add(_keyCButton, 2, 3);
        _keyboardLayout.Controls.Add(_keyVButton, 3, 3);
        _keyboardLayout.Controls.Add(_keyBButton, 4, 3);
        _keyboardLayout.Controls.Add(_keyNButton, 5, 3);
        _keyboardLayout.Controls.Add(_keyMButton, 6, 3);
        _keyboardLayout.Controls.Add(_keyDotButton, 7, 3);
        _keyboardLayout.Controls.Add(_keyUnderscoreButton, 8, 3);
        _keyboardLayout.Controls.Add(_keyDashButton, 9, 3);
        _keyboardLayout.Dock = DockStyle.Fill;
        _keyboardLayout.Location = new Point(14, 175);
        _keyboardLayout.Margin = new Padding(0);
        _keyboardLayout.Name = "_keyboardLayout";
        _keyboardLayout.RowCount = 4;
        _keyboardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _keyboardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _keyboardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _keyboardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _keyboardLayout.Size = new Size(1022, 304);
        _keyboardLayout.TabIndex = 3;
        // 
        // _key1Button
        // 
        _key1Button.AccessibleName = "Touch keyboard key 1";
        _key1Button.BackColor = Color.White;
        _key1Button.Dock = DockStyle.Fill;
        _key1Button.FlatStyle = FlatStyle.Flat;
        _key1Button.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _key1Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key1Button.Location = new Point(4, 4);
        _key1Button.Margin = new Padding(4);
        _key1Button.Name = "_key1Button";
        _key1Button.Required = false;
        _key1Button.Selected = false;
        _key1Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key1Button.Size = new Size(94, 68);
        _key1Button.TabIndex = 0;
        _key1Button.Tag = "1";
        _key1Button.Text = "1";
        _key1Button.UseVisualStyleBackColor = false;
        _key1Button.Click += OnCharacterClick;
        // 
        // _key2Button
        // 
        _key2Button.AccessibleName = "Touch keyboard key 2";
        _key2Button.BackColor = Color.White;
        _key2Button.Dock = DockStyle.Fill;
        _key2Button.FlatStyle = FlatStyle.Flat;
        _key2Button.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _key2Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key2Button.Location = new Point(106, 4);
        _key2Button.Margin = new Padding(4);
        _key2Button.Name = "_key2Button";
        _key2Button.Required = false;
        _key2Button.Selected = false;
        _key2Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key2Button.Size = new Size(94, 68);
        _key2Button.TabIndex = 1;
        _key2Button.Tag = "2";
        _key2Button.Text = "2";
        _key2Button.UseVisualStyleBackColor = false;
        _key2Button.Click += OnCharacterClick;
        // 
        // _key3Button
        // 
        _key3Button.AccessibleName = "Touch keyboard key 3";
        _key3Button.BackColor = Color.White;
        _key3Button.Dock = DockStyle.Fill;
        _key3Button.FlatStyle = FlatStyle.Flat;
        _key3Button.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _key3Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key3Button.Location = new Point(208, 4);
        _key3Button.Margin = new Padding(4);
        _key3Button.Name = "_key3Button";
        _key3Button.Required = false;
        _key3Button.Selected = false;
        _key3Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key3Button.Size = new Size(94, 68);
        _key3Button.TabIndex = 2;
        _key3Button.Tag = "3";
        _key3Button.Text = "3";
        _key3Button.UseVisualStyleBackColor = false;
        _key3Button.Click += OnCharacterClick;
        // 
        // _key4Button
        // 
        _key4Button.AccessibleName = "Touch keyboard key 4";
        _key4Button.BackColor = Color.White;
        _key4Button.Dock = DockStyle.Fill;
        _key4Button.FlatStyle = FlatStyle.Flat;
        _key4Button.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _key4Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key4Button.Location = new Point(310, 4);
        _key4Button.Margin = new Padding(4);
        _key4Button.Name = "_key4Button";
        _key4Button.Required = false;
        _key4Button.Selected = false;
        _key4Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key4Button.Size = new Size(94, 68);
        _key4Button.TabIndex = 3;
        _key4Button.Tag = "4";
        _key4Button.Text = "4";
        _key4Button.UseVisualStyleBackColor = false;
        _key4Button.Click += OnCharacterClick;
        // 
        // _key5Button
        // 
        _key5Button.AccessibleName = "Touch keyboard key 5";
        _key5Button.BackColor = Color.White;
        _key5Button.Dock = DockStyle.Fill;
        _key5Button.FlatStyle = FlatStyle.Flat;
        _key5Button.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _key5Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key5Button.Location = new Point(412, 4);
        _key5Button.Margin = new Padding(4);
        _key5Button.Name = "_key5Button";
        _key5Button.Required = false;
        _key5Button.Selected = false;
        _key5Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key5Button.Size = new Size(94, 68);
        _key5Button.TabIndex = 4;
        _key5Button.Tag = "5";
        _key5Button.Text = "5";
        _key5Button.UseVisualStyleBackColor = false;
        _key5Button.Click += OnCharacterClick;
        // 
        // _key6Button
        // 
        _key6Button.AccessibleName = "Touch keyboard key 6";
        _key6Button.BackColor = Color.White;
        _key6Button.Dock = DockStyle.Fill;
        _key6Button.FlatStyle = FlatStyle.Flat;
        _key6Button.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _key6Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key6Button.Location = new Point(514, 4);
        _key6Button.Margin = new Padding(4);
        _key6Button.Name = "_key6Button";
        _key6Button.Required = false;
        _key6Button.Selected = false;
        _key6Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key6Button.Size = new Size(94, 68);
        _key6Button.TabIndex = 5;
        _key6Button.Tag = "6";
        _key6Button.Text = "6";
        _key6Button.UseVisualStyleBackColor = false;
        _key6Button.Click += OnCharacterClick;
        // 
        // _key7Button
        // 
        _key7Button.AccessibleName = "Touch keyboard key 7";
        _key7Button.BackColor = Color.White;
        _key7Button.Dock = DockStyle.Fill;
        _key7Button.FlatStyle = FlatStyle.Flat;
        _key7Button.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _key7Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key7Button.Location = new Point(616, 4);
        _key7Button.Margin = new Padding(4);
        _key7Button.Name = "_key7Button";
        _key7Button.Required = false;
        _key7Button.Selected = false;
        _key7Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key7Button.Size = new Size(94, 68);
        _key7Button.TabIndex = 6;
        _key7Button.Tag = "7";
        _key7Button.Text = "7";
        _key7Button.UseVisualStyleBackColor = false;
        _key7Button.Click += OnCharacterClick;
        // 
        // _key8Button
        // 
        _key8Button.AccessibleName = "Touch keyboard key 8";
        _key8Button.BackColor = Color.White;
        _key8Button.Dock = DockStyle.Fill;
        _key8Button.FlatStyle = FlatStyle.Flat;
        _key8Button.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _key8Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key8Button.Location = new Point(718, 4);
        _key8Button.Margin = new Padding(4);
        _key8Button.Name = "_key8Button";
        _key8Button.Required = false;
        _key8Button.Selected = false;
        _key8Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key8Button.Size = new Size(94, 68);
        _key8Button.TabIndex = 7;
        _key8Button.Tag = "8";
        _key8Button.Text = "8";
        _key8Button.UseVisualStyleBackColor = false;
        _key8Button.Click += OnCharacterClick;
        // 
        // _key9Button
        // 
        _key9Button.AccessibleName = "Touch keyboard key 9";
        _key9Button.BackColor = Color.White;
        _key9Button.Dock = DockStyle.Fill;
        _key9Button.FlatStyle = FlatStyle.Flat;
        _key9Button.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _key9Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key9Button.Location = new Point(820, 4);
        _key9Button.Margin = new Padding(4);
        _key9Button.Name = "_key9Button";
        _key9Button.Required = false;
        _key9Button.Selected = false;
        _key9Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key9Button.Size = new Size(94, 68);
        _key9Button.TabIndex = 8;
        _key9Button.Tag = "9";
        _key9Button.Text = "9";
        _key9Button.UseVisualStyleBackColor = false;
        _key9Button.Click += OnCharacterClick;
        // 
        // _key0Button
        // 
        _key0Button.AccessibleName = "Touch keyboard key 0";
        _key0Button.BackColor = Color.White;
        _key0Button.Dock = DockStyle.Fill;
        _key0Button.FlatStyle = FlatStyle.Flat;
        _key0Button.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _key0Button.ForeColor = Color.FromArgb(29, 39, 58);
        _key0Button.Location = new Point(922, 4);
        _key0Button.Margin = new Padding(4);
        _key0Button.Name = "_key0Button";
        _key0Button.Required = false;
        _key0Button.Selected = false;
        _key0Button.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _key0Button.Size = new Size(96, 68);
        _key0Button.TabIndex = 9;
        _key0Button.Tag = "0";
        _key0Button.Text = "0";
        _key0Button.UseVisualStyleBackColor = false;
        _key0Button.Click += OnCharacterClick;
        // 
        // _keyQButton
        // 
        _keyQButton.AccessibleName = "Touch keyboard key Q";
        _keyQButton.BackColor = Color.White;
        _keyQButton.Dock = DockStyle.Fill;
        _keyQButton.FlatStyle = FlatStyle.Flat;
        _keyQButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyQButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyQButton.Location = new Point(4, 80);
        _keyQButton.Margin = new Padding(4);
        _keyQButton.Name = "_keyQButton";
        _keyQButton.Required = false;
        _keyQButton.Selected = false;
        _keyQButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyQButton.Size = new Size(94, 68);
        _keyQButton.TabIndex = 10;
        _keyQButton.Tag = "Q";
        _keyQButton.Text = "Q";
        _keyQButton.UseVisualStyleBackColor = false;
        _keyQButton.Click += OnCharacterClick;
        // 
        // _keyWButton
        // 
        _keyWButton.AccessibleName = "Touch keyboard key W";
        _keyWButton.BackColor = Color.White;
        _keyWButton.Dock = DockStyle.Fill;
        _keyWButton.FlatStyle = FlatStyle.Flat;
        _keyWButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyWButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyWButton.Location = new Point(106, 80);
        _keyWButton.Margin = new Padding(4);
        _keyWButton.Name = "_keyWButton";
        _keyWButton.Required = false;
        _keyWButton.Selected = false;
        _keyWButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyWButton.Size = new Size(94, 68);
        _keyWButton.TabIndex = 11;
        _keyWButton.Tag = "W";
        _keyWButton.Text = "W";
        _keyWButton.UseVisualStyleBackColor = false;
        _keyWButton.Click += OnCharacterClick;
        // 
        // _keyEButton
        // 
        _keyEButton.AccessibleName = "Touch keyboard key E";
        _keyEButton.BackColor = Color.White;
        _keyEButton.Dock = DockStyle.Fill;
        _keyEButton.FlatStyle = FlatStyle.Flat;
        _keyEButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyEButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyEButton.Location = new Point(208, 80);
        _keyEButton.Margin = new Padding(4);
        _keyEButton.Name = "_keyEButton";
        _keyEButton.Required = false;
        _keyEButton.Selected = false;
        _keyEButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyEButton.Size = new Size(94, 68);
        _keyEButton.TabIndex = 12;
        _keyEButton.Tag = "E";
        _keyEButton.Text = "E";
        _keyEButton.UseVisualStyleBackColor = false;
        _keyEButton.Click += OnCharacterClick;
        // 
        // _keyRButton
        // 
        _keyRButton.AccessibleName = "Touch keyboard key R";
        _keyRButton.BackColor = Color.White;
        _keyRButton.Dock = DockStyle.Fill;
        _keyRButton.FlatStyle = FlatStyle.Flat;
        _keyRButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyRButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyRButton.Location = new Point(310, 80);
        _keyRButton.Margin = new Padding(4);
        _keyRButton.Name = "_keyRButton";
        _keyRButton.Required = false;
        _keyRButton.Selected = false;
        _keyRButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyRButton.Size = new Size(94, 68);
        _keyRButton.TabIndex = 13;
        _keyRButton.Tag = "R";
        _keyRButton.Text = "R";
        _keyRButton.UseVisualStyleBackColor = false;
        _keyRButton.Click += OnCharacterClick;
        // 
        // _keyTButton
        // 
        _keyTButton.AccessibleName = "Touch keyboard key T";
        _keyTButton.BackColor = Color.White;
        _keyTButton.Dock = DockStyle.Fill;
        _keyTButton.FlatStyle = FlatStyle.Flat;
        _keyTButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyTButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyTButton.Location = new Point(412, 80);
        _keyTButton.Margin = new Padding(4);
        _keyTButton.Name = "_keyTButton";
        _keyTButton.Required = false;
        _keyTButton.Selected = false;
        _keyTButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyTButton.Size = new Size(94, 68);
        _keyTButton.TabIndex = 14;
        _keyTButton.Tag = "T";
        _keyTButton.Text = "T";
        _keyTButton.UseVisualStyleBackColor = false;
        _keyTButton.Click += OnCharacterClick;
        // 
        // _keyYButton
        // 
        _keyYButton.AccessibleName = "Touch keyboard key Y";
        _keyYButton.BackColor = Color.White;
        _keyYButton.Dock = DockStyle.Fill;
        _keyYButton.FlatStyle = FlatStyle.Flat;
        _keyYButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyYButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyYButton.Location = new Point(514, 80);
        _keyYButton.Margin = new Padding(4);
        _keyYButton.Name = "_keyYButton";
        _keyYButton.Required = false;
        _keyYButton.Selected = false;
        _keyYButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyYButton.Size = new Size(94, 68);
        _keyYButton.TabIndex = 15;
        _keyYButton.Tag = "Y";
        _keyYButton.Text = "Y";
        _keyYButton.UseVisualStyleBackColor = false;
        _keyYButton.Click += OnCharacterClick;
        // 
        // _keyUButton
        // 
        _keyUButton.AccessibleName = "Touch keyboard key U";
        _keyUButton.BackColor = Color.White;
        _keyUButton.Dock = DockStyle.Fill;
        _keyUButton.FlatStyle = FlatStyle.Flat;
        _keyUButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyUButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyUButton.Location = new Point(616, 80);
        _keyUButton.Margin = new Padding(4);
        _keyUButton.Name = "_keyUButton";
        _keyUButton.Required = false;
        _keyUButton.Selected = false;
        _keyUButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyUButton.Size = new Size(94, 68);
        _keyUButton.TabIndex = 16;
        _keyUButton.Tag = "U";
        _keyUButton.Text = "U";
        _keyUButton.UseVisualStyleBackColor = false;
        _keyUButton.Click += OnCharacterClick;
        // 
        // _keyIButton
        // 
        _keyIButton.AccessibleName = "Touch keyboard key I";
        _keyIButton.BackColor = Color.White;
        _keyIButton.Dock = DockStyle.Fill;
        _keyIButton.FlatStyle = FlatStyle.Flat;
        _keyIButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyIButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyIButton.Location = new Point(718, 80);
        _keyIButton.Margin = new Padding(4);
        _keyIButton.Name = "_keyIButton";
        _keyIButton.Required = false;
        _keyIButton.Selected = false;
        _keyIButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyIButton.Size = new Size(94, 68);
        _keyIButton.TabIndex = 17;
        _keyIButton.Tag = "I";
        _keyIButton.Text = "I";
        _keyIButton.UseVisualStyleBackColor = false;
        _keyIButton.Click += OnCharacterClick;
        // 
        // _keyOButton
        // 
        _keyOButton.AccessibleName = "Touch keyboard key O";
        _keyOButton.BackColor = Color.White;
        _keyOButton.Dock = DockStyle.Fill;
        _keyOButton.FlatStyle = FlatStyle.Flat;
        _keyOButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyOButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyOButton.Location = new Point(820, 80);
        _keyOButton.Margin = new Padding(4);
        _keyOButton.Name = "_keyOButton";
        _keyOButton.Required = false;
        _keyOButton.Selected = false;
        _keyOButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyOButton.Size = new Size(94, 68);
        _keyOButton.TabIndex = 18;
        _keyOButton.Tag = "O";
        _keyOButton.Text = "O";
        _keyOButton.UseVisualStyleBackColor = false;
        _keyOButton.Click += OnCharacterClick;
        // 
        // _keyPButton
        // 
        _keyPButton.AccessibleName = "Touch keyboard key P";
        _keyPButton.BackColor = Color.White;
        _keyPButton.Dock = DockStyle.Fill;
        _keyPButton.FlatStyle = FlatStyle.Flat;
        _keyPButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyPButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyPButton.Location = new Point(922, 80);
        _keyPButton.Margin = new Padding(4);
        _keyPButton.Name = "_keyPButton";
        _keyPButton.Required = false;
        _keyPButton.Selected = false;
        _keyPButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyPButton.Size = new Size(96, 68);
        _keyPButton.TabIndex = 19;
        _keyPButton.Tag = "P";
        _keyPButton.Text = "P";
        _keyPButton.UseVisualStyleBackColor = false;
        _keyPButton.Click += OnCharacterClick;
        // 
        // _keyAButton
        // 
        _keyAButton.AccessibleName = "Touch keyboard key A";
        _keyAButton.BackColor = Color.White;
        _keyAButton.Dock = DockStyle.Fill;
        _keyAButton.FlatStyle = FlatStyle.Flat;
        _keyAButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyAButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyAButton.Location = new Point(4, 156);
        _keyAButton.Margin = new Padding(4);
        _keyAButton.Name = "_keyAButton";
        _keyAButton.Required = false;
        _keyAButton.Selected = false;
        _keyAButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyAButton.Size = new Size(94, 68);
        _keyAButton.TabIndex = 20;
        _keyAButton.Tag = "A";
        _keyAButton.Text = "A";
        _keyAButton.UseVisualStyleBackColor = false;
        _keyAButton.Click += OnCharacterClick;
        // 
        // _keySButton
        // 
        _keySButton.AccessibleName = "Touch keyboard key S";
        _keySButton.BackColor = Color.White;
        _keySButton.Dock = DockStyle.Fill;
        _keySButton.FlatStyle = FlatStyle.Flat;
        _keySButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keySButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keySButton.Location = new Point(106, 156);
        _keySButton.Margin = new Padding(4);
        _keySButton.Name = "_keySButton";
        _keySButton.Required = false;
        _keySButton.Selected = false;
        _keySButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keySButton.Size = new Size(94, 68);
        _keySButton.TabIndex = 21;
        _keySButton.Tag = "S";
        _keySButton.Text = "S";
        _keySButton.UseVisualStyleBackColor = false;
        _keySButton.Click += OnCharacterClick;
        // 
        // _keyDButton
        // 
        _keyDButton.AccessibleName = "Touch keyboard key D";
        _keyDButton.BackColor = Color.White;
        _keyDButton.Dock = DockStyle.Fill;
        _keyDButton.FlatStyle = FlatStyle.Flat;
        _keyDButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyDButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyDButton.Location = new Point(208, 156);
        _keyDButton.Margin = new Padding(4);
        _keyDButton.Name = "_keyDButton";
        _keyDButton.Required = false;
        _keyDButton.Selected = false;
        _keyDButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyDButton.Size = new Size(94, 68);
        _keyDButton.TabIndex = 22;
        _keyDButton.Tag = "D";
        _keyDButton.Text = "D";
        _keyDButton.UseVisualStyleBackColor = false;
        _keyDButton.Click += OnCharacterClick;
        // 
        // _keyFButton
        // 
        _keyFButton.AccessibleName = "Touch keyboard key F";
        _keyFButton.BackColor = Color.White;
        _keyFButton.Dock = DockStyle.Fill;
        _keyFButton.FlatStyle = FlatStyle.Flat;
        _keyFButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyFButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyFButton.Location = new Point(310, 156);
        _keyFButton.Margin = new Padding(4);
        _keyFButton.Name = "_keyFButton";
        _keyFButton.Required = false;
        _keyFButton.Selected = false;
        _keyFButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyFButton.Size = new Size(94, 68);
        _keyFButton.TabIndex = 23;
        _keyFButton.Tag = "F";
        _keyFButton.Text = "F";
        _keyFButton.UseVisualStyleBackColor = false;
        _keyFButton.Click += OnCharacterClick;
        // 
        // _keyGButton
        // 
        _keyGButton.AccessibleName = "Touch keyboard key G";
        _keyGButton.BackColor = Color.White;
        _keyGButton.Dock = DockStyle.Fill;
        _keyGButton.FlatStyle = FlatStyle.Flat;
        _keyGButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyGButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyGButton.Location = new Point(412, 156);
        _keyGButton.Margin = new Padding(4);
        _keyGButton.Name = "_keyGButton";
        _keyGButton.Required = false;
        _keyGButton.Selected = false;
        _keyGButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyGButton.Size = new Size(94, 68);
        _keyGButton.TabIndex = 24;
        _keyGButton.Tag = "G";
        _keyGButton.Text = "G";
        _keyGButton.UseVisualStyleBackColor = false;
        _keyGButton.Click += OnCharacterClick;
        // 
        // _keyHButton
        // 
        _keyHButton.AccessibleName = "Touch keyboard key H";
        _keyHButton.BackColor = Color.White;
        _keyHButton.Dock = DockStyle.Fill;
        _keyHButton.FlatStyle = FlatStyle.Flat;
        _keyHButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyHButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyHButton.Location = new Point(514, 156);
        _keyHButton.Margin = new Padding(4);
        _keyHButton.Name = "_keyHButton";
        _keyHButton.Required = false;
        _keyHButton.Selected = false;
        _keyHButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyHButton.Size = new Size(94, 68);
        _keyHButton.TabIndex = 25;
        _keyHButton.Tag = "H";
        _keyHButton.Text = "H";
        _keyHButton.UseVisualStyleBackColor = false;
        _keyHButton.Click += OnCharacterClick;
        // 
        // _keyJButton
        // 
        _keyJButton.AccessibleName = "Touch keyboard key J";
        _keyJButton.BackColor = Color.White;
        _keyJButton.Dock = DockStyle.Fill;
        _keyJButton.FlatStyle = FlatStyle.Flat;
        _keyJButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyJButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyJButton.Location = new Point(616, 156);
        _keyJButton.Margin = new Padding(4);
        _keyJButton.Name = "_keyJButton";
        _keyJButton.Required = false;
        _keyJButton.Selected = false;
        _keyJButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyJButton.Size = new Size(94, 68);
        _keyJButton.TabIndex = 26;
        _keyJButton.Tag = "J";
        _keyJButton.Text = "J";
        _keyJButton.UseVisualStyleBackColor = false;
        _keyJButton.Click += OnCharacterClick;
        // 
        // _keyKButton
        // 
        _keyKButton.AccessibleName = "Touch keyboard key K";
        _keyKButton.BackColor = Color.White;
        _keyKButton.Dock = DockStyle.Fill;
        _keyKButton.FlatStyle = FlatStyle.Flat;
        _keyKButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyKButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyKButton.Location = new Point(718, 156);
        _keyKButton.Margin = new Padding(4);
        _keyKButton.Name = "_keyKButton";
        _keyKButton.Required = false;
        _keyKButton.Selected = false;
        _keyKButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyKButton.Size = new Size(94, 68);
        _keyKButton.TabIndex = 27;
        _keyKButton.Tag = "K";
        _keyKButton.Text = "K";
        _keyKButton.UseVisualStyleBackColor = false;
        _keyKButton.Click += OnCharacterClick;
        // 
        // _keyLButton
        // 
        _keyLButton.AccessibleName = "Touch keyboard key L";
        _keyLButton.BackColor = Color.White;
        _keyLButton.Dock = DockStyle.Fill;
        _keyLButton.FlatStyle = FlatStyle.Flat;
        _keyLButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyLButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyLButton.Location = new Point(820, 156);
        _keyLButton.Margin = new Padding(4);
        _keyLButton.Name = "_keyLButton";
        _keyLButton.Required = false;
        _keyLButton.Selected = false;
        _keyLButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyLButton.Size = new Size(94, 68);
        _keyLButton.TabIndex = 28;
        _keyLButton.Tag = "L";
        _keyLButton.Text = "L";
        _keyLButton.UseVisualStyleBackColor = false;
        _keyLButton.Click += OnCharacterClick;
        // 
        // _keyAtButton
        // 
        _keyAtButton.AccessibleName = "Touch keyboard key @";
        _keyAtButton.BackColor = Color.White;
        _keyAtButton.Dock = DockStyle.Fill;
        _keyAtButton.FlatStyle = FlatStyle.Flat;
        _keyAtButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyAtButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyAtButton.Location = new Point(922, 156);
        _keyAtButton.Margin = new Padding(4);
        _keyAtButton.Name = "_keyAtButton";
        _keyAtButton.Required = false;
        _keyAtButton.Selected = false;
        _keyAtButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyAtButton.Size = new Size(96, 68);
        _keyAtButton.TabIndex = 29;
        _keyAtButton.Tag = "@";
        _keyAtButton.Text = "@";
        _keyAtButton.UseVisualStyleBackColor = false;
        _keyAtButton.Click += OnCharacterClick;
        // 
        // _keyZButton
        // 
        _keyZButton.AccessibleName = "Touch keyboard key Z";
        _keyZButton.BackColor = Color.White;
        _keyZButton.Dock = DockStyle.Fill;
        _keyZButton.FlatStyle = FlatStyle.Flat;
        _keyZButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyZButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyZButton.Location = new Point(4, 232);
        _keyZButton.Margin = new Padding(4);
        _keyZButton.Name = "_keyZButton";
        _keyZButton.Required = false;
        _keyZButton.Selected = false;
        _keyZButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyZButton.Size = new Size(94, 68);
        _keyZButton.TabIndex = 30;
        _keyZButton.Tag = "Z";
        _keyZButton.Text = "Z";
        _keyZButton.UseVisualStyleBackColor = false;
        _keyZButton.Click += OnCharacterClick;
        // 
        // _keyXButton
        // 
        _keyXButton.AccessibleName = "Touch keyboard key X";
        _keyXButton.BackColor = Color.White;
        _keyXButton.Dock = DockStyle.Fill;
        _keyXButton.FlatStyle = FlatStyle.Flat;
        _keyXButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyXButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyXButton.Location = new Point(106, 232);
        _keyXButton.Margin = new Padding(4);
        _keyXButton.Name = "_keyXButton";
        _keyXButton.Required = false;
        _keyXButton.Selected = false;
        _keyXButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyXButton.Size = new Size(94, 68);
        _keyXButton.TabIndex = 31;
        _keyXButton.Tag = "X";
        _keyXButton.Text = "X";
        _keyXButton.UseVisualStyleBackColor = false;
        _keyXButton.Click += OnCharacterClick;
        // 
        // _keyCButton
        // 
        _keyCButton.AccessibleName = "Touch keyboard key C";
        _keyCButton.BackColor = Color.White;
        _keyCButton.Dock = DockStyle.Fill;
        _keyCButton.FlatStyle = FlatStyle.Flat;
        _keyCButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyCButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyCButton.Location = new Point(208, 232);
        _keyCButton.Margin = new Padding(4);
        _keyCButton.Name = "_keyCButton";
        _keyCButton.Required = false;
        _keyCButton.Selected = false;
        _keyCButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyCButton.Size = new Size(94, 68);
        _keyCButton.TabIndex = 32;
        _keyCButton.Tag = "C";
        _keyCButton.Text = "C";
        _keyCButton.UseVisualStyleBackColor = false;
        _keyCButton.Click += OnCharacterClick;
        // 
        // _keyVButton
        // 
        _keyVButton.AccessibleName = "Touch keyboard key V";
        _keyVButton.BackColor = Color.White;
        _keyVButton.Dock = DockStyle.Fill;
        _keyVButton.FlatStyle = FlatStyle.Flat;
        _keyVButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyVButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyVButton.Location = new Point(310, 232);
        _keyVButton.Margin = new Padding(4);
        _keyVButton.Name = "_keyVButton";
        _keyVButton.Required = false;
        _keyVButton.Selected = false;
        _keyVButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyVButton.Size = new Size(94, 68);
        _keyVButton.TabIndex = 33;
        _keyVButton.Tag = "V";
        _keyVButton.Text = "V";
        _keyVButton.UseVisualStyleBackColor = false;
        _keyVButton.Click += OnCharacterClick;
        // 
        // _keyBButton
        // 
        _keyBButton.AccessibleName = "Touch keyboard key B";
        _keyBButton.BackColor = Color.White;
        _keyBButton.Dock = DockStyle.Fill;
        _keyBButton.FlatStyle = FlatStyle.Flat;
        _keyBButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyBButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyBButton.Location = new Point(412, 232);
        _keyBButton.Margin = new Padding(4);
        _keyBButton.Name = "_keyBButton";
        _keyBButton.Required = false;
        _keyBButton.Selected = false;
        _keyBButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyBButton.Size = new Size(94, 68);
        _keyBButton.TabIndex = 34;
        _keyBButton.Tag = "B";
        _keyBButton.Text = "B";
        _keyBButton.UseVisualStyleBackColor = false;
        _keyBButton.Click += OnCharacterClick;
        // 
        // _keyNButton
        // 
        _keyNButton.AccessibleName = "Touch keyboard key N";
        _keyNButton.BackColor = Color.White;
        _keyNButton.Dock = DockStyle.Fill;
        _keyNButton.FlatStyle = FlatStyle.Flat;
        _keyNButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyNButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyNButton.Location = new Point(514, 232);
        _keyNButton.Margin = new Padding(4);
        _keyNButton.Name = "_keyNButton";
        _keyNButton.Required = false;
        _keyNButton.Selected = false;
        _keyNButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyNButton.Size = new Size(94, 68);
        _keyNButton.TabIndex = 35;
        _keyNButton.Tag = "N";
        _keyNButton.Text = "N";
        _keyNButton.UseVisualStyleBackColor = false;
        _keyNButton.Click += OnCharacterClick;
        // 
        // _keyMButton
        // 
        _keyMButton.AccessibleName = "Touch keyboard key M";
        _keyMButton.BackColor = Color.White;
        _keyMButton.Dock = DockStyle.Fill;
        _keyMButton.FlatStyle = FlatStyle.Flat;
        _keyMButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyMButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyMButton.Location = new Point(616, 232);
        _keyMButton.Margin = new Padding(4);
        _keyMButton.Name = "_keyMButton";
        _keyMButton.Required = false;
        _keyMButton.Selected = false;
        _keyMButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyMButton.Size = new Size(94, 68);
        _keyMButton.TabIndex = 36;
        _keyMButton.Tag = "M";
        _keyMButton.Text = "M";
        _keyMButton.UseVisualStyleBackColor = false;
        _keyMButton.Click += OnCharacterClick;
        // 
        // _keyDotButton
        // 
        _keyDotButton.AccessibleName = "Touch keyboard key .";
        _keyDotButton.BackColor = Color.White;
        _keyDotButton.Dock = DockStyle.Fill;
        _keyDotButton.FlatStyle = FlatStyle.Flat;
        _keyDotButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyDotButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyDotButton.Location = new Point(718, 232);
        _keyDotButton.Margin = new Padding(4);
        _keyDotButton.Name = "_keyDotButton";
        _keyDotButton.Required = false;
        _keyDotButton.Selected = false;
        _keyDotButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyDotButton.Size = new Size(94, 68);
        _keyDotButton.TabIndex = 37;
        _keyDotButton.Tag = ".";
        _keyDotButton.Text = ".";
        _keyDotButton.UseVisualStyleBackColor = false;
        _keyDotButton.Click += OnCharacterClick;
        // 
        // _keyUnderscoreButton
        // 
        _keyUnderscoreButton.AccessibleName = "Touch keyboard key _";
        _keyUnderscoreButton.BackColor = Color.White;
        _keyUnderscoreButton.Dock = DockStyle.Fill;
        _keyUnderscoreButton.FlatStyle = FlatStyle.Flat;
        _keyUnderscoreButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyUnderscoreButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyUnderscoreButton.Location = new Point(820, 232);
        _keyUnderscoreButton.Margin = new Padding(4);
        _keyUnderscoreButton.Name = "_keyUnderscoreButton";
        _keyUnderscoreButton.Required = false;
        _keyUnderscoreButton.Selected = false;
        _keyUnderscoreButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyUnderscoreButton.Size = new Size(94, 68);
        _keyUnderscoreButton.TabIndex = 38;
        _keyUnderscoreButton.Tag = "_";
        _keyUnderscoreButton.Text = "_";
        _keyUnderscoreButton.UseVisualStyleBackColor = false;
        _keyUnderscoreButton.Click += OnCharacterClick;
        // 
        // _keyDashButton
        // 
        _keyDashButton.AccessibleName = "Touch keyboard key -";
        _keyDashButton.BackColor = Color.White;
        _keyDashButton.Dock = DockStyle.Fill;
        _keyDashButton.FlatStyle = FlatStyle.Flat;
        _keyDashButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _keyDashButton.ForeColor = Color.FromArgb(29, 39, 58);
        _keyDashButton.Location = new Point(922, 232);
        _keyDashButton.Margin = new Padding(4);
        _keyDashButton.Name = "_keyDashButton";
        _keyDashButton.Required = false;
        _keyDashButton.Selected = false;
        _keyDashButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _keyDashButton.Size = new Size(96, 68);
        _keyDashButton.TabIndex = 39;
        _keyDashButton.Tag = "-";
        _keyDashButton.Text = "-";
        _keyDashButton.UseVisualStyleBackColor = false;
        _keyDashButton.Click += OnCharacterClick;
        // 
        // _footerLayout
        // 
        _footerLayout.ColumnCount = 7;
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
        _footerLayout.Controls.Add(_shiftButton, 0, 0);
        _footerLayout.Controls.Add(_symbolsButton, 1, 0);
        _footerLayout.Controls.Add(_spaceButton, 2, 0);
        _footerLayout.Controls.Add(_backspaceButton, 3, 0);
        _footerLayout.Controls.Add(_clearButton, 4, 0);
        _footerLayout.Controls.Add(_cancelButton, 5, 0);
        _footerLayout.Controls.Add(_enterButton, 6, 0);
        _footerLayout.Dock = DockStyle.Fill;
        _footerLayout.Location = new Point(14, 479);
        _footerLayout.Margin = new Padding(0);
        _footerLayout.Name = "_footerLayout";
        _footerLayout.Padding = new Padding(0, 7, 0, 0);
        _footerLayout.RowCount = 1;
        _footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _footerLayout.Size = new Size(1022, 77);
        _footerLayout.TabIndex = 4;
        // 
        // _shiftButton
        // 
        _shiftButton.AccessibleName = "Touch keyboard SHIFT";
        _shiftButton.BackColor = Color.White;
        _shiftButton.Dock = DockStyle.Fill;
        _shiftButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _shiftButton.FlatStyle = FlatStyle.Flat;
        _shiftButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _shiftButton.ForeColor = Color.FromArgb(29, 39, 58);
        _shiftButton.Location = new Point(4, 11);
        _shiftButton.Margin = new Padding(4);
        _shiftButton.Name = "_shiftButton";
        _shiftButton.Required = false;
        _shiftButton.Selected = false;
        _shiftButton.SelectedBackColor = Color.FromArgb(91, 68, 218);
        _shiftButton.Size = new Size(124, 62);
        _shiftButton.TabIndex = 0;
        _shiftButton.Text = "SHIFT";
        _shiftButton.UseVisualStyleBackColor = false;
        _shiftButton.Click += OnShiftClick;
        // 
        // _symbolsButton
        // 
        _symbolsButton.AccessibleName = "Touch keyboard SYMBOLS";
        _symbolsButton.BackColor = Color.White;
        _symbolsButton.Dock = DockStyle.Fill;
        _symbolsButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _symbolsButton.FlatStyle = FlatStyle.Flat;
        _symbolsButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _symbolsButton.ForeColor = Color.FromArgb(29, 39, 58);
        _symbolsButton.Location = new Point(136, 11);
        _symbolsButton.Margin = new Padding(4);
        _symbolsButton.Name = "_symbolsButton";
        _symbolsButton.Required = false;
        _symbolsButton.Selected = false;
        _symbolsButton.SelectedBackColor = Color.FromArgb(91, 68, 218);
        _symbolsButton.Size = new Size(124, 62);
        _symbolsButton.TabIndex = 1;
        _symbolsButton.Text = "!@#$";
        _symbolsButton.UseVisualStyleBackColor = false;
        _symbolsButton.Click += OnSymbolsClick;
        // 
        // _spaceButton
        // 
        _spaceButton.AccessibleName = "Touch keyboard SPACE";
        _spaceButton.BackColor = Color.White;
        _spaceButton.Dock = DockStyle.Fill;
        _spaceButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _spaceButton.FlatStyle = FlatStyle.Flat;
        _spaceButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _spaceButton.ForeColor = Color.FromArgb(29, 39, 58);
        _spaceButton.Location = new Point(268, 11);
        _spaceButton.Margin = new Padding(4);
        _spaceButton.Name = "_spaceButton";
        _spaceButton.Required = false;
        _spaceButton.Selected = false;
        _spaceButton.SelectedBackColor = Color.FromArgb(91, 68, 218);
        _spaceButton.Size = new Size(196, 62);
        _spaceButton.TabIndex = 2;
        _spaceButton.Text = "SPACE";
        _spaceButton.UseVisualStyleBackColor = false;
        _spaceButton.Click += OnSpaceClick;
        // 
        // _backspaceButton
        // 
        _backspaceButton.AccessibleName = "Touch keyboard BACK";
        _backspaceButton.BackColor = Color.White;
        _backspaceButton.Dock = DockStyle.Fill;
        _backspaceButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _backspaceButton.FlatStyle = FlatStyle.Flat;
        _backspaceButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _backspaceButton.ForeColor = Color.FromArgb(29, 39, 58);
        _backspaceButton.Location = new Point(472, 11);
        _backspaceButton.Margin = new Padding(4);
        _backspaceButton.Name = "_backspaceButton";
        _backspaceButton.Required = false;
        _backspaceButton.Selected = false;
        _backspaceButton.SelectedBackColor = Color.FromArgb(91, 68, 218);
        _backspaceButton.Size = new Size(135, 62);
        _backspaceButton.TabIndex = 3;
        _backspaceButton.Text = "BACK";
        _backspaceButton.UseVisualStyleBackColor = false;
        _backspaceButton.Click += OnBackspaceClick;
        // 
        // _clearButton
        // 
        _clearButton.AccessibleName = "Touch keyboard CLEAR";
        _clearButton.BackColor = Color.White;
        _clearButton.Dock = DockStyle.Fill;
        _clearButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _clearButton.FlatStyle = FlatStyle.Flat;
        _clearButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _clearButton.ForeColor = Color.FromArgb(29, 39, 58);
        _clearButton.Location = new Point(615, 11);
        _clearButton.Margin = new Padding(4);
        _clearButton.Name = "_clearButton";
        _clearButton.Required = false;
        _clearButton.Selected = false;
        _clearButton.SelectedBackColor = Color.FromArgb(91, 68, 218);
        _clearButton.Size = new Size(114, 62);
        _clearButton.TabIndex = 4;
        _clearButton.Text = "CLEAR";
        _clearButton.UseVisualStyleBackColor = false;
        _clearButton.Click += OnClearClick;
        // 
        // _cancelButton
        // 
        _cancelButton.AccessibleName = "Touch keyboard CANCEL";
        _cancelButton.BackColor = Color.White;
        _cancelButton.Dock = DockStyle.Fill;
        _cancelButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _cancelButton.FlatStyle = FlatStyle.Flat;
        _cancelButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _cancelButton.ForeColor = Color.FromArgb(29, 39, 58);
        _cancelButton.Location = new Point(737, 11);
        _cancelButton.Margin = new Padding(4);
        _cancelButton.Name = "_cancelButton";
        _cancelButton.Required = false;
        _cancelButton.Selected = false;
        _cancelButton.SelectedBackColor = Color.FromArgb(91, 68, 218);
        _cancelButton.Size = new Size(124, 62);
        _cancelButton.TabIndex = 5;
        _cancelButton.Text = "CANCEL";
        _cancelButton.UseVisualStyleBackColor = false;
        _cancelButton.Click += OnCancelClick;
        // 
        // _enterButton
        // 
        _enterButton.AccessibleName = "Touch keyboard ENTER";
        _enterButton.BackColor = Color.FromArgb(91, 68, 218);
        _enterButton.Dock = DockStyle.Fill;
        _enterButton.FlatAppearance.BorderColor = Color.FromArgb(91, 68, 218);
        _enterButton.FlatStyle = FlatStyle.Flat;
        _enterButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _enterButton.ForeColor = Color.White;
        _enterButton.Location = new Point(869, 11);
        _enterButton.Margin = new Padding(4);
        _enterButton.Name = "_enterButton";
        _enterButton.Required = false;
        _enterButton.Selected = true;
        _enterButton.SelectedBackColor = Color.FromArgb(91, 68, 218);
        _enterButton.Size = new Size(149, 62);
        _enterButton.TabIndex = 6;
        _enterButton.Text = "ENTER";
        _enterButton.UseVisualStyleBackColor = false;
        _enterButton.Click += OnEnterClick;
        // 
        // TouchKeyboardForm
        // 
        AcceptButton = _enterButton;
        AutoScaleDimensions = new SizeF(7F, 14F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = _cancelButton;
        ClientSize = new Size(1050, 569);
        ControlBox = false;
        Controls.Add(_rootLayout);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        IconOptions.Icon = (Icon)resources.GetObject("TouchKeyboardForm.IconOptions.Icon");
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(1050, 569);
        Name = "TouchKeyboardForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "MIRS Touch Keyboard";
        _rootLayout.ResumeLayout(false);
        _rootLayout.PerformLayout();
        _keyboardLayout.ResumeLayout(false);
        _footerLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
}
