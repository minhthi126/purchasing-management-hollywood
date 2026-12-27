using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmTienDoMua : QuanLyMuaHangHollyWoodFurniture.Forms.WorkflowFormBase
    {
        public FrmTienDoMua()
        {
            InitializeComponent();
            Configure(
                "Theo dõi tiến độ",
                @"SELECT d.MaDonDatMua, d.NgayLap, d.NgayGiaoYeuCau,
                    n.TenNCC, v.TenNVL AS VatTu, v.DonViTinh, d.TrangThai,
                    ct.SoLuongDatMua AS Dat,
                    t.DaGiaoThuong,
                    ISNULL(b.DaGiaoBu,0) AS DaGiaoBu,
                    ISNULL(g.DaGiao,0) AS DaGiao,
                    CASE WHEN ct.SoLuongDatMua>t.DaGiaoThuong
                         THEN ct.SoLuongDatMua-t.DaGiaoThuong ELSE 0 END AS ConGiaoThuong,
                    ISNULL(q.QCDat,0) AS QCDat,
                    ISNULL(i.DaNhap,0) AS DaNhap,
                    CASE WHEN ct.SoLuongDatMua>ISNULL(i.DaNhap,0)
                         THEN ct.SoLuongDatMua-ISNULL(i.DaNhap,0) ELSE 0 END AS ConThieu,
                    CASE WHEN ISNULL(i.DaNhap,0)>=ct.SoLuongDatMua THEN N'Đã nhập đủ'
                         WHEN d.NgayGuiNCC IS NULL THEN N'Chưa gửi NCC'
                         WHEN d.NgayGiaoYeuCau<CAST(GETDATE() AS date) THEN N'Quá hạn'
                         WHEN ISNULL(i.DaNhap,0)>0 THEN N'Nhập một phần'
                         ELSE N'Chờ giao / QC' END AS TinhTrang
                  FROM DONDATMUA d
                  JOIN HOPDONGMUA h ON h.MaHopDong=d.MaHopDong
                  JOIN NHACUNGCAP n ON n.MaNCC=h.MaNCC
                  JOIN CHITIETDONDATMUA ct ON ct.MaDonDatMua=d.MaDonDatMua
                  JOIN NGUYENVATLIEU v ON v.MaNVL=ct.MaNVL
                  OUTER APPLY (
                      SELECT CAST(SUM(c.SoLuongGiao) AS DECIMAL(28,2)) AS DaGiao
                      FROM DOTGIAOHANG a
                      JOIN CHITIETGIAOHANG c ON c.MaDotGiao=a.MaDotGiao
                      WHERE a.MaDonDatMua=d.MaDonDatMua AND c.MaNVL=ct.MaNVL
                  ) g
                  OUTER APPLY (
                      SELECT CAST(SUM(c.SoLuongBu) AS DECIMAL(28,2)) AS DaGiaoBu
                      FROM DOTGIAOHANG a
                      JOIN VW_GIAOBUTHEOPHIEUTRA c ON c.MaDotGiao=a.MaDotGiao
                      WHERE a.MaDonDatMua=d.MaDonDatMua AND c.MaNVL=ct.MaNVL
                  ) b
                  CROSS APPLY (
                      SELECT ISNULL(g.DaGiao,0)-ISNULL(b.DaGiaoBu,0) AS DaGiaoThuong
                  ) t
                  OUTER APPLY (
                      SELECT CAST(SUM(c.SoLuongDat) AS DECIMAL(28,2)) AS QCDat
                      FROM DOTGIAOHANG a
                      JOIN KIEMTRACHATLUONG k ON k.MaDotGiao=a.MaDotGiao
                      JOIN CHITIETKIEMTRACHATLUONG c ON c.MaKiemTra=k.MaKiemTra
                      WHERE a.MaDonDatMua=d.MaDonDatMua AND c.MaNVL=ct.MaNVL
                  ) q
                  OUTER APPLY (
                      SELECT CAST(SUM(c.SoLuongNhap) AS DECIMAL(28,2)) AS DaNhap
                      FROM DOTGIAOHANG a
                      JOIN KIEMTRACHATLUONG k ON k.MaDotGiao=a.MaDotGiao
                      JOIN CHITIETPHIEUNHAPKHO c ON c.MaKiemTra=k.MaKiemTra
                      WHERE a.MaDonDatMua=d.MaDonDatMua AND c.MaNVL=ct.MaNVL
                  ) i
                  ORDER BY d.NgayGiaoYeuCau,d.MaDonDatMua,v.TenNVL",
                "GHI NHẬN ĐỢT GIAO");

            SetHint("Theo dõi từng vật tư: giao thường, giao bù và số lượng còn thiếu nhập kho.");
            // Áp dụng sau định dạng chung, kể cả khi lọc hoặc làm mới.
            grid.DataBindingComplete += delegate { ApplyCompactColumns(); };
            btnNew.Visible = false;
            btnOpen.Text = "XEM ĐƠN";
            if (!Security.HasRole("VT001", "VT002", "VT005", "VT008"))
            {
                btnAction.Text = "CHỈ THEO DÕI";
                btnAction.Enabled = false;
            }
        }

        private bool applyingCompactColumns;
        private static readonly CultureInfo ProgressCulture = CultureInfo.GetCultureInfo("vi-VN");

        protected override void LoadData()
        {
            base.LoadData();
            ApplyCompactColumns();
        }

        private void ApplyCompactColumns()
        {
            if (applyingCompactColumns || grid == null || grid.IsDisposed || grid.Columns.Count == 0)
                return;

            applyingCompactColumns = true;
            grid.SuspendLayout();
            try
            {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(3, 3, 3, 3);
                grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                grid.DefaultCellStyle.Padding = new Padding(3, 2, 3, 2);
                grid.ScrollBars = ScrollBars.Both;
                grid.ShowCellToolTips = true;

                // Bỏ cố định tạm thời trước khi sắp xếp thứ tự cột.
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    col.Frozen = false;
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                }

                // Ưu tiên các chỉ tiêu tiến độ; thông tin tra cứu bổ sung ở bên phải.
                int index = 0;
                SetCompactColumn("MaDonDatMua", "Mã đơn\nđặt mua", 78, index++, false, false);
                SetCompactColumn("VatTu", "Nguyên vật liệu", 150, index++, true, false);
                SetCompactColumn("DonViTinh", "ĐVT", 48, index++, false, false);
                SetCompactColumn("NgayGiaoYeuCau", "Hạn giao", 92, index++, false, false);
                SetCompactColumn("Dat", "Đã đặt", 61, index++, false, true);
                SetCompactColumn("DaGiaoThuong", "Đã giao\nthường", 66, index++, false, true);
                SetCompactColumn("DaGiaoBu", "Đã giao\nbù", 60, index++, false, true);
                SetCompactColumn("DaGiao", "Tổng đã\ngiao", 66, index++, false, true);
                SetCompactColumn("ConGiaoThuong", "Còn giao\nthường", 70, index++, false, true);
                SetCompactColumn("QCDat", "SL đạt\nchất lượng", 75, index++, false, true);
                SetCompactColumn("DaNhap", "Đã nhập", 65, index++, false, true);
                SetCompactColumn("ConThieu", "Còn thiếu\nnhập", 72, index++, false, true);
                SetCompactColumn("TinhTrang", "Tình trạng", 104, index++, true, false, true);
                SetCompactColumn("TenNCC", "Nhà cung cấp", 160, index++, true, false);
                SetCompactColumn("NgayLap", "Ngày lập", 92, index++, false, false);
                SetCompactColumn("TrangThai", "Trạng thái đơn", 108, index++, true, false, true);

                DataGridViewColumn code = FindProgressColumn("MaDonDatMua");
                if (code != null) code.Frozen = true;
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            }
            finally
            {
                applyingCompactColumns = false;
                grid.ResumeLayout(true);
            }
        }

        private DataGridViewColumn FindProgressColumn(string field)
        {
            foreach (DataGridViewColumn col in grid.Columns)
                if (string.Equals(col.DataPropertyName, field, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(col.Name, field, StringComparison.OrdinalIgnoreCase))
                    return col;
            return null;
        }

        private void SetCompactColumn(string field, string title, int width, int index,
            bool wrap, bool quantity, bool centerText = false)
        {
            DataGridViewColumn col = FindProgressColumn(field);
            if (col == null) return;

            col.HeaderText = title;
            if (index < grid.Columns.Count) col.DisplayIndex = index;
            col.DefaultCellStyle.WrapMode = wrap ? DataGridViewTriState.True : DataGridViewTriState.False;
            col.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
            col.DefaultCellStyle.Padding = new Padding(3, 2, 3, 2);
            col.HeaderCell.Style.Padding = new Padding(3, 3, 3, 3);
            var alignment = wrap && !centerText ? DataGridViewContentAlignment.MiddleLeft : DataGridViewContentAlignment.MiddleCenter;
            col.DefaultCellStyle.Alignment = alignment;
            col.HeaderCell.Style.Alignment = alignment;
            col.DefaultCellStyle.FormatProvider = ProgressCulture;
            if (quantity)
                col.DefaultCellStyle.Format = "#,##0.##";
            else if (field == "NgayLap" || field == "NgayGiaoYeuCau")
                col.DefaultCellStyle.Format = "dd/MM/yyyy";

            float scale = Math.Max(1F, grid.DeviceDpi / 96F);
            int desired = (int)Math.Ceiling(width * scale);
            // Cột số, mã và ngày không được cắt nội dung đang hiển thị.
            if (!wrap)
            {
                int content = col.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCellsExceptHeader, true);
                desired = Math.Max(desired, content + 4);
            }
            // Hạ giới hạn của định dạng chung trước khi thu gọn cột.
            col.MinimumWidth = (int)Math.Ceiling(36 * scale);
            col.Width = Math.Max(col.MinimumWidth, desired);
        }

        protected override void OnNew() { }

        protected override void OnOpen()
        {
            DataRow r = CurrentRow();
            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chọn đơn đặt mua cần xem.");
                return;
            }

            using (var f = new FrmHoSoDonMua(Convert.ToString(r["MaDonDatMua"])))
                f.ShowDialog(this);
        }

        protected override void OnAction()
        {
            if (!Security.HasRole("VT001", "VT002", "VT005", "VT008"))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Tài khoản hiện tại chỉ được theo dõi tiến độ. " +
                    "Thu mua hoặc Kho mới được ghi nhận đợt giao.");
                return;
            }

            DataRow r = CurrentRow();
            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Vui lòng chọn đơn đặt mua cần ghi nhận giao hàng.");
                return;
            }

            string maDon = Convert.ToString(r["MaDonDatMua"]).Trim();
            string trangThai = Convert.ToString(r["TrangThai"]).Trim();
            if (trangThai != "Đã gửi NCC")
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Đơn đặt mua " + maDon +
                    " chưa được gửi cho nhà cung cấp.\n\n" +
                    "Chỉ được ghi nhận giao hàng sau khi đơn đã gửi NCC.",
                    "Không thể ghi nhận giao hàng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (var f = new FrmGhiNhanGiaoHang(maDon))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    LoadData();
            }
        }
    }
}
