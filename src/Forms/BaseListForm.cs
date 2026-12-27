using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms
{
    public class BaseListForm : Form
    {
        protected string TableName;
        protected string ScreenTitle;
        protected DataTable data;
        protected Label lblTitle, lblSubtitle, lblCount;
        protected TextBox txtSearch;
        protected DataGridView grid;
        protected Button btnAdd, btnEdit, btnDelete, btnRefresh, btnExport;

        public BaseListForm()
        {
            InitializeBase();
        }

        protected void Configure(string table, string title)
        {
            TableName = table;
            ScreenTitle = title;
            lblTitle.Text = title;
            lblSubtitle.Text = "Tìm kiếm, cập nhật và theo dõi dữ liệu " + title.ToLowerInvariant() + ".";
            Text = title;
        }

        private void InitializeBase()
        {
            Theme.Apply(this);
            ClientSize = new Size(1080, 690);
            MinimumSize = new Size(880, 560);
            Text = "HOLLY WOOD FURNITURE";

            Panel pageHead = new Panel
            {
                Dock = DockStyle.Top,
                Height = 96,
                BackColor = Theme.Canvas,
                Padding = new Padding(28, 18, 28, 8)
            };
            Controls.Add(pageHead);

            lblTitle = new Label
            {
                Text = "Danh mục",
                Font = Theme.PageTitle,
                ForeColor = Theme.Ink,
                AutoSize = true,
                Location = new Point(28, 18),
                UseMnemonic = false
            };
            pageHead.Controls.Add(lblTitle);

            lblSubtitle = new Label
            {
                UseMnemonic = false,
                Text = "Quản lý dữ liệu dùng chung trong hệ thống.",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(30, 59)
            };
            pageHead.Controls.Add(lblSubtitle);
            Theme.LayoutPageHeading(pageHead, lblTitle, lblSubtitle);

            Panel toolsHost = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Theme.Canvas,
                Padding = new Padding(24, 0, 24, 10)
            };
            Controls.Add(toolsHost);
            toolsHost.BringToFront();

            TableLayoutPanel tools = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(14, 12, 14, 10),
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            tools.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tools.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            tools.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            toolsHost.Controls.Add(tools);
            UiKit.WireRounded(tools, 9);

            Panel searchHost = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 1, 16, 1), BackColor = Theme.Canvas, Padding = new Padding(10, 6, 10, 4) };
            UiKit.WireRounded(searchHost, 7);
            txtSearch = new TextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9.3F),
                BackColor = Theme.Canvas,
                ForeColor = Theme.Ink,
                Margin = new Padding(0)
            };
            UiKit.SetCue(txtSearch, "Tìm theo mã, tên hoặc nội dung...");
            txtSearch.TextChanged += delegate { ApplyFilter(); UpdateCount(); };
            searchHost.Controls.Add(txtSearch);
            tools.Controls.Add(searchHost, 0, 0);

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoScroll = true,
                Margin = new Padding(0),
                Padding = new Padding(0, 1, 0, 0)
            };
            tools.Controls.Add(actions, 1, 0);

            btnExport = MakeBtn("In", false, 105);
            btnRefresh = MakeBtn("↻  Làm mới", false, 105);
            btnDelete = MakeBtn("Xóa", false, 76);
            btnDelete.ForeColor = Theme.Red;
            btnEdit = MakeBtn("Sửa", false, 76);
            btnAdd = MakeBtn("＋  Thêm mới", true, 118);

            actions.Controls.Add(btnExport);
            actions.Controls.Add(btnRefresh);
            actions.Controls.Add(btnDelete);
            actions.Controls.Add(btnEdit);
            actions.Controls.Add(btnAdd);

            btnAdd.Click += delegate { AddRecord(); };
            btnEdit.Click += delegate { EditRecord(); };
            btnDelete.Click += delegate { DeleteRecord(); };
            btnRefresh.Click += delegate { txtSearch.Clear(); LoadData(); };
            btnExport.Click += delegate { ExportCsv(); };

            Panel host = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 2, 24, 24),
                BackColor = Theme.Canvas
            };
            Controls.Add(host);
            host.BringToFront();

            Panel gridCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(1)
            };
            host.Controls.Add(gridCard);
            UiKit.WireRounded(gridCard, 9);

            Panel foot = new Panel { Dock = DockStyle.Bottom, Height = 38, BackColor = Color.White, Padding = new Padding(14, 8, 14, 4) };
            lblCount = new Label { Dock = DockStyle.Left, AutoSize = false, Width = 260, ForeColor = Theme.Muted, Font = new Font("Segoe UI", 8.4F), Text = "0 bản ghi" };
            foot.Controls.Add(lblCount);
            gridCard.Controls.Add(foot);

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None
            };
            Theme.StyleGrid(grid);
            grid.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) EditRecord(); };
            gridCard.Controls.Add(grid);
            grid.BringToFront();

            Shown += delegate { LoadData(); };
        }

        private Button MakeBtn(string text, bool primary, int width)
        {
            Button b = new Button
            {
                Text = text,
                Size = new Size(width, 36),
                Margin = new Padding(7, 0, 0, 0)
            };
            if (primary) Theme.StylePrimary(b); else Theme.StyleSecondary(b);
            b.AutoSize = true; b.AutoSizeMode = AutoSizeMode.GrowOnly; b.MinimumSize = new Size(width, 36); b.Padding = new Padding(8,0,8,0);
            return b;
        }

        protected virtual string SelectSql { get { return "SELECT * FROM [" + TableName + "]"; } }

        protected virtual void LoadData()
        {
            if (string.IsNullOrEmpty(TableName)) return;
            try
            {
                data = Db.Query(SelectSql);
                grid.DataSource = data;
                GridPresentation.Apply(grid);
                ApplyFilter();
                UpdateCount();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected virtual void ApplyFilter()
        {
            if (data == null) return;
            string q = GridPresentation.EscapeSearchText(txtSearch.Text);
            if (q.Length == 0)
            {
                data.DefaultView.RowFilter = "";
                return;
            }
            string expr = string.Join(" OR ", data.Columns.Cast<DataColumn>()
                .Where(c => c.DataType == typeof(string))
                .Select(c => "CONVERT([" + c.ColumnName + "], 'System.String') LIKE '%" + q + "%'"));
            if (expr.Length > 0)
            {
                try { data.DefaultView.RowFilter = expr; } catch { }
            }
        }

        protected void UpdateCount()
        {
            if (lblCount == null) return;
            int showing = data == null ? 0 : data.DefaultView.Count;
            int total = data == null ? 0 : data.Rows.Count;
            lblCount.Text = showing == total ? total.ToString("N0") + " bản ghi" : showing.ToString("N0") + " / " + total.ToString("N0") + " bản ghi";
        }

        protected DataRow SelectedRow()
        {
            if (grid.CurrentRow == null) return null;
            DataRowView drv = grid.CurrentRow.DataBoundItem as DataRowView;
            return drv == null ? null : drv.Row;
        }

        protected virtual void AddRecord()
        {
            using (FrmRecordEditor f = new FrmRecordEditor(TableName))
                if (f.ShowDialog(this) == DialogResult.OK) LoadData();
        }

        protected virtual void EditRecord()
        {
            DataRow r = SelectedRow();
            if (r == null) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chọn dòng cần xem hoặc chỉnh sửa."); return; }
            try
            {
                var keys = TableSchema.Get(TableName).Where(c => c.IsPrimaryKey).ToList();
                if (keys.Count == 0) throw new Exception("Không xác định được khóa chính.");
                if (keys.Any(k => !r.Table.Columns.Contains(k.Name))) throw new Exception("Dữ liệu hiển thị thiếu khóa để mở hồ sơ.");
                var ps = keys.Select((c, i) => new SqlParameter("@p" + i, r[c.Name])).ToArray();
                string where = string.Join(" AND ", keys.Select((c, i) => "[" + c.Name + "]=@p" + i));
                DataTable full = Db.Query("SELECT * FROM [" + TableName + "] WHERE " + where, ps);
                if (full.Rows.Count == 0) throw new Exception("Không tìm thấy hồ sơ gốc.");
                using (FrmRecordEditor f = new FrmRecordEditor(TableName, full.Rows[0]))
                    if (f.ShowDialog(this) == DialogResult.OK) LoadData();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không thể mở hồ sơ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected virtual void DeleteRecord()
        {
            DataRow r = SelectedRow();
            if (r == null) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chọn dòng cần xóa."); return; }
            if (QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Xóa bản ghi đang chọn? Hệ thống sẽ chặn nếu dữ liệu đã phát sinh nghiệp vụ.",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                var keys = TableSchema.Get(TableName).Where(c => c.IsPrimaryKey).ToList();
                if (keys.Count == 0) throw new Exception("Không xác định được khóa chính.");
                SqlParameter[] ps = keys.Select((c, i) => new SqlParameter("@p" + i, r[c.Name])).ToArray();
                string where = string.Join(" AND ", keys.Select((c, i) => "[" + c.Name + "]=@p" + i));
                string obj = string.Join("/", keys.Select(c => Convert.ToString(r[c.Name])));
                Db.Execute("DELETE FROM [" + TableName + "] WHERE " + where, ps);
                Db.Log("Xóa " + ScreenTitle, obj, "Xóa hồ sơ danh mục.");
                LoadData();  
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex, TableName, true), "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected void ExportCsv()
        {
            FrmBaoCaoPreview.ShowGrid(this, ScreenTitle, grid);
        }
    }
}
