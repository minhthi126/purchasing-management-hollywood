using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms
{
    public class WorkflowFormBase : Form
    {
        protected Label lblTitle, lblHint, lblCount;
        protected DataGridView grid;
        protected TextBox txtSearch;
        protected Button btnNew, btnOpen, btnAction, btnRefresh, btnPrint;
        protected string QuerySql, ScreenTitle, ActionText;
        protected DataTable data;

        public WorkflowFormBase() { InitializeBase(); }

        protected void Configure(string title, string sql, string action = "XỬ LÝ NGHIỆP VỤ")
        {
            ScreenTitle = title; QuerySql = sql; ActionText = action;
            lblTitle.Text = title; btnAction.Text = action; Text = title;
        }

        protected void SetHint(string hint) { lblHint.Text = hint; }

        private void InitializeBase()
        {
            Theme.Apply(this);
            ClientSize = new Size(1180, 760);
            MinimumSize = new Size(0, 0);

            Panel pageHead = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Theme.Canvas, Padding = new Padding(28, 18, 28, 8) };
            Controls.Add(pageHead);
            lblTitle = new Label {
                UseMnemonic = false, Text = "Nghiệp vụ", Font = Theme.PageTitle, ForeColor = Theme.Ink, AutoSize = true, Location = new Point(28, 18) };
            pageHead.Controls.Add(lblTitle);
            lblHint = new Label {
                UseMnemonic = false, Text = "Theo dõi trạng thái và thực hiện bước tiếp theo theo đúng quy trình.", ForeColor = Theme.Muted, Font = new Font("Segoe UI", 9F), AutoSize = true, Location = new Point(30, 60) };
            pageHead.Controls.Add(lblHint);
            Theme.LayoutPageHeading(pageHead, lblTitle, lblHint);

            Panel toolHost = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Theme.Canvas, Padding = new Padding(24, 0, 24, 10) };
            Controls.Add(toolHost); toolHost.BringToFront();
            TableLayoutPanel tools = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14, 12, 14, 10), ColumnCount = 2, RowCount = 1 };
            tools.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
            tools.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 69F));
            toolHost.Controls.Add(tools); UiKit.WireRounded(tools, 9);

            Panel searchHost = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Canvas, Margin = new Padding(0, 1, 16, 1), Padding = new Padding(10, 6, 10, 4) };
            UiKit.WireRounded(searchHost, 7);
            txtSearch = new TextBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, BackColor = Theme.Canvas, ForeColor = Theme.Ink, Font = new Font("Segoe UI", 9.3F) };
            UiKit.SetCue(txtSearch, "Tìm mã, nhà cung cấp, trạng thái...");
            txtSearch.TextChanged += delegate { Filter(); UpdateCount(); };
            searchHost.Controls.Add(txtSearch); tools.Controls.Add(searchHost, 0, 0);

            FlowLayoutPanel actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, AutoScroll = true, Padding = new Padding(0, 1, 0, 0), Margin = new Padding(0) };
            tools.Controls.Add(actions, 1, 0);
            btnPrint = Btn("In", false, 103);
            btnRefresh = Btn("↻  Làm mới", false, 102);
            btnAction = Btn("Xử lý", true, 140);
            btnOpen = Btn("Xem chi tiết", false, 112);
            btnNew = Btn("＋  Tạo mới", true, 108);
            actions.Controls.Add(btnPrint); actions.Controls.Add(btnRefresh); actions.Controls.Add(btnAction); actions.Controls.Add(btnOpen); actions.Controls.Add(btnNew);

            btnNew.Click += delegate { OnNew(); };
            btnOpen.Click += delegate { OnOpen(); };
            btnAction.Click += delegate { OnAction(); };
            btnRefresh.Click += delegate { txtSearch.Clear(); LoadData(); };
            btnPrint.Click += delegate { ExportCurrent(); };

            Panel host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 2, 24, 24), BackColor = Theme.Canvas };
            Controls.Add(host); host.BringToFront();
            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(1) };
            UiKit.WireRounded(card, 9); host.Controls.Add(card);

            Panel footer = new Panel { Dock = DockStyle.Bottom, Height = 38, BackColor = Color.White, Padding = new Padding(14, 8, 14, 4) };
            lblCount = new Label { Dock = DockStyle.Left, AutoSize = false, Width = 300, Text = "0 bản ghi", ForeColor = Theme.Muted, Font = new Font("Segoe UI", 8.4F) };
            footer.Controls.Add(lblCount); card.Controls.Add(footer);

            grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
            Theme.StyleGrid(grid); GridPresentation.Apply(grid);
            grid.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) OnOpen(); };
            card.Controls.Add(grid); grid.BringToFront();
            Shown += delegate { LoadData(); };
        }

        private Button Btn(string text, bool primary, int width)
        {
            Button b = new Button { Text = text, Size = new Size(width, 36), Margin = new Padding(7, 0, 0, 0) };
            if (primary) Theme.StylePrimary(b); else Theme.StyleSecondary(b);
            b.AutoSize = true; b.AutoSizeMode = AutoSizeMode.GrowOnly; b.MinimumSize = new Size(width, 36); b.Padding = new Padding(8,0,8,0);
            return b;
        }

        protected DataRow CurrentRow()
        {
            DataRowView drv = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as DataRowView;
            return drv == null ? null : drv.Row;
        }

        protected virtual void LoadData()
        {
            try
            {
                data = Db.Query(QuerySql);
                grid.DataSource = data;
                GridPresentation.Apply(grid);
                Filter();
                UpdateCount();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không tải được dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Filter()
        {
            if (data == null) return;
            string q = GridPresentation.EscapeSearchText(txtSearch.Text);
            if (q == "") { data.DefaultView.RowFilter = ""; return; }
            List<string> parts = new List<string>();
            foreach (DataColumn c in data.Columns)
                if (c.DataType == typeof(string)) parts.Add("CONVERT([" + c.ColumnName + "], 'System.String') LIKE '%" + q + "%'");
            try { data.DefaultView.RowFilter = string.Join(" OR ", parts); } catch { }
        }

        private void UpdateCount()
        {
            if (data == null) { lblCount.Text = "0 bản ghi"; return; }
            int showing = data.DefaultView.Count, total = data.Rows.Count;
            lblCount.Text = showing == total ? total.ToString("N0") + " bản ghi" : showing.ToString("N0") + " / " + total.ToString("N0") + " bản ghi";
        }

        protected virtual void OnNew() { }
        protected virtual void OnOpen() { }
        protected virtual void OnAction() { }

        protected void ExportCurrent()
        {
            FrmBaoCaoPreview.ShowGrid(this, ScreenTitle, grid);
        }
    }
}
