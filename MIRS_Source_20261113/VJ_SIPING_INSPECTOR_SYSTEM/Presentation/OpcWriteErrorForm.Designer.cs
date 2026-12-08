using System.ComponentModel;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

partial class OpcWriteErrorForm
{
    private IContainer components = null!;
    private TableLayoutPanel _rootLayout = null!;
    private Label _titleLabel = null!;
    private Label _instructionLabel = null!;
    private TouchButton _okButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        _rootLayout = new TableLayoutPanel();
        _titleLabel = new Label();
        _instructionLabel = new Label();
        _okButton = new TouchButton();
        _rootLayout.SuspendLayout();
        SuspendLayout();
        _rootLayout.Name = "_rootLayout";
        _rootLayout.Dock = DockStyle.Fill;
        _rootLayout.Padding = new Padding(12);
        _rootLayout.ColumnCount = 1;
        _rootLayout.RowCount = 3;
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
        _rootLayout.Controls.Add(_titleLabel, 0, 0);
        _rootLayout.Controls.Add(_instructionLabel, 0, 1);
        _rootLayout.Controls.Add(_okButton, 0, 2);
        _titleLabel.Name = "_titleLabel";
        _titleLabel.Dock = DockStyle.Fill;
        _titleLabel.Margin = new Padding(0);
        _titleLabel.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
        _titleLabel.Text = "OPC WRITE ERROR";
        _titleLabel.TextAlign = ContentAlignment.MiddleCenter;
        _instructionLabel.Name = "_instructionLabel";
        _instructionLabel.Dock = DockStyle.Fill;
        _instructionLabel.Margin = new Padding(0);
        _instructionLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        _instructionLabel.Text = "CHECK LINE / MACHINE";
        _instructionLabel.TextAlign = ContentAlignment.MiddleCenter;
        _okButton.Name = "_okButton";
        _okButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
        _okButton.Margin = new Padding(0, 4, 0, 0);
        _okButton.Size = new Size(180, 54);
        _okButton.Text = "OK";
        _okButton.DialogResult = DialogResult.OK;
        AcceptButton = _okButton;
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(224, 67, 67);
        ForeColor = Color.White;
        ClientSize = new Size(900, 230);
        Controls.Add(_rootLayout);
        FormBorderStyle = FormBorderStyle.None;
        ControlBox = false;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Name = "OpcWriteErrorForm";
        Text = "OPC WRITE ERROR";
        _rootLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
