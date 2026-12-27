using System;
using System.Data;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Forms.Transactions;
using QuanLyMuaHangHollyWoodFurniture.Forms;
namespace QuanLyMuaHangHollyWoodFurniture.Forms.Catalog
{
    public partial class FrmDonHangKhach : BaseListForm
    {
        public FrmDonHangKhach()
        {
            InitializeComponent();
            Configure("DONHANGKHACH","Đơn hàng khách");
            lblSubtitle.Text = "Đơn hàng đầu vào làm căn cứ tính nhu cầu nguyên vật liệu.";
            btnEdit.Text = "Xem chi tiết";
        }
        protected override string SelectSql
        {
            get
            {
                return @"SELECT d.MaDHK,k.TenKH AS KhachHang,d.NgayTiepNhan,d.NgayGiaoYeuCau,
                                COUNT(c.MaSP) AS SoSanPham,
                                CASE WHEN EXISTS(SELECT 1 FROM NHUCAUMUA n WHERE n.MaDHK=d.MaDHK) THEN N'Đã tính nhu cầu' ELSE N'Chưa tính nhu cầu' END AS TrangThai,
                                d.GhiChu
                         FROM DONHANGKHACH d
                         JOIN KHACHHANG k ON k.MaKH=d.MaKH
                         LEFT JOIN CHITIETDONHANGKHACH c ON c.MaDHK=d.MaDHK
                         GROUP BY d.MaDHK,k.TenKH,d.NgayTiepNhan,d.NgayGiaoYeuCau,d.GhiChu
                         ORDER BY d.NgayTiepNhan DESC";
            }
        }
        protected override void EditRecord()
        {
            DataRow r=SelectedRow();
            if(r==null){QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chọn đơn hàng cần xem.");return;}
            using(var f=new FrmHoSoDonHangKhach(Convert.ToString(r["MaDHK"]))) f.ShowDialog(this);
            LoadData();
        }

    }
}
