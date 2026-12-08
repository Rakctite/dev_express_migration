using System.Runtime.CompilerServices;
using DevExpress.XtraEditors;
using VJ_SIPING_INSPECTOR_SYSTEM.Infrastructure;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

// One shared display context follows Form.Owner through settings, nested editors and touch keyboards.
internal static class UiLocalization
{
    internal sealed class Context(UiTextCatalog catalog, string language)
    {
        public UiTextCatalog Catalog { get; set; } = catalog;
        public string Language { get; set; } = UiTextCatalog.NormalizeLanguage(language);
    }
    private sealed class FormState(Form form)
    {
        public Context? Context;
        public string Screen { get; } = form.GetType().Name;
        public Dictionary<Control, Binding> Bindings { get; } = [];
        public HashSet<Control> Tracked { get; } = [];
    }
    private sealed class Binding(Control control, FormState owner)
    {
        private string _source = control.Text;
        private bool _updating;
        public void Changed(object? sender, EventArgs args)
        {
            if (_updating) return;
            _source = control.Text;
            Apply();
        }
        public void Apply()
        {
            if (owner.Context is not { } context) return;
            var key = owner.Screen + "." + (control is Form ? "$title" : control.Name);
            var translated = context.Catalog.Translate(key, _source, context.Language);
            if (key == "MainForm._totalCountTitle" && !translated.Contains('\n'))
            {
                var words = translated.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                if (words.Length > 1)
                    translated = string.Join(' ', words[..(words.Length / 2)]) + "\r\n" + string.Join(' ', words[(words.Length / 2)..]);
            }
            if (control.Text == translated) return;
            _updating = true;
            try { control.Text = translated; }
            finally { _updating = false; }
        }
    }
    private static readonly ConditionalWeakTable<Form, FormState> States = new();

    // No files, devices or global language state are touched by designer constructors.
    public static void Attach(Form form)
    {
        if (States.TryGetValue(form, out _)) return;
        var state = new FormState(form);
        States.Add(form, state);
        Track(form, state);
        form.Shown += (_, _) =>
        {
            state.Context ??= FindContext(form.Owner);
            Refresh(form);
            if (form is not MainForm) UiDialogBounds.KeepOnScreen(form, Screen.FromControl(form).WorkingArea);
        };
        form.DpiChanged += (_, _) =>
        {
            if (form is MainForm || !form.IsHandleCreated || form.IsDisposed || form.Disposing) return;
            form.BeginInvoke(new Action(() =>
            {
                if (!form.IsDisposed && !form.Disposing) UiDialogBounds.KeepOnScreen(form, Screen.FromControl(form).WorkingArea);
            }));
        };
    }

    public static void SetContext(Form form, Context context)
    {
        Attach(form);
        States.GetValue(form, _ => throw new InvalidOperationException()).Context = context;
        Refresh(form);
    }

    public static void Refresh(Form form)
    {
        if (States.TryGetValue(form, out var state))
            foreach (var binding in state.Bindings.Values.ToArray()) binding.Apply();
        UiTextLayout.Refresh(form);
        foreach (Form child in form.OwnedForms) Refresh(child);
    }

    public static string Text(Form form, string scope, string english) =>
        FindContext(form) is { } context ? context.Catalog.Translate(scope, english, context.Language) : english;

    public static DialogResult ShowMessage(IWin32Window owner, string message, string caption,
        MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
    {
        var context = FindContext(owner as Form);
        return XtraMessageBox.Show(owner,
            context?.Catalog.Translate("Messages.Body", message, context.Language) ?? message,
            context?.Catalog.Translate("Messages.Caption", caption, context.Language) ?? caption,
            buttons, icon, defaultButton);
    }

    private static Context? FindContext(Form? form)
    {
        for (var current = form; current is not null; current = current.Owner)
            if (States.TryGetValue(current, out var state) && state.Context is { } context) return context;
        return null;
    }

    private static void Track(Control control, FormState state)
    {
        if (!state.Tracked.Add(control)) return;
        // Bind only declared UI text; titles, configured option names and data displays keep their original values.
        var dataValue = control.Name.EndsWith("Value", StringComparison.Ordinal) || control.Name == "_clockLabel";
        var inputKey = control is ButtonBase && control.Tag is string or int;
        var targetKey = state.Screen + "." + (control is Form ? "$title" : control.Name);
        if ((control is Form or Label or ButtonBase) && !inputKey && !dataValue && UiTextCatalog.IsTranslationTarget(targetKey))
        {
            var binding = new Binding(control, state);
            state.Bindings.Add(control, binding);
            control.TextChanged += binding.Changed;
            if (!IsPairedMainTitle(state.Screen, control.Name)) UiTextLayout.Attach(control);
            binding.Apply();
        }
        control.ControlAdded += (_, args) => Track(args.Control!, state);
        control.ControlRemoved += (_, args) => Untrack(args.Control!, state);
        foreach (Control child in control.Controls) Track(child, state);
    }

    private static void Untrack(Control control, FormState state)
    {
        state.Tracked.Remove(control);
        if (state.Bindings.Remove(control, out var binding)) control.TextChanged -= binding.Changed;
        foreach (Control child in control.Controls) Untrack(child, state);
    }

    private static bool IsPairedMainTitle(string screen, string name) => screen == "MainForm" && name is
        "_processTitle" or "_workstationTitle" or "_lineGroupTitle" or "_machineGroupTitle" or
        "_totalCountTitle" or "_lastIdTitle" or "_seasonTitle" or "_colorCodeTitle" or "_progressTitle" or
        "_robotTitle" or "_modelTitle" or "_sideTitle";
}
