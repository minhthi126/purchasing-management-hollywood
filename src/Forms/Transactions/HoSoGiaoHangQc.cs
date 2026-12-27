
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    internal static class HoSoGiaoHangQc
    {
        private static readonly Color Forest =
            Color.FromArgb(23, 76, 60);

        private static readonly Color Background =
            Color.FromArgb(245, 247, 243);

        private static readonly Color Green =
            Color.FromArgb(40, 124, 89);

        private static readonly Color Red =
            Color.FromArgb(190, 65, 65);

        private static readonly Color Amber =
            Color.FromArgb(170, 108, 24);

        private static readonly CultureInfo Vi =
            CultureInfo.GetCultureInfo("vi-VN");

        // ============================================
        // ĐỊNH DẠNG DANH SÁCH TRÊN FORM CHÍNH
        // ============================================

        internal static void DinhDangDanhSach(
            Control host,
            params string[] layout)
        {
            DataGridView attached = null;

            Action attach = delegate
            {
                DataGridView dgv = TimGrid(host);

                if (dgv == null || dgv == attached)
                    return;

                attached = dgv;

                dgv.CellFormatting += ToMauTrangThai;

                dgv.DataBindingComplete += delegate
                {
                    if (dgv.IsDisposed)
                        return;

                    if (dgv.IsHandleCreated)
                    {
                        dgv.BeginInvoke(
                            (MethodInvoker)delegate
                            {
                                if (!dgv.IsDisposed)
                                    ApDungDanhSach(dgv, layout);
                            });
                    }
                    else
                    {
                        ApDungDanhSach(dgv, layout);
                    }
                };

                ApDungDanhSach(dgv, layout);
            };

            host.HandleCreated += delegate
            {
                attach();
            };

            Form form = host as Form;

            if (form != null)
            {
                form.Load += delegate
                {
                    attach();

                    if (attached != null)
                        ApDungDanhSach(attached, layout);
                };
            }

            attach();
        }

        private static DataGridView TimGrid(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                DataGridView dgv = control as DataGridView;

                if (dgv != null)
                    return dgv;

                DataGridView child = TimGrid(control);

                if (child != null)
                    return child;
            }

            return null;
        }

        private static DataGridViewColumn TimCot(
            DataGridView dgv,
            string name)
        {
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (string.Equals(
                        col.Name,
                        name,
                        StringComparison.OrdinalIgnoreCase) ||

                    string.Equals(
                        col.DataPropertyName,
                        name,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return col;
                }
            }

            return null;
        }

        private static void ApDungDanhSach(
            DataGridView dgv,
            string[] layout)
        {
            if (dgv.Columns.Count == 0)
                return;

            dgv.ReadOnly = true;

            dgv.RowHeadersVisible = false;

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;

            dgv.EnableHeadersVisualStyles = false;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgv.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            int index = 0;

            foreach (string item in layout)
            {
                string[] parts = item.Split('|');

                if (parts.Length != 3)
                    continue;

                DataGridViewColumn col =
                    TimCot(dgv, parts[0]);

                if (col == null)
                    continue;

                col.HeaderText = parts[1];
                col.MinimumWidth = 65;

                col.FillWeight = float.Parse(
                    parts[2],
                    CultureInfo.InvariantCulture);

                col.Visible = true;
                col.ReadOnly = true;

                if (index < dgv.Columns.Count)
                    col.DisplayIndex = index++;

                col.DefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;

                bool center =
                    parts[0] == "MaKiemTra" ||
                    parts[0] == "MaDotGiao" ||
                    parts[0] == "MaDonDatMua" ||
                    parts[0] == "NgayGiao" ||
                    parts[0] == "NgayKiemTra" ||
                    parts[0] == "SoLoaiNVL" ||
                    parts[0] == "KetQuaQC" ||
                    parts[0] == "XuLySauQC";

                col.HeaderCell.Style.Alignment =
                    center
                    ? DataGridViewContentAlignment.MiddleCenter
                    : DataGridViewContentAlignment.MiddleLeft;

                col.DefaultCellStyle.Alignment =
                    center
                    ? DataGridViewContentAlignment.MiddleCenter
                    : DataGridViewContentAlignment.MiddleLeft;

                if (parts[0] == "NgayGiao" ||
                    parts[0] == "NgayKiemTra")
                {
                    col.DefaultCellStyle.Format =
                        "dd/MM/yyyy";

                    col.MinimumWidth = 85;
                }
            }
        }

        private static void ToMauTrangThai(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            DataGridView dgv =
                sender as DataGridView;

            if (dgv == null ||
                e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                e.Value == null)
                return;

            string field =
                dgv.Columns[e.ColumnIndex]
                    .DataPropertyName;

            if (string.IsNullOrWhiteSpace(field))
            {
                field =
                    dgv.Columns[e.ColumnIndex].Name;
            }

            if (field == "KetQuaQC" ||
                field == "XuLySauQC")
            {
                string value =
                    Convert.ToString(e.Value).Trim();

                if (value == "Đạt toàn bộ" ||
                    value == "Đã nhập / trả đủ")
                {
                    e.CellStyle.ForeColor = Green;
                }
                else if (
                    value == "Có hàng không đạt")
                {
                    e.CellStyle.ForeColor = Red;
                }
                else
                {
                    e.CellStyle.ForeColor = Amber;
                }

                e.CellStyle.SelectionForeColor =
                    e.CellStyle.ForeColor;
            }

            if (field == "SL không đạt" ||
                field == "Chưa trả" ||
                field == "Chờ nhập")
            {
                decimal quantity;

                if (decimal.TryParse(
                        Convert.ToString(e.Value),
                        out quantity) &&
                    quantity > 0)
                {
                    e.CellStyle.ForeColor =
                        field == "SL không đạt"
                        ? Red
                        : Amber;
                }
            }
        }

        // ============================================
        // HỖ TRỢ TRUY VẤN
        // ============================================

        private static DataTable Query(
            string sql,
            string ma)
        {
            return Db.Query(
                sql,
                new SqlParameter(
                    "@m",
                    SqlDbType.VarChar,
                    20)
                {
                    Value = ma
                });
        }

        private static string TextOf(
            DataRow row,
            string column)
        {
            if (row[column] == DBNull.Value)
                return "—";

            string value =
                Convert.ToString(row[column]).Trim();

            return string.IsNullOrWhiteSpace(value)
                ? "—"
                : value;
        }

        private static string DateOf(
            DataRow row,
            string column)
        {
            return row[column] == DBNull.Value
                ? "—"
                : Convert.ToDateTime(row[column])
                    .ToString("dd/MM/yyyy");
        }

        private static string DieuKienQC(bool theoDot)
        {
            return theoDot
                ? " WHERE k.MaDotGiao = @m "
                : " WHERE k.MaKiemTra = @m ";
        }

        private static void RemoveColumn(
            DataTable dt,
            string name)
        {
            if (dt.Columns.Contains(name))
                dt.Columns.Remove(name);
        }

        // ============================================
        // CHI TIẾT VẬT TƯ GIAO
        // ============================================

        private static DataTable LayVatTuGiao(
            string maDot)
        {
            return Query(@"
                SELECT
                    c.MaNVL AS [Mã NVL],
                    v.TenNVL AS [Nguyên vật liệu],
                    v.DonViTinh AS [ĐVT],
                    d.SoLuongDatMua AS [SL đặt mua],
                    c.SoLuongGiao AS [SL giao]

                FROM CHITIETGIAOHANG c

                JOIN DOTGIAOHANG g
                    ON g.MaDotGiao = c.MaDotGiao

                JOIN NGUYENVATLIEU v
                    ON v.MaNVL = c.MaNVL

                LEFT JOIN CHITIETDONDATMUA d
                    ON d.MaDonDatMua = g.MaDonDatMua
                   AND d.MaNVL = c.MaNVL

                WHERE c.MaDotGiao = @m

                ORDER BY c.MaNVL",
                maDot);
        }

        // ============================================
        // CHI TIẾT KẾT QUẢ QC
        // ============================================

        private static DataTable LayKetQuaQC(
            string ma,
            bool theoDot)
        {
            var dt = Query(@"
                SELECT
                    k.MaKiemTra AS [Mã QC],
                    k.NgayKiemTra AS [Ngày QC],
                    nv.HoTen AS [Người kiểm tra],
                    k.SoPhieuKhongDat AS [Phiếu không đạt],

                    c.MaNVL AS [Mã NVL],
                    v.TenNVL AS [Nguyên vật liệu],
                    v.DonViTinh AS [ĐVT],

                    g.SoLuongGiao AS [SL giao],
                    c.SoLuongDat AS [SL đạt],
                    c.SoLuongKhongDat AS [SL không đạt],

                    c.LyDoKhongDat AS [Lý do không đạt]

                FROM KIEMTRACHATLUONG k

                JOIN CHITIETKIEMTRACHATLUONG c
                    ON c.MaKiemTra = k.MaKiemTra

                JOIN NGUYENVATLIEU v
                    ON v.MaNVL = c.MaNVL

                JOIN NHANVIEN nv
                    ON nv.MaNV = k.MaNV

                LEFT JOIN CHITIETGIAOHANG g
                    ON g.MaDotGiao = k.MaDotGiao
                   AND g.MaNVL = c.MaNVL "

                + DieuKienQC(theoDot) +

                @"ORDER BY k.NgayKiemTra,
                           k.MaKiemTra,
                           c.MaNVL",
                ma);

            if (!theoDot)
            {
                RemoveColumn(dt, "Mã QC");
                RemoveColumn(dt, "Ngày QC");
                RemoveColumn(dt, "Người kiểm tra");
                RemoveColumn(dt, "Phiếu không đạt");
            }

            return dt;
        }

        // ============================================
        // TÌNH TRẠNG NHẬP KHO SAU QC
        // ============================================

        private static DataTable LayNhapKho(
            string ma,
            bool theoDot)
        {
            var dt = Query(@"
                SELECT
                    k.MaKiemTra AS [Mã QC],
                    c.MaNVL AS [Mã NVL],
                    v.TenNVL AS [Nguyên vật liệu],
                    v.DonViTinh AS [ĐVT],

                    c.SoLuongDat AS [SL đạt],

                    ISNULL(p.DaNhap, 0) AS [Đã nhập],

                    CASE
                        WHEN c.SoLuongDat >
                             ISNULL(p.DaNhap, 0)
                        THEN c.SoLuongDat -
                             ISNULL(p.DaNhap, 0)
                        ELSE 0
                    END AS [Chờ nhập]

                FROM KIEMTRACHATLUONG k

                JOIN CHITIETKIEMTRACHATLUONG c
                    ON c.MaKiemTra = k.MaKiemTra

                JOIN NGUYENVATLIEU v
                    ON v.MaNVL = c.MaNVL

                OUTER APPLY
                (
                    SELECT SUM(x.SoLuongNhap) AS DaNhap
                    FROM CHITIETPHIEUNHAPKHO x

                    WHERE x.MaKiemTra = c.MaKiemTra
                      AND x.MaNVL = c.MaNVL
                ) p "

                + DieuKienQC(theoDot) +

                @"AND c.SoLuongDat > 0
                  ORDER BY k.MaKiemTra, c.MaNVL",
                ma);

            if (!theoDot)
                RemoveColumn(dt, "Mã QC");

            return dt;
        }

        // ============================================
        // TÌNH TRẠNG TRẢ HÀNG VÀ GIAO BÙ
        // ============================================

        private static DataTable LayTraHang(
            string ma,
            bool theoDot)
        {
            var dt = Query(@"
                SELECT
                    k.MaKiemTra AS [Mã QC],
                    c.MaNVL AS [Mã NVL],
                    v.TenNVL AS [Nguyên vật liệu],
                    v.DonViTinh AS [ĐVT],

                    c.SoLuongKhongDat AS [SL không đạt],

                    ISNULL(t.DaTra, 0) AS [Đã trả],

                    CASE
                        WHEN c.SoLuongKhongDat >
                             ISNULL(t.DaTra, 0)
                        THEN c.SoLuongKhongDat -
                             ISNULL(t.DaTra, 0)
                        ELSE 0
                    END AS [Chưa trả],

                    ISNULL(b.DaGiaoBu, 0) AS [Đã giao bù]

                FROM KIEMTRACHATLUONG k

                JOIN CHITIETKIEMTRACHATLUONG c
                    ON c.MaKiemTra = k.MaKiemTra

                JOIN NGUYENVATLIEU v
                    ON v.MaNVL = c.MaNVL

                OUTER APPLY
                (
                    SELECT SUM(x.SoLuongTra) AS DaTra
                    FROM CHITIETPHIEUTRAHANG x

                    WHERE x.MaKiemTra = c.MaKiemTra
                      AND x.MaNVL = c.MaNVL
                ) t

                OUTER APPLY
                (
                    SELECT SUM(x.SoLuongBu) AS DaGiaoBu
                    FROM VW_GIAOBUTHEOPHIEUTRA x

                    WHERE x.MaKiemTra = c.MaKiemTra
                      AND x.MaNVL = c.MaNVL
                ) b "

                + DieuKienQC(theoDot) +

                @"AND c.SoLuongKhongDat > 0
                  ORDER BY k.MaKiemTra, c.MaNVL",
                ma);

            if (!theoDot)
                RemoveColumn(dt, "Mã QC");

            return dt;
        }

        // ============================================
        // XEM HỒ SƠ ĐỢT GIAO HÀNG
        // ============================================

        internal static void XemDotGiao(
            IWin32Window owner,
            string maDot)
        {
            var dt = Query(@"
                SELECT
                    g.MaDotGiao,
                    g.MaDonDatMua,
                    g.NgayGiao,
                    g.SoPhieuGiaoHang,
                    g.GhiChu,
                    n.TenNCC,
                    h.SoHopDong,
                    d.NgayGiaoYeuCau,

                    CASE WHEN EXISTS
                    (
                        SELECT 1
                        FROM KIEMTRACHATLUONG k
                        WHERE k.MaDotGiao = g.MaDotGiao
                    )
                    THEN 1 ELSE 0 END AS DaQC

                FROM DOTGIAOHANG g

                JOIN DONDATMUA d
                    ON d.MaDonDatMua = g.MaDonDatMua

                JOIN HOPDONGMUA h
                    ON h.MaHopDong = d.MaHopDong

                JOIN NHACUNGCAP n
                    ON n.MaNCC = h.MaNCC

                WHERE g.MaDotGiao = @m",
                maDot);

            if (dt.Rows.Count == 0)
            {
                throw new InvalidOperationException(
                    "Không tìm thấy đợt giao " + maDot);
            }

            DataRow r = dt.Rows[0];

            string status =
                Convert.ToInt32(r["DaQC"]) == 1
                ? "Đã có kết quả QC"
                : "Chưa kiểm tra QC";

            string left =
                "Nhà cung cấp: " +
                TextOf(r, "TenNCC") + "\n\n" +

                "Mã đơn đặt mua: " +
                TextOf(r, "MaDonDatMua") + "\n\n" +

                "Ngày giao: " +
                DateOf(r, "NgayGiao") + "\n\n" +

                "Số phiếu giao hàng: " +
                TextOf(r, "SoPhieuGiaoHang");

            string right =
                "Số hợp đồng: " +
                TextOf(r, "SoHopDong") + "\n\n" +

                "Hạn giao yêu cầu: " +
                DateOf(r, "NgayGiaoYeuCau") + "\n\n" +

                "Ghi chú: " +
                TextOf(r, "GhiChu");

            var tabs = new TabControl();

            tabs.TabPages.Add(
                TaoTab(
                    "Chi tiết vật tư giao",
                    LayVatTuGiao(maDot),
                    "Chưa có chi tiết vật tư giao."));

            tabs.TabPages.Add(
                TaoTab(
                    "Kết quả kiểm tra QC",
                    LayKetQuaQC(maDot, true),
                    "Chưa có kết quả kiểm tra QC."));

            tabs.TabPages.Add(
                TaoTab(
                    "Nhập kho",
                    LayNhapKho(maDot, true),
                    "Chưa có vật tư đạt để theo dõi nhập kho."));

            tabs.TabPages.Add(
                TaoTab(
                    "Trả hàng & giao bù",
                    LayTraHang(maDot, true),
                    "Chưa có vật tư không đạt cần theo dõi."));

            HienThiHoSo(
                owner,
                "Hồ sơ đợt giao hàng",
                "Đợt giao hàng · " + maDot,
                status,
                left,
                right,
                tabs);
        }

        // ============================================
        // XEM HỒ SƠ KẾT QUẢ KIỂM TRA QC
        // ============================================

        internal static void XemKiemTra(
            IWin32Window owner,
            string maKT)
        {
            var dt = Query(@"
                SELECT
                    k.MaKiemTra,
                    k.MaDotGiao,
                    k.NgayKiemTra,
                    k.SoPhieuKhongDat,
                    k.GhiChu,
                    g.MaDonDatMua,
                    g.NgayGiao,
                    g.SoPhieuGiaoHang,
                    n.TenNCC,
                    nv.HoTen AS NguoiKiemTra

                FROM KIEMTRACHATLUONG k

                JOIN DOTGIAOHANG g
                    ON g.MaDotGiao = k.MaDotGiao

                JOIN DONDATMUA d
                    ON d.MaDonDatMua = g.MaDonDatMua

                JOIN HOPDONGMUA h
                    ON h.MaHopDong = d.MaHopDong

                JOIN NHACUNGCAP n
                    ON n.MaNCC = h.MaNCC

                JOIN NHANVIEN nv
                    ON nv.MaNV = k.MaNV

                WHERE k.MaKiemTra = @m",
                maKT);

            if (dt.Rows.Count == 0)
            {
                throw new InvalidOperationException(
                    "Không tìm thấy kết quả QC " + maKT);
            }

            DataRow r = dt.Rows[0];

            DataTable qc =
                LayKetQuaQC(maKT, false);

            bool hasBad = false;

            foreach (DataRow item in qc.Rows)
            {
                if (Convert.ToDecimal(
                        item["SL không đạt"]) > 0)
                {
                    hasBad = true;
                    break;
                }
            }

            string status =
                qc.Rows.Count == 0
                ? "Chưa có chi tiết"
                : hasBad
                    ? "Có hàng không đạt"
                    : "Đạt toàn bộ";

            string left =
                "Nhà cung cấp: " +
                TextOf(r, "TenNCC") + "\n\n" +

                "Đơn đặt mua: " +
                TextOf(r, "MaDonDatMua") + "\n\n" +

                "Đợt giao: " +
                TextOf(r, "MaDotGiao") + "\n\n" +

                "Ngày giao: " +
                DateOf(r, "NgayGiao");

            string right =
                "Người kiểm tra: " +
                TextOf(r, "NguoiKiemTra") + "\n\n" +

                "Ngày kiểm tra: " +
                DateOf(r, "NgayKiemTra") + "\n\n" +

                "Phiếu không đạt: " +
                TextOf(r, "SoPhieuKhongDat") + "\n\n" +

                "Ghi chú: " +
                TextOf(r, "GhiChu");

            var tabs = new TabControl();

            tabs.TabPages.Add(
                TaoTab(
                    "Chi tiết kiểm tra",
                    qc,
                    "Chưa có chi tiết kiểm tra chất lượng."));

            tabs.TabPages.Add(
                TaoTab(
                    "Nhập kho",
                    LayNhapKho(maKT, false),
                    "Không có vật tư đạt để theo dõi nhập kho."));

            tabs.TabPages.Add(
                TaoTab(
                    "Trả hàng & giao bù",
                    LayTraHang(maKT, false),
                    "Không có vật tư không đạt cần theo dõi."));

            HienThiHoSo(
                owner,
                "Hồ sơ kiểm tra chất lượng",
                "Kiểm tra chất lượng · " + maKT,
                status,
                left,
                right,
                tabs);
        }

        // ============================================
        // TẠO TAB CHỈ ĐỌC
        // ============================================

        private static TabPage TaoTab(
            string title,
            DataTable data,
            string emptyMessage)
        {
            var tab = new TabPage(title)
            {
                BackColor = Color.White,
                Padding = new Padding(4)
            };

            if (data.Rows.Count == 0)
            {
                var label = new Label
                {
                    Dock = DockStyle.Fill,
                    Text = emptyMessage,
                    TextAlign =
                        ContentAlignment.MiddleCenter,
                    ForeColor = Color.DimGray
                };

                tab.Controls.Add(label);
                return tab;
            }

            var dgv = new DataGridView();

            Theme.StyleGrid(dgv);

            dgv.Name = "gridHoSo";
            dgv.Dock = DockStyle.Fill;
            dgv.BindingContext = new BindingContext();

            dgv.AutoGenerateColumns = true;
            dgv.ReadOnly = true;

            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;

            dgv.RowHeadersVisible = false;

            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;

            dgv.EnableHeadersVisualStyles = false;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dgv.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            tab.Controls.Add(dgv);

            dgv.DataSource = data;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                string name = col.DataPropertyName;

                col.MinimumWidth = 60;
                col.ReadOnly = true;

                col.DefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;

                col.HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleLeft;

                col.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleLeft;

                if (name == "Nguyên vật liệu")
                {
                    col.FillWeight = 155;
                    col.MinimumWidth = 130;
                }

                if (name == "Lý do không đạt")
                {
                    col.FillWeight = 240;
                    col.MinimumWidth = 170;
                }

                if (name == "Người kiểm tra")
                {
                    col.FillWeight = 135;
                }

                if (name == "Phiếu không đạt")
                {
                    col.FillWeight = 130;
                }

                if (name == "ĐVT")
                {
                    col.FillWeight = 45;

                    col.HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

                    col.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (col.ValueType == typeof(DateTime))
                {
                    col.DefaultCellStyle.Format =
                        "dd/MM/yyyy";

                    col.MinimumWidth = 85;

                    col.HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

                    col.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                if (col.ValueType == typeof(decimal) ||
                    col.ValueType == typeof(int) ||
                    col.ValueType == typeof(double) ||
                    col.ValueType == typeof(long))
                {
                    col.DefaultCellStyle.Format =
                        "#,##0.##";

                    col.DefaultCellStyle.FormatProvider =
                        Vi;

                    col.HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

                    col.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

                    col.FillWeight = 75;
                }
            }

            dgv.CellFormatting += ToMauTrangThai;

            return tab;
        }

        // ============================================
        // GIAO DIỆN HỒ SƠ DÙNG CHUNG
        // ============================================

        private static Label TaoNhanThongTin(
            string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                AutoSize = true,
                ForeColor = Forest,
                Padding = new Padding(14),
                Margin = new Padding(0)
            };
        }

        private static void DinhDangTab(TabControl tabs)
        {
            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;

            tabs.SizeMode = TabSizeMode.Normal;

            tabs.Appearance = TabAppearance.Normal;

            tabs.Padding = new Point(14, 6);

            tabs.Font = new Font("Segoe UI", 10F);

            tabs.DrawItem += delegate (
                object sender, DrawItemEventArgs e)
            {
                if (e.Index < 0 ||
                    e.Index >= tabs.TabPages.Count)
                    return;

                Rectangle rect = tabs.GetTabRect(e.Index);

                bool selected =
                    e.Index == tabs.SelectedIndex;

                Color backColor = selected
                    ? Color.FromArgb(23, 76, 60)
                    : Color.FromArgb(231, 240, 234);

                Color textColor = selected
                    ? Color.White
                    : Color.FromArgb(23, 76, 60);

                Color borderColor = selected
                    ? Color.FromArgb(23, 76, 60)
                    : Color.FromArgb(197, 215, 204);

                using (var brush = new SolidBrush(backColor))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }

                using (var pen = new Pen(borderColor))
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
                    textColor,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis);
            };

            tabs.SelectedIndexChanged += delegate
            {
                tabs.Invalidate();
            };

            tabs.Invalidate();
        }

        private static void HienThiHoSo(
            IWin32Window owner,
            string windowTitle,
            string titleText,
            string statusText,
            string leftText,
            string rightText,
            TabControl tabs)
        {
            using (var f = new Form())
            {
                Rectangle work;

                Control ownerControl = owner as Control;

                if (ownerControl != null)
                {
                    work = Screen.FromControl(
                        ownerControl).WorkingArea;
                }
                else
                {
                    work = Screen.PrimaryScreen.WorkingArea;
                }

                f.Text = windowTitle;

                f.StartPosition =
                    FormStartPosition.CenterParent;

                f.Font =
                    new Font("Segoe UI", 10F);

                f.BackColor = Background;

                f.MinimumSize =
                    new Size(650, 450);

                f.Size = new Size(
                    Math.Min(1350, work.Width - 40),
                    Math.Min(800, work.Height - 40));

                f.Shown += delegate
                {
                    if (f.Width > work.Width ||
                        f.Height > work.Height)
                    {
                        f.WindowState =
                            FormWindowState.Maximized;
                    }
                };

                var root = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 4,
                    Padding = new Padding(20),
                    Margin = new Padding(0),
                    BackColor = Background
                };

                root.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent, 100F));

                root.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));

                root.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));

                root.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100F));

                root.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));

                // Tiêu đề và tình trạng.

                var heading = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    ColumnCount = 2,
                    RowCount = 2,
                    Margin = new Padding(0, 0, 0, 12)
                };

                heading.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent, 72F));

                heading.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent, 28F));

                heading.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));

                heading.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));

                var title = new Label
                {
                    Text = titleText,
                    AutoSize = true,
                    Dock = DockStyle.Fill,
                    Font = new Font(
                        "Segoe UI Semibold", 22F),
                    ForeColor = Forest,
                    Margin = new Padding(0, 0, 0, 6)
                };

                var status = new Label
                {
                    Text = statusText,
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    TextAlign =
                        ContentAlignment.MiddleCenter,
                    BackColor =
                        Color.FromArgb(231, 240, 234),
                    ForeColor =
                        statusText == "Có hàng không đạt"
                        ? Red
                        : statusText == "Chưa kiểm tra QC" ||
                          statusText == "Chưa có chi tiết"
                            ? Amber
                            : Forest,
                    Font = new Font(
                        "Segoe UI Semibold", 11F),
                    Padding = new Padding(10),
                    Margin = new Padding(10, 0, 0, 0)
                };

                var readOnly = new Label
                {
                    Text = "Hồ sơ nghiệp vụ · Chỉ đọc",
                    AutoSize = true,
                    Dock = DockStyle.Fill,
                    ForeColor = Color.DimGray,
                    Margin = new Padding(0, 4, 0, 6)
                };

                heading.Controls.Add(title, 0, 0);
                heading.Controls.Add(status, 1, 0);
                heading.Controls.Add(readOnly, 0, 1);
                heading.SetColumnSpan(readOnly, 2);

                // Thông tin hồ sơ hai cột.

                var info = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    ColumnCount = 2,
                    RowCount = 1,
                    BackColor = Color.White,
                    Margin = new Padding(0, 0, 0, 14)
                };

                info.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent, 50F));

                info.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent, 50F));

                info.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));

                Label left = TaoNhanThongTin(leftText);
                Label right = TaoNhanThongTin(rightText);

                info.Controls.Add(left, 0, 0);
                info.Controls.Add(right, 1, 0);

                info.SizeChanged += delegate
                {
                    int width = Math.Max(
                        100,
                        info.ClientSize.Width / 2 - 8);

                    left.MaximumSize =
                        new Size(width, 0);

                    right.MaximumSize =
                        new Size(width, 0);
                };

                // Khu vực tab hồ sơ.


                tabs.Dock = DockStyle.Fill;
                tabs.Margin = new Padding(0);

                DinhDangTab(tabs);


                // Nút đóng.

                var footer = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    FlowDirection =
                        FlowDirection.RightToLeft,
                    WrapContents = false,
                    Padding = new Padding(0, 12, 0, 0)
                };

                var btnClose = new Button
                {
                    Text = "ĐÓNG",
                    Size = new Size(125, 40),
                    BackColor = Color.White,
                    ForeColor = Forest,
                    FlatStyle = FlatStyle.Flat,
                    UseVisualStyleBackColor = false,
                    DialogResult = DialogResult.Cancel,
                    Cursor = Cursors.Hand
                };

                btnClose.FlatAppearance.BorderSize = 1;

                btnClose.FlatAppearance.BorderColor =
                    Color.FromArgb(200, 215, 205);

                footer.Controls.Add(btnClose);

                // Ghép toàn bộ giao diện.

                root.Controls.Add(heading, 0, 0);
                root.Controls.Add(info, 0, 1);
                root.Controls.Add(tabs, 0, 2);
                root.Controls.Add(footer, 0, 3);

                f.Controls.Add(root);

                f.CancelButton = btnClose;

                f.ShowDialog(owner);
            }
        }
    }
}
