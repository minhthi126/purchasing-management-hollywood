
using System;
using System.Data;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmTraHang :
        QuanLyMuaHangHollyWoodFurniture.Forms.WorkflowFormBase
    {
        public FrmTraHang()
        {
            InitializeComponent();

            Configure(
                "Trả hàng nhà cung cấp",
                @"
                ;WITH LienKet AS
                (
                    SELECT
                        c.MaPhieuTra,
                        c.MaKiemTra,
                        c.MaNVL,
                        c.SoLuongTra,
                        c.PhuongAnKhacPhuc,
                        dg.MaDonDatMua,
                        n.TenNCC,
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
                    OUTER APPLY
                    (
                        SELECT SUM(g.SoLuongBu) AS DaBu
                        FROM VW_GIAOBUTHEOPHIEUTRA g
                        WHERE g.MaPhieuTra = c.MaPhieuTra
                          AND g.MaKiemTra = c.MaKiemTra
                          AND g.MaNVL = c.MaNVL
                    ) b
                )
                SELECT
                    p.MaPhieuTra,
                    p.NgayTra,

                    ISNULL(STUFF(
                    (
                        SELECT DISTINCT
                            N', ' + RTRIM(l.MaDonDatMua)
                        FROM LienKet l
                        WHERE l.MaPhieuTra = p.MaPhieuTra
                        FOR XML PATH(''), TYPE
                    ).value('.', 'NVARCHAR(MAX)'),
                    1, 2, N''), N'') AS MaDonDatMua,

                    ISNULL(STUFF(
                    (
                        SELECT DISTINCT
                            N', ' + l.TenNCC
                        FROM LienKet l
                        WHERE l.MaPhieuTra = p.MaPhieuTra
                        FOR XML PATH(''), TYPE
                    ).value('.', 'NVARCHAR(MAX)'),
                    1, 2, N''), N'') AS TenNCC,

                    (
                        SELECT COUNT(DISTINCT c.MaNVL)
                        FROM CHITIETPHIEUTRAHANG c
                        WHERE c.MaPhieuTra = p.MaPhieuTra
                    ) AS SoLoaiNVL,

                    nv.HoTen AS NguoiLap,

                    CASE
                        WHEN NOT EXISTS
                        (
                            SELECT 1 FROM LienKet l
                            WHERE l.MaPhieuTra = p.MaPhieuTra
                        )
                        THEN N'Chưa có chi tiết'

                        WHEN NOT EXISTS
                        (
                            SELECT 1 FROM LienKet l
                            WHERE l.MaPhieuTra = p.MaPhieuTra
                              AND l.PhuongAnKhacPhuc = N'Giao bù'
                        )
                        THEN N'Không yêu cầu giao bù'

                        WHEN EXISTS
                        (
                            SELECT 1 FROM LienKet l
                            WHERE l.MaPhieuTra = p.MaPhieuTra
                              AND l.PhuongAnKhacPhuc = N'Giao bù'
                              AND l.SoLuongTra > l.DaBu
                        )
                        THEN
                            CASE WHEN EXISTS
                            (
                                SELECT 1 FROM LienKet l
                                WHERE l.MaPhieuTra = p.MaPhieuTra
                                  AND l.DaBu > 0
                            )
                            THEN N'Giao bù một phần'
                            ELSE N'Chờ giao bù'
                            END

                        ELSE N'Đã giao bù đủ'
                    END AS TinhTrangGiaoBu

                FROM PHIEUTRAHANG p
                JOIN NHANVIEN nv
                    ON nv.MaNV = p.MaNV

                ORDER BY p.MaPhieuTra DESC",

                "LẬP PHIẾU TRẢ HÀNG");

            SetHint(
                "Theo dõi phiếu trả nhà cung cấp " +
                "và trạng thái giao bù vật tư không đạt.");

            btnNew.Visible = false;

            btnOpen.Text = "Xem chi tiết";

            btnAction.Text = "LẬP PHIẾU TRẢ HÀNG";

            btnAction.Visible = CanWarehouse();

            HoSoGiaoHangQc.DinhDangDanhSach(
                this,
                "MaPhieuTra|Mã phiếu trả|85",
                "NgayTra|Ngày trả|85",
                "MaDonDatMua|Mã đơn đặt mua|95",
                "TenNCC|Nhà cung cấp|170",
                "SoLoaiNVL|Số loại vật tư|75",
                "NguoiLap|Người lập|130",
                "TinhTrangGiaoBu|Trạng thái|130");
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

            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            foreach (string name in new[] { "MaPhieuTra", "NgayTra", "MaDonDatMua",
                "SoLoaiNVL", "TinhTrangGiaoBu" })
            {
                if (!grid.Columns.Contains(name)) continue;
                var col = grid.Columns[name];
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (grid.Columns.Contains("NgayTra"))
            {
                var col = grid.Columns["NgayTra"];
                col.DefaultCellStyle.Format = "dd/MM/yyyy";
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                col.MinimumWidth = 100;
            }
            foreach (string name in new[] { "SoLoaiNVL" })
            {
                if (!grid.Columns.Contains(name)) continue;
                var col = grid.Columns[name];
                col.DefaultCellStyle.Format = "#,##0.##";
                col.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
                col.MinimumWidth = 65;
            }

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

        private static bool CanWarehouse()
        {
            return Security.HasRole("VT005", "VT008");
        }

        protected override void OnNew()
        {
            OnAction();
        }

        protected override void OnOpen()
        {
            DataRow r = CurrentRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Vui lòng chọn phiếu trả hàng cần xem.");
                return;
            }

            string maPhieu = Convert.ToString(
                r["MaPhieuTra"]).Trim();

            try
            {
                using (var f =
                    new FrmChiTietPhieuTra(maPhieu))
                {
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể xem hồ sơ phiếu trả",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        protected override void OnAction()
        {
            if (!CanWarehouse())
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Chỉ Nhân viên kho hoặc Quản trị hệ thống " +
                    "được lập phiếu trả hàng.");
                return;
            }

            try
            {
                using (var f = new FrmLapPhieuTra())
                {
                    f.ShowDialog(this);
                }

                LoadData();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể lập phiếu trả hàng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
