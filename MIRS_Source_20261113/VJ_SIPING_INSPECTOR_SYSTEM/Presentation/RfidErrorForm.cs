using DevExpress.XtraEditors;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

[System.ComponentModel.DesignerCategory("Form")]
// Keep the operator message short; diagnostic details remain in the main footer and logs.
public sealed partial class RfidErrorForm : XtraForm
{
    public RfidErrorForm()
    {
        InitializeComponent();
        UiLocalization.Attach(this);
        UiTextLayout.Attach(_messageLabel, singleLine: true);
    }
}
