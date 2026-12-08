using System.Globalization;
using System.Runtime.InteropServices;
using VJ_SIPING_INSPECTOR_SYSTEM.Configuration;
using VJ_SIPING_INSPECTOR_SYSTEM.Domain;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

[System.ComponentModel.DesignerCategory("Form")]
public sealed partial class ProductionDashboardForm : Form
{
    private const int WsExComposited = 0x02000000;
    private const int WmSetRedraw = 0x000B;
    private const int TouchScrollWidth = 48;
    private const uint RedrawDashboard = 0x0001 | 0x0004 | 0x0080 | 0x0400; // Invalidate, erase, redraw children and frame.
    private const string LoadingText = "LOADING PRODUCTION DATA…";
    private static readonly Color Ink = Color.FromArgb(24, 34, 57);
    private static readonly Color TotalFill = Color.FromArgb(219, 234, 252);
    private static readonly Color DefectFill = Color.FromArgb(253, 231, 230);
    private static readonly Color DefectInk = Color.FromArgb(157, 27, 33);
    private readonly Font _emphasisFont;
    private readonly AppSettings? _settings;
    private readonly Dictionary<(string Model, int Code), IssueTypeDefinition> _definitions = [];
    private ProductionDashboard? _report;
    private string? _selectedModel;

    public ProductionDashboardForm()
    {
        InitializeComponent();
        _emphasisFont = new Font(_shift1Grid.Font, FontStyle.Bold);
        ConfigureGrid(_shift1Grid, _shift1Scroll);
        ConfigureGrid(_shift2Grid, _shift2Scroll);
        UiTextLayout.Attach(_heading, singleLine: true, minimumFontScale: 0.65F);
        UiTextLayout.Attach(_equipmentIdentity, singleLine: true, minimumFontScale: 0.65F);
        foreach (var control in new Control[] { _status, _shift1Heading, _shift2Heading, _close, _totalTab })
            UiTextLayout.Attach(control, singleLine: true);
        UiLocalization.Attach(this);
        _close.Click += (_, _) => Close();
        _totalTab.Click += (_, _) => SelectModel(null);
        _free3Tab.Click += (_, _) => SelectModel(InspectionProtocol.Free3);
        _free5Tab.Click += (_, _) => SelectModel(InspectionProtocol.Free5);
    }

    internal ProductionDashboardForm(AppSettings settings, UiLocalization.Context language, DateOnly date, string equipmentIdentity) : this()
    {
        _settings = settings;
        _equipmentIdentity.Text = equipmentIdentity;
        foreach (var issue in settings.InspectionOptions.IssueTypes.Where(issue => !issue.IsPass))
            _definitions[(InspectionProtocol.ModelAlias(issue.Model), issue.Code)] = issue;
        UiLocalization.SetContext(this, language);
        BeginReport(date);
    }

    internal void BeginReport(DateOnly date)
    {
        _report = null;
        _date.Text = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        UpdateGrids(() =>
        {
            _shift1Grid.Rows.Clear();
            _shift2Grid.Rows.Clear();
        });
        SetStatus(LoadingText);
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var parameters = base.CreateParams;
            // Buffer the whole window so the header and both child grids appear in one paint pass.
            parameters.ExStyle |= WsExComposited;
            return parameters;
        }
    }

    protected override void OnLoad(EventArgs e)
    {
        if (Owner is not null) Bounds = Screen.FromControl(Owner).WorkingArea;
        base.OnLoad(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _emphasisFont?.Dispose();
        base.Dispose(disposing);
    }

    internal void SetReport(ProductionDashboard report)
    {
        _report = report;
        _date.Text = report.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        RenderModel(null);
    }

    internal void ShowUnavailable() => SetStatus("PRODUCTION DATA UNAVAILABLE");

    private void SetStatus(string text)
    {
        _status.Text = text;
        _totalTab.Enabled = _free3Tab.Enabled = _free5Tab.Enabled = _report is not null;
    }

    private void SelectModel(string? model)
    {
        if (_report is null || model == _selectedModel) return;
        _status.Text = LoadingText;
        // Paint the status before the UI thread rebuilds the two grids.
        _status.Update();
        RenderModel(model);
    }

    private void RenderModel(string? model)
    {
        if (_report is null || _settings is null) return;
        _selectedModel = model;
        _totalTab.Selected = model is null;
        _free3Tab.Selected = model == InspectionProtocol.Free3;
        _free5Tab.Selected = model == InspectionProtocol.Free5;

        var records = _report.Sizes.Where(size => model is null || size.Model == model).ToArray();
        var sizes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var mapping in _settings.SizeMappings)
            sizes.TryAdd(InspectionProtocol.SizeAlias(mapping.Protocol), mapping.Display);
        foreach (var size in records.Select(record => record.Size).Distinct().Order(StringComparer.Ordinal))
            sizes.TryAdd(size, size);

        // Only the same named defect is combined across models. A code can mean different defects on each model.
        var defects = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (key, issue) in _definitions.OrderBy(entry => entry.Key.Code))
            if (issue.IsActive && (model is null || key.Model.Length == 0 || key.Model == model))
                defects.TryAdd(issue.Name, issue.GetDisplayName(_settings.Language));

        var details = new Dictionary<(string Model, int Code), string>();
        foreach (var record in records)
        foreach (var code in record.DefectCounts.Keys)
        {
            var key = (record.Model, code);
            if (details.ContainsKey(key)) continue;
            var issue = _definitions.GetValueOrDefault(key) ?? _definitions.GetValueOrDefault((string.Empty, code));
            var modelName = _settings.ResolveModelDisplayValue(record.Model);
            var label = issue?.Name ?? $"ISSUE {code:D2} ({modelName})";
            defects.TryAdd(label, issue?.GetDisplayName(_settings.Language) ?? TextForGrid(label));
            details.Add(key, label);
        }

        UpdateGrids(() =>
        {
            FillGrid(_shift1Grid, sizes, defects, records.Where(size => size.Shift == 1), details);
            FillGrid(_shift2Grid, sizes, defects, records.Where(size => size.Shift == 2), details);
            SetStatus(records.Length == 0 ? "NO SAVES IN THESE SHIFTS" : string.Empty);
        });
    }

    private void UpdateGrids(Action update)
    {
        var window = IsHandleCreated && Visible ? Handle : 0;
        // Hold redraw at the window level until both grids and the toolbar are ready to repaint together.
        if (window != 0) SendMessage(window, WmSetRedraw, 0, 0);
        try
        {
            update();
            UpdateScrollBar(_shift1Grid, _shift1Scroll);
            UpdateScrollBar(_shift2Grid, _shift2Scroll);
        }
        finally
        {
            if (window != 0)
            {
                SendMessage(window, WmSetRedraw, 1, 0);
                RedrawWindow(window, 0, 0, RedrawDashboard);
            }
        }
    }

    [DllImport("user32.dll", EntryPoint = "SendMessageW")]
    private static extern nint SendMessage(nint window, int message, nint wParam, nint lParam);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RedrawWindow(nint window, nint updateRectangle, nint updateRegion, uint flags);

    private void FillGrid(DataGridView grid, Dictionary<string, string> sizes, Dictionary<string, string> defects,
        IEnumerable<ProductionSizeTotals> records, Dictionary<(string Model, int Code), string> details)
    {
        var bySize = records.ToLookup(record => record.Size, StringComparer.OrdinalIgnoreCase);
        var counts = sizes.Keys.Select(size => bySize[size].Sum(record => record.Count)).ToArray();
        var leftCounts = sizes.Keys.Select(size => bySize[size].Sum(record => record.LeftCount)).ToArray();
        var rightCounts = sizes.Keys.Select(size => bySize[size].Sum(record => record.RightCount)).ToArray();
        var defective = sizes.Keys.Select(size => bySize[size].Sum(record => record.Defective)).ToArray();
        var rates = counts.Select((count, index) => DefectRate(defective[index], count)).ToArray();
        var defectCounts = records.SelectMany(record => record.DefectCounts.Select(defect =>
                (record.Size, Name: details[(record.Model, defect.Key)], Count: defect.Value)))
            .ToLookup(defect => defect.Name, StringComparer.OrdinalIgnoreCase);

        grid.SuspendLayout();
        try
        {
            grid.Rows.Clear();
            grid.Columns.Clear();
            var scale = DeviceDpi / 96F;
            var caption = new DataGridViewTextBoxColumn
            {
                HeaderText = TextForGrid("RESULT"), AutoSizeMode = DataGridViewAutoSizeColumnMode.None, Frozen = true,
                Width = Math.Clamp(grid.Parent!.ClientSize.Width / 5, (int)(160 * scale), (int)(260 * scale)),
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft, WrapMode = DataGridViewTriState.True,
                    Padding = new Padding((int)(8 * scale), 0, 4, 0)
                }
            };
            caption.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            var totalColumn = CreateQuantityColumn(TextForGrid("TOTAL"), (int)(76 * scale));
            totalColumn.FillWeight = 130F;
            totalColumn.DefaultCellStyle.BackColor = TotalFill;
            totalColumn.DefaultCellStyle.Font = _emphasisFont;
            grid.Columns.AddRange([caption, .. sizes.Values.Select(size => CreateQuantityColumn(size, (int)(52 * scale))), totalColumn]);

            var totalRow = CreateCountRow(grid, TextForGrid("TOTAL COUNT"), counts, showZeros: true);
            totalRow.DefaultCellStyle.BackColor = TotalFill;
            totalRow.DefaultCellStyle.Font = _emphasisFont;
            var passRow = CreateCountRow(grid, TextForGrid("PASS"), counts.Zip(defective, (count, bad) => count - bad).ToArray());
            passRow.DefaultCellStyle.Font = _emphasisFont;
            var defectiveRow = CreateCountRow(grid, TextForGrid("DEFECTIVE"), defective);
            defectiveRow.DefaultCellStyle.Font = _emphasisFont;
            for (var i = 0; i < defective.Length; i++)
                if (defective[i] != 0) MarkDefect(defectiveRow.Cells[i + 1]);
            var detailPadding = new Padding((int)(22 * scale), 0, 4, 0);
            var leftRow = CreateCountRow(grid, TextForGrid("LEFT SHOE"), leftCounts, showZeros: true);
            var rightRow = CreateCountRow(grid, TextForGrid("RIGHT SHOE"), rightCounts, showZeros: true);
            leftRow.Cells[0].Style.Padding = detailPadding;
            rightRow.Cells[0].Style.Padding = detailPadding;
            var rows = new List<DataGridViewRow> { totalRow, leftRow, rightRow, passRow, defectiveRow };
            foreach (var defect in defects)
            {
                var byDefectSize = defectCounts[defect.Key].ToLookup(item => item.Size, StringComparer.OrdinalIgnoreCase);
                var values = sizes.Keys.Select(size => byDefectSize[size].Sum(item => item.Count)).ToArray();
                var row = CreateCountRow(grid, defect.Value, values);
                row.Cells[0].Style.Padding = detailPadding;
                rows.Add(row);
            }
            var rateRow = new DataGridViewRow();
            rateRow.CreateCells(grid, [TextForGrid("DEFECT RATE"), .. rates.Cast<object>(), DefectRate(defective.Sum(), counts.Sum())]);
            rateRow.DefaultCellStyle.Font = _emphasisFont;
            var highestRate = counts.Select((count, index) => count == 0 ? 0D : (double)defective[index] / count).Max();
            for (var i = 0; i < counts.Length; i++)
                if (defective[i] != 0 && (double)defective[i] / counts[i] == highestRate) MarkDefect(rateRow.Cells[i + 1]);
            rows.Add(rateRow);
            grid.Rows.AddRange([.. rows]);
            grid.ClearSelection();

            grid.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders);
            var available = grid.ClientSize.Height - grid.ColumnHeadersHeight - 2;
            var rowHeight = Math.Clamp(available / grid.Rows.Count, (int)(22 * scale), (int)(38 * scale));
            foreach (DataGridViewRow row in grid.Rows) row.Height = Math.Max(row.Height, rowHeight);
        }
        finally { grid.ResumeLayout(); }
    }

    private void ConfigureGrid(DataGridView grid, VScrollBar scroll)
    {
        grid.ReadOnly = true;
        grid.BorderStyle = BorderStyle.FixedSingle;
        // The grid uses the system width for its vertical bar. Dock a wider bar beside it instead.
        grid.ScrollBars = ScrollBars.Horizontal;
        grid.AllowUserToAddRows = grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = grid.AllowUserToResizeColumns = false;
        grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.BackgroundColor = Color.White;
        grid.GridColor = Color.FromArgb(178, 194, 216);
        grid.EnableHeadersVisualStyles = false;
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.White, ForeColor = Ink,
            SelectionBackColor = Color.White, SelectionForeColor = Ink, NullValue = "—"
        };
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 254);
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            Alignment = DataGridViewContentAlignment.MiddleCenter, BackColor = Color.FromArgb(223, 233, 246),
            ForeColor = Ink, Font = _emphasisFont, Padding = new Padding(3, 1, 3, 1)
        };
        grid.SelectionChanged += (_, _) => grid.ClearSelection();
        scroll.Scroll += (_, e) =>
        {
            ScrollToRow(grid, e.NewValue);
            e.NewValue = Math.Max(0, grid.FirstDisplayedScrollingRowIndex);
        };
        grid.Scroll += (_, e) =>
        {
            if (scroll.Visible && e.ScrollOrientation == ScrollOrientation.VerticalScroll)
                scroll.Value = Math.Clamp(grid.FirstDisplayedScrollingRowIndex, 0, scroll.Maximum - scroll.LargeChange + 1);
        };
        grid.Parent!.SizeChanged += (_, _) =>
        {
            if (grid.IsHandleCreated) grid.BeginInvoke(() => UpdateScrollBar(grid, scroll));
        };
        grid.DpiChangedAfterParent += (_, _) => UpdateScrollBar(grid, scroll);

        var wheelDelta = 0;
        grid.MouseWheel += (_, e) =>
        {
            if (!scroll.Visible || (ModifierKeys & (Keys.Control | Keys.Shift | Keys.Alt)) != Keys.None) return;
            if (e is HandledMouseEventArgs handled) handled.Handled = true;
            wheelDelta += e.Delta;
            var notches = wheelDelta / 120;
            wheelDelta %= 120;
            var lines = SystemInformation.MouseWheelScrollLines;
            var lastTopRow = scroll.Maximum - scroll.LargeChange + 1;
            ScrollToRow(grid, Math.Clamp(scroll.Value - notches * (lines < 0 ? scroll.LargeChange : lines), 0, lastTopRow));
        };
    }

    private static void UpdateScrollBar(DataGridView grid, VScrollBar scroll)
    {
        if (!grid.IsHandleCreated || grid.IsDisposed) return;
        scroll.Width = grid.LogicalToDeviceUnits(TouchScrollWidth);
        var tableSize = grid.Parent!.ClientSize;
        var minimumWidth = grid.Columns.Cast<DataGridViewColumn>().Sum(column => column.Frozen ? column.Width : column.MinimumWidth);
        var rowSpace = tableSize.Height - grid.ColumnHeadersHeight - 2; // The grid has a one-pixel border.
        var horizontalBarHeight = SystemInformation.HorizontalScrollBarHeight;
        var spaceWithoutVerticalBar = rowSpace - (minimumWidth > tableSize.Width - 2 ? horizontalBarHeight : 0);
        var needsScroll = spaceWithoutVerticalBar > 0 && grid.Rows.GetRowsHeight(DataGridViewElementStates.Visible) > spaceWithoutVerticalBar;
        scroll.Visible = needsScroll;
        if (!needsScroll)
        {
            if (rowSpace > 0) ScrollToRow(grid, 0);
            return;
        }

        if (minimumWidth > tableSize.Width - scroll.Width - 2) rowSpace -= horizontalBarHeight;
        // The lowest position should show the last page, without leaving blank rows under it.
        var lastTopRow = grid.RowCount - 1;
        var height = grid.Rows[lastTopRow].Height;
        while (lastTopRow > 0 && height + grid.Rows[lastTopRow - 1].Height <= rowSpace)
        {
            lastTopRow--;
            height += grid.Rows[lastTopRow].Height;
        }
        var pageRows = grid.RowCount - lastTopRow;
        scroll.LargeChange = pageRows;
        scroll.Maximum = grid.RowCount - 1;
        ScrollToRow(grid, Math.Min(grid.FirstDisplayedScrollingRowIndex, lastTopRow));
        scroll.Value = Math.Clamp(grid.FirstDisplayedScrollingRowIndex, 0, lastTopRow);
    }

    private static void ScrollToRow(DataGridView grid, int rowIndex)
    {
        if (rowIndex >= 0 && grid.FirstDisplayedScrollingRowIndex >= 0 && rowIndex < grid.RowCount)
            grid.FirstDisplayedScrollingRowIndex = rowIndex;
    }

    private static DataGridViewTextBoxColumn CreateQuantityColumn(string header, int width) =>
        new() { HeaderText = header, MinimumWidth = width, SortMode = DataGridViewColumnSortMode.NotSortable };

    private static DataGridViewRow CreateCountRow(DataGridView grid, string label, int[] values, bool showZeros = false)
    {
        var row = new DataGridViewRow();
        row.CreateCells(grid, [label, .. values.Select(value => value == 0 && !showZeros ? (object)"—" : value), values.Sum()]);
        return row;
    }

    private static string DefectRate(int defective, int count) => count == 0 ? "—" :
        (100D * defective / count).ToString("0.0", CultureInfo.InvariantCulture) + "%";

    private static void MarkDefect(DataGridViewCell cell)
    {
        cell.Style.BackColor = DefectFill;
        cell.Style.ForeColor = DefectInk;
    }

    private string TextForGrid(string english) => UiLocalization.Text(this, "ProductionDashboardForm.Grid", english);
}
