
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Forms;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmLichSuPheDuyet : BaseListForm
    {
        public FrmLichSuPheDuyet()
        {
            InitializeComponent();

            Configure(
                "LICHSUPHEDUYETDONMUA",
                "Lịch sử phê duyệt đơn");

            lblSubtitle.Text =
                "Tra cứu và theo dõi toàn bộ quá trình " +
                "phê duyệt đơn đặt mua qua từng cấp.";

            UiKit.SetCue(txtSearch,
                "Tìm mã đơn, người duyệt, kết quả...");

            // Lịch sử chỉ được xem, không chỉnh sửa.
            btnAdd.Visible = false;
            btnAdd.Enabled = false;

            btnDelete.Visible = false;
            btnDelete.Enabled = false;

            // Tận dụng nút Sửa làm nút Xem chi tiết.
            btnEdit.Text = "Xem chi tiết";
            btnEdit.AutoSize = true;
            btnEdit.MinimumSize = new Size(135, 36);

            btnRefresh.Text = "↻  Làm mới";
            btnExport.Text = "In";

            Theme.StyleSecondary(btnEdit);

            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
        }

        // ==========================================
        // TRUY VẤN LỊCH SỬ PHÊ DUYỆT
        // ==========================================

        protected override string SelectSql
        {
            get
            {
                return @"
                    SELECT
                        p.MaDonDatMua,
                        p.MaLanDuyet,
                        p.LanTrinh,

                        N'Cấp ' +
                        CONVERT(NVARCHAR(10), p.CapDuyet)
                            AS CapDuyet,

                        COALESCE(nv.HoTen, p.MaNV)
                            AS NguoiDuyet,

                        CASE
                            WHEN p.CapDuyet = 1
                                THEN N'Trưởng phòng thu mua'
                            WHEN p.CapDuyet = 2
                                THEN N'Giám đốc'
                            ELSE N'Không xác định'
                        END AS VaiTroDuyet,

                        p.ThoiDiemXuLy,
                        p.KetQua,
                        p.LyDo

                    FROM LICHSUPHEDUYETDONMUA p

                    LEFT JOIN NHANVIEN nv
                        ON nv.MaNV = p.MaNV

                    ORDER BY
                        p.ThoiDiemXuLy DESC,
                        p.MaLanDuyet DESC";
            }
        }

        // ==========================================
        // ĐỊNH DẠNG DANH SÁCH
        // ==========================================

        protected override void LoadData()
        {
            base.LoadData();

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            SetColumn("MaDonDatMua",
                "Mã đơn đặt mua", 145, false);

            SetColumn("MaLanDuyet",
                "Mã lần duyệt", 115, false);

            SetColumn("LanTrinh",
                "Lần trình", 90, true);

            SetColumn("CapDuyet",
                "Cấp duyệt", 95, true);

            SetColumn("NguoiDuyet",
                "Người duyệt", 190, false);

            SetColumn("VaiTroDuyet",
                "Vai trò khi duyệt", 190, false);

            SetColumn("ThoiDiemXuLy",
                "Thời điểm xử lý", 175, true);

            SetColumn("KetQua",
                "Kết quả", 110, true);

            SetColumn("LyDo",
                "Ý kiến xử lý", 420, false);

            if (grid.Columns.Contains("ThoiDiemXuLy"))
            {
                grid.Columns["ThoiDiemXuLy"]
                    .DefaultCellStyle.Format =
                    "dd/MM/yyyy HH:mm";
            }

            if (grid.Columns.Contains("LyDo"))
            {
                grid.Columns["LyDo"]
                    .DefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;
            }

            grid.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;

            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
        }

        private void SetColumn(
            string name,
            string title,
            int width,
            bool center)
        {
            if (!grid.Columns.Contains(name))
                return;

            DataGridViewColumn col =
                grid.Columns[name];

            col.HeaderText = title;

            col.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.None;

            col.Width = width;

            col.DefaultCellStyle.Alignment = center
                ? DataGridViewContentAlignment.MiddleCenter
                : DataGridViewContentAlignment.MiddleLeft;

            col.HeaderCell.Style.Alignment = center
                ? DataGridViewContentAlignment.MiddleCenter
                : DataGridViewContentAlignment.MiddleLeft;
        }

        // ==========================================
        // XEM CHI TIẾT LẦN PHÊ DUYỆT
        // ==========================================

        protected override void EditRecord()
        {
            DataRow r = SelectedRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Vui lòng chọn lần phê duyệt cần xem.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            string lyDo = Convert.ToString(r["LyDo"]);

            if (string.IsNullOrWhiteSpace(lyDo))
                lyDo = "Không có ý kiến bổ sung.";

            string thoiDiem = r["ThoiDiemXuLy"] == DBNull.Value
                ? "Chưa xác định"
                : Convert.ToDateTime(r["ThoiDiemXuLy"])
                    .ToString("dd/MM/yyyy HH:mm");

            string noiDung =
                "Mã đơn đặt mua: " +
                    r["MaDonDatMua"] + "\n\n" +

                "Mã lần duyệt: " +
                    r["MaLanDuyet"] + "\n" +

                "Lần trình: " +
                    r["LanTrinh"] + "\n" +

                "Cấp duyệt: " +
                    r["CapDuyet"] + "\n\n" +

                "Người duyệt: " +
                    r["NguoiDuyet"] + "\n" +

                "Vai trò khi duyệt: " +
                    r["VaiTroDuyet"] + "\n" +

                "Thời điểm xử lý: " +
                    thoiDiem + "\n\n" +

                "Kết quả: " +
                    r["KetQua"] + "\n\n" +

                "Ý kiến xử lý:\n" + lyDo;

            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                this,
                noiDung,
                "Chi tiết lịch sử phê duyệt",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ==========================================
        // BẢO VỆ LỊCH SỬ PHÊ DUYỆT
        // ==========================================

        protected override void AddRecord()
        {
            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                "Lịch sử phê duyệt được hệ thống " +
                "tự động ghi nhận. " +
                "Không được thêm thủ công.",
                "Không thể thực hiện",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        protected override void DeleteRecord()
        {
            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                "Không được xóa lịch sử phê duyệt " +
                "để đảm bảo tính minh bạch " +
                "và khả năng truy vết dữ liệu.",
                "Không thể thực hiện",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}
