
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmXuLySauQC : Form
    {
        private DataTable dataNhap;
        private DataTable dataTra;

        private bool loading = true;
        private bool saving = false;
        private bool changed = false;

        private readonly string initialQC;
        private readonly bool chiNhapKho;

        private string loadedQC;

        private Label lblNhapInfo;
        private TextBox txtGhiChuNhap;

        private TabPage tabTraDaTach;

        private static readonly CultureInfo Vi =
            CultureInfo.GetCultureInfo("vi-VN");

        private static readonly Color Forest =
            Color.FromArgb(23, 76, 60);

        private static readonly Color Canvas =
            Color.FromArgb(245, 247, 243);

        private static readonly Color PaleGreen =
            Color.FromArgb(231, 240, 234);

        private static readonly Color InputColor =
            Color.FromArgb(220, 239, 226);

        private static readonly Color InputSelected =
            Color.FromArgb(184, 218, 199);

        private static readonly Color DisabledBack =
            Color.FromArgb(225, 231, 227);

        private static readonly Color DisabledFore =
            Color.FromArgb(120, 135, 128);

        // ==========================================
        // TRUY VẤN CHI TIẾT KẾT QUẢ KIỂM TRA
        // ==========================================

        private const string LinesSql = @"
            SELECT
                c.MaNVL,
                v.TenNVL,
                v.DonViTinh,
                c.SoLuongDat,
                c.SoLuongKhongDat,
                c.LyDoKhongDat,

                ISNULL(n.DaNhap, 0) AS DaNhap,
                ISNULL(t.DaTra, 0) AS DaTra

            FROM CHITIETKIEMTRACHATLUONG c

            JOIN NGUYENVATLIEU v
                ON v.MaNVL = c.MaNVL

            OUTER APPLY
            (
                SELECT SUM(x.SoLuongNhap) AS DaNhap
                FROM CHITIETPHIEUNHAPKHO x
                WHERE x.MaKiemTra = c.MaKiemTra
                  AND x.MaNVL = c.MaNVL
            ) n

            OUTER APPLY
            (
                SELECT SUM(x.SoLuongTra) AS DaTra
                FROM CHITIETPHIEUTRAHANG x
                WHERE x.MaKiemTra = c.MaKiemTra
                  AND x.MaNVL = c.MaNVL
            ) t

            WHERE c.MaKiemTra = @k

            ORDER BY c.MaNVL";

        // ==========================================
        // CONSTRUCTOR
        // ==========================================

        public FrmXuLySauQC()
            : this(null, false)
        {
        }

        public FrmXuLySauQC(string maKiemTra)
            : this(maKiemTra, false)
        {
        }

        public FrmXuLySauQC(
            string maKiemTra,
            bool chiNhapKho)
        {
            initialQC = maKiemTra;

            this.chiNhapKho = chiNhapKho;

            InitializeComponent();

            Theme.StyleGrid(grid);
            Theme.StyleGrid(gridTra);

            CauHinhBang(grid, true);
            CauHinhBang(gridTra, false);

            DinhDangTab();

            if (chiNhapKho)
            {
                ThietLapCheDoNhapKho();
            }

            tabs.SelectedIndexChanged += delegate
            {
                CapNhatNut();
            };

            Load += Frm_Load;

            FormClosing += delegate
            {
                if (changed)
                {
                    DialogResult = DialogResult.OK;
                }
            };

            Shown += delegate
            {
                Rectangle work =
                    Screen.FromControl(this).WorkingArea;

                if (Width > work.Width ||
                    Height > work.Height)
                {
                    WindowState =
                        FormWindowState.Maximized;
                }
            };

            Disposed += delegate
            {
                if (tabTraDaTach != null &&
                    !tabTraDaTach.IsDisposed)
                {
                    tabTraDaTach.Dispose();
                }
            };
        }

        // ==========================================
        // PHÂN QUYỀN
        // ==========================================

        private static bool CoQuyen()
        {
            return Security.HasRole(
                "VT005", "VT008");
        }

        private static SqlParameter QCParameter(
            string ma)
        {
            return new SqlParameter(
                "@k", SqlDbType.VarChar, 20)
            {
                Value = ma
            };
        }

        // ==========================================
        // CHẾ ĐỘ CHỈ LẬP PHIẾU NHẬP KHO
        // ==========================================

        private void ThietLapCheDoNhapKho()
        {
            Text = "Lập phiếu nhập kho";

            lblTitle.Text = "Lập phiếu nhập kho";

            lblQC.Text =
                "Kết quả kiểm tra còn vật tư cần nhập kho";

            btnNhap.Text = "LƯU PHIẾU NHẬP KHO";

            btnTra.Visible = false;
            btnTra.Enabled = false;

            if (tabs.TabPages.Count > 1)
            {
                tabTraDaTach = tabs.TabPages[1];

                tabs.TabPages.Remove(tabTraDaTach);
            }

            tabs.SelectedIndex = 0;

            TabPage page = tabs.TabPages[0];

            page.Text = "Chi tiết vật tư nhập kho";

            // Tạo khu vực thông tin bổ sung.
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,

                ColumnCount = 1,
                RowCount = 2,

                BackColor = Color.White,

                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent, 100F));

            layout.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            layout.RowStyles.Add(
                new RowStyle(
                    SizeType.Percent, 100F));

            var infoPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,

                AutoSize = true,

                ColumnCount = 2,
                RowCount = 2,

                BackColor = Color.White,

                Padding = new Padding(12),

                Margin = new Padding(0)
            };

            infoPanel.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Absolute, 100F));

            infoPanel.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent, 100F));

            infoPanel.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            infoPanel.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            lblNhapInfo = new Label
            {
                AutoSize = true,

                Dock = DockStyle.Fill,

                ForeColor = Forest,

                Margin = new Padding(0, 0, 0, 10),

                Text = "Đang tải thông tin người lập..."
            };

            var lblGhiChu = new Label
            {
                AutoSize = true,

                Text = "Ghi chú",

                ForeColor = Forest,

                Anchor = AnchorStyles.Left
            };

            txtGhiChuNhap = new TextBox
            {
                Dock = DockStyle.Fill,

                Text = "Nhập vật tư đạt chất lượng.",

                MaxLength = 100,

                Margin = new Padding(0, 0, 0, 4)
            };

            infoPanel.Controls.Add(
                lblNhapInfo, 0, 0);

            infoPanel.SetColumnSpan(
                lblNhapInfo, 2);

            infoPanel.Controls.Add(
                lblGhiChu, 0, 1);

            infoPanel.Controls.Add(
                txtGhiChuNhap, 1, 1);

            layout.Controls.Add(
                infoPanel, 0, 0);

            if (grid.Parent != null)
            {
                grid.Parent.Controls.Remove(grid);
            }

            grid.Dock = DockStyle.Fill;

            layout.Controls.Add(grid, 0, 1);

            page.Controls.Add(layout);

            layout.BringToFront();

            // Đổi tên nút đóng nếu Designer có btnClose.
            Control[] controls =
                Controls.Find("btnClose", true);

            if (controls.Length > 0)
            {
                Button button = controls[0] as Button;

                if (button != null)
                {
                    button.Text = "Hủy";

                    button.CausesValidation = false;
                }
            }
        }

        // ==========================================
        // TẢI DANH SÁCH KẾT QUẢ QC
        // ==========================================

        private void Frm_Load(
            object s,
            EventArgs e)
        {
            loading = true;

            btnNhap.Enabled = false;
            btnTra.Enabled = false;

            try
            {
                if (!CoQuyen())
                {
                    throw new InvalidOperationException(
                        "Chỉ Nhân viên kho hoặc Quản trị " +
                        "hệ thống được thực hiện nghiệp vụ này.");
                }

                if (chiNhapKho)
                {
                    TaiThongTinNguoiLap();
                }

                var dt = Db.Query(@"
                    SELECT
                        k.MaKiemTra,
                        k.NgayKiemTra,
                        k.SoPhieuKhongDat,
                        g.MaDotGiao,
                        g.MaDonDatMua,
                        n.TenNCC,

                       (
    RTRIM(k.MaKiemTra) + N' - ' +
    RTRIM(g.MaDotGiao) + N' - ' +
    RTRIM(g.MaDonDatMua) + N' - ' +
    n.TenNCC
) AS HienThi

                    FROM KIEMTRACHATLUONG k

                    JOIN DOTGIAOHANG g
                        ON g.MaDotGiao = k.MaDotGiao

                    JOIN DONDATMUA d
                        ON d.MaDonDatMua = g.MaDonDatMua

                    JOIN HOPDONGMUA h
                        ON h.MaHopDong = d.MaHopDong

                    JOIN NHACUNGCAP n
                        ON n.MaNCC = h.MaNCC

                    WHERE
                    (
                        @chiNhap = 0

                        OR EXISTS
                        (
                            SELECT 1
                            FROM CHITIETKIEMTRACHATLUONG ct

                            WHERE ct.MaKiemTra = k.MaKiemTra

                              AND ct.SoLuongDat >
                              ISNULL
                              (
                                  (
                                      SELECT SUM(p.SoLuongNhap)

                                      FROM CHITIETPHIEUNHAPKHO p

                                      WHERE p.MaKiemTra =
                                            ct.MaKiemTra

                                        AND p.MaNVL =
                                            ct.MaNVL
                                  ),
                                  0
                              )
                        )
                    )

                    ORDER BY k.NgayKiemTra DESC,
                             k.MaKiemTra DESC",

                    new SqlParameter(
                        "@chiNhap",
                        SqlDbType.Bit)
                    {
                        Value = chiNhapKho
                    });

                // Khắc phục lỗi DataRowView.
                // Thiết lập DisplayMember và ValueMember
                // trước khi gán DataSource.
                cboQC.DisplayMember = "HienThi";

                cboQC.ValueMember = "MaKiemTra";

                cboQC.DataSource = dt;

                if (!string.IsNullOrWhiteSpace(
                    initialQC))
                {
                    int index = -1;

                    for (int i = 0;
                         i < dt.Rows.Count;
                         i++)
                    {
                        string ma = Convert.ToString(
                            dt.Rows[i]["MaKiemTra"])
                            .Trim();

                        if (string.Equals(
                            ma,
                            initialQC.Trim(),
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
                            "Không tìm thấy kết quả kiểm tra " +
                            initialQC +
                            " hoặc kết quả này đã được nhập đủ.");
                    }

                    cboQC.SelectedIndex = index;

                    cboQC.Enabled = false;
                }
                else if (chiNhapKho)
                {
                    // Yêu cầu người dùng chủ động chọn QC.
                    cboQC.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),

                    "Không thể mở chức năng " +
                    "nhập kho / trả hàng",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning);

                DialogResult = DialogResult.Cancel;

                Close();

                return;
            }
            finally
            {
                loading = false;
            }

            LoadLines();
        }

        // ==========================================
        // THÔNG TIN NGƯỜI LẬP PHIẾU
        // ==========================================

        private void TaiThongTinNguoiLap()
        {
            if (lblNhapInfo == null)
                return;

            var dt = Db.Query(@"
                SELECT
                    CAST(GETDATE() AS date) AS NgayLap,

                    (
                        SELECT HoTen
                        FROM NHANVIEN
                        WHERE MaNV = @nv
                    ) AS NguoiLap",

                new SqlParameter(
                    "@nv", Session.MaNV));

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];

                lblNhapInfo.Text =

                    "Ngày nhập kho: " +

                    Convert.ToDateTime(
                        r["NgayLap"])
                        .ToString("dd/MM/yyyy")

                    + "     |     Người lập: " +

                    Convert.ToString(
                        r["NguoiLap"]);
            }
        }

        // ==========================================
        // LẤY MÃ QC AN TOÀN
        // ==========================================

        private string LayMaQC()
        {
            var view =
                cboQC.SelectedItem as DataRowView;

            if (view != null &&
                view.Row.Table.Columns.Contains(
                    "MaKiemTra"))
            {
                return Convert.ToString(
                    view["MaKiemTra"]).Trim();
            }

            return cboQC.SelectedValue is string
                ? ((string)cboQC.SelectedValue).Trim()
                : string.Empty;
        }

        private void cboQC_SelectedIndexChanged(
            object s,
            EventArgs e)
        {
            if (loading || saving)
                return;

            LoadLines();
        }

        // ==========================================
        // TẢI CHI TIẾT NHẬP KHO VÀ TRẢ HÀNG
        // ==========================================

        private void LoadLines()
        {
            if (loading || saving)
                return;

            loading = true;

            btnNhap.Enabled = false;
            btnTra.Enabled = false;

            loadedQC = null;

            try
            {
                grid.CancelEdit();

                if (!chiNhapKho)
                    gridTra.CancelEdit();

                grid.DataSource = null;

                if (!chiNhapKho)
                    gridTra.DataSource = null;

                dataNhap = null;
                dataTra = null;

                string maQC = LayMaQC();

                if (string.IsNullOrWhiteSpace(maQC))
                {
                    if (chiNhapKho)
                    {
                        lblInfo.Text =
                            cboQC.Items.Count == 0

                            ? "Không có kết quả QC nào " +
                              "còn vật tư cần nhập kho."

                            : "Vui lòng chọn kết quả " +
                              "kiểm tra chất lượng.";
                    }
                    else
                    {
                        lblInfo.Text =
                            "Không có kết quả kiểm tra " +
                            "chất lượng.";
                    }

                    return;
                }

                var source = Db.Query(
                    LinesSql,
                    QCParameter(maQC));

                dataNhap = TaoDuLieuXuLy(
                    source, true);

                grid.DataSource = dataNhap;

                CanChinhLaiBang(grid);

                if (!chiNhapKho)
                {
                    dataTra = TaoDuLieuXuLy(
                        source, false);

                    gridTra.DataSource = dataTra;

                    CanChinhLaiBang(gridTra);
                }

                loadedQC = maQC;

                var info =
                    cboQC.SelectedItem as DataRowView;

                if (info != null)
                {
                    string phieu = Convert.ToString(
                        info["SoPhieuKhongDat"]).Trim();

                    if (string.IsNullOrWhiteSpace(phieu))
                    {
                        phieu = "Không có";
                    }

                    lblInfo.Text =

                        "Ngày kiểm tra: " +

                        Convert.ToDateTime(
                            info["NgayKiemTra"])
                            .ToString("dd/MM/yyyy")

                        + "     |     Phiếu không đạt: " +

                        phieu;
                }
            }
            catch (Exception ex)
            {
                loadedQC = null;

                grid.DataSource = null;

                if (!chiNhapKho)
                    gridTra.DataSource = null;

                dataNhap = null;
                dataTra = null;

                lblInfo.Text =
                    "Không tải được dữ liệu kiểm tra.";

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,

                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),

                    "Không thể tải dữ liệu",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning);
            }
            finally
            {
                loading = false;

                CapNhatNut();
            }
        }

        // ==========================================
        // TẠO DỮ LIỆU CHO HAI TAB
        // ==========================================

        private static DataTable TaoDuLieuXuLy(
            DataTable source,
            bool nhap)
        {
            var dt = new DataTable();

            dt.Columns.Add(
                "MaNVL", typeof(string));

            dt.Columns.Add(
                "TenNVL", typeof(string));

            dt.Columns.Add(
                "DonViTinh", typeof(string));

            dt.Columns.Add(
                "SoLuong", typeof(decimal));

            dt.Columns.Add(
                "DaXuLy", typeof(decimal));

            dt.Columns.Add(
                "ConLai", typeof(decimal));

            dt.Columns.Add(
                "LanNay", typeof(decimal));

            if (!nhap)
            {
                dt.Columns.Add(
                    "LyDoKhongDat",
                    typeof(string));
            }

            foreach (DataRow r in source.Rows)
            {
                decimal soLuong = Convert.ToDecimal(
                    r[nhap
                        ? "SoLuongDat"
                        : "SoLuongKhongDat"]);

                decimal daXuLy = Convert.ToDecimal(
                    r[nhap
                        ? "DaNhap"
                        : "DaTra"]);

                if (soLuong <= 0)
                    continue;

                decimal conLai =
                    Math.Max(
                        0M,
                        soLuong - daXuLy);

                DataRow row = dt.NewRow();

                row["MaNVL"] =
                    Convert.ToString(
                        r["MaNVL"]).Trim();

                row["TenNVL"] =
                    r["TenNVL"];

                row["DonViTinh"] =
                    r["DonViTinh"];

                row["SoLuong"] =
                    soLuong;

                row["DaXuLy"] =
                    daXuLy;

                row["ConLai"] =
                    conLai;

                // Mặc định xử lý phần còn lại.
                row["LanNay"] =
                    conLai;

                if (!nhap)
                {
                    row["LyDoKhongDat"] =
                        Convert.ToString(
                            r["LyDoKhongDat"]);
                }

                dt.Rows.Add(row);
            }

            return dt;
        }

        // ==========================================
        // THIẾT LẬP DATAGRIDVIEW
        // ==========================================

        private void CauHinhBang(
            DataGridView dgv,
            bool nhap)
        {
            dgv.AutoGenerateColumns = false;

            dgv.Columns.Clear();

            dgv.ReadOnly = false;

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;

            dgv.RowHeadersVisible = false;

            dgv.EnableHeadersVisualStyles = false;

            dgv.BackgroundColor = Color.White;

            dgv.BorderStyle = BorderStyle.None;

            dgv.MultiSelect = false;

            dgv.SelectionMode =
                DataGridViewSelectionMode.CellSelect;

            dgv.EditMode =
                DataGridViewEditMode.EditOnEnter;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgv.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode
                    .AutoSize;

            ThemCot(
                dgv,
                "MaNVL",
                "Mã nguyên vật liệu",
                100,
                false,
                false);

            ThemCot(
                dgv,
                "TenNVL",
                "Nguyên vật liệu",
                170,
                false,
                false);

            ThemCot(
                dgv,
                "DonViTinh",
                "ĐVT",
                50,
                true,
                false);

            ThemCot(
                dgv,
                "SoLuong",
                nhap ? "SL đạt" : "SL không đạt",
                80,
                true,
                false);

            ThemCot(
                dgv,
                "DaXuLy",
                nhap ? "Đã nhập" : "Đã trả",
                80,
                true,
                false);

            ThemCot(
                dgv,
                "ConLai",
                "Còn lại",
                80,
                true,
                false);

            ThemCot(
                dgv,
                "LanNay",
                nhap
                    ? "Nhập lần này"
                    : "Trả lần này",
                90,
                true,
                true);

            if (!nhap)
            {
                ThemCot(
                    dgv,
                    "LyDoKhongDat",
                    "Lý do không đạt",
                    240,
                    false,
                    false);
            }

            dgv.CellValidating +=
                Grid_CellValidating;

            dgv.CellParsing +=
                Grid_CellParsing;

            dgv.CellFormatting +=
                Grid_CellFormatting;

            dgv.CellEndEdit += delegate (
                object s,
                DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 &&
                    e.ColumnIndex >= 0)
                {
                    dgv.Rows[e.RowIndex]
                        .Cells[e.ColumnIndex]
                        .ErrorText = "";
                }
            };

            dgv.DataError += delegate (
                object s,
                DataGridViewDataErrorEventArgs e)
            {
                e.ThrowException = false;

                e.Cancel = true;

                if (loading)
                    return;

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,

                    "Số lượng không hợp lệ. " +
                    "Vui lòng kiểm tra lại.",

                    "Thông báo",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning);
            };
        }

        // ==========================================
        // TẠO VÀ ĐỊNH DẠNG CỘT
        // ==========================================

        private void ThemCot(
            DataGridView dgv,
            string name,
            string header,
            float weight,
            bool center,
            bool editable)
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name = name,

                DataPropertyName = name,

                HeaderText = header,

                ReadOnly = !editable,

                FillWeight = weight,

                MinimumWidth =
                    name == "LyDoKhongDat"
                    ? 180
                    : 55,

                AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill,

                SortMode =
                    DataGridViewColumnSortMode.NotSortable
            };

            col.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            col.HeaderCell.Style.WrapMode =
                DataGridViewTriState.True;

            var alignment = center

                ? DataGridViewContentAlignment.MiddleCenter

                : DataGridViewContentAlignment.MiddleLeft;

            col.HeaderCell.Style.Alignment =
                alignment;

            col.DefaultCellStyle.Alignment =
                alignment;

            if (LaCotSo(name))
            {
                col.ValueType = typeof(decimal);

                col.DefaultCellStyle.Format =
                    editable
                    ? "0.##"
                    : "#,##0.##";

                col.DefaultCellStyle.FormatProvider =
                    Vi;
            }
            else
            {
                col.ValueType = typeof(string);
            }

            if (editable)
            {
                col.HeaderCell.Style.BackColor =
                    InputColor;

                col.DefaultCellStyle.BackColor =
                    InputColor;

                col.DefaultCellStyle.SelectionBackColor =
                    InputSelected;

                col.DefaultCellStyle.ForeColor =
                    Forest;

                col.DefaultCellStyle.SelectionForeColor =
                    Forest;
            }

            dgv.Columns.Add(col);
        }

        private static bool LaCotSo(string name)
        {
            return name == "SoLuong" ||
                   name == "DaXuLy" ||
                   name == "ConLai" ||
                   name == "LanNay";
        }

        private static bool LaCotCanGiua(
            string name)
        {
            return name == "DonViTinh" ||
                   LaCotSo(name);
        }

        private void CanChinhLaiBang(
            DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewColumn col
                in dgv.Columns)
            {
                string name =
                    col.DataPropertyName;

                var alignment =
                    LaCotCanGiua(name)

                    ? DataGridViewContentAlignment.MiddleCenter

                    : DataGridViewContentAlignment.MiddleLeft;

                col.HeaderCell.Style.Alignment =
                    alignment;

                col.DefaultCellStyle.Alignment =
                    alignment;

                col.DefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;

                if (name == "LyDoKhongDat")
                {
                    col.FillWeight = 240;

                    col.MinimumWidth = 180;
                }

                foreach (DataGridViewRow row
                    in dgv.Rows)
                {
                    row.Cells[col.Index]
                        .Style.Alignment = alignment;
                }
            }

            dgv.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void Grid_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            var dgv = sender as DataGridView;

            if (dgv == null ||
                e.ColumnIndex < 0)
                return;

            string name =
                dgv.Columns[e.ColumnIndex]
                    .DataPropertyName;

            if (LaCotCanGiua(name))
            {
                e.CellStyle.Alignment =
                    DataGridViewContentAlignment
                        .MiddleCenter;
            }

            if (LaCotSo(name))
            {
                e.CellStyle.FormatProvider = Vi;

                e.CellStyle.Format =
                    name == "LanNay"
                    ? "0.##"
                    : "#,##0.##";
            }

            if (name == "LanNay")
            {
                e.CellStyle.BackColor =
                    InputColor;

                e.CellStyle.SelectionBackColor =
                    InputSelected;

                e.CellStyle.ForeColor =
                    Forest;

                e.CellStyle.SelectionForeColor =
                    Forest;
            }
        }

        // ==========================================
        // KIỂM TRA SỐ LƯỢNG NHẬP LIỆU
        // ==========================================

        private static bool ThuDocSoLuong(
            object value,
            out decimal q)
        {
            return decimal.TryParse(
                Convert.ToString(value, Vi).Trim(),

                NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowLeadingSign,

                Vi,

                out q);
        }

        private void Grid_CellValidating(
            object sender,
            DataGridViewCellValidatingEventArgs e)
        {
            if (loading ||
                saving ||
                e.RowIndex < 0 ||
                e.ColumnIndex < 0)
                return;

            var dgv = sender as DataGridView;

            if (dgv == null)
                return;

            if (dgv.Columns[e.ColumnIndex]
                .DataPropertyName != "LanNay")
                return;

            decimal conLai = Convert.ToDecimal(
                dgv.Rows[e.RowIndex]
                    .Cells["ConLai"].Value);

            decimal q;

            bool valid = ThuDocSoLuong(
                e.FormattedValue,
                out q);

            if (!valid ||
                q < 0 ||
                q > conLai ||
                decimal.Round(q, 2) != q)
            {
                e.Cancel = true;

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,

                    "Số lượng phải từ 0 đến " +

                    conLai.ToString(
                        "0.##", Vi) +

                    " và tối đa 2 chữ số thập phân.",

                    "Số lượng không hợp lệ",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning);
            }
        }

        private void Grid_CellParsing(
            object sender,
            DataGridViewCellParsingEventArgs e)
        {
            var dgv = sender as DataGridView;

            if (dgv == null ||
                e.ColumnIndex < 0)
                return;

            if (dgv.Columns[e.ColumnIndex]
                .DataPropertyName != "LanNay")
                return;

            decimal q;

            if (ThuDocSoLuong(e.Value, out q))
            {
                e.Value = q;

                e.ParsingApplied = true;
            }
        }

        // ==========================================
        // ĐỒNG BỘ MÀU SẮC TAB
        // ==========================================

        private void DinhDangTab()
        {
            tabs.DrawMode =
                TabDrawMode.OwnerDrawFixed;

            tabs.SizeMode =
                TabSizeMode.Normal;

            tabs.Padding = new Point(14, 6);

            tabs.DrawItem += delegate (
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

                Color back =
                    selected ? Forest : PaleGreen;

                Color fore =
                    selected ? Color.White : Forest;

                using (var brush =
                    new SolidBrush(back))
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

                    fore,

                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine |
                    TextFormatFlags.NoPrefix |
                    TextFormatFlags.EndEllipsis);
            };

            tabs.SelectedIndexChanged += delegate
            {
                tabs.Invalidate();
            };
        }

        // ==========================================
        // KIỂM TRA SỐ LƯỢNG CÒN LẠI
        // ==========================================

        private static bool ConSoLuong(
            DataTable dt)
        {
            if (dt == null)
                return false;

            foreach (DataRow r in dt.Rows)
            {
                if (Convert.ToDecimal(
                    r["ConLai"]) > 0)
                {
                    return true;
                }
            }

            return false;
        }

        // ==========================================
        // CẬP NHẬT TRẠNG THÁI CÁC NÚT
        // ==========================================

        private void CapNhatNut()
        {
            bool nhap =
                chiNhapKho ||
                tabs.SelectedIndex == 0;

            btnNhap.Visible = nhap;

            btnTra.Visible =
                !chiNhapKho && !nhap;

            bool available =
                !loading &&
                !saving &&
                CoQuyen() &&
                !string.IsNullOrWhiteSpace(
                    loadedQC);

            btnNhap.Enabled =
                available &&
                ConSoLuong(dataNhap);

            btnTra.Enabled =
                !chiNhapKho &&
                available &&
                ConSoLuong(dataTra);

            DinhDangTrangThaiNut(btnNhap);

            DinhDangTrangThaiNut(btnTra);

            if (string.IsNullOrWhiteSpace(
                loadedQC))
            {
                lblHint.Text =
                    chiNhapKho &&
                    cboQC.Items.Count == 0

                    ? "Không còn kết quả kiểm tra " +
                      "cần nhập kho."

                    : "Vui lòng chọn kết quả kiểm tra " +
                      "để thực hiện nghiệp vụ.";

                return;
            }

            if (nhap)
            {
                lblHint.Text =
                    ConSoLuong(dataNhap)

                    ? "Nhập số lượng thực tế tại cột xanh. " +
                      "Nhập 0 nếu chưa nhập vật tư đó."

                    : "Không còn vật tư đạt cần nhập kho.";
            }
            else
            {
                lblHint.Text =
                    ConSoLuong(dataTra)

                    ? "Nhập số lượng cần trả tại cột xanh. " +
                      "Phương án khắc phục: Giao bù."

                    : "Không còn vật tư không đạt cần trả.";
            }
        }

        private void DinhDangTrangThaiNut(
            Button button)
        {
            button.UseVisualStyleBackColor = false;

            button.BackColor =
                button.Enabled
                ? Forest
                : DisabledBack;

            button.ForeColor =
                button.Enabled
                ? Color.White
                : DisabledFore;

            button.Cursor =
                button.Enabled
                ? Cursors.Hand
                : Cursors.Default;
        }

        // ==========================================
        // SỰ KIỆN NÚT LẬP PHIẾU
        // ==========================================

        private void btnNhap_Click(
            object s,
            EventArgs e)
        {
            LuuPhieu(true);
        }

        private void btnTra_Click(
            object s,
            EventArgs e)
        {
            LuuPhieu(false);
        }

        private static SqlParameter QuantityParameter(
            string name,
            decimal q)
        {
            return new SqlParameter(
                name,
                SqlDbType.Decimal)
            {
                Precision = 18,

                Scale = 2,

                Value = q
            };
        }

        // ==========================================
        // KIỂM TRA VÀ LƯU CHỨNG TỪ
        // ==========================================

        private void LuuPhieu(bool nhap)
        {
            if (loading || saving)
                return;

            if (chiNhapKho && !nhap)
                return;

            if (!CoQuyen())
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,

                    "Chỉ Nhân viên kho hoặc Quản trị " +
                    "hệ thống được thực hiện nghiệp vụ này.",

                    "Không có quyền thực hiện",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning);

                return;
            }

            string maQC = LayMaQC();

            if (string.IsNullOrWhiteSpace(maQC) ||
                !string.Equals(
                    maQC,
                    loadedQC,
                    StringComparison.OrdinalIgnoreCase))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Kết quả QC chưa được tải đúng.");

                return;
            }

            DataGridView dgv =
                nhap ? grid : gridTra;

            DataTable dt =
                nhap ? dataNhap : dataTra;

            if (dt == null ||
                dt.Rows.Count == 0)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Không có nguyên vật liệu cần xử lý.");

                return;
            }

            try
            {
                if (!dgv.EndEdit())
                    return;

                dgv.BindingContext[dt]
                    .EndCurrentEdit();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,

                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),

                    "Số lượng không hợp lệ",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning);

                return;
            }

            var quantities =
                new Dictionary<string, decimal>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (DataRow r in dt.Rows)
            {
                if (r["LanNay"] == DBNull.Value)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Không được để trống số lượng.");

                    return;
                }

                decimal q =
                    Convert.ToDecimal(r["LanNay"]);

                decimal remaining =
                    Convert.ToDecimal(r["ConLai"]);

                string maNVL =
                    Convert.ToString(
                        r["MaNVL"]).Trim();

                if (q < 0 ||
                    q > remaining ||
                    decimal.Round(q, 2) != q)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Số lượng không hợp lệ ở vật tư " +
                        maNVL);

                    return;
                }

                if (q > 0)
                {
                    if (quantities.ContainsKey(maNVL))
                    {
                        QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                            "Dữ liệu vật tư bị trùng: " +
                            maNVL);

                        return;
                    }

                    quantities.Add(maNVL, q);
                }
            }

            if (quantities.Count == 0)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,

                    "Cần nhập số lượng lớn hơn 0 " +
                    "cho ít nhất một vật tư.",

                    "Chưa có số lượng cần xử lý",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning);

                return;
            }

            string loaiPhieu =
                nhap
                ? "phiếu nhập kho"
                : "phiếu trả hàng";

            string message =

                "Xác nhận lập " +

                loaiPhieu +

                " cho kết quả kiểm tra " +

                maQC +

                "?\n\n";

            int displayed = 0;

            foreach (DataRow r in dt.Rows)
            {
                string key =
                    Convert.ToString(
                        r["MaNVL"]).Trim();

                if (!quantities.ContainsKey(key))
                    continue;

                if (displayed >= 8)
                {
                    message +=
                        "... và các vật tư còn lại.\n";

                    break;
                }

                message +=

                    Convert.ToString(
                        r["TenNVL"]) +

                    ": " +

                    quantities[key]
                        .ToString("0.##", Vi) +

                    " " +

                    Convert.ToString(
                        r["DonViTinh"]) +

                    "\n";

                displayed++;
            }

            if (!nhap)
            {
                message +=
                    "\nPhương án khắc phục: Giao bù.";
            }

            if (QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                this,

                message,

                "Xác nhận lập chứng từ",

                MessageBoxButtons.YesNo,

                MessageBoxIcon.Question,

                MessageBoxDefaultButton.Button2)

                != DialogResult.Yes)
            {
                return;
            }

            string ghiChuNhap =
                "Nhập vật tư đạt chất lượng.";

            if (nhap &&
                chiNhapKho &&
                txtGhiChuNhap != null &&
                !string.IsNullOrWhiteSpace(
                    txtGhiChuNhap.Text))
            {
                ghiChuNhap =
                    txtGhiChuNhap.Text.Trim();
            }

            saving = true;

            CapNhatNut();

            cboQC.Enabled = false;

            string code = null;

            bool committed = false;

            // ======================================
            // TRANSACTION LƯU CHỨNG TỪ
            // ======================================

            try
            {
                using (var c = Db.Open())
                using (var tx = c.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    // Khóa kết quả QC để hạn chế
                    // ghi nhận trùng khi nhiều người thao tác.
                    using (var cmd = new SqlCommand(@"
                        SELECT CASE

                            WHEN NgayKiemTra <=
                                 CAST(GETDATE() AS date)

                            THEN 1 ELSE 0 END

                        FROM KIEMTRACHATLUONG
                            WITH (UPDLOCK, HOLDLOCK)

                        WHERE MaKiemTra = @k",

                        c, tx))
                    {
                        cmd.Parameters.Add(
                            QCParameter(maQC));

                        object result =
                            cmd.ExecuteScalar();

                        if (result == null ||
                            result == DBNull.Value)
                        {
                            throw new InvalidOperationException(
                                "Không tìm thấy kết quả QC.");
                        }

                        if (Convert.ToInt32(result) != 1)
                        {
                            throw new InvalidOperationException(
                                "Ngày lập chứng từ không được " +
                                "trước ngày kiểm tra chất lượng.");
                        }
                    }

                    // Đọc lại dữ liệu mới nhất
                    // ngay trong transaction.
                    var fresh = new DataTable();

                    using (var cmd =
                        new SqlCommand(
                            LinesSql, c, tx))

                    using (var da =
                        new SqlDataAdapter(cmd))
                    {
                        cmd.Parameters.Add(
                            QCParameter(maQC));

                        da.Fill(fresh); Db.TrimFixedCodes(fresh);
                    }

                    var verified =
                        new HashSet<string>(
                            StringComparer.OrdinalIgnoreCase);

                    foreach (DataRow r in fresh.Rows)
                    {
                        string maNVL =
                            Convert.ToString(
                                r["MaNVL"]).Trim();

                        decimal q;

                        if (!quantities.TryGetValue(
                            maNVL, out q))
                            continue;

                        decimal permitted =
                            Convert.ToDecimal(
                                r[nhap
                                    ? "SoLuongDat"
                                    : "SoLuongKhongDat"]);

                        decimal processed =
                            Convert.ToDecimal(
                                r[nhap
                                    ? "DaNhap"
                                    : "DaTra"]);

                        decimal remaining =
                            permitted - processed;

                        if (q > remaining)
                        {
                            throw new InvalidOperationException(
                                "Số lượng còn lại đã thay đổi " +
                                "ở vật tư " + maNVL +

                                ". Vui lòng kiểm tra lại dữ liệu.");
                        }

                        verified.Add(maNVL);
                    }

                    if (verified.Count !=
                        quantities.Count)
                    {
                        throw new InvalidOperationException(
                            "Chi tiết kết quả QC đã thay đổi. " +
                            "Vui lòng tải lại dữ liệu.");
                    }

                    // Sinh mã phiếu mới.
                    code = CodeGenerator.Next(

                        c,

                        tx,

                        nhap
                            ? "PHIEUNHAPKHO"
                            : "PHIEUTRAHANG",

                        nhap
                            ? "MaPhieuNhap"
                            : "MaPhieuTra",

                        nhap ? "PN" : "PT",

                        3);

                    // Lưu thông tin chung của phiếu.
                    string headerSql = nhap

                        ? @"
                            INSERT INTO PHIEUNHAPKHO
                            (
                                MaPhieuNhap,
                                NgayNhap,
                                GhiChu,
                                MaNV
                            )
                            VALUES
                            (
                                @m,
                                CAST(GETDATE() AS date),
                                @ghiChu,
                                @nv
                            )"

                        : @"
                            INSERT INTO PHIEUTRAHANG
                            (
                                MaPhieuTra,
                                NgayTra,
                                LyDoTra,
                                GhiChu,
                                MaNV
                            )
                            VALUES
                            (
                                @m,
                                CAST(GETDATE() AS date),

                                N'Hàng không đạt QC đầu vào',

                                N'Lập từ kết quả kiểm tra QC.',

                                @nv
                            )";

                    using (var cmd =
                        new SqlCommand(
                            headerSql, c, tx))
                    {
                        cmd.Parameters.AddWithValue(
                            "@m", code);

                        cmd.Parameters.AddWithValue(
                            "@nv", Session.MaNV);

                        if (nhap)
                        {
                            cmd.Parameters.AddWithValue(
                                "@ghiChu", ghiChuNhap);
                        }

                        cmd.ExecuteNonQuery();
                    }

                    // Lưu chi tiết từng vật tư.
                    string detailSql = nhap

                        ? @"
                            INSERT INTO CHITIETPHIEUNHAPKHO
                            (
                                MaPhieuNhap,
                                MaKiemTra,
                                MaNVL,
                                SoLuongNhap
                            )
                            VALUES
                            (
                                @p, @k, @v, @q
                            )"

                        : @"
                            INSERT INTO CHITIETPHIEUTRAHANG
                            (
                                MaPhieuTra,
                                MaKiemTra,
                                MaNVL,
                                SoLuongTra,
                                PhuongAnKhacPhuc
                            )
                            VALUES
                            (
                                @p, @k, @v, @q,

                                N'Giao bù'
                            )";

                    foreach (var item in quantities)
                    {
                        using (var cmd =
                            new SqlCommand(
                                detailSql, c, tx))
                        {
                            cmd.Parameters.AddWithValue(
                                "@p", code);

                            cmd.Parameters.Add(
                                QCParameter(maQC));

                            cmd.Parameters.Add(
                                "@v",
                                SqlDbType.VarChar,
                                20).Value = item.Key;

                            cmd.Parameters.Add(
                                QuantityParameter(
                                    "@q",
                                    item.Value));

                            cmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();

                    committed = true;
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,

                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),

                    nhap
                        ? "Không thể nhập kho"
                        : "Không thể trả hàng",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning);
            }
            finally
            {
                saving = false;

                cboQC.Enabled =
                    string.IsNullOrWhiteSpace(
                        initialQC);
            }

            if (!committed)
            {
                LoadLines();

                return;
            }

            changed = true;

            // ======================================
            // GHI NHẬT KÝ NGHIỆP VỤ
            // ======================================

            string warning = "";

            try
            {
                Db.Log(

                    nhap
                        ? "Lập phiếu nhập kho"
                        : "Lập phiếu trả NCC",

                    code,

                    (nhap
                        ? "Nhập phần đạt QC "
                        : "Trả phần không đạt QC ")

                    + maQC +

                    (nhap
                        ? ""
                        : "; phương án giao bù"));
            }
            catch (Exception ex)
            {
                warning =

                    "\n\nLưu ý: Không ghi được nhật ký: " +

                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex);
            }

            // ======================================
            // THÔNG BÁO LƯU THÀNH CÔNG
            // ======================================

            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                this,

                "Đã lập " +

                loaiPhieu +

                " thành công.\n\n" +

                "Mã chứng từ: " +

                code +

                "\n" +

                "Mã kiểm tra: " +

                maQC +

                "\n" +

                "Số loại vật tư: " +

                quantities.Count +

                (nhap
                    ? ""
                    : "\nPhương án khắc phục: Giao bù.") +

                warning,

                "Ghi nhận thành công",

                MessageBoxButtons.OK,

                MessageBoxIcon.Information);

            // Khi mở từ menu Nhập kho:
            // lưu xong quay về danh sách phiếu nhập.
            if (chiNhapKho)
            {
                DialogResult = DialogResult.OK;

                Close();

                return;
            }

            // Khi mở từ Giao hàng & QC:
            // cập nhật dữ liệu và tiếp tục xử lý.
            LoadLines();
        }
    }
}
