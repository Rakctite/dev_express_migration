using System.ComponentModel;

namespace VJ_SIPING_INSPECTOR_SYSTEM.Presentation;

partial class ProductionDashboardForm
{
    private TableLayoutPanel _rootLayout = null!;
    private TableLayoutPanel _headerLayout = null!;
    private TableLayoutPanel _toolbar = null!;
    private Label _heading = null!;
    private Label _equipmentIdentity = null!;
    private Label _date = null!;
    private Label _status = null!;
    private Label _shift1Heading = null!;
    private Label _shift2Heading = null!;
    private TouchButton _close = null!;
    private TouchButton _totalTab = null!;
    private TouchButton _free3Tab = null!;
    private TouchButton _free5Tab = null!;
    private Panel _shift1Table = null!;
    private Panel _shift2Table = null!;
    private DataGridView _shift1Grid = null!;
    private DataGridView _shift2Grid = null!;
    private VScrollBar _shift1Scroll = null!;
    private VScrollBar _shift2Scroll = null!;

    private void InitializeComponent()
    {
        ComponentResourceManager resources = new ComponentResourceManager(typeof(ProductionDashboardForm));
        _rootLayout = new TableLayoutPanel();
        _headerLayout = new TableLayoutPanel();
        _toolbar = new TableLayoutPanel();
        _heading = new Label();
        _equipmentIdentity = new Label();
        _date = new Label();
        _status = new Label();
        _shift1Heading = new Label();
        _shift2Heading = new Label();
        _close = new TouchButton();
        _totalTab = new TouchButton();
        _free3Tab = new TouchButton();
        _free5Tab = new TouchButton();
        _shift1Table = new Panel();
        _shift2Table = new Panel();
        _shift1Grid = new DataGridView();
        _shift2Grid = new DataGridView();
        _shift1Scroll = new VScrollBar();
        _shift2Scroll = new VScrollBar();
        SuspendLayout();

        _rootLayout.Name = "_rootLayout";
        _rootLayout.Dock = DockStyle.Fill;
        _rootLayout.Padding = new Padding(8);
        _rootLayout.ColumnCount = 1;
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _rootLayout.RowCount = 6;
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        _headerLayout.Name = "_headerLayout";
        _headerLayout.Dock = DockStyle.Fill;
        _headerLayout.Margin = new Padding(0);
        _headerLayout.BackColor = Color.FromArgb(24, 34, 57);
        _headerLayout.ColumnCount = 3;
        _headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
        _headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
        _headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
        _headerLayout.RowCount = 1;
        _headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _headerLayout.Controls.Add(_heading, 0, 0);
        _headerLayout.Controls.Add(_equipmentIdentity, 1, 0);
        _headerLayout.Controls.Add(_close, 2, 0);

        _toolbar.Name = "_toolbar";
        _toolbar.Dock = DockStyle.Fill;
        _toolbar.Margin = new Padding(0);
        _toolbar.ColumnCount = 5;
        _toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
        _toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
        _toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
        _toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
        _toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _toolbar.RowCount = 1;
        _toolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _toolbar.Controls.Add(_date, 0, 0);
        _toolbar.Controls.Add(_totalTab, 1, 0);
        _toolbar.Controls.Add(_free3Tab, 2, 0);
        _toolbar.Controls.Add(_free5Tab, 3, 0);
        _toolbar.Controls.Add(_status, 4, 0);

        _heading.Name = "_heading";
        _heading.Dock = DockStyle.Fill;
        _heading.Margin = new Padding(0);
        _heading.Padding = new Padding(10, 0, 4, 0);
        _heading.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        _heading.ForeColor = Color.White;
        _heading.TextAlign = ContentAlignment.MiddleLeft;
        _heading.Text = "MIRS | TODAY’S PRODUCTION STATUS";

        _equipmentIdentity.Name = "_equipmentIdentity";
        _equipmentIdentity.Dock = DockStyle.Fill;
        _equipmentIdentity.Margin = new Padding(0);
        _equipmentIdentity.Padding = new Padding(4, 0, 12, 0);
        _equipmentIdentity.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _equipmentIdentity.ForeColor = Color.FromArgb(223, 233, 246);
        _equipmentIdentity.TextAlign = ContentAlignment.MiddleRight;
        _equipmentIdentity.Text = "LINE —  ·  MACHINE —  ·  WORKSTATION ID —";

        _date.Name = "_date";
        _date.Dock = DockStyle.Fill;
        _date.Margin = new Padding(0);
        _date.Padding = new Padding(10, 0, 4, 0);
        _date.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        _date.TextAlign = ContentAlignment.MiddleLeft;

        _status.Name = "_status";
        _status.Dock = DockStyle.Fill;
        _status.Margin = new Padding(0);
        _status.Padding = new Padding(4, 0, 8, 0);
        _status.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _status.TextAlign = ContentAlignment.MiddleRight;

        _shift1Heading.Name = "_shift1Heading";
        _shift1Heading.Dock = DockStyle.Fill;
        _shift1Heading.Margin = new Padding(0);
        _shift1Heading.Padding = new Padding(10, 0, 4, 0);
        _shift1Heading.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _shift1Heading.BackColor = Color.FromArgb(38, 94, 207);
        _shift1Heading.ForeColor = Color.White;
        _shift1Heading.TextAlign = ContentAlignment.MiddleLeft;
        _shift1Heading.Text = "SHIFT 1    06:00 – 14:00";

        _shift2Heading.Name = "_shift2Heading";
        _shift2Heading.Dock = DockStyle.Fill;
        _shift2Heading.Margin = new Padding(0);
        _shift2Heading.Padding = new Padding(10, 0, 4, 0);
        _shift2Heading.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _shift2Heading.BackColor = Color.FromArgb(58, 95, 136);
        _shift2Heading.ForeColor = Color.White;
        _shift2Heading.TextAlign = ContentAlignment.MiddleLeft;
        _shift2Heading.Text = "SHIFT 2    14:00 – 22:00";

        _close.Name = "_close";
        _close.Dock = DockStyle.Fill;
        _close.Margin = new Padding(7, 6, 7, 6);
        _close.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _close.Text = "CLOSE";
        _close.DialogResult = DialogResult.Cancel;

        _totalTab.Name = "_totalTab";
        _totalTab.Dock = DockStyle.Fill;
        _totalTab.Margin = new Padding(0, 5, 6, 5);
        _totalTab.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _totalTab.Text = "TOTAL";
        _totalTab.Selected = true;

        _free3Tab.Name = "_free3Tab";
        _free3Tab.Dock = DockStyle.Fill;
        _free3Tab.Margin = new Padding(0, 5, 6, 5);
        _free3Tab.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _free3Tab.Text = "FREE3.0";

        _free5Tab.Name = "_free5Tab";
        _free5Tab.Dock = DockStyle.Fill;
        _free5Tab.Margin = new Padding(0, 5, 6, 5);
        _free5Tab.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _free5Tab.Text = "FREE5.0";

        _shift1Table.Name = "_shift1Table";
        _shift1Table.Dock = DockStyle.Fill;
        _shift1Table.Margin = new Padding(0, 0, 0, 7);
        _shift1Table.Controls.Add(_shift1Grid);
        _shift1Table.Controls.Add(_shift1Scroll);

        _shift2Table.Name = "_shift2Table";
        _shift2Table.Dock = DockStyle.Fill;
        _shift2Table.Margin = new Padding(0);
        _shift2Table.Controls.Add(_shift2Grid);
        _shift2Table.Controls.Add(_shift2Scroll);

        _shift1Grid.Name = "_shift1Grid";
        _shift1Grid.Dock = DockStyle.Fill;
        _shift1Grid.Font = new Font("Segoe UI", 10F);
        _shift1Grid.TabStop = false;

        _shift2Grid.Name = "_shift2Grid";
        _shift2Grid.Dock = DockStyle.Fill;
        _shift2Grid.Font = new Font("Segoe UI", 10F);
        _shift2Grid.TabStop = false;

        _shift1Scroll.Name = "_shift1Scroll";
        _shift1Scroll.Dock = DockStyle.Right;
        _shift1Scroll.Visible = false;

        _shift2Scroll.Name = "_shift2Scroll";
        _shift2Scroll.Dock = DockStyle.Right;
        _shift2Scroll.Visible = false;

        _rootLayout.Controls.Add(_headerLayout, 0, 0);
        _rootLayout.Controls.Add(_toolbar, 0, 1);
        _rootLayout.Controls.Add(_shift1Heading, 0, 2);
        _rootLayout.Controls.Add(_shift1Table, 0, 3);
        _rootLayout.Controls.Add(_shift2Heading, 0, 4);
        _rootLayout.Controls.Add(_shift2Table, 0, 5);
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(240, 244, 250);
        ForeColor = Color.FromArgb(24, 34, 57);
        Font = new Font("Segoe UI", 11F);
        ClientSize = new Size(1360, 800);
        CancelButton = _close;
        Controls.Add(_rootLayout);
        FormBorderStyle = FormBorderStyle.None;
        Icon = (Icon)resources.GetObject("$this.Icon")!;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "MIRS | TODAY’S PRODUCTION STATUS";
        ResumeLayout(false);
    }
}
