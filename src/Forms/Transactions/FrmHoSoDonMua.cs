using System;
using System.Data;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.Forms;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmHoSoDonMua : Form
    {
        private string maDon;
        private int capDuyet;
        private bool loaded;
        private TextBox txtLyDo;
        private Button btnApprove, btnReject;
        private DataGridView gridPrices, gridSamples;
        private Label lblContractValidity, lblNote, lblChecks;
        private string totalText = "Chưa xác định";
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        public string KetQuaDuyet { get; private set; }
        public string LyDoDuyet { get; private set; }
        public int LanTrinhHienThi { get; private set; }
        public string TrangThaiHienThi { get; private set; }

        public FrmHoSoDonMua() : this(null, 0) { }
        public FrmHoSoDonMua(string maDonDatMua) : this(maDonDatMua, 0) { }
        public FrmHoSoDonMua(string maDonDatMua, int cap)
        {
            maDon = maDonDatMua;
            capDuyet = cap;
            InitializeComponent();
            ApplyStyle();
            BuildLayout();
        }

        private void ApplyStyle()
        {
            Theme.Apply(this);
            Theme.StyleSecondary(btnClose);
            Theme.StyleSecondary(btnPrint);
            foreach (DataGridView g in new[] { gridLines, gridApprovals, gridAllocations })
                PrepareGrid(g);
            Theme.StyleAllTabs(this);
        }

        private static void PrepareGrid(DataGridView g)
        {
            Theme.StyleGrid(g);
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            g.ScrollBars = ScrollBars.Both;
            g.Dock = DockStyle.Fill;
            // Không đổi kích thước cột đồng bộ trong SizeChanged: sự kiện này có
            // thể xảy ra giữa lúc WinForms đang thêm dòng hoặc bố trí thanh cuộn.
            bool queued = false;
            int lastWidth = -1;
            Action queueFit = delegate
            {
                if (queued || g.IsDisposed || !g.IsHandleCreated || !g.Visible) return;
                if (lastWidth == g.ClientSize.Width) return;
                queued = true;
                g.BeginInvoke((MethodInvoker)delegate
                {
                    queued = false;
                    if (g.IsDisposed || !g.Visible) return;
                    lastWidth = g.ClientSize.Width;
                    FrmDonDatMua.DdmFitColumns(g);
                });
            };
            g.SizeChanged += delegate { queueFit(); };
            g.VisibleChanged += delegate { lastWidth = -1; queueFit(); };
        }

        private static Label NewLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                ForeColor = Theme.Ink,
                UseMnemonic = false,
                Margin = new Padding(0, 0, 0, 4)
            };
        }

        private static void SetupLabel(Label l, Font font, Color color)
        {
            l.AutoSize = true;
            l.Dock = DockStyle.Fill;
            l.Font = font;
            l.ForeColor = color;
            l.TextAlign = ContentAlignment.MiddleLeft;
            l.UseMnemonic = false;
            l.Margin = new Padding(0, 0, 12, 4);
        }

        private void BuildLayout()
        {
            SuspendLayout();
            try
            {
                Text = capDuyet == 0 ? "Hồ sơ đơn đặt mua" : "Phê duyệt đơn đặt mua cấp " + capDuyet;
                StartPosition = FormStartPosition.CenterParent;
                ClientSize = new Size(1320, 740);
                MinimumSize = new Size(860, 620);
                MaximizeBox = true;
                ShowInTaskbar = false;
                // Dùng lại các control trong Designer, chỉ sắp xếp lại bằng layout.
                Controls.Clear();
                pnlTop.Controls.Clear();
                pnlSummary.Controls.Clear();
                pnlBottom.Controls.Clear();
                pnlTop.Dispose(); pnlSummary.Dispose(); pnlBottom.Dispose();

                var root = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(20),
                    ColumnCount = 1,
                    RowCount = 5,
                    BackColor = Theme.Canvas
                };
                root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                Controls.Add(root);

                var heading = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    ColumnCount = 2,
                    RowCount = 2,
                    Margin = new Padding(0, 0, 0, 10)
                };
                heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76));
                heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
                SetupLabel(lblTitle, Theme.PageTitle, Theme.Ink);
                SetupLabel(lblSub, Theme.Font, Theme.Muted);
                SetupLabel(lblStatus, Theme.SubTitle, Theme.Forest);
                lblStatus.BackColor = Theme.Mint;
                lblStatus.TextAlign = ContentAlignment.MiddleCenter;
                heading.Controls.Add(lblTitle, 0, 0);
                heading.Controls.Add(lblSub, 0, 1);
                heading.Controls.Add(lblStatus, 1, 0);
                heading.SetRowSpan(lblStatus, 2);
                root.Controls.Add(heading, 0, 0);

                var summary = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    ColumnCount = 2,
                    RowCount = 6,
                    BackColor = Color.White,
                    Padding = new Padding(14),
                    Margin = new Padding(0, 0, 0, 10)
                };
                summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
                summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
                foreach (Label l in new[] { lblSupplier, lblContract, lblCreated, lblDue, lblSent })
                    SetupLabel(l, Theme.Font, Theme.Ink);
                SetupLabel(lblTotal, Theme.Title, Theme.Forest);
                lblContractValidity = NewLabel("");
                lblNote = NewLabel("");
                lblChecks = NewLabel("Đang tải căn cứ mua hàng...");
                lblChecks.ForeColor = Theme.Forest;
                lblChecks.Font = new Font(Theme.Font, FontStyle.Bold);
                summary.Controls.Add(lblSupplier, 0, 0);
                summary.Controls.Add(lblContract, 1, 0);
                summary.Controls.Add(lblCreated, 0, 1);
                summary.Controls.Add(lblDue, 1, 1);
                summary.Controls.Add(lblSent, 0, 2);
                summary.Controls.Add(lblTotal, 1, 2);
                summary.Controls.Add(lblContractValidity, 0, 3);
                summary.SetColumnSpan(lblContractValidity, 2);
                summary.Controls.Add(lblNote, 0, 4);
                summary.SetColumnSpan(lblNote, 2);
                summary.Controls.Add(lblChecks, 0, 5);
                summary.SetColumnSpan(lblChecks, 2);
                summary.SizeChanged += delegate {
                    int w = Math.Max(100, summary.ClientSize.Width - summary.Padding.Horizontal - 20);
                    lblContractValidity.MaximumSize = new Size(w, 0);
                    lblNote.MaximumSize = new Size(w, 0);
                    lblChecks.MaximumSize = new Size(w, 0);
                    foreach (Label l in new[] { lblSupplier, lblCreated, lblSent })
                        l.MaximumSize = new Size(Math.Max(100, (int)(w * 0.52) - 12), 0);
                    foreach (Label l in new[] { lblContract, lblDue, lblTotal })
                        l.MaximumSize = new Size(Math.Max(100, (int)(w * 0.48) - 12), 0);
                };
                root.Controls.Add(summary, 0, 1);

                tabs.Dock = DockStyle.Fill;
                tabs.Margin = new Padding(0, 0, 0, 8);
                tabLines.Text = "Chi tiết đơn đặt mua";
                tabApproval.Text = "Lịch sử phê duyệt";
                tabs.TabPages.Clear();
                // Giữ các grid gốc để không ảnh hưởng nút In hoặc dữ liệu chi tiết.
                tabLines.Controls.Remove(gridLines);
                tabAllocation.Controls.Remove(gridAllocations);
                BuildTwoSections(tabLines, "Nguyên vật liệu đặt mua", gridLines,
                    "Phân bổ cho nhu cầu và đơn hàng khách", gridAllocations, 260, 260);
                tabs.TabPages.Add(tabLines);

                gridPrices = new DataGridView(); PrepareGrid(gridPrices);
                gridSamples = new DataGridView(); PrepareGrid(gridSamples);
                var evidence = new TabPage("Căn cứ mua hàng") { BackColor = Color.White };
                BuildTwoSections(evidence,
                    "Đối chiếu báo giá tại ngày lập đơn", gridPrices,
                    "Lịch sử xác nhận mẫu của cùng nhà cung cấp và vật tư\n" +
                    "Ưu tiên mẫu đã xác nhận gần nhất đến ngày lập đơn; dữ liệu tham chiếu, không liên kết trực tiếp với đơn.",
                    gridSamples, 230, 360);
                tabs.TabPages.Add(evidence);
                tabs.TabPages.Add(tabApproval);
                tabAllocation.Dispose(); // gridAllocations đã chuyển sang tab Chi tiết.
                Theme.StyleTabs(tabs);
                tabs.SelectedIndex = 0;
                root.Controls.Add(tabs, 0, 2);

                var review = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    ColumnCount = 1,
                    RowCount = 3,
                    BackColor = Color.White,
                    Padding = new Padding(10),
                    Margin = new Padding(0, 0, 0, 8)
                };
                review.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                review.Controls.Add(NewLabel("Người xử lý: " + Session.HoTen + " – " + Session.TenVaiTro), 0, 0);
                review.Controls.Add(NewLabel("Ý kiến phê duyệt / Lý do từ chối (bắt buộc khi từ chối):"), 0, 1);
                txtLyDo = new TextBox
                {
                    Multiline = true,
                    ScrollBars = ScrollBars.Vertical,
                    Dock = DockStyle.Fill,
                    Height = 54,
                    MaxLength = 500,
                    Margin = new Padding(0)
                };
                review.Controls.Add(txtLyDo, 0, 2);
                root.Controls.Add(review, 0, 3);
                review.Visible = capDuyet != 0;

                var footer = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    FlowDirection = FlowDirection.RightToLeft,
                    WrapContents = false,
                    Margin = new Padding(0)
                };
                btnClose.Text = capDuyet == 0 ? "Đóng" : "Hủy";
                btnClose.Size = new Size(90, 38);
                btnPrint.Text = "In";
                btnPrint.Size = new Size(78, 38);
                btnPrint.Enabled = false;
                btnApprove = new Button { Text = "Phê duyệt cấp " + capDuyet, Size = new Size(155, 38), Enabled = false };
                btnReject = new Button { Text = "Từ chối", Size = new Size(110, 38), Enabled = false };
                Theme.StylePrimary(btnApprove);
                Theme.StyleSecondary(btnReject);
                btnReject.ForeColor = Theme.Red;
                btnApprove.Click += delegate { FinishDecision("Phê duyệt"); };
                btnReject.Click += delegate { FinishDecision("Từ chối"); };
                footer.Controls.Add(btnClose);
                if (capDuyet != 0) { footer.Controls.Add(btnReject); footer.Controls.Add(btnApprove); }
                else { btnApprove.Dispose(); btnReject.Dispose(); }
                footer.Controls.Add(btnPrint);
                root.Controls.Add(footer, 0, 4);
                // Giữ sự kiện nút In/Đóng từ Designer, tránh đăng ký hai lần.
                btnClose.DialogResult = DialogResult.Cancel;
                CancelButton = btnClose;
                AcceptButton = null;
                Shown += delegate
                {
                    Rectangle area = Screen.FromControl(this).WorkingArea;
                    if (Width > area.Width || Height > area.Height)
                        WindowState = FormWindowState.Maximized;
                };
            }
            finally { ResumeLayout(true); }
        }

        // Mỗi bảng chỉ chiếm chiều cao cần thiết; giới hạn khi có nhiều dòng.
        // Cửa sổ nhỏ có thể cuộn dọc cả tab mà không che bảng hoặc nút xử lý.
        private static int PreferredGridHeight(DataGridView grid, int maxHeight)
        {
            int scale = Math.Max(1, (int)Math.Ceiling(grid.Font.Height / 15.0));
            int limit = Math.Max(maxHeight, (int)Math.Ceiling(maxHeight * grid.Font.Height / 16.0));
            int header = grid.ColumnHeadersVisible ? grid.ColumnHeadersHeight : 0;
            int height = header + 4;
            int visibleWidth = grid.Columns.GetColumnsWidth(DataGridViewElementStates.Visible);
            if (visibleWidth + (grid.RowHeadersVisible ? grid.RowHeadersWidth : 0) >
                grid.ClientSize.Width - 3)
                height += SystemInformation.HorizontalScrollBarHeight;
            int baseHeight = height;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (!row.Visible || row.IsNewRow) continue;
                height += row.Height;
                if (height >= limit) break;
            }
            int minimum = baseHeight + Math.Max(grid.RowTemplate.Height, grid.Font.Height + 10);
            // Luôn đủ chỗ cho tiêu đề và ít nhất một dòng.
            return Math.Max(minimum, Math.Min(height, limit)) + 2 * scale;
        }

        private static void ResetGridToTop(DataGridView grid)
        {
            if (!grid.Visible || grid.Rows.Count == 0 || grid.Columns.Count == 0) return;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (!row.Visible || row.IsNewRow || row.Frozen) continue;
                try { grid.FirstDisplayedScrollingRowIndex = row.Index; }
                catch (InvalidOperationException) { }
                catch (ArgumentOutOfRangeException) { }
                break;
            }
        }

        private static void BuildTwoSections(TabPage page, string firstTitle,
            DataGridView first, string secondTitle, DataGridView second,
            int firstMaxHeight, int secondMaxHeight)
        {
            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(8)
            };
            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Color.White,
                Margin = new Padding(0),
                Height = 250
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            content.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
            Label h1 = NewLabel(firstTitle), h2 = NewLabel(secondTitle);
            h1.Font = new Font(Theme.Font, FontStyle.Bold);
            h2.Font = new Font(Theme.Font, FontStyle.Bold);
            h1.Margin = new Padding(0, 2, 0, 5);
            h2.Margin = new Padding(0, 12, 0, 5);
            first.Margin = new Padding(0); second.Margin = new Padding(0);
            content.Controls.Add(h1, 0, 0); content.Controls.Add(first, 0, 1);
            content.Controls.Add(h2, 0, 2); content.Controls.Add(second, 0, 3);
            scroll.Controls.Add(content); page.Controls.Add(scroll);

            bool queued = false, fitting = false, resetTop = true;
            Action fit = delegate
            {
                if (fitting || scroll.IsDisposed || !page.Visible) return;
                fitting = true;
                try
                {
                    int width = Math.Max(100, content.ClientSize.Width - 4);
                    h1.MaximumSize = new Size(width, 0);
                    h2.MaximumSize = new Size(width, 0);
                    FrmDonDatMua.DdmFitColumns(first);
                    FrmDonDatMua.DdmFitColumns(second);
                    int a = PreferredGridHeight(first, firstMaxHeight);
                    int b = PreferredGridHeight(second, secondMaxHeight);
                    content.RowStyles[1].Height = a;
                    content.RowStyles[3].Height = b;
                    int height = h1.GetPreferredSize(new Size(width, 0)).Height + h1.Margin.Vertical + a +
                        h2.GetPreferredSize(new Size(width, 0)).Height + h2.Margin.Vertical + b + 4;
                    if (content.Height != height) content.Height = height;
                    content.PerformLayout();
                    if (resetTop)
                    {
                        resetTop = false;
                        ResetGridToTop(first);
                        ResetGridToTop(second);
                    }
                }
                finally { fitting = false; }
            };
            Action queueFit = delegate
            {
                if (queued || fitting || scroll.IsDisposed || !scroll.IsHandleCreated || !page.Visible) return;
                queued = true;
                scroll.BeginInvoke((MethodInvoker)delegate
                {
                    queued = false;
                    if (!scroll.IsDisposed) fit();
                });
            };
            scroll.SizeChanged += delegate { queueFit(); };
            scroll.HandleCreated += delegate { queueFit(); };
            page.Enter += delegate { resetTop = true; queueFit(); };
            page.VisibleChanged += delegate { if (page.Visible) { resetTop = true; queueFit(); } };
            first.RowsAdded += delegate { resetTop = true; queueFit(); };
            second.RowsAdded += delegate { resetTop = true; queueFit(); };
            // Sau khi bảng được bind và định dạng, tính lại đúng chiều cao các dòng.
            first.RowHeightChanged += delegate { queueFit(); };
            second.RowHeightChanged += delegate { queueFit(); };
            queueFit();
        }

        private static string Code(DataRow row, string column)
        {
            return Convert.ToString(row[column]).Trim();
        }

        // Các chỉ tiêu chỉ đọc: tham chiếu dữ liệu hiện có tại ngày lập đơn.
        // Không thay thế kiểm tra ràng buộc khi trình duyệt ở CSDL.
        private void ShowPurchaseChecks(DataTable lines, DataTable allocations,
            DataTable prices, DataTable samples, DateTime orderDate, bool validContract)
        {
            var quantities = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow a in allocations.Rows)
            {
                string key = Code(a, "MaNVL"); decimal old;
                quantities.TryGetValue(key, out old);
                quantities[key] = old + Convert.ToDecimal(a["SoLuongPhanBo"]);
            }
            var priceMatches = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow a in prices.Rows)
                if (Code(a, "Trạng thái đối chiếu") == "Khớp đơn giá")
                    priceMatches.Add(Code(a, "MaNVL"));
            var sampleExempt = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var samplePassed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var sampleRequired = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow a in samples.Rows)
            {
                string key = Code(a, "MaNVL");
                if (!Convert.ToBoolean(a["CanMau"]) || Convert.ToBoolean(a["DaMuaTruoc"]))
                    sampleExempt.Add(key);
                else sampleRequired.Add(key);
                if (Code(a, "Kết quả mẫu") == "Đạt" && !a.IsNull("Ngày xác nhận") &&
                    Convert.ToDateTime(a["Ngày xác nhận"]).Date <= orderDate)
                    samplePassed.Add(key);
            }
            int matchedAllocation = 0, matchedPrice = 0, matchedSample = 0;
            int exempt = 0, pending = 0;
            foreach (DataRow line in lines.Rows)
            {
                string key = Code(line, "MaNVL"); decimal allocated;
                if (quantities.TryGetValue(key, out allocated) && allocated == Convert.ToDecimal(line["SoLuongDatMua"]))
                    matchedAllocation++;
                if (priceMatches.Contains(key)) matchedPrice++;
                if (sampleExempt.Contains(key)) exempt++;
                else if (sampleRequired.Contains(key) && samplePassed.Contains(key)) matchedSample++;
                else pending++;
            }
            int count = lines.Rows.Count;
            string allocationText = count == 0 ? "Chưa có vật tư" :
                matchedAllocation == count ? "Đã phân bổ đủ số lượng đặt mua" :
                (count - matchedAllocation) + " vật tư chưa khớp số lượng phân bổ";
            string priceText = count == 0 ? "Chưa có giá để đối chiếu" :
                matchedPrice == count ? "Đơn giá khớp báo giá" :
                (count - matchedPrice) + " vật tư cần kiểm tra báo giá";
            var sampleMessages = new List<string>();
            if (matchedSample > 0)
                sampleMessages.Add(matchedSample + " vật tư có mẫu được xác nhận đạt");
            if (exempt > 0)
                sampleMessages.Add(exempt + " vật tư không bắt buộc xác nhận mẫu");
            if (pending > 0)
                sampleMessages.Add(pending + " vật tư cần rà soát xác nhận mẫu");
            if (sampleMessages.Count == 0) sampleMessages.Add("Chưa có vật tư để rà soát");
            lblChecks.Text = "Rà soát hồ sơ tại ngày lập đơn: " +
                (validContract ? "Hợp đồng có hiệu lực" : "Hợp đồng không có hiệu lực") +
                " | " + allocationText + " | " + priceText +
                "\nXác nhận mẫu: " + string.Join("; ", sampleMessages) + ".";
            lblChecks.ForeColor = count > 0 && validContract && matchedAllocation == count &&
                matchedPrice == count && pending == 0 ? Theme.Forest : Theme.Red;
        }

        private static string NextStep(string status)
        {
            switch ((status ?? "").Trim())
            {
                case "Nháp": return "Tiếp theo: Thu mua trình duyệt đơn";
                case "Bị từ chối": return "Tiếp theo: Chỉnh sửa và trình duyệt lại";
                case "Chờ duyệt cấp 1": return "Tiếp theo: Trưởng phòng thu mua phê duyệt";
                case "Chờ duyệt cấp 2": return "Tiếp theo: Giám đốc phê duyệt";
                case "Đã phê duyệt": return "Tiếp theo: Thu mua ghi nhận gửi đơn cho NCC";
                case "Đã gửi NCC": return "Tiếp theo: Theo dõi giao hàng";
                default: return "Theo dõi trạng thái xử lý của đơn";
            }
        }

        private static string DateText(object value)
        {
            return value == null || value == DBNull.Value ? "Chưa xác định" : Convert.ToDateTime(value).ToString("dd/MM/yyyy");
        }

        private DataTable QueryOrder(string sql)
        {
            return Db.Query(sql, new SqlParameter("@m", maDon));
        }

        private static void BindGrid(DataGridView g, DataTable data)
        {
            // Hồ sơ chỉ đọc: tạo cột và dòng từ DataTable theo thứ tự DefaultView.
            // Không gắn DataSource để tránh DataBindingComplete tự định dạng bảng
            // trong lúc đang nạp nhiều dòng. Giữ kiểu dữ liệu gốc để In/Xuất vẫn đúng.
            g.SuspendLayout();
            try
            {
                g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                g.DataSource = null;
                g.Rows.Clear();
                g.Columns.Clear();
                g.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Ink;
                g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Ink;
                g.ColumnHeadersDefaultCellStyle.Font = new Font(g.Font, FontStyle.Bold);
                var sourceColumns = new List<DataColumn>();
                foreach (DataColumn dc in data.Columns)
                {
                    string key = dc.ColumnName;
                    if (key == "CanMau" || key == "DaMuaTruoc" || key == "MucUuTienMau") continue;
                    var col = new DataGridViewTextBoxColumn
                    {
                        Name = key,
                        DataPropertyName = key,
                        HeaderText = GridPresentation.Header(key),
                        ValueType = dc.DataType,
                        ReadOnly = true,
                        AutoSizeMode = DataGridViewAutoSizeColumnMode.None
                    };
                    col.DefaultCellStyle.FormatProvider = Vi;
                    col.DefaultCellStyle.Format = GridPresentation.FormatFor(key, dc.DataType);
                    col.DefaultCellStyle.NullValue = "";
                    g.Columns.Add(col);
                    sourceColumns.Add(dc);
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;
                    switch (key)
                    {
                        case "MaNVL": col.HeaderText = "Mã NVL"; break;
                        case "TenNVL": col.HeaderText = "Nguyên vật liệu"; break;
                        case "DonViTinh": col.HeaderText = "ĐVT"; break;
                        case "SoLuongDatMua": col.HeaderText = "Số lượng"; break;
                        case "DonGiaDatMua": col.HeaderText = "Đơn giá (VNĐ)"; break;
                        case "ThanhTien": col.HeaderText = "Thành tiền (VNĐ)"; break;
                        case "SoLuongPhanBo": col.HeaderText = "SL phân bổ"; break;
                        case "MaNhuCau": col.HeaderText = "Mã nhu cầu"; break;
                        case "MaDHK": col.HeaderText = "Mã đơn hàng khách"; break;
                        case "NguoiDuyet": col.HeaderText = "Người duyệt"; break;
                        case "Đơn giá báo giá": col.HeaderText = "Giá báo giá (VNĐ)"; break;
                        case "Ngày nhận mẫu": col.HeaderText = "Ngày nhận\nmẫu"; break;
                        case "Ngày xác nhận": col.HeaderText = "Ngày xác\nnhận"; break;
                        case "Lần gửi mẫu": col.HeaderText = "Lần gửi\nmẫu"; break;
                    }
                    bool money = key == "DonGiaDatMua" || key == "ThanhTien" || key == "Đơn giá báo giá";
                    bool number = col.ValueType == typeof(decimal) || col.ValueType == typeof(int) || col.ValueType == typeof(byte);
                    bool date = col.ValueType == typeof(DateTime);
                    bool status = key == "KetQua" || key == "Kết quả mẫu" || key == "Trạng thái đối chiếu";
                    bool code = key.StartsWith("Ma", StringComparison.Ordinal) || key.StartsWith("Mã ", StringComparison.Ordinal);
                    bool unit = key == "DonViTinh";
                    bool longText = key == "LyDo" || key == "Nội dung phản hồi";
                    bool name = key == "TenNVL" || key == "NguoiDuyet" || key == "Người xác nhận";
                    int width = longText ? 230 : name ? 160 : money ? 120 : date ? (key == "ThoiDiemXuLy" ? 150 : 95) : unit ? 65 : status ? 112 : code ? 85 : 80;
                    // Bảng lịch sử mẫu nhiều cột: ưu tiên tên vật tư, phản hồi và người xác nhận;
                    // mã, số lần gửi và ngày tháng dùng độ rộng gọn hơn.
                    if (data.Columns.Contains("MucUuTienMau"))
                    {
                        switch (key)
                        {
                            case "MaNVL": width = 66; break;
                            case "TenNVL": width = 140; break;
                            case "Mã yêu cầu": case "Mã mẫu": width = 73; break;
                            case "Lần gửi mẫu": width = 55; break;
                            case "Ngày nhận mẫu": case "Ngày xác nhận": width = 85; break;
                            case "Kết quả mẫu": width = 82; break;
                            case "Nội dung phản hồi": width = 205; break;
                            case "Người xác nhận": width = 120; break;
                        }
                    }
                    var align = money ? DataGridViewContentAlignment.MiddleRight :
                        (number || date || code || unit || status) ? DataGridViewContentAlignment.MiddleCenter : DataGridViewContentAlignment.MiddleLeft;
                    FrmDonDatMua.DdmColumn(g, col, width, align, longText || name || status);
                    col.HeaderCell.Style.Padding = col.DefaultCellStyle.Padding;
                    col.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                    if (money) col.DefaultCellStyle.Format = "N0";
                    else if (number) col.DefaultCellStyle.Format = "#,##0.##";
                    if (key == "ThoiDiemXuLy") col.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                foreach (DataRowView view in data.DefaultView)
                {
                    var values = new object[sourceColumns.Count];
                    for (int i = 0; i < sourceColumns.Count; i++)
                        values[i] = view.Row[sourceColumns[i]];
                    g.Rows.Add(values);
                }
                FrmDonDatMua.DdmFitColumns(g);
            }
            finally { g.ResumeLayout(true); }
        }

        private void FrmHoSoDonMua_Shown(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(maDon)) return;
            string stage = "Thông tin chung và hợp đồng";
            lblTotal.Text = "Tổng tiền: Chưa xác định";
            try
            {
                DataTable h = QueryOrder(@"SELECT d.MaDonDatMua,d.NgayLap,d.NgayGiaoYeuCau,d.LanTrinh,d.NgayGuiNCC,d.TrangThai,d.GhiChu,
                    hd.SoHopDong,hd.NgayKy,hd.NgayHieuLuc,hd.NgayHetHan,hd.SoNgayThanhToan,n.MaNCC,n.TenNCC,nv.HoTen AS NguoiLap
                    FROM DONDATMUA d JOIN HOPDONGMUA hd ON hd.MaHopDong=d.MaHopDong
                    JOIN NHACUNGCAP n ON n.MaNCC=hd.MaNCC JOIN NHANVIEN nv ON nv.MaNV=d.MaNV
                    WHERE d.MaDonDatMua=@m");
                if (h.Rows.Count == 0) throw new InvalidOperationException("Không tìm thấy đơn đặt mua.");
                DataRow r = h.Rows[0];
                LanTrinhHienThi = Convert.ToInt32(r["LanTrinh"]);
                TrangThaiHienThi = Convert.ToString(r["TrangThai"]);
                lblTitle.Text = (capDuyet == 0 ? "Đơn đặt mua - " : "Phê duyệt cấp " + capDuyet + " - ") + maDon;
                lblSub.Text = "Lần trình: " + LanTrinhHienThi + " | " + NextStep(TrangThaiHienThi);
                lblStatus.Text = TrangThaiHienThi;
                switch (TrangThaiHienThi.Trim())
                {
                    case "Chờ duyệt cấp 1":
                    case "Chờ duyệt cấp 2":
                        lblStatus.ForeColor = Theme.Amber; lblStatus.BackColor = Theme.AmberBg; break;
                    case "Bị từ chối":
                        lblStatus.ForeColor = Theme.Red; lblStatus.BackColor = Theme.RedBg; break;
                    case "Đã phê duyệt":
                    case "Đã gửi NCC":
                        lblStatus.ForeColor = Theme.Forest; lblStatus.BackColor = Theme.Mint; break;
                    default:
                        lblStatus.ForeColor = Theme.Muted; lblStatus.BackColor = Theme.Soft; break;
                }
                lblSupplier.Text = "Nhà cung cấp: " + r["TenNCC"];
                lblContract.Text = "Số hợp đồng: " + r["SoHopDong"];
                lblCreated.Text = "Ngày lập: " + DateText(r["NgayLap"]) + " | Người lập: " + r["NguoiLap"];
                lblDue.Text = "Hạn giao: " + DateText(r["NgayGiaoYeuCau"]);
                lblSent.Text = "Ngày gửi NCC: " + (r.IsNull("NgayGuiNCC") ? "Chưa gửi" : DateText(r["NgayGuiNCC"]));
                DateTime orderDate = Convert.ToDateTime(r["NgayLap"]).Date;
                bool validContract = Convert.ToDateTime(r["NgayKy"]).Date <= orderDate &&
                    Convert.ToDateTime(r["NgayHieuLuc"]).Date <= orderDate &&
                    (r.IsNull("NgayHetHan") || Convert.ToDateTime(r["NgayHetHan"]).Date >= orderDate);
                lblContractValidity.Text = "Hiệu lực hợp đồng: " + DateText(r["NgayHieuLuc"]) + " – " +
                    (r.IsNull("NgayHetHan") ? "Không ghi ngày hết hạn" : DateText(r["NgayHetHan"])) +
                    " | " + (validContract ? "Có hiệu lực tại ngày lập" : "Không có hiệu lực tại ngày lập") +
                    " | Thanh toán: " + r["SoNgayThanhToan"] + " ngày";
                lblNote.Text = "Ghi chú: " + (string.IsNullOrWhiteSpace(Convert.ToString(r["GhiChu"])) ? "Không có" : Convert.ToString(r["GhiChu"]));

                stage = "Đọc chi tiết vật tư";
                DataTable lines = QueryOrder(@"SELECT c.MaNVL,v.TenNVL,v.DonViTinh,c.SoLuongDatMua,c.DonGiaDatMua,
                    CAST(c.SoLuongDatMua*c.DonGiaDatMua AS DECIMAL(18,0)) AS ThanhTien
                    FROM CHITIETDONDATMUA c JOIN NGUYENVATLIEU v ON v.MaNVL=c.MaNVL
                    WHERE c.MaDonDatMua=@m ORDER BY c.MaNVL");
                stage = "Tính tổng tiền";
                decimal total = 0;
                foreach (DataRow x in lines.Rows) total += Convert.ToDecimal(x["ThanhTien"]);
                totalText = CurrencyFormat.Vnd(total);
                lblTotal.Text = "Tổng tiền: " + totalText;
                stage = "Hiển thị chi tiết vật tư";
                BindGrid(gridLines, lines);

                stage = "Phân bổ nhu cầu";
                DataTable allocations = QueryOrder(@"SELECT p.MaNhuCau,nc.MaDHK,p.MaNVL,v.TenNVL,v.DonViTinh,p.SoLuongPhanBo
                    FROM VW_NHUCAUDATMUA p JOIN NGUYENVATLIEU v ON v.MaNVL=p.MaNVL
                    JOIN NHUCAUMUA nc ON nc.MaNhuCau=p.MaNhuCau
                    WHERE p.MaDonDatMua=@m ORDER BY p.MaNhuCau,p.MaNVL");
                BindGrid(gridAllocations, allocations);
                stage = "Lịch sử phê duyệt";
                BindGrid(gridApprovals, QueryOrder(@"SELECT p.LanTrinh,p.CapDuyet,p.ThoiDiemXuLy,p.KetQua,p.LyDo,nv.HoTen AS NguoiDuyet
                    FROM LICHSUPHEDUYETDONMUA p JOIN NHANVIEN nv ON nv.MaNV=p.MaNV
                    WHERE p.MaDonDatMua=@m ORDER BY p.LanTrinh,p.CapDuyet,p.ThoiDiemXuLy"));
                stage = "Đối chiếu báo giá";
                DataTable prices = QueryOrder(@"SELECT c.MaNVL,v.TenNVL,g.MaGiaMua AS [Mã báo giá],c.DonGiaDatMua,
                    g.DonGia AS [Đơn giá báo giá],g.NgayApDung AS [Ngày áp dụng],g.NgayKetThuc AS [Ngày kết thúc],
                    CASE WHEN g.MaGiaMua IS NULL THEN N'Chưa có báo giá hiệu lực'
                         WHEN g.DonGia=c.DonGiaDatMua THEN N'Khớp đơn giá' ELSE N'Chênh đơn giá' END AS [Trạng thái đối chiếu]
                    FROM CHITIETDONDATMUA c JOIN DONDATMUA d ON d.MaDonDatMua=c.MaDonDatMua
                    JOIN HOPDONGMUA hd ON hd.MaHopDong=d.MaHopDong JOIN NGUYENVATLIEU v ON v.MaNVL=c.MaNVL
                    LEFT JOIN BAOGIANHACUNGCAP g ON g.MaNCC=hd.MaNCC AND g.MaNVL=c.MaNVL
                    AND g.NgayApDung<=d.NgayLap AND (g.NgayKetThuc IS NULL OR g.NgayKetThuc>=d.NgayLap)
                    WHERE c.MaDonDatMua=@m ORDER BY c.MaNVL,g.NgayApDung");
                BindGrid(gridPrices, prices);
                stage = "Lịch sử xác nhận mẫu";
                DataTable samples = QueryOrder(@"SELECT c.MaNVL,v.TenNVL,y.MaYeuCauMau AS [Mã yêu cầu],m.MaMau AS [Mã mẫu],
                    m.LanGuiMau AS [Lần gửi mẫu],m.NgayNhanMau AS [Ngày nhận mẫu],m.NgayXacNhan AS [Ngày xác nhận],
                    CASE WHEN y.MaYeuCauMau IS NULL THEN N'Chưa có hồ sơ mẫu'
                         WHEN m.MaMau IS NULL THEN N'Chưa nhận mẫu'
                         WHEN m.KetQuaXacNhan IS NULL THEN N'Chờ xác nhận' ELSE m.KetQuaXacNhan END AS [Kết quả mẫu],
                    m.NoiDungPhanHoi AS [Nội dung phản hồi],nv.HoTen AS [Người xác nhận],
                    v.YeuCauXacNhanMau AS CanMau,
                    CAST(CASE WHEN EXISTS (
                        SELECT 1 FROM DONDATMUA d0 JOIN HOPDONGMUA h0 ON h0.MaHopDong=d0.MaHopDong
                        JOIN CHITIETDONDATMUA c0 ON c0.MaDonDatMua=d0.MaDonDatMua
                        WHERE h0.MaNCC=hd.MaNCC AND c0.MaNVL=c.MaNVL
                        AND d0.NgayLap<d.NgayLap AND d0.NgayGuiNCC IS NOT NULL
                    ) THEN 1 ELSE 0 END AS bit) AS DaMuaTruoc
                    FROM CHITIETDONDATMUA c JOIN DONDATMUA d ON d.MaDonDatMua=c.MaDonDatMua
                    JOIN HOPDONGMUA hd ON hd.MaHopDong=d.MaHopDong JOIN NGUYENVATLIEU v ON v.MaNVL=c.MaNVL
                    LEFT JOIN YEUCAUMAU y ON y.MaNCC=hd.MaNCC AND y.MaNVL=c.MaNVL
                    LEFT JOIN MAUNGUYENVATLIEU m ON m.MaYeuCauMau=y.MaYeuCauMau
                    LEFT JOIN NHANVIEN nv ON nv.MaNV=m.MaNV
                    WHERE c.MaDonDatMua=@m ORDER BY c.MaNVL,y.NgayYeuCau DESC,m.LanGuiMau DESC");
                // Sắp xếp hiển thị tại C#, giữ nguyên tất cả dòng lịch sử và truy vấn SQL.
                // Ưu tiên các mẫu đã được xác nhận đến ngày lập; không loại bỏ mẫu về sau.
                samples.Columns.Add("MucUuTienMau", typeof(int));
                foreach (DataRow sample in samples.Rows)
                    sample["MucUuTienMau"] = !sample.IsNull("Ngày xác nhận") &&
                        Convert.ToDateTime(sample["Ngày xác nhận"]).Date <= orderDate ? 0 : 1;
                samples.DefaultView.Sort = "MaNVL ASC, MucUuTienMau ASC, [Ngày xác nhận] DESC, [Lần gửi mẫu] DESC, [Mã mẫu] DESC";
                BindGrid(gridSamples, samples);
                stage = "Tổng hợp kết quả rà soát";
                ShowPurchaseChecks(lines, allocations, prices, samples, orderDate, validContract);

                loaded = true;
                btnPrint.Enabled = true;
                if (capDuyet != 0)
                {
                    bool canDecide = lines.Rows.Count > 0 && IsExpectedRoleAndStatus();
                    btnApprove.Enabled = canDecide;
                    btnReject.Enabled = canDecide;
                    if (!canDecide) QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đơn không có vật tư hoặc không ở đúng cấp phê duyệt. Chỉ có thể xem hồ sơ.",
                        "Không thể xử lý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                loaded = false;
                lblChecks.Text = "Chưa tải được đầy đủ căn cứ mua hàng.";
                lblChecks.ForeColor = Theme.Red;
                btnPrint.Enabled = false;
                if (capDuyet != 0) { btnApprove.Enabled = false; btnReject.Enabled = false; }
                System.Diagnostics.Debug.WriteLine("FrmHoSoDonMua / " + maDon + " / " + stage + ": " + ex);
                string message = ex is InvalidOperationException && ex.Message == "Không tìm thấy đơn đặt mua."
                    ? ex.Message : "Không tải được đầy đủ hồ sơ đơn đặt mua.\nBước gặp lỗi: " + stage +
                        " (" + ex.GetType().Name + ").\nVui lòng làm mới hoặc liên hệ quản trị.";
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(message,
                    "Không tải được hồ sơ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsExpectedRoleAndStatus()
        {
            return (capDuyet == 1 && Security.HasRole("VT002") && TrangThaiHienThi == "Chờ duyệt cấp 1") ||
                   (capDuyet == 2 && Security.HasRole("VT003") && TrangThaiHienThi == "Chờ duyệt cấp 2");
        }

        private void FinishDecision(string result)
        {
            if (!loaded || !IsExpectedRoleAndStatus()) return;
            string reason = txtLyDo.Text.Trim();
            if (result == "Từ chối" && reason.Length == 0)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Vui lòng nhập lý do từ chối đơn đặt mua.", "Thiếu lý do từ chối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLyDo.Focus(); return;
            }
            KetQuaDuyet = result;
            LyDoDuyet = reason.Length == 0 ? null : reason;
            // Chỉ trả quyết định về màn hình cha; chưa ghi SQL tại form hồ sơ.
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnClose_Click(object sender, EventArgs e) { DialogResult = DialogResult.Cancel; Close(); }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (loaded) FrmBaoCaoPreview.ShowGrid(this, "Đơn đặt mua " + maDon, gridLines, totalText);
        }
    }
}
