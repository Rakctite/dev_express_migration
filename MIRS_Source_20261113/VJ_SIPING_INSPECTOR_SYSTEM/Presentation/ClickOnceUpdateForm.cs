namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

[System.ComponentModel.DesignerCategory("Form")]
public sealed partial class ClickOnceUpdateForm : Form
{
    public ClickOnceUpdateForm()
    {
        InitializeComponent();
        UiLocalization.Attach(this);
    }

    internal ClickOnceUpdateForm(string version) : this() =>
        _messageLabel.Text = $"MIRS v{version} is ready to install.\r\nMIRS will close and reopen to update.";
}
