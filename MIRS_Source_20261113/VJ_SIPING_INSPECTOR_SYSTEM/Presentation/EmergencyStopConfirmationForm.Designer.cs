namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

partial class EmergencyStopConfirmationForm
{
    private TableLayoutPanel _rootLayout = null!;
    private TableLayoutPanel _actionsLayout = null!;
    private Label _warningTitle = null!;
    private Label _questionLabel = null!;
    private Label _requestLabel = null!;
    private TouchButton _cancelButton = null!;
    private TouchButton _confirmButton = null!;

    private void InitializeComponent()
    {
        _rootLayout = new TableLayoutPanel();
        _actionsLayout = new TableLayoutPanel();
        _warningTitle = new Label();
        _questionLabel = new Label();
        _requestLabel = new Label();
        _cancelButton = new TouchButton();
        _confirmButton = new TouchButton();
        _rootLayout.SuspendLayout();
        _actionsLayout.SuspendLayout();
        SuspendLayout();

        _rootLayout.Name = "_rootLayout";
        _rootLayout.Dock = DockStyle.Fill;
        _rootLayout.BackColor = Color.FromArgb(158, 25, 36);
        _rootLayout.Padding = new Padding(20, 12, 20, 16);
        _rootLayout.ColumnCount = 1;
        _rootLayout.RowCount = 4;
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 31F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 18F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 27F));
        _rootLayout.Controls.Add(_warningTitle, 0, 0);
        _rootLayout.Controls.Add(_questionLabel, 0, 1);
        _rootLayout.Controls.Add(_requestLabel, 0, 2);
        _rootLayout.Controls.Add(_actionsLayout, 0, 3);

        _warningTitle.Name = "_warningTitle";
        _warningTitle.Dock = DockStyle.Fill;
        _warningTitle.Font = new Font("Segoe UI", 27F, FontStyle.Bold);
        _warningTitle.Text = "LOADING STOP";
        _warningTitle.TextAlign = ContentAlignment.MiddleCenter;
        _questionLabel.Name = "_questionLabel";
        _questionLabel.Dock = DockStyle.Fill;
        _questionLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _questionLabel.Text = "Stop loading products on\r\nLine 08, Machine 01?";
        _questionLabel.TextAlign = ContentAlignment.MiddleCenter;
        _requestLabel.Name = "_requestLabel";
        _requestLabel.Dock = DockStyle.Fill;
        _requestLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _requestLabel.Text = "The current job will continue. No new products will be loaded.";
        _requestLabel.TextAlign = ContentAlignment.MiddleCenter;

        _actionsLayout.Name = "_actionsLayout";
        _actionsLayout.Dock = DockStyle.Fill;
        _actionsLayout.Margin = new Padding(0, 6, 0, 0);
        _actionsLayout.ColumnCount = 2;
        _actionsLayout.RowCount = 1;
        _actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _actionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _actionsLayout.Controls.Add(_cancelButton, 0, 0);
        _actionsLayout.Controls.Add(_confirmButton, 1, 0);
        _cancelButton.Name = "_cancelButton";
        _cancelButton.Dock = DockStyle.Fill;
        _cancelButton.Margin = new Padding(0, 0, 6, 0);
        _cancelButton.Text = "CANCEL";
        _cancelButton.DialogResult = DialogResult.Cancel;
        _cancelButton.TabIndex = 0;
        _confirmButton.Name = "_confirmButton";
        _confirmButton.Dock = DockStyle.Fill;
        _confirmButton.Margin = new Padding(6, 0, 0, 0);
        _confirmButton.SelectedBackColor = Color.FromArgb(107, 16, 25);
        _confirmButton.Selected = true;
        _confirmButton.FlatAppearance.BorderColor = Color.White;
        _confirmButton.Text = "CONFIRM";
        _confirmButton.DialogResult = DialogResult.OK;
        _confirmButton.TabIndex = 1;

        AcceptButton = _cancelButton;
        CancelButton = _cancelButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(720, 290);
        Controls.Add(_rootLayout);
        ForeColor = Color.White;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowIcon = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Name = "EmergencyStopConfirmationForm";
        Text = "LOADING STOP";
        _actionsLayout.ResumeLayout(false);
        _rootLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
