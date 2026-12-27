using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using QuanLyMuaHangHollyWoodFurniture.UI;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmPheDuyetDonMua : QuanLyMuaHangHollyWoodFurniture.Forms.WorkflowFormBase
    {
        public FrmPheDuyetDonMua()
        {
            InitializeComponent();
            string condition;
            string action;
            if (Security.HasRole("VT002"))
            {
                condition = "d.TrangThai=N'Chờ duyệt cấp 1'";
                action = "PHÊ DUYỆT CẤP 1";
            }
            else if (Security.HasRole("VT003"))
            {
                condition = "d.TrangThai=N'Chờ duyệt cấp 2'";
                action = "PHÊ DUYỆT CẤP 2";
            }
            else
            {
                condition = "d.TrangThai IN(N'Chờ duyệt cấp 1',N'Chờ duyệt cấp 2')";
                action = "XEM QUY TRÌNH DUYỆT";
            }

            Configure("Phê duyệt đơn",
                @"SELECT d.MaDonDatMua,n.TenNCC,
                         ISNULL(t.SoLoai,0) AS [Số loại NVL],
                         ISNULL(t.TongTien,0) AS [Tổng tiền (VNĐ)],
                         d.TrangThai,d.LanTrinh,d.NgayLap,d.NgayGiaoYeuCau,
                         h.SoHopDong,nv.HoTen AS NguoiLap
                  FROM DONDATMUA d
                  JOIN HOPDONGMUA h ON h.MaHopDong=d.MaHopDong
                  JOIN NHACUNGCAP n ON n.MaNCC=h.MaNCC
                  JOIN NHANVIEN nv ON nv.MaNV=d.MaNV
                  OUTER APPLY (SELECT COUNT(*) AS SoLoai,
                      SUM(CAST(c.SoLuongDatMua*c.DonGiaDatMua AS DECIMAL(18,0))) AS TongTien
                      FROM CHITIETDONDATMUA c WHERE c.MaDonDatMua=d.MaDonDatMua) t
                  WHERE " + condition + " ORDER BY d.NgayLap,d.MaDonDatMua", action);
            SetHint("Xem hồ sơ, kiểm tra vật tư, giá trị đơn hàng và phê duyệt theo đúng thẩm quyền.");
            // Tận dụng nút có sẵn để giữ chức năng lịch sử chung.
            btnNew.Visible = true;
            btnNew.Text = "Lịch sử xử lý";
            Theme.StyleSecondary(btnNew);
            btnOpen.Text = "Xem chi tiết";
            btnRefresh.Text = "↻  Làm mới";
            btnPrint.Text = "In";

            CompactButton(btnNew, 160);
            CompactButton(btnOpen, 145);
            CompactButton(btnAction, 200);
            CompactButton(btnRefresh, 130);
            CompactButton(btnPrint, 75);

            var actions = btnOpen.Parent as FlowLayoutPanel;
            var tools = actions == null ? null : actions.Parent as TableLayoutPanel;

            if (tools != null && tools.ColumnStyles.Count == 2)
            {
                tools.ColumnStyles[0].SizeType = SizeType.Percent;
                tools.ColumnStyles[0].Width = 35F;

                tools.ColumnStyles[1].SizeType = SizeType.Percent;
                tools.ColumnStyles[1].Width = 65F;
            }

            if (!Security.HasRole("VT002") && !Security.HasRole("VT003"))
            {
                btnAction.Text = "CHỈ THEO DÕI";
                Theme.StyleSecondary(btnAction);
                btnAction.Enabled = false;
            }
        }

        private static void CompactButton(Button b, int width)
        {
            b.AutoSize = false;
            b.MinimumSize = new Size(width, 36);
            b.Size = new Size(width, 36);
            b.Padding = new Padding(3, 0, 3, 0);
        }

        protected override void LoadData()
        {
            base.LoadData();
            var vi = CultureInfo.GetCultureInfo("vi-VN");
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.DataPropertyName == "Số loại NVL" || col.DataPropertyName == "Tổng tiền (VNĐ)")
                {
                    col.DefaultCellStyle.FormatProvider = vi;
                    col.DefaultCellStyle.Format = "N0";
                    col.DefaultCellStyle.Alignment = col.DataPropertyName == "Số loại NVL"
                        ? DataGridViewContentAlignment.MiddleCenter : DataGridViewContentAlignment.MiddleRight;
                    col.HeaderCell.Style.Alignment = col.DefaultCellStyle.Alignment;
                    col.Width = col.DataPropertyName == "Số loại NVL" ? 95 : 145;
                }
            }
        }

        protected override void OnNew()
        {
            using (var f = new FrmLichSuPheDuyet()) f.ShowDialog(this);
        }

        protected override void OnOpen()
        {
            DataRow r = CurrentRow();
            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chọn đơn đặt mua cần xem.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var f = new FrmHoSoDonMua(Convert.ToString(r["MaDonDatMua"])))
                f.ShowDialog(this);
        }

        protected override void OnAction()
        {
            if (!Security.HasRole("VT002") && !Security.HasRole("VT003"))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Tài khoản quản trị được phép theo dõi toàn bộ quy trình nhưng không ký duyệt thay Trưởng phòng thu mua hoặc Giám đốc.\n\nHãy đăng nhập đúng vai trò để thực hiện phê duyệt.", "Phân quyền phê duyệt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataRow r = CurrentRow();
            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chọn đơn đặt mua cần phê duyệt.");
                return;
            }

            int cap = Security.HasRole("VT002") ? 1 : 2;
            string expected = cap == 1 ? "Chờ duyệt cấp 1" : "Chờ duyệt cấp 2";
            if (!string.Equals(Convert.ToString(r["TrangThai"]), expected, StringComparison.OrdinalIgnoreCase))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đơn này không ở đúng bước phê duyệt của tài khoản hiện tại.");
                return;
            }

            string ma = Convert.ToString(r["MaDonDatMua"]);
            int lan = Convert.ToInt32(r["LanTrinh"]);
            string ket;
            string lydo;
            using (var f = new FrmHoSoDonMua(ma, cap))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
                ket = f.KetQuaDuyet;
                lydo = f.LyDoDuyet;
                if (f.LanTrinhHienThi != lan || f.TrangThaiHienThi != expected)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đơn đã thay đổi. Vui lòng làm mới và kiểm tra lại hồ sơ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadData();
                    return;
                }
            }
            if (!Security.HasRole(cap == 1 ? "VT002" : "VT003") ||
                (ket != "Phê duyệt" && ket != "Từ chối") ||
                (ket == "Từ chối" && string.IsNullOrWhiteSpace(lydo))) return;

            try
            {
                using (SqlConnection c = Db.Open())
                using (SqlTransaction tx = c.BeginTransaction())
                {
                    try
                    {
                        string currentStatus;
                        int currentSubmission;
                        using (var cmd = new SqlCommand("SELECT TrangThai,LanTrinh FROM DONDATMUA WITH (UPDLOCK,ROWLOCK) WHERE MaDonDatMua=@m", c, tx))
                        {
                            cmd.Parameters.AddWithValue("@m", ma);
                            using (var rd = cmd.ExecuteReader())
                            {
                                if (!rd.Read()) throw new InvalidOperationException("Không tìm thấy đơn đặt mua.");
                                currentStatus = rd.GetString(0);
                                currentSubmission = rd.GetInt32(1);
                            }
                        }
                        if (!string.Equals(currentStatus, expected, StringComparison.OrdinalIgnoreCase) || currentSubmission != lan)
                            throw new InvalidOperationException("Đơn đã được người khác xử lý hoặc trạng thái đã thay đổi. Hãy làm mới dữ liệu.");

                        if (cap == 2)
                        {
                            using (var cmd = new SqlCommand(@"SELECT COUNT(*) FROM LICHSUPHEDUYETDONMUA
                                WHERE MaDonDatMua=@m AND LanTrinh=@l AND CapDuyet=1 AND KetQua=N'Phê duyệt'", c, tx))
                            {
                                cmd.Parameters.AddWithValue("@m", ma);
                                cmd.Parameters.AddWithValue("@l", lan);
                                if (Convert.ToInt32(cmd.ExecuteScalar()) != 1)
                                    throw new InvalidOperationException("Đơn chưa được phê duyệt cấp 1 ở lần trình hiện tại.");
                            }
                        }
                        string id = CodeGenerator.Next(c, tx, "LICHSUPHEDUYETDONMUA", "MaLanDuyet", "PD", 4);
                        using (var cmd = new SqlCommand(@"INSERT INTO LICHSUPHEDUYETDONMUA(MaLanDuyet,LanTrinh,CapDuyet,ThoiDiemXuLy,KetQua,LyDo,MaDonDatMua,MaNV)
                                                         VALUES(@id,@l,@c,SYSDATETIME(),@k,@ly,@m,@nv)", c, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@l", lan);
                            cmd.Parameters.AddWithValue("@c", cap);
                            cmd.Parameters.AddWithValue("@k", ket);
                            cmd.Parameters.AddWithValue("@ly", (object)lydo ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@m", ma);
                            cmd.Parameters.AddWithValue("@nv", Session.MaNV);
                            cmd.ExecuteNonQuery();
                        }

                        string next = ket == "Từ chối" ? "Bị từ chối" : (cap == 1 ? "Chờ duyệt cấp 2" : "Đã phê duyệt");
                        using (var cmd = new SqlCommand("UPDATE DONDATMUA SET TrangThai=@s WHERE MaDonDatMua=@m AND TrangThai=@old AND LanTrinh=@l", c, tx))
                        {
                            cmd.Parameters.AddWithValue("@s", next);
                            cmd.Parameters.AddWithValue("@m", ma);
                            cmd.Parameters.AddWithValue("@old", expected);
                            cmd.Parameters.AddWithValue("@l", lan);
                            if (cmd.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("Không thể cập nhật trạng thái vì đơn đã thay đổi.");
                        }
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }

                Db.Log((ket == "Phê duyệt" ? "Duyệt PO cấp " : "Từ chối PO cấp ") + cap, ma,
                    ket == "Phê duyệt" ? (cap == 1 ? "Chuyển sang duyệt cấp 2" : "Đủ điều kiện gửi NCC") : lydo);

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(ket == "Phê duyệt"
                    ? (cap == 1 ? "Đã duyệt cấp 1. Bước tiếp theo: Giám đốc duyệt cấp 2." : "Đã duyệt đủ hai cấp. Đơn có thể được gửi nhà cung cấp.")
                    : "Đã ghi nhận từ chối và lưu lý do trong lịch sử phê duyệt.",
                    "Kết quả xử lý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                var sqlError = ex as SqlException;
                string message = ex is InvalidOperationException ? ex.Message :
                    "Không thể lưu kết quả xử lý. Vui lòng làm mới và thử lại.";
                if (sqlError != null && (sqlError.Number == 2601 || sqlError.Number == 2627))
                    message = "Kết quả xử lý có thể đã được ghi nhận. Vui lòng làm mới danh sách và kiểm tra lịch sử.";
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(message, "Không thể phê duyệt", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
