using System;
using System.Data;
using System.Globalization;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms
{
    public class ReportFormBase : Form
    {
        protected Label lblTitle, lblSubtitle, lblKpi1, lblKpi2, lblKpi3;
        private Label kpi1Caption, kpi2Caption, kpi3Caption, kpi4Caption, lblKpi4;
        private TableLayoutPanel kpiHost;
        private string reportPeriod;
        private Label lblResult;
        private bool arrangingGrid;
        private bool gridReady;
        protected DateTimePicker dtFrom, dtTo;
        protected DataGridView grid;
        protected Button btnView, btnPrint;
        protected string Sql;
        protected DataTable data;

        public ReportFormBase()
        {
            Theme.Apply(this);
            ClientSize = new Size(1180, 760);
            MinimumSize = new Size(0, 0);

            Panel head = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Theme.Canvas, Padding = new Padding(16, 4, 16, 4) };
            Controls.Add(head);
            lblTitle = new Label { Font = new Font("Segoe UI Semibold", 14F), ForeColor = Theme.Ink, AutoSize = true, Location = new Point(28, 18), Text = "Báo cáo", UseMnemonic = false };
            head.Controls.Add(lblTitle);
            lblSubtitle = new Label { Font = new Font("Segoe UI", 9F), ForeColor = Theme.Muted, AutoSize = true, Location = new Point(30, 60), Text = "Lọc dữ liệu theo thời gian, xem kết quả và in báo cáo.", UseMnemonic = false };
            head.Controls.Add(lblSubtitle);
            lblSubtitle.Visible = false;
            lblTitle.Location = new Point(16, 10);

            Panel filterHost = new Panel { Dock = DockStyle.Top, Height = 78, BackColor = Theme.Canvas, Padding = new Padding(12, 0, 12, 6) };
            Controls.Add(filterHost); filterHost.BringToFront();
            Panel filter = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16, 10, 16, 8) };
            filterHost.Controls.Add(filter); UiKit.WireRounded(filter, 9);

            filter.Controls.Add(new Label { Text = "Từ ngày", Location = new Point(18, 11), AutoSize = true, ForeColor = Theme.Muted, Font = new Font("Segoe UI", 8.3F) });
            dtFrom = new DateTimePicker { Location = new Point(18, 34), Width = 150, Height = 32, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today.AddMonths(-3) };
            filter.Controls.Add(dtFrom);
            filter.Controls.Add(new Label { Text = "Đến ngày", Location = new Point(185, 11), AutoSize = true, ForeColor = Theme.Muted, Font = new Font("Segoe UI", 8.3F) });
            dtTo = new DateTimePicker { Location = new Point(185, 34), Width = 150, Height = 32, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Value = DateTime.Today };
            filter.Controls.Add(dtTo);

            btnView = new Button { Text = "Xem báo cáo", Location = new Point(360, 30), Size = new Size(128, 36) };
            Theme.StylePrimary(btnView); filter.Controls.Add(btnView); btnView.Click += delegate { LoadReport(); };
            btnPrint = new Button { Text = "In", Location = new Point(500, 30), Size = new Size(95, 36) };
            Theme.StyleSecondary(btnPrint); filter.Controls.Add(btnPrint); btnPrint.Click += delegate { if (LoadReport()) FrmBaoCaoPreview.ShowGrid(this, lblTitle.Text, grid, reportPeriod + " | " + ReportSummary()); };

            TableLayoutPanel kpis = kpiHost = new TableLayoutPanel { Dock = DockStyle.Top, Height = 90, BackColor = Theme.Canvas, Padding = new Padding(12, 0, 12, 8), ColumnCount = 3, RowCount = 1 };
            kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F)); kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F)); kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            Controls.Add(kpis); kpis.BringToFront();
            lblKpi1 = AddKpi(kpis, 0, "Chỉ tiêu 1");
            lblKpi2 = AddKpi(kpis, 1, "Chỉ tiêu 2");
            lblKpi3 = AddKpi(kpis, 2, "Chỉ tiêu");

            Panel host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 12, 12), BackColor = Theme.Canvas };
            Controls.Add(host); host.BringToFront();
            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(1) };
            UiKit.WireRounded(card, 9); host.Controls.Add(card);
            grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false };
            Theme.StyleGrid(grid); card.Controls.Add(grid);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 3, 6, 3);
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            grid.ScrollBars = ScrollBars.Both;
            lblResult = new Label { Text = "", Dock = DockStyle.Bottom, Height = 26, ForeColor = Theme.Muted, Padding = new Padding(8, 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft };
            card.Controls.Add(lblResult); grid.BringToFront();

            grid.SizeChanged += delegate { if (gridReady) ArrangeGrid(); };
            Shown += delegate { LoadReport(); };
        }

        private Label AddKpi(TableLayoutPanel host, int col, string caption)
        {
            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(col == 0 ? 0 : 7, 0, col == host.ColumnCount - 1 ? 0 : 7, 0), Padding = new Padding(12, 6, 12, 5) };
            UiKit.WireRounded(card, 9); host.Controls.Add(card, col, 0);
            Label cap = new Label { Text = caption, Dock = DockStyle.Top, Height = 34, ForeColor = Theme.Muted, Font = new Font("Segoe UI", 8.5F) };
            Label value = new Label { Text = "—", Dock = DockStyle.Fill, ForeColor = Theme.Forest, Font = new Font("Segoe UI Semibold", 11F), TextAlign = ContentAlignment.MiddleLeft };
            card.Controls.Add(value); card.Controls.Add(cap);
            if (col == 0) kpi1Caption = cap;
            if (col == 1) kpi2Caption = cap;
            if (col == 2) kpi3Caption = cap;
            if (col == 3) kpi4Caption = cap;
            return value;
        }

        protected void Configure(string title, string sql)
        {
            lblTitle.Text = title;
            Text = title;
            Sql = sql;
            if (title == "Đối chiếu theo kỳ" || title == "Theo dõi xác nhận mẫu" || title == "Công nợ & hạn thanh toán")
            {
                kpiHost.ColumnCount = 4; kpiHost.ColumnStyles.Clear();
                for (int i = 0; i < 4; i++) kpiHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                lblKpi4 = AddKpi(kpiHost, 3, "Chỉ tiêu 4");
                foreach (Control c in kpiHost.Controls)
                    c.Margin = new Padding(kpiHost.GetColumn(c) == 0 ? 0 : 7, 0, kpiHost.GetColumn(c) == 3 ? 0 : 7, 0);
            }
        }

        protected virtual bool LoadReport()
        {
            try
            {
                if (dtFrom.Value.Date > dtTo.Value.Date) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Từ ngày phải nhỏ hơn hoặc bằng đến ngày."); return false; }
                gridReady = false;
                data = Db.Query(Sql,
                    new System.Data.SqlClient.SqlParameter("@from", dtFrom.Value.Date),
                    new System.Data.SqlClient.SqlParameter("@to", dtTo.Value.Date));
                grid.DataSource = data;
                reportPeriod = "Từ ngày " + dtFrom.Value.ToString("dd/MM/yyyy") + " đến ngày " + dtTo.Value.ToString("dd/MM/yyyy");
                GridPresentation.Apply(grid);
                ApplyReportHeaders();
                gridReady = true;
                ArrangeGrid();
                UpdateKpi();
                lblResult.Text = data.Rows.Count == 0 ? "Không có dữ liệu trong khoảng ngày đã chọn." : "Đã cập nhật • " + DateTime.Now.ToString("HH:mm:ss");
                return true;
            }
            catch (Exception ex)
            {
                gridReady = false; data = null; grid.DataSource = null; UpdateKpi(); lblResult.Text = "Không tải được báo cáo.";
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Lỗi báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private string ReportSummary()
        {
            string summary = kpi1Caption.Text + ": " + lblKpi1.Text + " | " + kpi2Caption.Text + ": " + lblKpi2.Text + " | " + kpi3Caption.Text + ": " + lblKpi3.Text;
            if (lblKpi4 != null) summary += " | " + kpi4Caption.Text + ": " + lblKpi4.Text;
            return summary;
        }
        private decimal Sum(string col)
        {
            return data == null || !data.Columns.Contains(col) ? 0 : data.Rows.Cast<DataRow>().Where(r => !r.IsNull(col)).Sum(r => Convert.ToDecimal(r[col]));
        }
        private int CountWhere(string col, Func<decimal, bool> predicate)
        {
            return data == null || !data.Columns.Contains(col) ? 0 : data.Rows.Cast<DataRow>().Count(r => !r.IsNull(col) && predicate(Convert.ToDecimal(r[col])));
        }
        private void SetKpi(Label caption, Label value, string name, string content)
        {
            if (caption == null || value == null) return;
            caption.Text = name;
            value.Text = data == null ? "—" : content;
        }

        private void UpdateKpi()
        {
            var rows = data == null ? new DataRow[0] : data.Rows.Cast<DataRow>().ToArray();
            int total = rows.Length;
            string title = lblTitle.Text;
            if (title == "Tiến độ đáp ứng đơn khách")
            {
                var orders = rows.GroupBy(r => Convert.ToString(r["MaDHK"])).ToList();
                int complete = orders.Count(g => g.All(r => !r.IsNull("ConThieu") && Convert.ToDecimal(r["ConThieu"]) == 0));
                SetKpi(kpi1Caption, lblKpi1, "Tổng đơn hàng khách", orders.Count.ToString("N0"));
                SetKpi(kpi2Caption, lblKpi2, "Đơn đã đủ vật tư", complete.ToString("N0"));
                SetKpi(kpi3Caption, lblKpi3, "Đơn còn thiếu vật tư", (orders.Count - complete).ToString("N0"));
            }
            else if (title == "Theo dõi xác nhận mẫu")
            {
                int confirmed = rows.Count(r => Convert.ToString(r["TrangThai"]).Trim() == "Đã xác nhận");
                SetKpi(kpi1Caption, lblKpi1, "Tổng yêu cầu xác nhận mẫu", total.ToString("N0"));
                SetKpi(kpi2Caption, lblKpi2, "Yêu cầu đã xác nhận", confirmed.ToString("N0"));
                SetKpi(kpi3Caption, lblKpi3, "Yêu cầu chưa xác nhận", (total - confirmed).ToString("N0"));
                SetKpi(kpi4Caption, lblKpi4, "Tổng lượt xử lý mẫu", Sum("LuotXuLy").ToString("N0"));
            }
            else if (title == "Giao hàng – kiểm tra chất lượng – hàng bù")
            {
                int missing = CountWhere("ConPhaiDat", v => v > 0);
                SetKpi(kpi1Caption, lblKpi1, "Hạng mục vật tư đặt mua", total.ToString("N0"));
                SetKpi(kpi2Caption, lblKpi2, "Hạng mục đủ SL đạt", (total - missing).ToString("N0"));
                SetKpi(kpi3Caption, lblKpi3, "Hạng mục thiếu SL đạt", missing.ToString("N0"));
            }
            else if (title == "Tổng hợp giá trị mua")
            {
                SetKpi(kpi1Caption, lblKpi1, "Tổng đơn đặt mua", total.ToString("N0"));
                SetKpi(kpi2Caption, lblKpi2, "Giá trị đặt mua (chưa thuế)", CurrencyFormat.Vnd(Sum("GiaTri")));
                SetKpi(kpi3Caption, lblKpi3, "Giá trị đã nhập (chưa thuế)", CurrencyFormat.Vnd(Sum("GiaTriDaNhap")));
            }
            else if (title == "Đối chiếu theo kỳ")
            {
                var closed = rows.Where(r => !r.IsNull("NgayChotXong")).ToList();
                SetKpi(kpi1Caption, lblKpi1, "Tổng kỳ đối chiếu", total.ToString("N0"));
                SetKpi(kpi2Caption, lblKpi2, "Kỳ đã chốt", closed.Count.ToString("N0"));
                SetKpi(kpi3Caption, lblKpi3, "Kỳ chưa chốt", (total - closed.Count).ToString("N0"));
                SetKpi(kpi4Caption, lblKpi4, "Tổng giá trị đã chốt", CurrencyFormat.Vnd(closed.Sum(r => Convert.ToDecimal(r["TongTien"]))));
            }
            else if (title == "Công nợ & hạn thanh toán")
            {
                SetKpi(kpi1Caption, lblKpi1, "Tổng số hóa đơn", total.ToString("N0"));
                SetKpi(kpi2Caption, lblKpi2, "Tổng giá trị hóa đơn", CurrencyFormat.Vnd(Sum("TongTien")));
                SetKpi(kpi3Caption, lblKpi3, "Đã thanh toán", CurrencyFormat.Vnd(Sum("DaTra")));
                SetKpi(kpi4Caption, lblKpi4, "Còn phải trả", CurrencyFormat.Vnd(Sum("ConNo")));
            }
            else
            {
                SetKpi(kpi1Caption, lblKpi1, "Số bản ghi", total.ToString("N0"));
                SetKpi(kpi2Caption, lblKpi2, "Chỉ tiêu", "—");
                SetKpi(kpi3Caption, lblKpi3, "Chỉ tiêu", "—");
            }
        }

        // Đổi tên hiển thị, không đổi tên trường SQL.
        private void ApplyReportHeaders()
        {
            foreach (DataGridViewColumn c in grid.Columns)
            {
                switch (c.DataPropertyName)
                {
                    case "LoiLuyKe": c.HeaderText = "SL không đạt lũy kế"; break;
                    case "ConPhaiDat": c.HeaderText = "SL còn thiếu"; break;
                    case "GiaTri": c.HeaderText = "Giá trị đặt mua (VNĐ)"; break;
                    case "SoDongHang": c.HeaderText = "Số hạng mục"; break;
                    case "DongKhop": c.HeaderText = "Hạng mục khớp"; break;
                    case "TongDong": c.HeaderText = "Tổng hạng mục"; break;
                    case "DieuKhoanNgay": c.HeaderText = "Thời hạn (ngày)"; break;
                    case "DaTra": c.HeaderText = "Đã thanh toán (VNĐ)"; break;
                    case "ConNo": c.HeaderText = "Còn phải trả (VNĐ)"; break;
                }
            }
        }

        // Cân chỉnh riêng bảng báo cáo. Không sửa Theme hoặc GridPresentation.
        private void ArrangeGrid()
        {
            if (arrangingGrid || grid.IsDisposed || grid.Columns.Count == 0 || grid.ClientSize.Width <= 0) return;
            arrangingGrid = true;
            grid.SuspendLayout();
            try
            {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                grid.AllowUserToResizeRows = false;
                grid.RowHeadersVisible = false;
                grid.ScrollBars = ScrollBars.Both;
                grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(3, 2, 3, 2);
                grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                grid.DefaultCellStyle.Padding = new Padding(3, 0, 3, 0);
                grid.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.NotSet;
                grid.AlternatingRowsDefaultCellStyle.WrapMode = DataGridViewTriState.NotSet;
                var cols = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToArray();
                if (cols.Length == 0) return;
                int[] widths = new int[cols.Length];
                int[] weights = new int[cols.Length];
                for (int i = 0; i < cols.Length; i++)
                {
                    var c = cols[i];
                    string key = c.DataPropertyName;
                    bool date = c.ValueType == typeof(DateTime);
                    bool numeric = c.ValueType != null && (c.ValueType == typeof(decimal) || c.ValueType == typeof(int) || c.ValueType == typeof(long) || c.ValueType == typeof(short) || c.ValueType == typeof(double) || c.ValueType == typeof(float));
                    bool longText = key == "TenNCC" || key == "KhachHang" || key == "VatTu" || key == "TrangThai" || key == "CanhBao" || key == "KetQuaXacNhan";
                    bool money = c.HeaderText.IndexOf("VNĐ", StringComparison.OrdinalIgnoreCase) >= 0;
                    c.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    c.MinimumWidth = 25;
                    c.DefaultCellStyle.Padding = new Padding(3, 0, 3, 0);
                    c.DefaultCellStyle.WrapMode = longText ? DataGridViewTriState.True : DataGridViewTriState.False;
                    c.HeaderCell.Style.Padding = new Padding(3, 2, 3, 2);
                    c.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                    var align = numeric ? DataGridViewContentAlignment.MiddleRight :
                        (longText && key != "TrangThai" && key != "CanhBao" && key != "KetQuaXacNhan") ? DataGridViewContentAlignment.MiddleLeft : DataGridViewContentAlignment.MiddleCenter;
                    c.HeaderCell.Style.Alignment = align;
                    c.DefaultCellStyle.Alignment = align;
                    c.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
                    if (money) c.DefaultCellStyle.Format = "N0";
                    if (date) c.DefaultCellStyle.Format = "dd/MM/yyyy";
                    Font font = c.DefaultCellStyle.Font ?? grid.DefaultCellStyle.Font ?? grid.Font;
                    int unit = Math.Max(13, font.Height);
                    int minimum = longText ? (key == "TenNCC" || key == "KhachHang" ? unit * 9 : unit * 6) : unit * 4;
                    if (!longText)
                    {
                        foreach (DataGridViewRow r in grid.Rows)
                        {
                            string value = Convert.ToString(r.Cells[c.Index].FormattedValue).Trim();
                            minimum = Math.Max(minimum, TextRenderer.MeasureText(value, font).Width + 8);
                        }
                    }
                    widths[i] = minimum;
                    weights[i] = key == "TenNCC" || key == "KhachHang" ? 4 : key == "VatTu" ? 3 : money ? 2 : 1;
                    c.MinimumWidth = minimum;
                }
                int available = grid.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4;
                int extra = Math.Max(0, available - widths.Sum());
                int weightTotal = weights.Sum();
                int used = 0;
                for (int i = 0; i < cols.Length; i++)
                {
                    int add = i == cols.Length - 1 ? extra - used : extra * weights[i] / weightTotal;
                    cols[i].Width = widths[i] + add;
                    used += add;
                }
                // Tất cả các hàng có cùng chiều cao, đủ để hiển thị nội dung dài nhất.
                int height = Math.Max(32, grid.Font.Height * 2 + 6);
                foreach (DataGridViewRow r in grid.Rows)
                    foreach (var c in cols)
                    {
                        if (c.DefaultCellStyle.WrapMode != DataGridViewTriState.True) continue;
                        Font font = c.DefaultCellStyle.Font ?? grid.DefaultCellStyle.Font ?? grid.Font;
                        string value = Convert.ToString(r.Cells[c.Index].FormattedValue);
                        int h = TextRenderer.MeasureText(value, font, new Size(Math.Max(10, c.Width - 10), 10000), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height + 8;
                        height = Math.Max(height, h);
                    }
                grid.RowTemplate.Height = height;
                foreach (DataGridViewRow r in grid.Rows) r.Height = height;
                grid.HorizontalScrollingOffset = 0;
            }
            finally
            {
                grid.ResumeLayout(true);
                arrangingGrid = false;
            }
        }
    }
}
