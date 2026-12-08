using System.ComponentModel;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// Static JSON editor layout. File validation, backup and save/apply handling belong in the main form file.
partial class InspectionOptionsFileEditorForm
{
    private IContainer components = null!;
    private TableLayoutPanel _rootLayout = null!;
    private TableLayoutPanel _headerLayout = null!;
    private Label _titleLabel = null!;
    private Label _subtitleLabel = null!;
    private TextBox _pathInput = null!;
    private TextBox _jsonInput = null!;
    private Label _statusLabel = null!;
    private TableLayoutPanel _footerLayout = null!;
    private TouchButton _cancelButton = null!;
    private TouchButton _resetDefaultsButton = null!;
    private TouchButton _saveButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        ComponentResourceManager resources = new ComponentResourceManager(typeof(InspectionOptionsFileEditorForm));
        _rootLayout = new TableLayoutPanel();
        _headerLayout = new TableLayoutPanel();
        _titleLabel = new Label();
        _subtitleLabel = new Label();
        _pathInput = new TextBox();
        _jsonInput = new TextBox();
        _statusLabel = new Label();
        _footerLayout = new TableLayoutPanel();
        _resetDefaultsButton = new TouchButton();
        _cancelButton = new TouchButton();
        _saveButton = new TouchButton();
        _rootLayout.SuspendLayout();
        _headerLayout.SuspendLayout();
        _footerLayout.SuspendLayout();
        SuspendLayout();
        // 
        // _rootLayout
        // 
        _rootLayout.ColumnCount = 1;
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _rootLayout.Controls.Add(_headerLayout, 0, 0);
        _rootLayout.Controls.Add(_pathInput, 0, 1);
        _rootLayout.Controls.Add(_jsonInput, 0, 2);
        _rootLayout.Controls.Add(_statusLabel, 0, 3);
        _rootLayout.Controls.Add(_footerLayout, 0, 4);
        _rootLayout.Dock = DockStyle.Fill;
        _rootLayout.Location = new Point(0, 0);
        _rootLayout.Margin = new Padding(0);
        _rootLayout.Name = "_rootLayout";
        _rootLayout.RowCount = 5;
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 73F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 71F));
        _rootLayout.Size = new Size(960, 691);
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
        _headerLayout.Size = new Size(960, 73);
        _headerLayout.TabIndex = 0;
        // 
        // _titleLabel
        // 
        _titleLabel.Dock = DockStyle.Fill;
        _titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _titleLabel.ForeColor = Color.White;
        _titleLabel.Location = new Point(27, 7);
        _titleLabel.Name = "_titleLabel";
        _titleLabel.Size = new Size(906, 34);
        _titleLabel.TabIndex = 0;
        _titleLabel.Text = "INSPECTION OPTIONS";
        _titleLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // _subtitleLabel
        // 
        _subtitleLabel.Dock = DockStyle.Fill;
        _subtitleLabel.Font = new Font("Segoe UI", 10F);
        _subtitleLabel.ForeColor = Color.FromArgb(190, 201, 222);
        _subtitleLabel.Location = new Point(27, 41);
        _subtitleLabel.Name = "_subtitleLabel";
        _subtitleLabel.Size = new Size(906, 26);
        _subtitleLabel.TabIndex = 1;
        _subtitleLabel.Text = "Robot, model, size, side and issue type configuration";
        // 
        // _pathInput
        // 
        _pathInput.AccessibleName = "Inspection options file path";
        _pathInput.Dock = DockStyle.Fill;
        _pathInput.Font = new Font("Segoe UI", 10F);
        _pathInput.Location = new Point(20, 84);
        _pathInput.Margin = new Padding(20, 11, 20, 7);
        _pathInput.Name = "_pathInput";
        _pathInput.ReadOnly = true;
        _pathInput.Size = new Size(920, 25);
        _pathInput.TabIndex = 1;
        _pathInput.TabStop = false;
        // 
        // _jsonInput
        // 
        _jsonInput.AcceptsReturn = true;
        _jsonInput.AcceptsTab = true;
        _jsonInput.AccessibleName = "Inspection options JSON editor";
        _jsonInput.BackColor = Color.White;
        _jsonInput.Dock = DockStyle.Fill;
        _jsonInput.Font = new Font("Consolas", 12F);
        _jsonInput.ForeColor = Color.FromArgb(24, 34, 57);
        _jsonInput.Location = new Point(20, 122);
        _jsonInput.Margin = new Padding(20, 0, 20, 0);
        _jsonInput.MaxLength = int.MaxValue;
        _jsonInput.Multiline = true;
        _jsonInput.Name = "_jsonInput";
        _jsonInput.ScrollBars = ScrollBars.Both;
        _jsonInput.Size = new Size(920, 435);
        _jsonInput.TabIndex = 2;
        _jsonInput.WordWrap = false;
        _jsonInput.TextChanged += OnJsonTextChanged;
        // 
        // _statusLabel
        // 
        _statusLabel.AccessibleName = "Inspection options editor status";
        _statusLabel.Dock = DockStyle.Fill;
        _statusLabel.Font = new Font("Segoe UI", 10F);
        _statusLabel.ForeColor = Color.FromArgb(74, 96, 128);
        _statusLabel.Location = new Point(3, 557);
        _statusLabel.Name = "_statusLabel";
        _statusLabel.Padding = new Padding(20, 6, 20, 2);
        _statusLabel.Size = new Size(954, 63);
        _statusLabel.TabIndex = 3;
        _statusLabel.Text = "SAVE FILE / Ctrl+S validates and applies changes immediately. Existing valid selections are kept; removed choices must be selected again. CANCEL leaves the file unchanged.";
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _footerLayout
        // 
        _footerLayout.BackColor = Color.White;
        _footerLayout.ColumnCount = 4;
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        _footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        _footerLayout.Controls.Add(_resetDefaultsButton, 0, 0);
        _footerLayout.Controls.Add(_cancelButton, 2, 0);
        _footerLayout.Controls.Add(_saveButton, 3, 0);
        _footerLayout.Dock = DockStyle.Fill;
        _footerLayout.Location = new Point(0, 620);
        _footerLayout.Margin = new Padding(0);
        _footerLayout.Name = "_footerLayout";
        _footerLayout.Padding = new Padding(20, 7, 20, 11);
        _footerLayout.RowCount = 1;
        _footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _footerLayout.Size = new Size(960, 71);
        _footerLayout.TabIndex = 4;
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
        _resetDefaultsButton.Location = new Point(20, 7);
        _resetDefaultsButton.Margin = new Padding(0, 0, 6, 0);
        _resetDefaultsButton.Name = "_resetDefaultsButton";
        _resetDefaultsButton.Required = false;
        _resetDefaultsButton.Selected = true;
        _resetDefaultsButton.SelectedBackColor = Color.FromArgb(74, 96, 128);
        _resetDefaultsButton.Size = new Size(194, 53);
        _resetDefaultsButton.TabIndex = 0;
        _resetDefaultsButton.Text = "RESET DEFAULTS";
        _resetDefaultsButton.UseVisualStyleBackColor = false;
        _resetDefaultsButton.Click += OnResetDefaultsClick;
        // 
        // _cancelButton
        // 
        _cancelButton.BackColor = Color.White;
        _cancelButton.DialogResult = DialogResult.Cancel;
        _cancelButton.Dock = DockStyle.Fill;
        _cancelButton.FlatAppearance.BorderColor = Color.FromArgb(190, 198, 211);
        _cancelButton.FlatStyle = FlatStyle.Flat;
        _cancelButton.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        _cancelButton.ForeColor = Color.FromArgb(29, 39, 58);
        _cancelButton.Location = new Point(604, 7);
        _cancelButton.Margin = new Padding(4, 0, 4, 0);
        _cancelButton.Name = "_cancelButton";
        _cancelButton.Required = false;
        _cancelButton.Selected = false;
        _cancelButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _cancelButton.Size = new Size(152, 53);
        _cancelButton.TabIndex = 1;
        _cancelButton.Text = "CANCEL";
        _cancelButton.UseVisualStyleBackColor = false;
        // 
        // _saveButton
        // 
        _saveButton.AccessibleName = "Save inspection options file";
        _saveButton.BackColor = Color.FromArgb(44, 107, 237);
        _saveButton.Dock = DockStyle.Fill;
        _saveButton.Enabled = false;
        _saveButton.FlatAppearance.BorderColor = Color.FromArgb(44, 107, 237);
        _saveButton.FlatStyle = FlatStyle.Flat;
        _saveButton.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        _saveButton.ForeColor = Color.White;
        _saveButton.Location = new Point(764, 7);
        _saveButton.Margin = new Padding(4, 0, 0, 0);
        _saveButton.Name = "_saveButton";
        _saveButton.Required = false;
        _saveButton.Selected = true;
        _saveButton.SelectedBackColor = Color.FromArgb(44, 107, 237);
        _saveButton.Size = new Size(176, 53);
        _saveButton.TabIndex = 2;
        _saveButton.Text = "SAVE FILE";
        _saveButton.UseVisualStyleBackColor = false;
        _saveButton.Click += OnSaveFileClick;
        // 
        // InspectionOptionsFileEditorForm
        // 
        AutoScaleDimensions = new SizeF(7F, 14F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = _cancelButton;
        ClientSize = new Size(960, 691);
        Controls.Add(_rootLayout);
        IconOptions.Icon = (Icon)resources.GetObject("InspectionOptionsFileEditorForm.IconOptions.Icon");
        MaximizeBox = false;
        MinimizeBox = false;
        MinimumSize = new Size(780, 523);
        Name = "InspectionOptionsFileEditorForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "MIRS Inspection Options";
        Shown += OnEditorShown;
        _rootLayout.ResumeLayout(false);
        _rootLayout.PerformLayout();
        _headerLayout.ResumeLayout(false);
        _footerLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
