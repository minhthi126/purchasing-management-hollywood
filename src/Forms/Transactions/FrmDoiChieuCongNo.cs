using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using QuanLyMuaHangHollyWoodFurniture.UI;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmDoiChieuCongNo : QuanLyMuaHangHollyWoodFurniture.Forms.WorkflowFormBase
    {
        public FrmDoiChieuCongNo()
        {
            InitializeComponent();
            Configure("Đối chiếu công nợ", @"SELECT d.MaDoiChieu,n.TenNCC,d.TuNgay,d.DenNgay,
                SUM(CASE WHEN c.KetQuaDoiChieu=N'Khớp' THEN 1 ELSE 0 END) AS DongKhop,
                COUNT(c.MaDongDoiChieu) AS TongDong,SUM(ISNULL(c.ThanhTienNCC,0)) AS TongGiaTri,
              CASE d.TrangThai
    WHEN N'Đã xác nhận thu mua' THEN N'Thu mua đã xác nhận'
    ELSE d.TrangThai
END AS TrangThai,
                d.NgayThuMuaXacNhan,d.NgayHoanTatChot,
                d.TrangThai AS TrangThaiGoc
                FROM DOICHIEUCONGNO d JOIN NHACUNGCAP n ON n.MaNCC=d.MaNCC
                LEFT JOIN CHITIETDOICHIEUCONGNO c ON c.MaDoiChieu=d.MaDoiChieu
                GROUP BY d.MaDoiChieu,n.TenNCC,d.TuNgay,d.DenNgay,d.TrangThai,d.NgayThuMuaXacNhan,d.NgayHoanTatChot
                ORDER BY d.MaDoiChieu DESC", "XÁC NHẬN");
            SetHint("Quản lý kỳ đối chiếu công nợ và theo dõi chênh lệch với nhà cung cấp.");
            btnNew.Text = "TẠO ĐỐI CHIẾU";
            btnNew.Visible = Security.HasRole("VT001", "VT002", "VT008");
            btnOpen.Text = "Xem chi tiết";
            grid.SelectionChanged += delegate { CapNhatNut(); };
            grid.DataBindingComplete += delegate { DinhDangBang(); CapNhatNut(); };
            CapNhatNut();
        }
        protected override void LoadData()
        {
            DataTable old = data;
            base.LoadData();
            if (data == null || object.ReferenceEquals(old, data)) return;
            data.DefaultView.Sort = string.Empty;
            DinhDangBang();
            DoiChieuUi.VeDauBang(grid);
            lblCount.Text += " | Cập nhật: " + DateTime.Now.ToString("HH:mm:ss");
            CapNhatNut();
        }

        private void DinhDangBang()
        {
            if (grid.Columns.Contains("TrangThaiGoc"))
                grid.Columns["TrangThaiGoc"].Visible = false;
            DoiChieuUi.Bang(grid,
                "MaDoiChieu|Mã đối chiếu|82|C",
                "TenNCC|Nhà cung cấp|190|L",
                "TuNgay|Từ ngày|85|C",
                "DenNgay|Đến ngày|85|C",
                "DongKhop|SL dòng khớp|60|C",
                "TongDong|Tổng số dòng|62|C",
                "TongGiaTri|Tổng giá trị (VNĐ)|118|R",
                "TrangThai|Trạng thái|118|C",
                "NgayThuMuaXacNhan|Ngày xác nhận|85|C",
                "NgayHoanTatChot|Ngày chốt|85|C");
        }

        private void CapNhatNut()
        {
            var r = CurrentRow();
            string tt = r == null ? "" : Convert.ToString(r["TrangThaiGoc"]).Trim();
            bool closed = tt.Contains("hoàn tất") || tt.Contains("Đã chốt");
            bool confirm = !closed && (string.IsNullOrWhiteSpace(tt) ||
                tt.Contains("Lập") || tt.Contains("Chờ") || tt == "Đang đối chiếu");
            bool finish = tt == "Đã xác nhận thu mua";
            bool canConfirm = Security.HasRole("VT001", "VT002", "VT008");
            bool canFinish = Session.MaVaiTro == "VT006" || Session.MaVaiTro == "VT008";
            btnAction.Text = closed ? "ĐÃ CHỐT" : finish || (!canConfirm && canFinish) ? "CHỐT" : "XÁC NHẬN";
            DoiChieuUi.NutChinh(btnAction, r != null && ((confirm && canConfirm) || (finish && canFinish)));
        }

        protected override void OnNew() { if (!Security.HasRole("VT001", "VT002", "VT008")) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Kỳ đối chiếu do bộ phận Thu mua khởi tạo từ chứng từ nhập kho."); return; } using (var f = new FrmTaoKyDoiChieu()) { if (f.ShowDialog(this) == DialogResult.OK) LoadData(); } }
        protected override void OnOpen() { var r = CurrentRow(); if (r == null) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chọn kỳ đối chiếu."); return; } using (var f = new FrmHoSoDoiChieu(Convert.ToString(r["MaDoiChieu"]).Trim())) f.ShowDialog(this); LoadData(); }
        protected override void OnAction()
        {
            var r = CurrentRow(); if (r == null) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chọn kỳ đối chiếu."); return; }
            try
            {
                string ma = Convert.ToString(r["MaDoiChieu"]).Trim(), tt = Convert.ToString(r["TrangThaiGoc"]).Trim();
                if (string.IsNullOrWhiteSpace(tt) || tt.Contains("Lập") || tt.Contains("Chờ") || tt == "Đang đối chiếu")
                {
                    if (!Security.HasRole("VT001", "VT002", "VT008")) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chỉ Thu mua/Trưởng phòng thu mua được xác nhận số liệu đối chiếu."); return; }
                    Db.Execute("UPDATE DOICHIEUCONGNO SET NgayThuMuaXacNhan=CAST(GETDATE() AS date),TrangThai=N'Đã xác nhận thu mua' WHERE MaDoiChieu=@m", new SqlParameter("@m", ma));
                    Db.Log("Xác nhận đối chiếu", ma, "Thu mua xác nhận số liệu đối chiếu");
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đã xác nhận số liệu đối chiếu. Chờ kế toán rà soát và chốt.");
                }
                else if (tt.Contains("hoàn tất") || tt.Contains("Đã chốt")) QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Kỳ đối chiếu đã chốt.");
                else if (tt == "Đã xác nhận thu mua")
                {
                    if (Session.MaVaiTro != "VT006" && Session.MaVaiTro != "VT008") { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chỉ Kế toán hoặc Quản trị hệ thống được hoàn tất chốt công nợ."); return; }
                    Db.Execute("UPDATE DOICHIEUCONGNO SET NgayHoanTatChot=CAST(GETDATE() AS date),MaNVRaSoat=@nv,TrangThai=N'Đã chốt' WHERE MaDoiChieu=@m", new SqlParameter("@nv", Session.MaNV), new SqlParameter("@m", ma));
                    Db.Log("Hoàn tất chốt công nợ", ma, "Kế toán rà soát và chốt kỳ đối chiếu");
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đã hoàn tất chốt công nợ.");
                }
                else QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Trạng thái hiện tại không cho phép chốt kỳ.");
                LoadData();
            }
            catch (Exception ex) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không thể thực hiện", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
