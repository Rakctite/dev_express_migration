namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

partial class ClickOnceUpdateForm
{
    private TableLayoutPanel _layout = null!;
    private Label _titleLabel = null!;
    private Label _messageLabel = null!;
    private TouchButton _laterButton = null!;
    private TouchButton _updateButton = null!;

    private void InitializeComponent()
    {
        _layout = new TableLayoutPanel();
        _titleLabel = new Label();
        _messageLabel = new Label();
        _laterButton = new TouchButton();
        _updateButton = new TouchButton();
        _layout.SuspendLayout();
        SuspendLayout();

        _layout.Dock = DockStyle.Fill;
        _layout.Padding = new Padding(16);
        _layout.ColumnCount = 2;
        _layout.RowCount = 3;
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 26F));
        _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
        _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 28F));
        _layout.Controls.Add(_titleLabel, 0, 0);
        _layout.Controls.Add(_messageLabel, 0, 1);
        _layout.Controls.Add(_laterButton, 0, 2);
        _layout.Controls.Add(_updateButton, 1, 2);
        _layout.SetColumnSpan(_titleLabel, 2);
        _layout.SetColumnSpan(_messageLabel, 2);

        _titleLabel.Name = "_titleLabel";
        _titleLabel.Dock = DockStyle.Fill;
        _titleLabel.BackColor = Color.FromArgb(24, 34, 57);
        _titleLabel.ForeColor = Color.White;
        _titleLabel.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        _titleLabel.TextAlign = ContentAlignment.MiddleCenter;
        _titleLabel.Text = "UPDATE AVAILABLE";
        _messageLabel.Name = "_messageLabel";
        _messageLabel.Dock = DockStyle.Fill;
        _messageLabel.Font = new Font("Segoe UI", 14F);
        _messageLabel.TextAlign = ContentAlignment.MiddleCenter;
        _messageLabel.Text = "MIRS v1.0.8 is ready to install.\r\nMIRS will close and reopen to update.";

        _laterButton.Name = "_laterButton";
        _laterButton.Dock = DockStyle.Fill;
        _laterButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _laterButton.Text = "LATER";
        _laterButton.DialogResult = DialogResult.Cancel;
        _laterButton.TabIndex = 0;
        _updateButton.Name = "_updateButton";
        _updateButton.Dock = DockStyle.Fill;
        _updateButton.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        _updateButton.Text = "UPDATE";
        _updateButton.Selected = true;
        _updateButton.DialogResult = DialogResult.OK;
        _updateButton.TabIndex = 1;

        AcceptButton = _laterButton;
        CancelButton = _laterButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(580, 245);
        Controls.Add(_layout);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Name = "ClickOnceUpdateForm";
        Text = "UPDATE AVAILABLE";
        _layout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
