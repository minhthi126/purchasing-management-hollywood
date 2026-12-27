
using System;
using System.Data;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Forms;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Catalog
{
    public partial class FrmSanPham : BaseListForm
    {
        public FrmSanPham()
        {
            InitializeComponent();
            Configure("SANPHAM", "Sản phẩm & BOM");
            lblSubtitle.Text = "Sản phẩm và định mức vật tư theo phiên bản BOM đang áp dụng.";
            btnEdit.Text = "Xem BOM";
        }

        protected override string SelectSql
        {
            get
            {
                return @"SELECT s.MaSP,s.TenSP,s.QuyCach,s.DonViTinh,
                                b.PhienBan AS PhienBanBOM,
                                b.TrangThai AS TrangThaiBOM,
                                ISNULL(x.SoLoaiVatTu,0) AS SoLoaiVatTu
                         FROM SANPHAM s
                         OUTER APPLY (
                             SELECT TOP 1 MaDinhMuc,PhienBan,TrangThai
                             FROM DINHMUCNGUYENVATLIEU b0
                             WHERE b0.MaSP=s.MaSP
                             ORDER BY CASE 
                                 WHEN b0.TrangThai=N'Đang áp dụng' 
                                 THEN 0 ELSE 1 END,
                                 b0.PhienBan DESC
                         ) b
                         OUTER APPLY (
                             SELECT COUNT(*) SoLoaiVatTu
                             FROM CHITIETDINHMUC c
                             WHERE c.MaDinhMuc=b.MaDinhMuc
                         ) x
                         ORDER BY s.MaSP ASC";
            }
        }

        protected override void EditRecord()
        {
            DataRow row = SelectedRow();

            if (row == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Chọn sản phẩm cần xem BOM.");
                return;
            }

            using (var f = new FrmSanPhamBomChiTiet(
                Convert.ToString(row["MaSP"])))
            {
                f.ShowDialog(this);
            }

            LoadData();
        }
    }
}
