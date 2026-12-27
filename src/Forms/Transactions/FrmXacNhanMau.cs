using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmXacNhanMau : WorkflowFormBase
    {
        public FrmXacNhanMau()
        {
            InitializeComponent();
            SampleUi.WireGrid(grid, true);

            Configure("Xác nhận mẫu nguyên vật liệu", @"
                SELECT m.MaMau,
                       m.MaYeuCauMau,
                       n.TenNCC,
                       y.MaNVL,
                       v.TenNVL,
                       m.LanGuiMau,
                       m.NgayNhanMau,
                       m.NgayXacNhan,
                       ISNULL(
                           m.KetQuaXacNhan,
                           N'Chờ xác nhận'
                       ) AS KetQuaXacNhan,
                       m.NoiDungPhanHoi,
                       nv.HoTen AS NguoiXacNhan
                FROM MAUNGUYENVATLIEU m
                JOIN YEUCAUMAU y
                    ON y.MaYeuCauMau=m.MaYeuCauMau
                JOIN NHACUNGCAP n
                    ON n.MaNCC=y.MaNCC
                JOIN NGUYENVATLIEU v
                    ON v.MaNVL=y.MaNVL
                LEFT JOIN NHANVIEN nv
                    ON nv.MaNV=m.MaNV
                ORDER BY m.MaMau ASC",
                "XÁC NHẬN ĐẠT / KHÔNG ĐẠT");

            SetHint(
                "Nhân viên QC kiểm tra chất lượng mẫu và ghi nhận kết quả đạt hoặc không đạt.");

            // Mẫu chỉ được tạo từ màn hình yêu cầu mẫu.
            btnNew.Visible = false;
        }

        protected override void LoadData()
        {
            base.LoadData();
            SampleUi.ApplyGridLayout(grid, true);
        }

        // ==========================================
        // KHÔNG TẠO MẪU TRỰC TIẾP TỪ MÀN QC
        // ==========================================

        protected override void OnNew()
        {
            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                "Vui lòng ghi nhận mẫu tại màn hình Yêu cầu mẫu.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // ==========================================
        // XEM CHI TIẾT MẪU
        // ==========================================

        protected override void OnOpen()
        {
            DataRow r = CurrentRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Vui lòng chọn mẫu cần xem.");
                return;
            }

            SampleUi.Show(
                this,
                "Chi tiết mẫu nguyên vật liệu",
                null,
                new[]
                {
                    SampleUi.Field("Mã mẫu",
                        SampleUi.ReadOnlyText(r["MaMau"])),

                    SampleUi.Field("Mã yêu cầu mẫu",
                        SampleUi.ReadOnlyText(r["MaYeuCauMau"])),

                    SampleUi.Field("Nhà cung cấp",
                        SampleUi.ReadOnlyText(r["TenNCC"])),

                    SampleUi.Field("Nguyên vật liệu",
                        SampleUi.ReadOnlyText(
                            Convert.ToString(r["MaNVL"]).Trim() + " - " +
                            Convert.ToString(r["TenNVL"]).Trim())),

                    SampleUi.Field("Lần gửi mẫu",
                        SampleUi.ReadOnlyText(r["LanGuiMau"])),

                    SampleUi.Field("Ngày nhận mẫu",
                        SampleUi.ReadOnlyText(
                            SampleUi.DateText(r["NgayNhanMau"]))),

                    SampleUi.Field("Ngày xác nhận",
                        SampleUi.ReadOnlyText(
                            SampleUi.DateText(r["NgayXacNhan"]))),

                    SampleUi.Field("Kết quả kiểm tra",
                        SampleUi.ReadOnlyText(r["KetQuaXacNhan"])),

                    SampleUi.Field("Nội dung phản hồi",
                        SampleUi.Note(
                            Convert.ToString(r["NoiDungPhanHoi"]),
                            true)),

                    SampleUi.Field("Người xác nhận",
                        SampleUi.ReadOnlyText(r["NguoiXacNhan"]))
                },
                null);
        }

        // ==========================================
        // QC XÁC NHẬN ĐẠT / KHÔNG ĐẠT
        // ==========================================

        protected override void OnAction()
        {
            DataRow r = CurrentRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Vui lòng chọn mẫu cần xác nhận.");
                return;
            }

            // Chỉ sử dụng quyền của nhân viên QC.
            if (!Security.HasRole("VT004"))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Chỉ nhân viên QC được xác nhận chất lượng mẫu.",
                    "Không có quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string maMau = Convert.ToString(r["MaMau"]);
            string maYC = Convert.ToString(r["MaYeuCauMau"]);

            string ketQuaCu = Convert.ToString(
                r["KetQuaXacNhan"]).Trim();

            if (ketQuaCu == "Đạt" ||
                ketQuaCu == "Không đạt" ||
                r["NgayXacNhan"] != DBNull.Value)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Mẫu này đã được xác nhận. Không thể xác nhận lại.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                string maNV = Convert.ToString(
                    Session.MaNV).Trim();

                string hoTen = Convert.ToString(Db.Scalar(
                    "SELECT HoTen FROM NHANVIEN WHERE MaNV=@nv",
                    new SqlParameter("@nv", maNV)));

                if (string.IsNullOrWhiteSpace(hoTen))
                {
                    throw new Exception(
                        "Không xác định được người xác nhận. Vui lòng đăng nhập lại.");
                }

                var ngayXN = SampleUi.DateInput();

                var cboKetQua = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    MaxDropDownItems = 2
                };

                cboKetQua.Items.Add("Đạt");
                cboKetQua.Items.Add("Không đạt");
                cboKetQua.SelectedIndex = -1;

                var phanHoi = SampleUi.Note("");

                string ketQua = "";

                DialogResult result = SampleUi.Show(
                    this,
                    "QC xác nhận chất lượng mẫu",
                    "LƯU KẾT QUẢ",
                    new[]
                    {
                        SampleUi.Field("Mã mẫu",
                            SampleUi.ReadOnlyText(maMau)),

                        SampleUi.Field("Mã yêu cầu mẫu",
                            SampleUi.ReadOnlyText(maYC)),

                        SampleUi.Field("Nhà cung cấp",
                            SampleUi.ReadOnlyText(r["TenNCC"])),

                        SampleUi.Field("Nguyên vật liệu",
                            SampleUi.ReadOnlyText(
                                Convert.ToString(r["MaNVL"]).Trim() + " - " +
                            Convert.ToString(r["TenNVL"]).Trim())),

                        SampleUi.Field("Lần gửi mẫu",
                            SampleUi.ReadOnlyText(r["LanGuiMau"])),

                        SampleUi.Field("Ngày nhận mẫu",
                            SampleUi.ReadOnlyText(
                                SampleUi.DateText(r["NgayNhanMau"]))),

                        SampleUi.Field("Ngày xác nhận *", ngayXN),

                        SampleUi.Field("Kết quả kiểm tra *",
                            cboKetQua),

                        SampleUi.Field("Nội dung phản hồi",
                            phanHoi),

                        SampleUi.Field("Người xác nhận",
                            SampleUi.ReadOnlyText(hoTen))
                    },
                    delegate
                    {
                        if (!Security.HasRole("VT004"))
                            throw new Exception(
                                "Bạn không có quyền xác nhận mẫu.");

                        ketQua = Convert.ToString(
                            cboKetQua.SelectedItem);

                        if (ketQua != "Đạt" &&
                            ketQua != "Không đạt")
                        {
                            throw new Exception(
                                "Vui lòng chọn kết quả kiểm tra mẫu.");
                        }

                        if (ketQua == "Không đạt" &&
                            string.IsNullOrWhiteSpace(phanHoi.Text))
                        {
                            phanHoi.Focus();

                            throw new Exception(
                                "Vui lòng nhập lý do mẫu không đạt.");
                        }

                        using (var c = Db.Open())
                        using (var tx = c.BeginTransaction(
                            IsolationLevel.Serializable))
                        {
                            // Khóa yêu cầu mẫu trước khi xử lý.
                            DataTable yc = SampleUi.Query(c, tx, @"
                                SELECT TrangThai
                                FROM YEUCAUMAU
                                     WITH (UPDLOCK,HOLDLOCK)
                                WHERE MaYeuCauMau=@yc",
                                new SqlParameter("@yc", maYC));

                            if (yc.Rows.Count == 0)
                                throw new Exception(
                                    "Không tìm thấy yêu cầu mẫu.");

                            string trangThai = Convert.ToString(
                                yc.Rows[0]["TrangThai"]).Trim();

                            if (trangThai != "Chờ xác nhận")
                                throw new Exception(
                                    "Yêu cầu không ở trạng thái chờ xác nhận.");

                            // Kiểm tra mẫu mới nhất của yêu cầu.
                            DataTable mau = SampleUi.Query(c, tx, @"
                                SELECT TOP 1 MaMau,
                                       NgayNhanMau,
                                       NgayXacNhan,
                                       KetQuaXacNhan
                                FROM MAUNGUYENVATLIEU
                                     WITH (UPDLOCK,HOLDLOCK)
                                WHERE MaYeuCauMau=@yc
                                ORDER BY LanGuiMau DESC",
                                new SqlParameter("@yc", maYC));

                            if (mau.Rows.Count == 0)
                                throw new Exception(
                                    "Không tìm thấy mẫu cần xác nhận.");

                            DataRow m = mau.Rows[0];

                            if (!string.Equals(
                                    Convert.ToString(m["MaMau"]),
                                    maMau,
                                    StringComparison.OrdinalIgnoreCase))
                            {
                                throw new Exception(
                                    "Chỉ được xác nhận lần gửi mẫu mới nhất.");
                            }

                            if (m["NgayXacNhan"] != DBNull.Value ||
                                m["KetQuaXacNhan"] != DBNull.Value)
                            {
                                throw new Exception(
                                    "Mẫu đã được xác nhận trước đó.");
                            }

                            if (ngayXN.Value.Date <
                                Convert.ToDateTime(
                                    m["NgayNhanMau"]).Date)
                            {
                                throw new Exception(
                                    "Ngày xác nhận không được trước ngày nhận mẫu.");
                            }

                            string noiDung = phanHoi.Text.Trim();

                            SampleUi.Execute(c, tx, @"
                                UPDATE MAUNGUYENVATLIEU
                                SET NgayXacNhan=@ngay,
                                    KetQuaXacNhan=@kq,
                                    NoiDungPhanHoi=@nd,
                                    MaNV=@nv
                                WHERE MaMau=@m",
                                new SqlParameter("@ngay",
                                    ngayXN.Value.Date),
                                new SqlParameter("@kq", ketQua),
                                new SqlParameter("@nd",
                                    string.IsNullOrWhiteSpace(noiDung)
                                    ? (object)DBNull.Value
                                    : noiDung),
                                new SqlParameter("@nv", maNV),
                                new SqlParameter("@m", maMau));

                            string status = ketQua == "Đạt"
                                ? "Đã xác nhận"
                                : "Cần gửi lại mẫu";

                            SampleUi.Execute(c, tx, @"
                                UPDATE YEUCAUMAU
                                SET TrangThai=@tt
                                WHERE MaYeuCauMau=@yc",
                                new SqlParameter("@tt", status),
                                new SqlParameter("@yc", maYC));

                            tx.Commit();
                        }
                    });

                if (result == DialogResult.OK)
                {
                    SampleUi.Saved(
                        "QC xác nhận mẫu",
                        maMau,
                        ketQua == "Đạt"
                            ? "Mẫu đạt yêu cầu chất lượng."
                            : "Mẫu không đạt. Yêu cầu nhà cung cấp gửi lại mẫu.");

                    LoadData();
                }
            }
            catch (Exception ex)
            {
                SampleUi.Error(ex);
            }
        }
    }
}
