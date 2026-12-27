using System;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
            Theme.StyleGrid(gridTasks);
            UiKit.WireRounded(pnlHero, 11);
            UiKit.WireRounded(pnlCard1, 9);
            UiKit.WireRounded(pnlCard2, 9);
            UiKit.WireRounded(pnlCard3, 9);
            UiKit.WireRounded(pnlCard4, 9);
            UiKit.WireRounded(pnlTasks, 9);
        }

        private void FrmDashboard_Shown(object sender, EventArgs e) { LoadKpi(); }

        private void LoadKpi()
        {
            try
            {
                lblStatus.Text = string.Empty;
                lblKpi1.Text = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM NHUCAUMUA n WHERE EXISTS(SELECT 1 FROM CHITIETNHUCAUMUA c WHERE c.MaNhuCau=n.MaNhuCau AND c.SoLuongCanMua>ISNULL((SELECT SUM(CASE WHEN ISNULL(i.SL,0)<=ISNULL(t.SL,0) THEN 0 WHEN ISNULL(i.SL,0)-ISNULL(t.SL,0)>=a.SoLuongPhanBo THEN a.SoLuongPhanBo ELSE ISNULL(i.SL,0)-ISNULL(t.SL,0) END) FROM VW_NHUCAUDATMUA a OUTER APPLY(SELECT SUM(x.SoLuongNhap) SL FROM DOTGIAOHANG g JOIN KIEMTRACHATLUONG k ON k.MaDotGiao=g.MaDotGiao JOIN CHITIETPHIEUNHAPKHO x ON x.MaKiemTra=k.MaKiemTra AND x.MaNVL=a.MaNVL WHERE g.MaDonDatMua=a.MaDonDatMua) i OUTER APPLY(SELECT SUM(b.SoLuongPhanBo) SL FROM VW_NHUCAUDATMUA b JOIN NHUCAUMUA nb ON nb.MaNhuCau=b.MaNhuCau WHERE b.MaDonDatMua=a.MaDonDatMua AND b.MaNVL=a.MaNVL AND (nb.NgayLap<n.NgayLap OR (nb.NgayLap=n.NgayLap AND b.MaNhuCau<n.MaNhuCau))) t WHERE a.MaNhuCau=n.MaNhuCau AND a.MaNVL=c.MaNVL),0))" )).ToString("N0");
                lblKpi2.Text = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM DONDATMUA WHERE TrangThai IN(N'Chờ duyệt cấp 1',N'Chờ duyệt cấp 2')" )).ToString("N0");
                lblKpi3.Text = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM DOTGIAOHANG WHERE NgayGiao >= DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1) AND NgayGiao < DATEADD(MONTH,1,DATEFROMPARTS(YEAR(GETDATE()),MONTH(GETDATE()),1))" )).ToString("N0");
                lblKpi4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
                lblKpi4.Text = CurrencyFormat.Vnd(Db.Scalar(@"SELECT ISNULL(SUM(h.TongThanhToan-ISNULL(t.DaTra,0)),0) FROM HOADONNHACUNGCAP h OUTER APPLY(SELECT SUM(x.SoTien) DaTra FROM THANHTOANHOADON x WHERE x.MaHoaDon=h.MaHoaDon)t"));

                gridTasks.DataSource = Db.Query(@"
SELECT TOP 12
       d.MaDonDatMua AS [Mã đơn đặt mua],
       n.TenNCC AS [Nhà cung cấp],
       d.NgayGiaoYeuCau AS [Ngày giao yêu cầu],
       d.TrangThai AS [Trạng thái]
FROM DONDATMUA d
JOIN HOPDONGMUA h ON h.MaHopDong=d.MaHopDong
JOIN NHACUNGCAP n ON n.MaNCC=h.MaNCC
WHERE d.TrangThai<>N'Hủy' AND (d.NgayGuiNCC IS NULL OR EXISTS(SELECT 1 FROM CHITIETDONDATMUA c WHERE c.MaDonDatMua=d.MaDonDatMua AND c.SoLuongDatMua>ISNULL((SELECT SUM(x.SoLuongNhap) FROM DOTGIAOHANG g JOIN KIEMTRACHATLUONG k ON k.MaDotGiao=g.MaDotGiao JOIN CHITIETPHIEUNHAPKHO x ON x.MaKiemTra=k.MaKiemTra AND x.MaNVL=c.MaNVL WHERE g.MaDonDatMua=d.MaDonDatMua),0)))
ORDER BY CASE WHEN d.TrangThai IN(N'Chờ duyệt cấp 1',N'Chờ duyệt cấp 2') THEN 0 ELSE 1 END,
         d.NgayGiaoYeuCau,d.MaDonDatMua");
                GridPresentation.Apply(gridTasks);

                // Tự động giãn các cột theo chiều rộng bảng
                gridTasks.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                gridTasks.Columns["Mã đơn đặt mua"].FillWeight = 20;
                gridTasks.Columns["Nhà cung cấp"].FillWeight = 40;
                gridTasks.Columns["Ngày giao yêu cầu"].FillWeight = 20;
                gridTasks.Columns["Trạng thái"].FillWeight = 20;

                // Căn chỉnh tiêu đề và dữ liệu ngay hàng thẳng lối
                foreach (DataGridViewColumn col in gridTasks.Columns)
                {
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                    var align = col.Name == "Nhà cung cấp"
                        ? DataGridViewContentAlignment.MiddleLeft
                        : DataGridViewContentAlignment.MiddleCenter;

                    col.HeaderCell.Style.Alignment = align;
                    col.DefaultCellStyle.Alignment = align;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Không tải được dữ liệu tổng quan: " + QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex);
            }
        }
    }
}
