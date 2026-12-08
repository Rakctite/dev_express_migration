using System.ComponentModel;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

partial class RfidErrorForm
{
    private IContainer components = null!;
    private TableLayoutPanel _rootLayout = null!;
    private Label _messageLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        ComponentResourceManager resources = new ComponentResourceManager(typeof(RfidErrorForm));
        _rootLayout = new TableLayoutPanel();
        _messageLabel = new Label();
        _rootLayout.SuspendLayout();
        SuspendLayout();
        _rootLayout.Name = "_rootLayout";
        _rootLayout.Dock = DockStyle.Fill;
        _rootLayout.Padding = new Padding(16);
        _rootLayout.ColumnCount = 1;
        _rootLayout.RowCount = 1;
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _rootLayout.Controls.Add(_messageLabel, 0, 0);
        _messageLabel.Name = "_messageLabel";
        _messageLabel.Dock = DockStyle.Fill;
        _messageLabel.Margin = new Padding(0);
        _messageLabel.BackColor = Color.FromArgb(224, 67, 67);
        _messageLabel.ForeColor = Color.White;
        _messageLabel.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
        _messageLabel.Text = "RFID TAG ERROR";
        _messageLabel.TextAlign = ContentAlignment.MiddleCenter;
        _messageLabel.AutoEllipsis = true;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(600, 190);
        MinimumSize = new Size(360, 170);
        Controls.Add(_rootLayout);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "MIRS";
        Name = "RfidErrorForm";
        IconOptions.Icon = (Icon)resources.GetObject("$this.Icon");
        _rootLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
