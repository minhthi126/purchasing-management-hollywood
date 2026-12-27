
using System;
using System.Data;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmKiemTraChatLuong :
        QuanLyMuaHangHollyWoodFurniture.Forms.WorkflowFormBase
    {
        public FrmKiemTraChatLuong()
        {
            InitializeComponent();

            Configure(
                "Kiểm tra chất lượng đầu vào",

                @"SELECT
                    k.MaKiemTra,
                    k.MaDotGiao,
                    g.MaDonDatMua,
                    k.NgayKiemTra,
                    n.TenNCC,
                    nv.HoTen AS NguoiKiemTra,

                    CASE
                        WHEN NOT EXISTS
                        (
                            SELECT 1
                            FROM CHITIETKIEMTRACHATLUONG c
                            WHERE c.MaKiemTra = k.MaKiemTra
                        )
                        THEN N'Chưa có chi tiết'

                        WHEN EXISTS
                        (
                            SELECT 1
                            FROM CHITIETKIEMTRACHATLUONG c
                            WHERE c.MaKiemTra = k.MaKiemTra
                              AND c.SoLuongKhongDat > 0
                        )
                        THEN N'Có hàng không đạt'

                        ELSE N'Đạt toàn bộ'
                    END AS KetQuaQC,

                    CASE
                        WHEN NOT EXISTS
                        (
                            SELECT 1
                            FROM CHITIETKIEMTRACHATLUONG c
                            WHERE c.MaKiemTra = k.MaKiemTra
                        )
                        THEN N'Chưa có chi tiết'

                        WHEN x.ChoNhap = 1 AND y.ChoTra = 1
                        THEN N'Chờ nhập / trả'

                        WHEN x.ChoNhap = 1
                        THEN N'Chờ nhập kho'

                        WHEN y.ChoTra = 1
                        THEN N'Chờ trả hàng'

                        ELSE N'Đã nhập / trả đủ'
                    END AS XuLySauQC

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

                  CROSS APPLY
                  (
                      SELECT CASE WHEN EXISTS
                      (
                          SELECT 1
                          FROM CHITIETKIEMTRACHATLUONG c
                          WHERE c.MaKiemTra = k.MaKiemTra
                            AND c.SoLuongDat >
                            ISNULL
                            (
                                (
                                    SELECT SUM(p.SoLuongNhap)
                                    FROM CHITIETPHIEUNHAPKHO p
                                    WHERE p.MaKiemTra = c.MaKiemTra
                                      AND p.MaNVL = c.MaNVL
                                ), 0
                            )
                      )
                      THEN 1 ELSE 0 END AS ChoNhap
                  ) x

                  CROSS APPLY
                  (
                      SELECT CASE WHEN EXISTS
                      (
                          SELECT 1
                          FROM CHITIETKIEMTRACHATLUONG c
                          WHERE c.MaKiemTra = k.MaKiemTra
                            AND c.SoLuongKhongDat >
                            ISNULL
                            (
                                (
                                    SELECT SUM(p.SoLuongTra)
                                    FROM CHITIETPHIEUTRAHANG p
                                    WHERE p.MaKiemTra = c.MaKiemTra
                                      AND p.MaNVL = c.MaNVL
                                ), 0
                            )
                      )
                      THEN 1 ELSE 0 END AS ChoTra
                  ) y

                  ORDER BY k.MaKiemTra DESC",

                "NHẬP KHO / TRẢ HÀNG");

            SetHint(
                    "Theo dõi kết quả kiểm tra chất lượng, " +
                    "nhập kho hàng đạt và trả hàng không đạt.");

            btnNew.Text = "Lập kiểm tra";
            btnNew.Visible = CanQC();

            btnOpen.Text = "Xem chi tiết";

            btnAction.Text = "NHẬP KHO / TRẢ HÀNG";
            btnAction.Visible = CanWarehouse();

            HoSoGiaoHangQc.DinhDangDanhSach(
                this,
                "MaKiemTra|Mã kiểm tra|70",
                "MaDotGiao|Đợt giao|75",
                "MaDonDatMua|Mã đơn mua|85",
                "NgayKiemTra|Ngày kiểm tra|85",
                "TenNCC|Nhà cung cấp|145",
                "NguoiKiemTra|Người kiểm tra|135",
                "KetQuaQC|Kết quả kiểm tra|120",
                "XuLySauQC|Nhập kho / Trả hàng|125");
        }

        private static bool CanQC()
        {
            return Security.HasRole(
                "VT004", "VT002", "VT008");
        }

        private static bool CanWarehouse()
        {
            return Security.HasRole(
                "VT005", "VT008");
        }

        // Sau mỗi lần tải thành công, sắp xếp giảm dần theo mã.
        // Nút Làm mới của WorkflowFormBase đã xóa tìm kiếm và gọi LoadData().
        protected override void LoadData()
        {
            DataTable previousData = data;
            base.LoadData();

            // Không báo cập nhật thành công nếu truy vấn tải lại bị lỗi.
            if (data == null || ReferenceEquals(previousData, data))
                return;

            data.DefaultView.Sort = "[MaKiemTra] DESC";

            // Xóa dấu sắp xếp cũ trên tiêu đề cột.
            foreach (DataGridViewColumn col in grid.Columns)
            {
                col.HeaderCell.SortGlyphDirection = SortOrder.None;
            }

            // Chọn và cuộn về bản ghi đầu tiên.
            if (grid.Rows.Count > 0)
            {
                DataGridViewColumn firstColumn = null;
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (col.Visible && (firstColumn == null ||
                        col.DisplayIndex < firstColumn.DisplayIndex))
                        firstColumn = col;
                }

                if (firstColumn != null && grid.Rows[0].Visible)
                {
                    grid.CurrentCell = grid.Rows[0].Cells[firstColumn.Index];
                    grid.ClearSelection();
                    grid.Rows[0].Selected = true;
                    if (grid.IsHandleCreated)
                        grid.FirstDisplayedScrollingRowIndex = 0;
                }
            }

            // Phản hồi nhẹ, không mở hộp thoại mỗi lần làm mới.
            lblCount.Text += " | Cập nhật: " + DateTime.Now.ToString("HH:mm:ss");
        }

        protected override void OnNew()
        {
            if (!CanQC())
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Tài khoản không có quyền lập kiểm tra chất lượng.");
                return;
            }

            using (var f =
                new FrmLapKiemTraChatLuong())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    LoadData();
            }
        }

        protected override void OnOpen()
        {
            DataRow r = CurrentRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Vui lòng chọn kết quả kiểm tra cần xem.");
                return;
            }

            string maKT = Convert.ToString(
                r["MaKiemTra"]).Trim();

            try
            {
                HoSoGiaoHangQc.XemKiemTra(this, maKT);
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể xem hồ sơ kiểm tra chất lượng",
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
                    "được lập phiếu nhập kho và trả hàng.");

                return;
            }

            DataRow r = CurrentRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Vui lòng chọn kết quả kiểm tra chất lượng " +
                    "cần nhập kho hoặc trả hàng.");

                return;
            }

            string maQC = Convert.ToString(
                r["MaKiemTra"]).Trim();

            try
            {
                using (var f = new FrmXuLySauQC(maQC))
                {
                    f.ShowDialog(this);
                }

                LoadData();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể mở chức năng nhập kho / trả hàng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

    }
}
