
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.Forms;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmChiTietPhieuNhap : Form
    {
        private readonly string initialPhieu;

        private bool loading = true;
        private string loadedPhieu;

        private Label lblTitle;
        private Label lblInfo;

        private ComboBox cboPhieu;

        private TabControl tabs;

        private DataGridView gridNhap;
        private DataGridView gridQC;
        private DataGridView gridDon;

        private Button btnIn;

        private static readonly Color Forest =
            Color.FromArgb(23, 76, 60);

        private static readonly Color PaleGreen =
            Color.FromArgb(231, 240, 234);

        private static readonly Color Canvas =
            Color.FromArgb(245, 247, 243);

        private static readonly CultureInfo Vi =
            CultureInfo.GetCultureInfo("vi-VN");

        // Giữ constructor cũ để tương thích
        // với các vị trí gọi không truyền mã phiếu.
        public FrmChiTietPhieuNhap() : this(null)
        {
        }

        public FrmChiTietPhieuNhap(string maPhieu)
        {
            initialPhieu = maPhieu;

            InitializeComponent();

            TaoGiaoDien();

            Load += Frm_Load;
        }

        // ==========================================
        // THIẾT KẾ GIAO DIỆN HỒ SƠ
        // ==========================================

        private void TaoGiaoDien()
        {
            SuspendLayout();

            Text = "Hồ sơ phiếu nhập kho";

            BackColor = Canvas;

            Font = new Font("Segoe UI", 10F);

            AutoScaleMode = AutoScaleMode.Dpi;

            AutoScaleDimensions =
                new SizeF(96F, 96F);

            ClientSize = new Size(1120, 650);

            MinimumSize = new Size(760, 480);

            StartPosition =
                FormStartPosition.CenterParent;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Canvas,
                Padding = new Padding(18),
                Margin = new Padding(0)
            };

            root.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent, 100F));

            root.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            root.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            root.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            root.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            // Tiêu đề hồ sơ.
            var heading = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 12)
            };

            heading.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent, 100F));

            lblTitle = new Label
            {
                Text = "Phiếu nhập kho",
                AutoSize = true,
                Dock = DockStyle.Fill,

                Font = new Font(
                    "Segoe UI Semibold", 22F),

                ForeColor = Forest,

                Margin = new Padding(4, 0, 4, 5)
            };

            var lblReadOnly = new Label
            {
                Text = "Hồ sơ nghiệp vụ · Chỉ đọc",
                AutoSize = true,

                ForeColor =
                    Color.FromArgb(100, 120, 113),

                Margin = new Padding(4, 0, 4, 0)
            };

            heading.Controls.Add(lblTitle, 0, 0);
            heading.Controls.Add(lblReadOnly, 0, 1);

            root.Controls.Add(heading, 0, 0);

            // Khu vực chọn phiếu.
            // Chỉ hiện khi mở form không truyền mã phiếu.
            var selector = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                AutoSize = true,
                BackColor = Color.White,
                Padding = new Padding(12),
                Margin = new Padding(0, 0, 0, 10)
            };

            selector.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent, 100F));

            var lblPhieu = new Label
            {
                Text = "Chọn phiếu nhập kho",
                AutoSize = true,
                ForeColor = Forest
            };

            cboPhieu = new ComboBox
            {
                Dock = DockStyle.Fill,

                DropDownStyle =
                    ComboBoxStyle.DropDownList,

                DropDownWidth = 650,

                Margin = new Padding(0, 5, 0, 0)
            };

            cboPhieu.SelectedIndexChanged += delegate
            {
                if (!loading)
                    LoadHoSo();
            };

            selector.Controls.Add(lblPhieu, 0, 0);
            selector.Controls.Add(cboPhieu, 0, 1);

            root.Controls.Add(selector, 0, 1);

            selector.Visible =
                string.IsNullOrWhiteSpace(initialPhieu);

            // Thông tin chung của phiếu nhập.
            lblInfo = new Label
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                BackColor = Color.White,
                ForeColor = Forest,
                Padding = new Padding(14),
                Margin = new Padding(0, 0, 0, 10),
                Text = "Đang tải thông tin phiếu nhập...",
                UseMnemonic = false
            };

            root.Controls.Add(lblInfo, 0, 2);

            // Các tab nghiệp vụ.
            tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Font = new Font("Segoe UI", 10F),
                DrawMode = TabDrawMode.OwnerDrawFixed,
                SizeMode = TabSizeMode.Normal,
                Padding = new Point(14, 6)
            };

            gridNhap = TaoBang();
            gridQC = TaoBang();
            gridDon = TaoBang();

            ThemTab(
                "Chi tiết vật tư nhập",
                gridNhap);

            ThemTab(
                "Kết quả kiểm tra QC",
                gridQC);

            ThemTab(
                "Đơn đặt mua",
                gridDon);

            tabs.DrawItem += Tabs_DrawItem;

            tabs.SelectedIndexChanged += delegate
            {
                tabs.Invalidate();
            };

            root.Controls.Add(tabs, 0, 3);

            // Khu vực nút phía dưới.
            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,

                FlowDirection =
                    FlowDirection.RightToLeft,

                WrapContents = false,

                Margin = new Padding(0, 12, 0, 0)
            };

            var btnDong = TaoNut("ĐÓNG", 105);

            btnDong.DialogResult =
                DialogResult.Cancel;

            btnIn = TaoNut("In", 95);

            btnIn.Enabled = false;

            btnIn.Click += delegate
            {
                if (string.IsNullOrWhiteSpace(
                    loadedPhieu))
                    return;

                DataGridView selected =
                    tabs.SelectedIndex == 0
                    ? gridNhap
                    : tabs.SelectedIndex == 1
                        ? gridQC
                        : gridDon;

                FrmBaoCaoPreview.ShowGrid(
                    this,

                    "Phiếu nhập kho " +
                    loadedPhieu + " - " +
                    tabs.SelectedTab.Text,

                    selected);
            };

            footer.Controls.Add(btnDong);
            footer.Controls.Add(btnIn);

            root.Controls.Add(footer, 0, 4);

            CancelButton = btnDong;

            Controls.Add(root);

            ResumeLayout(true);
        }

        private Button TaoNut(
            string text,
            int width)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(width, 38),
                BackColor = Color.White,
                ForeColor = Forest,
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                Margin = new Padding(8, 0, 0, 0),
                Cursor = Cursors.Hand
            };

            b.FlatAppearance.BorderSize = 1;

            b.FlatAppearance.BorderColor =
                Color.FromArgb(197, 215, 204);

            return b;
        }

        private DataGridView TaoBang()
        {
            var dgv = new DataGridView();

            Theme.StyleGrid(dgv);

            dgv.Dock = DockStyle.Fill;

            dgv.ReadOnly = true;

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;

            dgv.RowHeadersVisible = false;

            dgv.MultiSelect = false;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.AutoGenerateColumns = true;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgv.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode
                    .AutoSize;

            dgv.BackgroundColor = Color.White;

            dgv.BorderStyle = BorderStyle.None;

            dgv.EnableHeadersVisualStyles = false;

            return dgv;
        }

        private void ThemTab(
            string title,
            DataGridView dgv)
        {
            var page = new TabPage
            {
                Text = title,
                BackColor = Color.White,
                Padding = new Padding(4)
            };

            page.Controls.Add(dgv);

            tabs.TabPages.Add(page);
        }

        // ==========================================
        // ĐỒNG BỘ MÀU SẮC TAB
        // ==========================================

        private void Tabs_DrawItem(
            object sender,
            DrawItemEventArgs e)
        {
            if (e.Index < 0 ||
                e.Index >= tabs.TabPages.Count)
                return;

            Rectangle rect =
                tabs.GetTabRect(e.Index);

            bool selected =
                e.Index == tabs.SelectedIndex;

            Color backColor =
                selected ? Forest : PaleGreen;

            Color foreColor =
                selected ? Color.White : Forest;

            using (var brush =
                new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(
                    brush, rect);
            }

            using (var pen =
                new Pen(
                    Color.FromArgb(197, 215, 204)))
            {
                e.Graphics.DrawRectangle(
                    pen,
                    rect.X,
                    rect.Y,
                    rect.Width - 1,
                    rect.Height - 1);
            }

            TextRenderer.DrawText(
                e.Graphics,
                tabs.TabPages[e.Index].Text,
                tabs.Font,
                rect,
                foreColor,

                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.NoPrefix |
                TextFormatFlags.EndEllipsis);
        }

        // ==========================================
        // KHỞI TẠO DANH SÁCH PHIẾU NHẬP
        // ==========================================

        private void Frm_Load(object s, EventArgs e)
        {
            loading = true;

            try
            {
                DataTable dt = Db.Query(
                    FrmNhapKho.SqlDanhSach);

                dt.Columns.Add(
                    "HienThi", typeof(string));

                foreach (DataRow r in dt.Rows)
                {
                    r["HienThi"] =
                        Convert.ToString(
                            r["MaPhieuNhap"]).Trim()

                        + " · " +

                        Convert.ToDateTime(
                            r["NgayNhap"])
                            .ToString("dd/MM/yyyy")

                        + " · " +

                        Convert.ToString(
                            r["NguoiLap"]);
                }

                cboPhieu.DisplayMember = "HienThi";

                cboPhieu.ValueMember =
                    "MaPhieuNhap";

                cboPhieu.DataSource = dt;

                if (!string.IsNullOrWhiteSpace(
                    initialPhieu))
                {
                    int index = -1;

                    for (int i = 0;
                         i < dt.Rows.Count;
                         i++)
                    {
                        string ma = Convert.ToString(
                            dt.Rows[i]["MaPhieuNhap"])
                            .Trim();

                        if (string.Equals(
                            ma,
                            initialPhieu.Trim(),
                            StringComparison
                                .OrdinalIgnoreCase))
                        {
                            index = i;
                            break;
                        }
                    }

                    if (index < 0)
                    {
                        throw new InvalidOperationException(
                            "Không tìm thấy phiếu nhập " +
                            initialPhieu);
                    }

                    cboPhieu.SelectedIndex = index;

                    cboPhieu.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể mở hồ sơ phiếu nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }
            finally
            {
                loading = false;
            }

            LoadHoSo();
        }

        private static SqlParameter ParamPhieu(
            string ma)
        {
            return new SqlParameter("@p", ma);
        }

        // ==========================================
        // TẢI HỒ SƠ CHI TIẾT
        // ==========================================

        private void LoadHoSo()
        {
            loadedPhieu = null;

            btnIn.Enabled = false;

            gridNhap.DataSource = null;
            gridQC.DataSource = null;
            gridDon.DataSource = null;

            lblTitle.Text = "Phiếu nhập kho";

            var selected =
                cboPhieu.SelectedItem as DataRowView;

            if (selected == null)
            {
                lblInfo.Text =
                    "Không có phiếu nhập kho.";

                return;
            }

            string ma = Convert.ToString(
                selected["MaPhieuNhap"]).Trim();

            try
            {
                // TAB 1: Chi tiết vật tư nhập kho.
                DataTable nhap = Db.Query(@"
                    SELECT
                        c.MaNVL AS [Mã NVL],
                        v.TenNVL AS [Nguyên vật liệu],
                        v.DonViTinh AS [ĐVT],
                        c.SoLuongNhap AS [SL nhập],
                        c.MaKiemTra AS [Mã QC],
                        g.MaDotGiao AS [Đợt giao],
                        g.MaDonDatMua AS [Đơn đặt mua]

                    FROM CHITIETPHIEUNHAPKHO c

                    JOIN NGUYENVATLIEU v
                        ON v.MaNVL = c.MaNVL

                    JOIN KIEMTRACHATLUONG k
                        ON k.MaKiemTra = c.MaKiemTra

                    JOIN DOTGIAOHANG g
                        ON g.MaDotGiao = k.MaDotGiao

                    WHERE c.MaPhieuNhap = @p

                    ORDER BY c.MaKiemTra,
                             c.MaNVL",

                    ParamPhieu(ma));

                // TAB 2: Kết quả QC liên quan.
                DataTable qc = Db.Query(@"
                    SELECT DISTINCT
                        k.MaKiemTra AS [Mã QC],
                        k.NgayKiemTra AS [Ngày kiểm tra],
                        c.MaNVL AS [Mã NVL],
                        v.TenNVL AS [Nguyên vật liệu],
                        v.DonViTinh AS [ĐVT],

                        ISNULL(giao.SLGiao, 0)
                            AS [SL giao],

                        q.SoLuongDat AS [SL đạt],

                        q.SoLuongKhongDat
                            AS [SL không đạt],

                        CONVERT(
                            NVARCHAR(MAX),
                            q.LyDoKhongDat)
                            AS [Lý do không đạt]

                    FROM CHITIETPHIEUNHAPKHO c

                    JOIN KIEMTRACHATLUONG k
                        ON k.MaKiemTra = c.MaKiemTra

                    JOIN CHITIETKIEMTRACHATLUONG q
                        ON q.MaKiemTra = c.MaKiemTra
                       AND q.MaNVL = c.MaNVL

                    JOIN NGUYENVATLIEU v
                        ON v.MaNVL = c.MaNVL

                    OUTER APPLY
                    (
                        SELECT SUM(g.SoLuongGiao)
                            AS SLGiao

                        FROM CHITIETGIAOHANG g

                        WHERE g.MaDotGiao = k.MaDotGiao
                          AND g.MaNVL = c.MaNVL
                    ) giao

                    WHERE c.MaPhieuNhap = @p

                    ORDER BY [Mã QC], [Mã NVL]",

                    ParamPhieu(ma));

                // TAB 3: Đơn đặt mua liên quan.
                DataTable don = Db.Query(@"
                    SELECT DISTINCT
                        d.MaDonDatMua AS [Đơn đặt mua],

                        h.SoHopDong AS [Số hợp đồng],

                        n.TenNCC AS [Nhà cung cấp],

                        v.MaNVL AS [Mã NVL],

                        v.TenNVL AS [Nguyên vật liệu],

                        v.DonViTinh AS [ĐVT],

                        ct.SoLuongDatMua AS [SL đặt mua],

                        d.NgayGiaoYeuCau AS [Hạn giao]

                    FROM CHITIETPHIEUNHAPKHO c

                    JOIN KIEMTRACHATLUONG k
                        ON k.MaKiemTra = c.MaKiemTra

                    JOIN DOTGIAOHANG g
                        ON g.MaDotGiao = k.MaDotGiao

                    JOIN DONDATMUA d
                        ON d.MaDonDatMua = g.MaDonDatMua

                    JOIN HOPDONGMUA h
                        ON h.MaHopDong = d.MaHopDong

                    JOIN NHACUNGCAP n
                        ON n.MaNCC = h.MaNCC

                    JOIN CHITIETDONDATMUA ct
                        ON ct.MaDonDatMua = d.MaDonDatMua
                       AND ct.MaNVL = c.MaNVL

                    JOIN NGUYENVATLIEU v
                        ON v.MaNVL = c.MaNVL

                    WHERE c.MaPhieuNhap = @p

                    ORDER BY [Đơn đặt mua], [Mã NVL]",

                    ParamPhieu(ma));

                object ghiChu = Db.Scalar(@"
                    SELECT GhiChu
                    FROM PHIEUNHAPKHO
                    WHERE MaPhieuNhap = @p",

                    ParamPhieu(ma));

                // Hiển thị dữ liệu các tab.
                gridNhap.DataSource = nhap;
                gridQC.DataSource = qc;
                gridDon.DataSource = don;

                DinhDangBang(gridNhap);
                DinhDangBang(gridQC);
                DinhDangBang(gridDon);

                // Thông tin chung của chứng từ.
                lblTitle.Text =
                    "Phiếu nhập kho · " + ma;

                lblInfo.Text =

                    "Nhà cung cấp: " +
                    HienThi(selected["TenNCC"]) +

                    "\nNgày nhập kho: " +
                    Convert.ToDateTime(
                        selected["NgayNhap"])
                        .ToString("dd/MM/yyyy") +

                    "     |     Người lập: " +
                    HienThi(selected["NguoiLap"]) +

                    "\nĐơn đặt mua: " +
                    HienThi(selected["MaDonDatMua"]) +

                    "     |     Mã QC: " +
                    HienThi(selected["MaKiemTra"]) +

                    "\nĐợt giao hàng: " +
                    NoiGiaTri(nhap, "Đợt giao") +

                    "     |     Số loại NVL: " +
                    HienThi(selected["SoLoaiNVL"]) +

                    "\nGhi chú: " +
                    HienThi(ghiChu);

                loadedPhieu = ma;

                btnIn.Enabled = true;
            }
            catch (Exception ex)
            {
                lblInfo.Text =
                    "Không tải được hồ sơ phiếu nhập.";

                gridNhap.DataSource = null;
                gridQC.DataSource = null;
                gridDon.DataSource = null;

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể tải hồ sơ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private static string HienThi(object value)
        {
            string text =
                Convert.ToString(value).Trim();

            return string.IsNullOrWhiteSpace(text)
                ? "—"
                : text;
        }

        private static string NoiGiaTri(
            DataTable dt,
            string column)
        {
            var seen = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            var values = new List<string>();

            foreach (DataRow r in dt.Rows)
            {
                string value = Convert.ToString(
                    r[column]).Trim();

                if (!string.IsNullOrWhiteSpace(value)
                    && seen.Add(value))
                {
                    values.Add(value);
                }
            }

            return values.Count == 0
                ? "—"
                : string.Join(", ", values);
        }

        // ==========================================
        // ĐỊNH DẠNG CÁC BẢNG CHI TIẾT
        // ==========================================

        private void DinhDangBang(
            DataGridView dgv)
        {
            dgv.ReadOnly = true;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewColumn col
                in dgv.Columns)
            {
                string name =
                    col.DataPropertyName;

                bool quantity =
                    name.StartsWith("SL ");

                bool date =
                    name.StartsWith("Ngày") ||
                    name == "Hạn giao";

                bool centered =
                    quantity ||
                    date ||
                    name == "ĐVT" ||
                    name.StartsWith("Mã") ||
                    name == "Đợt giao" ||
                    name == "Đơn đặt mua";

                col.HeaderText = name;

                col.ReadOnly = true;

                col.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;

                col.MinimumWidth = 55;

                col.FillWeight = 90;

                col.DefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;

                col.HeaderCell.Style.WrapMode =
                    DataGridViewTriState.True;

                var alignment = centered
                    ? DataGridViewContentAlignment
                        .MiddleCenter
                    : DataGridViewContentAlignment
                        .MiddleLeft;

                col.DefaultCellStyle.Alignment =
                    alignment;

                col.HeaderCell.Style.Alignment =
                    alignment;

                if (quantity)
                {
                    col.FillWeight = 75;

                    col.DefaultCellStyle.Format =
                        "#,##0.##";

                    col.DefaultCellStyle.FormatProvider =
                        Vi;
                }

                if (date)
                {
                    col.FillWeight = 100;

                    col.DefaultCellStyle.Format =
                        "dd/MM/yyyy";
                }

                if (name == "ĐVT")
                    col.FillWeight = 50;

                if (name == "Nguyên vật liệu" ||
                    name == "Nhà cung cấp")
                {
                    col.FillWeight = 175;
                }

                if (name == "Số hợp đồng")
                    col.FillWeight = 145;

                if (name == "Lý do không đạt")
                {
                    col.FillWeight = 230;

                    col.MinimumWidth = 150;
                }

                if (name == "SL không đạt")
                {
                    col.DefaultCellStyle.ForeColor =
                        Color.Firebrick;
                }
            }

            foreach (DataGridViewRow row in dgv.Rows)
            {
                foreach (DataGridViewCell cell
                    in row.Cells)
                {
                    cell.Style.Alignment =
                        dgv.Columns[cell.ColumnIndex]
                            .DefaultCellStyle.Alignment;
                }
            }
        }
    }
}
