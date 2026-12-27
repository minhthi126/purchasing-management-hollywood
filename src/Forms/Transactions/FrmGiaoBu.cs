
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmGiaoBu :
        QuanLyMuaHangHollyWoodFurniture.Forms.WorkflowFormBase
    {
        public FrmGiaoBu()
        {
            InitializeComponent();

            Configure(
                "Giao bù",
                @"
                ;WITH DongTra AS
                (
                    SELECT
                        c.MaPhieuTra,
                        c.MaKiemTra,
                        c.MaNVL,
                        v.TenNVL AS VatTu,
                        v.DonViTinh,
                        n.TenNCC,
                        dg.MaDonDatMua,
                        c.SoLuongTra,
                        ISNULL(b.DaBu, 0) AS DaBu
                    FROM CHITIETPHIEUTRAHANG c
                    JOIN KIEMTRACHATLUONG k
                        ON k.MaKiemTra = c.MaKiemTra
                    JOIN DOTGIAOHANG dg
                        ON dg.MaDotGiao = k.MaDotGiao
                    JOIN DONDATMUA d
                        ON d.MaDonDatMua = dg.MaDonDatMua
                    JOIN HOPDONGMUA h
                        ON h.MaHopDong = d.MaHopDong
                    JOIN NHACUNGCAP n
                        ON n.MaNCC = h.MaNCC
                    JOIN NGUYENVATLIEU v
                        ON v.MaNVL = c.MaNVL
                    OUTER APPLY
                    (
                        SELECT SUM(g.SoLuongBu) AS DaBu
                        FROM VW_GIAOBUTHEOPHIEUTRA g
                        WHERE g.MaPhieuTra = c.MaPhieuTra
                          AND g.MaKiemTra = c.MaKiemTra
                          AND g.MaNVL = c.MaNVL
                    ) b
                    WHERE c.PhuongAnKhacPhuc = N'Giao bù'
                )

                SELECT
                    t.MaPhieuTra,
                    t.MaKiemTra,
                    t.MaNVL,
                    t.MaDonDatMua,
                    CAST(NULL AS VARCHAR(20)) AS MaDotGiao,
                    t.TenNCC,
                    t.VatTu,
                    t.DonViTinh,
                    CAST(NULL AS DATE) AS NgayGiao,
                    CAST(NULL AS DECIMAL(18,2)) AS SoLuongBu,
                    CAST(t.SoLuongTra-t.DaBu AS DECIMAL(18,2))
                        AS ConLai,
                    N'Chờ giao bù' AS TinhTrang,
                    0 AS ThuTu
                FROM DongTra t
                WHERE t.SoLuongTra > t.DaBu

                UNION ALL

                SELECT
                    t.MaPhieuTra,
                    t.MaKiemTra,
                    t.MaNVL,
                    t.MaDonDatMua,
                    g.MaDotGiao,
                    t.TenNCC,
                    t.VatTu,
                    t.DonViTinh,
                    dg.NgayGiao,
                    g.SoLuongBu,
                    CAST(NULL AS DECIMAL(18,2)) AS ConLai,

                    CASE
                        WHEN NOT EXISTS
                        (
                            SELECT 1 FROM KIEMTRACHATLUONG k
                            WHERE k.MaDotGiao = g.MaDotGiao
                        )
                        THEN N'Chưa kiểm tra'

                        WHEN EXISTS
                        (
                            SELECT 1
                            FROM KIEMTRACHATLUONG k
                            JOIN CHITIETKIEMTRACHATLUONG c
                                ON c.MaKiemTra = k.MaKiemTra
                            WHERE k.MaDotGiao = g.MaDotGiao
                              AND c.SoLuongKhongDat > 0
                        )
                        THEN N'Có hàng không đạt'

                        WHEN NOT EXISTS
                        (
                            SELECT 1
                            FROM KIEMTRACHATLUONG k
                            JOIN CHITIETKIEMTRACHATLUONG c
                                ON c.MaKiemTra = k.MaKiemTra
                            WHERE k.MaDotGiao = g.MaDotGiao
                              AND c.MaNVL = t.MaNVL
                        )
                        THEN N'Chưa có chi tiết kiểm tra'

                        ELSE N'Đạt toàn bộ'
                    END AS TinhTrang,

                    1 AS ThuTu

                FROM DongTra t
                JOIN VW_GIAOBUTHEOPHIEUTRA g
                    ON g.MaPhieuTra = t.MaPhieuTra
                   AND g.MaKiemTra = t.MaKiemTra
                   AND g.MaNVL = t.MaNVL
                JOIN DOTGIAOHANG dg
                    ON dg.MaDotGiao = g.MaDotGiao

                ORDER BY MaPhieuTra DESC,
                         ThuTu,
                         MaDotGiao DESC,
                         MaKiemTra DESC,
                         MaNVL",

                "KIỂM TRA CHẤT LƯỢNG");

            SetHint(
                "Theo dõi vật tư chờ giao bù, " +
                "đợt giao bù và kết quả kiểm tra chất lượng.");

            btnNew.Text = "GHI NHẬN GIAO BÙ";
            btnNew.Visible = CanReceive();

            btnOpen.Text = "Xem chi tiết";

            btnAction.Text = "KIỂM TRA CHẤT LƯỢNG";
            btnAction.Visible = CanQC();

            HoSoGiaoHangQc.DinhDangDanhSach(
                this,
                "MaPhieuTra|Mã phiếu trả|80",
                "MaDotGiao|Mã đợt giao|80",
                "MaDonDatMua|Mã đơn đặt mua|90",
                "TenNCC|Nhà cung cấp|150",
                "VatTu|Nguyên vật liệu|155",
                "DonViTinh|ĐVT|45",
                "NgayGiao|Ngày giao bù|100",
                "SoLuongBu|SL giao bù|75",
                "ConLai|SL chờ bù|75",
                "TinhTrang|Trạng thái|115");
        }

        protected override void LoadData()
        {
            DataTable previous = data;
            base.LoadData();
            if (data == null || object.ReferenceEquals(previous, data))
                return;

            // QuerySql da sap xep theo ma. Bo thu tu sap xep thu cong cu.
            if (!string.IsNullOrEmpty(data.DefaultView.Sort))
                data.DefaultView.Sort = string.Empty;

            if (grid.IsHandleCreated && !grid.IsDisposed)
                grid.BeginInvoke((MethodInvoker)HoanTatHienThi);
            else
                HoanTatHienThi();
        }

        private void HoanTatHienThi()
        {
            if (IsDisposed || grid.IsDisposed || grid.Columns.Count == 0)
                return;
            foreach (string name in new[] { "ThuTu", "MaKiemTra", "MaNVL" })
                if (grid.Columns.Contains(name))
                    grid.Columns[name].Visible = false;

            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            foreach (string name in new[] { "MaPhieuTra", "MaDotGiao", "MaDonDatMua", "DonViTinh",
                "NgayGiao", "SoLuongBu", "ConLai", "TinhTrang" })
            {
                if (!grid.Columns.Contains(name)) continue;
                var col = grid.Columns[name];
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (grid.Columns.Contains("NgayGiao"))
            {
                var col = grid.Columns["NgayGiao"];
                col.DefaultCellStyle.Format = "dd/MM/yyyy";
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                col.MinimumWidth = 100;
            }
            foreach (string name in new[] { "SoLuongBu", "ConLai" })
            {
                if (!grid.Columns.Contains(name)) continue;
                var col = grid.Columns[name];
                col.DefaultCellStyle.Format = "#,##0.##";
                col.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
                col.MinimumWidth = 65;
            }
            if (grid.Columns.Contains("DonViTinh"))
                grid.Columns["DonViTinh"].MinimumWidth = 45;

            DataGridViewColumn first = null;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                col.HeaderCell.SortGlyphDirection = System.Windows.Forms.SortOrder.None;
                if (col.Visible && (first == null || col.DisplayIndex < first.DisplayIndex))
                    first = col;
            }
            int row = grid.Rows.GetFirstRow(DataGridViewElementStates.Visible);
            if (row >= 0 && first != null)
            {
                grid.ClearSelection();
                grid.CurrentCell = grid.Rows[row].Cells[first.Index];
                grid.Rows[row].Selected = true;
                grid.FirstDisplayedScrollingRowIndex = row;
                grid.HorizontalScrollingOffset = 0;
            }
            if (data != null)
            {
                int showing = data.DefaultView.Count;
                int total = data.Rows.Count;
                lblCount.Text = (showing == total ? total.ToString("N0") :
                    showing.ToString("N0") + " / " + total.ToString("N0"))
                    + " bản ghi | Cập nhật: " + DateTime.Now.ToString("HH:mm:ss");
            }
        }

        private static bool CanReceive()
        {
            return Security.HasRole(
                "VT001", "VT002", "VT005", "VT008");
        }

        private static bool CanQC()
        {
            return Security.HasRole(
                "VT004", "VT002", "VT008");
        }

        protected override void OnNew()
        {
            if (!Security.HasRole("VT001", "VT002", "VT005", "VT008"))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Tài khoản hiện tại không có quyền ghi nhận giao bù.",
                    "Không có quyền thực hiện",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DataRow r = CurrentRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Vui lòng chọn vật tư cần ghi nhận giao bù.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                string pt = Convert.ToString(r["MaPhieuTra"]).Trim();
                string kt = Convert.ToString(r["MaKiemTra"]).Trim();
                string v = Convert.ToString(r["MaNVL"]).Trim();

                object ketQua = Db.Scalar(
                    @"SELECT
                SUM(c.SoLuongTra) -
                ISNULL(
                    (
                        SELECT SUM(g.SoLuongBu)
                        FROM VW_GIAOBUTHEOPHIEUTRA g
                        WHERE g.MaPhieuTra = @pt
                          AND g.MaKiemTra = @kt
                          AND g.MaNVL = @v
                    ), 0
                )
              FROM CHITIETPHIEUTRAHANG c
              WHERE c.MaPhieuTra = @pt
                AND c.MaKiemTra = @kt
                AND c.MaNVL = @v
                AND c.PhuongAnKhacPhuc = N'Giao bù'",

                    new System.Data.SqlClient.SqlParameter("@pt", pt),
                    new System.Data.SqlClient.SqlParameter("@kt", kt),
                    new System.Data.SqlClient.SqlParameter("@v", v));

                if (ketQua == null || ketQua == DBNull.Value)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Vật tư được chọn không thuộc danh sách cần giao bù.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                decimal conLai = Convert.ToDecimal(ketQua);

                if (conLai <= 0)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Vật tư thuộc phiếu trả hàng " + pt +
                        " đã được giao bù đủ số lượng.\n\n" +

                        "Không cần ghi nhận thêm đợt giao bù.\n\n" +

                        "Vui lòng chọn Xem chi tiết để theo dõi " +
                        "kết quả kiểm tra chất lượng.",

                        "Đã giao bù đủ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                using (var f = new FrmGhiNhanGiaoBu(pt, kt, v))
                {
                    if (f.ShowDialog(this) == DialogResult.OK)
                        LoadData();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Không thể mở chức năng ghi nhận giao bù.\n\n" +
                    "Vui lòng làm mới danh sách và thử lại.\n\n" +
                    "Nếu lỗi vẫn tiếp diễn, hãy liên hệ " +
                    "Quản trị hệ thống.",

                    "Không thể ghi nhận giao bù",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        protected override void OnOpen()
        {
            DataRow r = CurrentRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Vui lòng chọn dòng giao bù cần xem.");
                return;
            }

            string pt = Convert.ToString(
                r["MaPhieuTra"]).Trim();

            string dg = Convert.ToString(
                r["MaDotGiao"]).Trim();

            try
            {
                using (var f =
                    new FrmChiTietPhieuTra(pt, dg))
                {
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex));
            }
        }

        protected override void OnAction()
        {
            if (!CanQC())
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Tài khoản không có quyền kiểm tra chất lượng.");
                return;
            }

            DataRow r = CurrentRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Vui lòng chọn đợt giao bù cần kiểm tra.");
                return;
            }

            string dg = Convert.ToString(
                r["MaDotGiao"]).Trim();

            if (string.IsNullOrWhiteSpace(dg))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Nhà cung cấp chưa giao bù vật tư này.\n\n" +
                    "Cần ghi nhận giao bù trước khi kiểm tra chất lượng.");
                return;
            }

            try
            {
                int count = Convert.ToInt32(Db.Scalar(
                    @"SELECT COUNT(*)
                      FROM KIEMTRACHATLUONG
                      WHERE MaDotGiao = @d",
                    new SqlParameter("@d", dg)));

                if (count > 0)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Đợt giao " + dg +
                        " đã được kiểm tra chất lượng.\n\n" +
                        "Vui lòng chọn Xem chi tiết để xem hồ sơ.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                using (var f =
                    new FrmLapKiemTraChatLuong(dg))
                {
                    if (f.ShowDialog(this) == DialogResult.OK)
                        LoadData();
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể kiểm tra chất lượng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
