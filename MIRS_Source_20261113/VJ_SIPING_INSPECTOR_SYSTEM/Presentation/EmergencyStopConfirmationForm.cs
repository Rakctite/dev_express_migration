namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

[System.ComponentModel.DesignerCategory("Form")]
public sealed partial class EmergencyStopConfirmationForm : Form
{
    public EmergencyStopConfirmationForm()
    {
        InitializeComponent();
        UiLocalization.Attach(this);
    }

    internal EmergencyStopConfirmationForm((string Line, string Machine) target) : this()
    {
        Target = target;
        _questionLabel.Text = $"Stop loading products on\r\nLine {target.Line}, Machine {target.Machine}?";
    }

    internal (string Line, string Machine) Target { get; }
}
