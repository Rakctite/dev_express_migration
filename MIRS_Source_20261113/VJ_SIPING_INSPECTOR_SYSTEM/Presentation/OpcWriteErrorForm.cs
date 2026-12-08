using DevExpress.XtraEditors;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

[System.ComponentModel.DesignerCategory("Form")]
// A rejected tag address requires operator acknowledgement, independently of the timed footer message.
public sealed partial class OpcWriteErrorForm : XtraForm
{
    public OpcWriteErrorForm()
    {
        InitializeComponent();
        UiTextLayout.Attach(_titleLabel, singleLine: true);
        UiTextLayout.Attach(_instructionLabel, singleLine: true);
        UiTextLayout.Attach(_okButton, singleLine: true);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        // Block Alt+F4 and user closing. Owner shutdown and Windows shutdown must still work.
        if (e.CloseReason == CloseReason.UserClosing && DialogResult != DialogResult.OK) e.Cancel = true;
    }
}
