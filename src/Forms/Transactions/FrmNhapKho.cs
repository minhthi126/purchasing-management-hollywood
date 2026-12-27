
using System;
using System.Data;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmNhapKho :
        QuanLyMuaHangHollyWoodFurniture.Forms.WorkflowFormBase
    {
        internal const string SqlDanhSach = @"
            WITH LienKet AS
            (
                SELECT
                    c.MaPhieuNhap,
                    c.MaKiemTra,
                    c.MaNVL,
                    g.MaDonDatMua,
                    n.TenNCC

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
            )

            SELECT
                p.MaPhieuNhap,
                p.NgayNhap,

                ISNULL(STUFF(
                (
                    SELECT DISTINCT
                        N', ' + RTRIM(l.MaDonDatMua)

                    FROM LienKet l

                    WHERE l.MaPhieuNhap = p.MaPhieuNhap

                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'),
                1, 2, N''), N'') AS MaDonDatMua,

                ISNULL(STUFF(
                (
                    SELECT DISTINCT
                        N', ' + RTRIM(l.MaKiemTra)

                    FROM LienKet l

                    WHERE l.MaPhieuNhap = p.MaPhieuNhap

                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'),
                1, 2, N''), N'') AS MaKiemTra,

                ISNULL(STUFF(
                (
                    SELECT DISTINCT
                        N', ' + l.TenNCC

                    FROM LienKet l

                    WHERE l.MaPhieuNhap = p.MaPhieuNhap

                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'),
                1, 2, N''), N'') AS TenNCC,

                (
                    SELECT COUNT(DISTINCT c.MaNVL)

                    FROM CHITIETPHIEUNHAPKHO c

                    WHERE c.MaPhieuNhap = p.MaPhieuNhap
                ) AS SoLoaiNVL,

                nv.HoTen AS NguoiLap

            FROM PHIEUNHAPKHO p

            JOIN NHANVIEN nv
                ON nv.MaNV = p.MaNV

            ORDER BY p.NgayNhap DESC,
                     p.MaPhieuNhap DESC";

        public FrmNhapKho()
        {
            InitializeComponent();

            Configure(
                "Nhập kho hàng mua",
                SqlDanhSach,
                "LẬP PHIẾU NHẬP KHO");

            SetHint(
                "Theo dõi và lập chứng từ nhập kho " +
                "nguyên vật liệu đạt chất lượng sau kiểm tra.");

            // Chỉ giữ một nút lập phiếu nhập kho.
            btnNew.Visible = false;

            btnOpen.Text = "Xem chi tiết";

            btnAction.Text = "LẬP PHIẾU NHẬP KHO";

            btnAction.Visible = CanWarehouse();

            HoSoGiaoHangQc.DinhDangDanhSach(
                this,
                "MaPhieuNhap|Mã phiếu nhập|90",
                "NgayNhap|Ngày nhập|85",
                "MaDonDatMua|Đơn đặt mua|90",
                "MaKiemTra|Mã QC|80",
                "TenNCC|Nhà cung cấp|170",
                "SoLoaiNVL|Số loại NVL|75",
                "NguoiLap|Người lập|135");
        }

        // ==========================================
        // PHÂN QUYỀN
        // ==========================================

        private static bool CanWarehouse()
        {
            return Security.HasRole(
                "VT005", "VT008");
        }

        // ==========================================
        // TẠO MỚI PHIẾU NHẬP
        // ==========================================

        protected override void OnNew()
        {
            OnAction();
        }

        // ==========================================
        // XEM HỒ SƠ PHIẾU NHẬP KHO
        // ==========================================

        protected override void OnOpen()
        {
            DataRow r = CurrentRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Vui lòng chọn phiếu nhập kho cần xem.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            string maPhieu = Convert.ToString(
                r["MaPhieuNhap"]).Trim();

            try
            {
                using (var f =
                    new FrmChiTietPhieuNhap(maPhieu))
                {
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể xem hồ sơ phiếu nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // ==========================================
        // LẬP PHIẾU NHẬP KHO
        // ==========================================

        protected override void OnAction()
        {
            if (!CanWarehouse())
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Chỉ Nhân viên kho hoặc Quản trị " +
                    "hệ thống được lập phiếu nhập kho.",

                    "Không có quyền thực hiện",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                // true: chỉ thực hiện nhập kho,
                // không hiển thị tab trả hàng.

                using (var f =
                    new FrmXuLySauQC(null, true))
                {
                    f.ShowDialog(this);
                }

                LoadData();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),

                    "Không thể lập phiếu nhập kho",

                    MessageBoxButtons.OK,

                    MessageBoxIcon.Warning);
            }
        }
    }
}
