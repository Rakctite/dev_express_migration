using System.ComponentModel;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// Static basic-information editor layout. Validation and draft handling belong in the main form file.
partial class BasicInformationTouchSettingsForm
{
    private IContainer components = null!;
    private TableLayoutPanel _rootLayout = null!;
    private TableLayoutPanel _headerLayout = null!;
    private Label _titleLabel = null!;
    private Label _subtitleLabel = null!;
    private Panel _contentPanel = null!;
    private TableLayoutPanel _fieldsLayout = null!;
    private Label _processNameLabel = null!;
    private TextBox _processNameInput = null!;
    private Label _lineNumberLabel = null!;
    private TextBox _lineNumberInput = null!;
    private Label _machineNumberLabel = null!;
    private TextBox _machineNumberInput = null!;
    private Label _workstationIdLabel = null!;
    private TextBox _workstationIdInput = null!;
    private Label _validationLabel = null!;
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
        ComponentResourceManager resources = new ComponentResourceManager(typeof(BasicInformationTouchSettingsForm));
        _rootLayout = new TableLayoutPanel();
        _headerLayout = new TableLayoutPanel();
        _titleLabel = new Label();
        _subtitleLabel = new Label();
        _contentPanel = new Panel();
        _fieldsLayout = new TableLayoutPanel();
        _processNameLabel = new Label();
        _processNameInput = new TextBox();
        _lineNumberLabel = new Label();
        _lineNumberInput = new TextBox();
        _machineNumberLabel = new Label();
        _machineNumberInput = new TextBox();
        _workstationIdLabel = new Label();
        _workstationIdInput = new TextBox();
        _validationLabel = new Label();
        _footerLayout = new TableLayoutPanel();
        _resetDefaultsButton = new TouchButton();
        _cancelButton = new TouchButton();
        _applyButton = new TouchButton();
        _rootLayout.SuspendLayout();
        _headerLayout.SuspendLayout();
        _contentPanel.SuspendLayout();
        _fieldsLayout.SuspendLayout();
        _footerLayout.SuspendLayout();
        SuspendLayout();
        // 
        // _rootLayout
        // 
        _rootLayout.ColumnCount = 1;
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _rootLayout.Controls.Add(_headerLayout, 0, 0);
        _rootLayout.Controls.Add(_contentPanel, 0, 1);
        _rootLayout.Controls.Add(_validationLabel, 0, 2);
        _rootLayout.Controls.Add(_footerLayout, 0, 3);
        _rootLayout.Dock = DockStyle.Fill;
        _rootLayout.Location = new Point(0, 0);
        _rootLayout.Name = "_rootLayout";
        _rootLayout.RowCount = 4;
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 73F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        _rootLayout.Size = new Size(900, 485);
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
        _titleLabel.Text = "BASIC INFORMATION";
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
        _subtitleLabel.Text = "Process, fixed equipment numbers, and system identification";
        // 
        // _contentPanel
        // 
        _contentPanel.BackColor = Color.FromArgb(203, 211, 224);
        _contentPanel.Controls.Add(_fieldsLayout);
        _contentPanel.Dock = DockStyle.Fill;
        _contentPanel.Location = new Point(18, 88);
        _contentPanel.Margin = new Padding(18, 15, 18, 6);
        _contentPanel.Name = "_contentPanel";
        _contentPanel.Padding = new Padding(1);
        _contentPanel.Size = new Size(864, 272);
        _contentPanel.TabIndex = 1;
        // 
        // _fieldsLayout
        // 
        _fieldsLayout.BackColor = Color.White;
        _fieldsLayout.ColumnCount = 2;
        _fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
        _fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _fieldsLayout.Controls.Add(_processNameLabel, 0, 0);
        _fieldsLayout.Controls.Add(_processNameInput, 1, 0);
        _fieldsLayout.Controls.Add(_lineNumberLabel, 0, 1);
        _fieldsLayout.Controls.Add(_lineNumberInput, 1, 1);
        _fieldsLayout.Controls.Add(_machineNumberLabel, 0, 2);
        _fieldsLayout.Controls.Add(_machineNumberInput, 1, 2);
        _fieldsLayout.Controls.Add(_workstationIdLabel, 0, 3);
        _fieldsLayout.Controls.Add(_workstationIdInput, 1, 3);
        _fieldsLayout.Dock = DockStyle.Fill;
        _fieldsLayout.Location = new Point(1, 1);
        _fieldsLayout.Name = "_fieldsLayout";
        _fieldsLayout.Padding = new Padding(12, 7, 12, 7);
        _fieldsLayout.RowCount = 4;
        _fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _fieldsLayout.Size = new Size(862, 270);
        _fieldsLayout.TabIndex = 0;
        // 
        // _processNameLabel
        // 
        _processNameLabel.BackColor = Color.FromArgb(238, 242, 247);
        _processNameLabel.Dock = DockStyle.Fill;
        _processNameLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _processNameLabel.ForeColor = Color.FromArgb(74, 96, 128);
        _processNameLabel.Location = new Point(16, 11);
        _processNameLabel.Margin = new Padding(4);
        _processNameLabel.Name = "_processNameLabel";
        _processNameLabel.Padding = new Padding(14, 0, 0, 0);
        _processNameLabel.Size = new Size(242, 56);
        _processNameLabel.TabIndex = 0;
        _processNameLabel.Text = "PROCESS NAME";
        _processNameLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _processNameInput
        // 
        _processNameInput.AccessibleName = "Basic information process name input";
        _processNameInput.BackColor = Color.White;
        _processNameInput.BorderStyle = BorderStyle.FixedSingle;
        _processNameInput.Dock = DockStyle.Fill;
        _processNameInput.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        _processNameInput.Location = new Point(266, 14);
        _processNameInput.Margin = new Padding(4, 7, 4, 7);
        _processNameInput.MaxLength = 64;
        _processNameInput.Name = "_processNameInput";
        _processNameInput.ReadOnly = true;
        _processNameInput.ShortcutsEnabled = false;
        _processNameInput.Size = new Size(580, 38);
        _processNameInput.TabIndex = 1;
        _processNameInput.Click += OnProcessNameClick;
        // 
        // _lineNumberLabel
        // 
        _lineNumberLabel.BackColor = Color.FromArgb(238, 242, 247);
        _lineNumberLabel.Dock = DockStyle.Fill;
        _lineNumberLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _lineNumberLabel.ForeColor = Color.FromArgb(74, 96, 128);
        _lineNumberLabel.Location = new Point(16, 75);
        _lineNumberLabel.Margin = new Padding(4);
        _lineNumberLabel.Name = "_lineNumberLabel";
        _lineNumberLabel.Padding = new Padding(14, 0, 0, 0);
        _lineNumberLabel.Size = new Size(242, 56);
        _lineNumberLabel.TabIndex = 2;
        _lineNumberLabel.Text = "LINE NUMBER (1-99)";
        _lineNumberLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _lineNumberInput
        // 
        _lineNumberInput.AccessibleName = "Basic information line number input";
        _lineNumberInput.BackColor = Color.White;
        _lineNumberInput.BorderStyle = BorderStyle.FixedSingle;
        _lineNumberInput.Dock = DockStyle.Fill;
        _lineNumberInput.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        _lineNumberInput.Location = new Point(266, 78);
        _lineNumberInput.Margin = new Padding(4, 7, 4, 7);
        _lineNumberInput.MaxLength = 2;
        _lineNumberInput.Name = "_lineNumberInput";
        _lineNumberInput.ReadOnly = true;
        _lineNumberInput.ShortcutsEnabled = false;
        _lineNumberInput.Size = new Size(580, 38);
        _lineNumberInput.TabIndex = 3;
        _lineNumberInput.Click += OnLineNumberClick;
        // 
        // _machineNumberLabel
        // 
        _machineNumberLabel.BackColor = Color.FromArgb(238, 242, 247);
        _machineNumberLabel.Dock = DockStyle.Fill;
        _machineNumberLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _machineNumberLabel.ForeColor = Color.FromArgb(74, 96, 128);
        _machineNumberLabel.Location = new Point(16, 139);
        _machineNumberLabel.Margin = new Padding(4);
        _machineNumberLabel.Name = "_machineNumberLabel";
        _machineNumberLabel.Padding = new Padding(14, 0, 0, 0);
        _machineNumberLabel.Size = new Size(242, 56);
        _machineNumberLabel.TabIndex = 4;
        _machineNumberLabel.Text = "MACHINE NUMBER (1-99)";
        _machineNumberLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _machineNumberInput
        // 
        _machineNumberInput.AccessibleName = "Basic information machine number input";
        _machineNumberInput.BackColor = Color.White;
        _machineNumberInput.BorderStyle = BorderStyle.FixedSingle;
        _machineNumberInput.Dock = DockStyle.Fill;
        _machineNumberInput.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        _machineNumberInput.Location = new Point(266, 142);
        _machineNumberInput.Margin = new Padding(4, 7, 4, 7);
        _machineNumberInput.MaxLength = 2;
        _machineNumberInput.Name = "_machineNumberInput";
        _machineNumberInput.ReadOnly = true;
        _machineNumberInput.ShortcutsEnabled = false;
        _machineNumberInput.Size = new Size(580, 38);
        _machineNumberInput.TabIndex = 5;
        _machineNumberInput.Click += OnMachineNumberClick;
        // 
        // _workstationIdLabel
        //
        _workstationIdLabel.BackColor = Color.FromArgb(238, 242, 247);
        _workstationIdLabel.Dock = DockStyle.Fill;
        _workstationIdLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        _workstationIdLabel.ForeColor = Color.FromArgb(74, 96, 128);
        _workstationIdLabel.Location = new Point(16, 203);
        _workstationIdLabel.Margin = new Padding(4);
        _workstationIdLabel.Name = "_workstationIdLabel";
        _workstationIdLabel.Padding = new Padding(14, 0, 0, 0);
        _workstationIdLabel.Size = new Size(242, 56);
        _workstationIdLabel.TabIndex = 6;
        _workstationIdLabel.Text = "WORKSTATION ID";
        _workstationIdLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // _workstationIdInput
        //
        _workstationIdInput.AccessibleName = "Basic information workstation ID input";
        _workstationIdInput.BackColor = Color.White;
        _workstationIdInput.BorderStyle = BorderStyle.FixedSingle;
        _workstationIdInput.Dock = DockStyle.Fill;
        _workstationIdInput.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        _workstationIdInput.Location = new Point(266, 206);
        _workstationIdInput.Margin = new Padding(4, 7, 4, 7);
        _workstationIdInput.MaxLength = 2;
        _workstationIdInput.Name = "_workstationIdInput";
        _workstationIdInput.ReadOnly = true;
        _workstationIdInput.ShortcutsEnabled = false;
        _workstationIdInput.Size = new Size(580, 38);
        _workstationIdInput.TabIndex = 7;
        _workstationIdInput.Click += OnWorkstationIdClick;
        // 
        // Manual production model choices
        // _validationLabel
        // 
        _validationLabel.AccessibleName = "Basic information validation";
        _validationLabel.Dock = DockStyle.Fill;
        _validationLabel.Font = new Font("Segoe UI", 9.5F);
        _validationLabel.ForeColor = Color.FromArgb(95, 106, 124);
        _validationLabel.Location = new Point(3, 366);
        _validationLabel.Name = "_validationLabel";
        _validationLabel.Padding = new Padding(24, 0, 24, 0);
        _validationLabel.Size = new Size(894, 41);
        _validationLabel.TabIndex = 2;
        _validationLabel.Text = "LINE / MACHINE: 1-99 | WORKSTATION ID: 01-99 | PROCESS NAME: max 64 characters.";
        _validationLabel.TextAlign = ContentAlignment.MiddleLeft;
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
        _footerLayout.Location = new Point(3, 410);
        _footerLayout.Name = "_footerLayout";
        _footerLayout.Padding = new Padding(18, 9, 18, 11);
        _footerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        _footerLayout.Size = new Size(894, 72);
        _footerLayout.TabIndex = 3;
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
        _resetDefaultsButton.Location = new Point(18, 9);
        _resetDefaultsButton.Margin = new Padding(0, 0, 6, 0);
        _resetDefaultsButton.Name = "_resetDefaultsButton";
        _resetDefaultsButton.Required = false;
        _resetDefaultsButton.Selected = true;
        _resetDefaultsButton.SelectedBackColor = Color.FromArgb(74, 96, 128);
        _resetDefaultsButton.Size = new Size(208, 52);
        _resetDefaultsButton.TabIndex = 0;
        _resetDefaultsButton.Text = "RESET DEFAULTS";
        _resetDefaultsButton.UseVisualStyleBackColor = false;
        _resetDefaultsButton.Click += OnResetDefaultsClick;
        // 
        // _cancelButton
        // 
        _cancelButton.AccessibleName = "Basic information CANCEL button";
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
        _cancelButton.Size = new Size(202, 52);
        _cancelButton.TabIndex = 1;
        _cancelButton.Text = "CANCEL";
        _cancelButton.UseVisualStyleBackColor = false;
        _cancelButton.Click += OnCancelClick;
        // 
        // _applyButton
        // 
        _applyButton.AccessibleName = "Basic information APPLY button";
        _applyButton.BackColor = Color.FromArgb(44, 107, 237);
        _applyButton.Dock = DockStyle.Fill;
        _applyButton.FlatAppearance.BorderColor = Color.FromArgb(44, 107, 237);
        _applyButton.FlatStyle = FlatStyle.Flat;
        _applyButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _applyButton.ForeColor = Color.White;
        _applyButton.Location = new Point(666, 9);
        _applyButton.Margin = new Padding(6, 0, 0, 0);
        _applyButton.Name = "_applyButton";
        _applyButton.Required = false;
        _applyButton.Selected = true;
        _applyButton.SelectedBackColor = Color.FromArgb(91, 68, 218);
        _applyButton.Size = new Size(210, 52);
        _applyButton.TabIndex = 2;
        _applyButton.Text = "APPLY";
        _applyButton.UseVisualStyleBackColor = false;
        _applyButton.Click += OnApplyClick;
        // 
        // BasicInformationTouchSettingsForm
        // 
        AcceptButton = _applyButton;
        AutoScaleDimensions = new SizeF(7F, 14F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = _cancelButton;
        ClientSize = new Size(900, 485);
        ControlBox = false;
        Controls.Add(_rootLayout);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        IconOptions.Icon = (Icon)resources.GetObject("BasicInformationTouchSettingsForm.IconOptions.Icon");
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(900, 485);
        Name = "BasicInformationTouchSettingsForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "MIRS Basic Information Settings";
        _rootLayout.ResumeLayout(false);
        _headerLayout.ResumeLayout(false);
        _contentPanel.ResumeLayout(false);
        _fieldsLayout.ResumeLayout(false);
        _fieldsLayout.PerformLayout();
        _footerLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion
}
