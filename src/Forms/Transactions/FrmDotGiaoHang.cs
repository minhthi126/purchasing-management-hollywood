
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmDotGiaoHang :
        QuanLyMuaHangHollyWoodFurniture.Forms.WorkflowFormBase
    {
        public FrmDotGiaoHang()
        {
            InitializeComponent();

            Configure(
                "Đợt giao hàng",
                @"SELECT
                    g.MaDotGiao,
                    g.MaDonDatMua,
                    g.NgayGiao,
                    n.TenNCC,
                    g.SoPhieuGiaoHang,

                    (SELECT COUNT(*)
                     FROM CHITIETGIAOHANG c
                     WHERE c.MaDotGiao = g.MaDotGiao)
                        AS SoLoaiNVL,

                    CASE
                        WHEN NOT EXISTS
                        (
                            SELECT 1
                            FROM KIEMTRACHATLUONG k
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
                            FROM CHITIETGIAOHANG c
                            WHERE c.MaDotGiao = g.MaDotGiao
                        )
                        OR EXISTS
                        (
                            SELECT 1
                            FROM CHITIETGIAOHANG c
                            WHERE c.MaDotGiao = g.MaDotGiao
                              AND c.SoLuongGiao >
                              ISNULL
                              (
                                  (
                                      SELECT SUM(
                                          q.SoLuongDat +
                                          q.SoLuongKhongDat)
                                      FROM KIEMTRACHATLUONG k
                                      JOIN CHITIETKIEMTRACHATLUONG q
                                          ON q.MaKiemTra = k.MaKiemTra
                                      WHERE k.MaDotGiao = g.MaDotGiao
                                        AND q.MaNVL = c.MaNVL
                                  ), 0
                              )
                        )
                        THEN N'Kiểm tra chưa đủ'

                        ELSE N'Đạt toàn bộ'
                    END AS KetQuaQC

                  FROM DOTGIAOHANG g

                  JOIN DONDATMUA d
                      ON d.MaDonDatMua = g.MaDonDatMua

                  JOIN HOPDONGMUA h
                      ON h.MaHopDong = d.MaHopDong

                  JOIN NHACUNGCAP n
                      ON n.MaNCC = h.MaNCC

                  ORDER BY g.MaDotGiao DESC",

                "KIỂM TRA CHẤT LƯỢNG ĐẦU VÀO");

            SetHint(
                "Theo dõi đợt giao hàng, vật tư giao " +
                "và tình trạng kiểm tra chất lượng.");

            btnNew.Visible = CanReceive();

            btnAction.Visible = CanQC();

            btnOpen.Text = "Xem chi tiết";

            HoSoGiaoHangQc.DinhDangDanhSach(
                this,
                "MaDotGiao|Mã đợt giao|85",
                "MaDonDatMua|Mã đơn mua|85",
                "NgayGiao|Ngày giao|85",
                "TenNCC|Nhà cung cấp|170",
                "SoPhieuGiaoHang|Số phiếu giao|130",
                "SoLoaiNVL|Số loại vật tư|75",
                "KetQuaQC|Kết quả kiểm tra|130");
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

        // Sau mỗi lần tải thành công, sắp xếp giảm dần theo mã.
        // Nút Làm mới của WorkflowFormBase đã xóa tìm kiếm và gọi LoadData().
        protected override void LoadData()
        {
            DataTable previousData = data;
            base.LoadData();

            // Không báo cập nhật thành công nếu truy vấn tải lại bị lỗi.
            if (data == null || ReferenceEquals(previousData, data))
                return;

            data.DefaultView.Sort = "[MaDotGiao] DESC";

            // Xóa dấu sắp xếp cũ trên tiêu đề cột.
            foreach (DataGridViewColumn col in grid.Columns)
            {
                col.HeaderCell.SortGlyphDirection = System.Windows.Forms.SortOrder.None;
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
            if (!CanReceive())
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Tài khoản không có quyền ghi nhận giao hàng.");
                return;
            }

            using (var f = new FrmGhiNhanGiaoHang())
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
                    "Vui lòng chọn đợt giao hàng cần xem.");
                return;
            }

            string maDot = Convert.ToString(
                r["MaDotGiao"]).Trim();

            try
            {
                HoSoGiaoHangQc.XemDotGiao(this, maDot);
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể xem hồ sơ đợt giao",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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
                    "Vui lòng chọn đợt giao cần kiểm tra.");
                return;
            }

            string maDot = Convert.ToString(
                r["MaDotGiao"]).Trim();

            try
            {
                int count = Convert.ToInt32(
                    Db.Scalar(
                        @"SELECT COUNT(*)
                          FROM KIEMTRACHATLUONG
                          WHERE MaDotGiao = @d",
                        new SqlParameter("@d", maDot)));

                if (count > 0)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Đợt giao " + maDot +
                        " đã được kiểm tra chất lượng.\n\n" +
                        "Vui lòng chọn Xem chi tiết để xem kết quả.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                using (var f =
                    new FrmLapKiemTraChatLuong(maDot))
                {
                    if (f.ShowDialog(this) == DialogResult.OK)
                        LoadData();
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể mở chức năng kiểm tra chất lượng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
