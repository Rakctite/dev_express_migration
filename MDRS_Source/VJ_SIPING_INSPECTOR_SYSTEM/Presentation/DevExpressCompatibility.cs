using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DevExpress.XtraEditors;

// Keep the existing form declarations and WinForms designer partial classes compatible.
public class XtraForm : Form
{
    public XtraForm()
    {
        IconOptions = new FormIconOptions(this);
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public FormIconOptions IconOptions { get; }

    public sealed class FormIconOptions
    {
        private readonly Form _form;

        internal FormIconOptions(Form form)
        {
            _form = form;
        }

        public Icon? Icon
        {
            get => _form.Icon;
            set => _form.Icon = value;
        }
    }
}

public static class XtraMessageBox
{
    public static DialogResult Show(IWin32Window owner, string text, string caption,
        MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
    {
        // The application uses OK for errors and Yes/No for reset confirmations.
        if (!Application.RenderWithVisualStyles || buttons is not (MessageBoxButtons.OK or MessageBoxButtons.YesNo))
            return MessageBox.Show(owner, text, caption, buttons, icon, defaultButton);

        var page = new TaskDialogPage
        {
            Caption = caption,
            Text = text,
            Icon = icon switch
            {
                MessageBoxIcon.Error => TaskDialogIcon.Error,
                MessageBoxIcon.Warning => TaskDialogIcon.Warning,
                MessageBoxIcon.Information => TaskDialogIcon.Information,
                _ => TaskDialogIcon.None
            }
        };

        if (buttons == MessageBoxButtons.OK)
        {
            page.Buttons.Add(TaskDialogButton.OK);
            page.AllowCancel = true;
        }
        else
        {
            page.Buttons.Add(TaskDialogButton.Yes);
            page.Buttons.Add(TaskDialogButton.No);
            page.DefaultButton = defaultButton == MessageBoxDefaultButton.Button2
                ? page.Buttons[1]
                : page.Buttons[0];
        }

        var result = TaskDialog.ShowDialog(owner, page, TaskDialogStartupLocation.CenterOwner);
        if (buttons == MessageBoxButtons.OK)
            return DialogResult.OK;

        return result == page.Buttons[0] ? DialogResult.Yes : DialogResult.No;
    }
}
