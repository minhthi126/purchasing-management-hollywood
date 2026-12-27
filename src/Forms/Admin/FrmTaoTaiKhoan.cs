
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Admin
{
    public partial class FrmTaoTaiKhoan : Form
    {
        private DataTable dsNhanVien;
        private bool dangTaiDuLieu;
        private string maNhanVienDaChon = "";

        private Button btnHienMatKhau;
        private Button btnTaoMatKhauMoi;

        public FrmTaoTaiKhoan()
        {
            InitializeComponent();

            Load += Frm_Load;

            cboNV.DropDownStyle = ComboBoxStyle.DropDown;
            cboNV.AutoCompleteMode = AutoCompleteMode.None;
            cboNV.AutoCompleteSource = AutoCompleteSource.None;
            cboNV.TextUpdate += CboNV_TextUpdate;

            cboNV.SelectedIndexChanged -= cboNV_SelectedIndexChanged;
            cboNV.SelectedIndexChanged += cboNV_SelectedIndexChanged;

            cboNV.SelectionChangeCommitted += delegate
            {
                if (!dangTaiDuLieu)
                    UpdateSuggestion();
            };

            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;

            // Cho phép quản trị viên tự nhập mật khẩu.
            txtPassword.ReadOnly = false;
            txtPassword.UseSystemPasswordChar = false;
            txtPassword.MaxLength = 128;

            Shown += delegate
            {
                TaoNutMatKhau();
            };
        }

        private void Frm_Load(object s, EventArgs e)
        {
            dangTaiDuLieu = true;

            try
            {
                dsNhanVien = Db.Query(@"
SELECT
    RTRIM(n.MaNV) AS MaNV,
    RTRIM(n.MaNV) + N' - ' + n.HoTen AS HoTen,
    n.ChucVu
FROM NHANVIEN n
WHERE n.TrangThai = N'Đang làm việc'
    AND n.BoPhan <> N'Hành chính'
    AND NOT EXISTS
    (
        SELECT 1
        FROM TAIKHOAN t
        WHERE t.MaNV = n.MaNV
    )
ORDER BY n.MaNV DESC");

                cboNV.DataSource = dsNhanVien;
                cboNV.DisplayMember = "HoTen";
                cboNV.ValueMember = "MaNV";

                var vt = Db.Query(@"
SELECT MaVaiTro, TenVaiTro
FROM VAITRO
WHERE MaVaiTro <> 'VT009'
ORDER BY MaVaiTro");

                cboRole.DataSource = vt;
                cboRole.DisplayMember = "TenVaiTro";
                cboRole.ValueMember = "MaVaiTro";

                // Để trống khi mở cửa sổ.
                cboNV.SelectedIndex = -1;
                cboNV.Text = "";

                cboRole.SelectedIndex = -1;

                txtUser.Clear();
                txtPassword.Clear();

                maNhanVienDaChon = "";

                cboNV.Focus();
            }
            catch (Exception ex)
            {
                AppMessage.Show(ErrorHandler.UserMessage(ex));
            }
            finally
            {
                dangTaiDuLieu = false;
            }
        }

        private void TaoNutMatKhau()
        {
            if (btnHienMatKhau != null)
                return;

            // Xác định vị trí bên dưới ô mật khẩu.
            Point location = PointToClient(
                txtPassword.Parent.PointToScreen(
                    new Point(
                        txtPassword.Left,
                        txtPassword.Bottom + 10)));

            FlowLayoutPanel panel = new FlowLayoutPanel
            {
                Location = location,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };

            btnHienMatKhau = new Button
            {
                Text = "Ẩn mật khẩu",
                AutoSize = true,
                MinimumSize = new Size(120, 32),
                Margin = new Padding(0, 0, 8, 0)
            };

            Theme.StyleSecondary(btnHienMatKhau);

            btnHienMatKhau.Click += delegate
            {
                txtPassword.UseSystemPasswordChar =
                    !txtPassword.UseSystemPasswordChar;

                btnHienMatKhau.Text =
                    txtPassword.UseSystemPasswordChar
                    ? "Hiện mật khẩu"
                    : "Ẩn mật khẩu";
            };

            btnTaoMatKhauMoi = new Button
            {
                Text = "Tạo mật khẩu mới",
                AutoSize = true,
                MinimumSize = new Size(155, 32),
                Margin = new Padding(0)
            };

            Theme.StyleSecondary(btnTaoMatKhauMoi);

            btnTaoMatKhauMoi.Click += delegate
            {
                if (cboNV.SelectedItem == null)
                {
                    AppMessage.Show(
                        "Vui lòng chọn nhân viên.");

                    cboNV.Focus();
                    return;
                }

                SinhMatKhau();
            };

            panel.Controls.Add(btnHienMatKhau);
            panel.Controls.Add(btnTaoMatKhauMoi);

            Controls.Add(panel);
            panel.BringToFront();
        }

        private void SinhMatKhau()
        {
            txtPassword.Text = Security.TemporaryPassword();

            // Hiển thị để quản trị viên bàn giao.
            txtPassword.UseSystemPasswordChar = false;

            if (btnHienMatKhau != null)
                btnHienMatKhau.Text = "Ẩn mật khẩu";
        }

        private void CboNV_TextUpdate(
            object sender, EventArgs e)
        {
            if (dangTaiDuLieu || dsNhanVien == null)
                return;

            string keyword = cboNV.Text;
            int cursor = cboNV.SelectionStart;

            dangTaiDuLieu = true;

            try
            {
                DataTable filtered = dsNhanVien.Clone();

                foreach (DataRow row in dsNhanVien.Rows)
                {
                    string display =
                        Convert.ToString(row["HoTen"]);

                    if (display.IndexOf(
                        keyword.Trim(),
                        StringComparison.CurrentCultureIgnoreCase) >= 0)
                    {
                        filtered.ImportRow(row);
                    }
                }

                cboNV.DataSource = null;
                cboNV.DataSource = filtered;

                cboNV.DisplayMember = "HoTen";
                cboNV.ValueMember = "MaNV";

                cboNV.SelectedIndex = -1;
                cboNV.Text = keyword;

                cboRole.SelectedIndex = -1;

                txtPassword.Clear();
                maNhanVienDaChon = "";

                if (cboNV.Focused &&
                    filtered.Rows.Count > 0)
                {
                    cboNV.DroppedDown = true;
                }

                cboNV.SelectionStart =
                    Math.Min(cursor, cboNV.Text.Length);

                cboNV.SelectionLength = 0;
            }
            finally
            {
                dangTaiDuLieu = false;
            }
        }

        private void cboNV_SelectedIndexChanged(
            object s, EventArgs e)
        {
            if (dangTaiDuLieu)
                return;

            UpdateSuggestion();
        }

        private void UpdateSuggestion()
        {
            DataRowView nv =
                cboNV.SelectedItem as DataRowView;

            if (nv == null)
            {
                cboRole.SelectedIndex = -1;
                txtPassword.Clear();
                maNhanVienDaChon = "";
                return;
            }

            string maNV =
                Convert.ToString(nv["MaNV"]).Trim();

            if (maNV == maNhanVienDaChon)
                return;

            maNhanVienDaChon = maNV;

            string chucVu =
                Convert.ToString(nv["ChucVu"]).Trim();

            cboRole.SelectedIndex = -1;

            // Gợi ý vai trò theo chức vụ.
            for (int i = 0;
                i < cboRole.Items.Count; i++)
            {
                DataRowView role =
                    cboRole.Items[i] as DataRowView;

                if (role == null)
                    continue;

                string tenVaiTro =
                    Convert.ToString(
                        role["TenVaiTro"]).Trim();

                if (string.Equals(
                    chucVu,
                    tenVaiTro,
                    StringComparison.CurrentCultureIgnoreCase))
                {
                    cboRole.SelectedIndex = i;
                    break;
                }
            }

            // Sinh mật khẩu khi chọn nhân viên.
            SinhMatKhau();
        }

        private bool KiemTraMatKhau(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                AppMessage.Show(
                    "Vui lòng nhập mật khẩu khởi tạo.");

                return false;
            }

            if (password.Length < 12 ||
                password.Length > 128)
            {
                AppMessage.Show(
                    "Mật khẩu phải có từ 12 đến 128 ký tự.");

                return false;
            }

            foreach (char c in password)
            {
                if (char.IsControl(c))
                {
                    AppMessage.Show(
                        "Mật khẩu chứa ký tự không hợp lệ.");

                    return false;
                }
            }

            return true;
        }

        private void btnSave_Click(object s, EventArgs e)
        {
            if (!Security.HasRole("VT008"))
            {
                AppMessage.Show(
                    "Bạn không có quyền thực hiện chức năng này.");

                return;
            }

            DataRowView nv =
                cboNV.SelectedItem as DataRowView;

            if (nv == null ||
                !string.Equals(
                    cboNV.Text.Trim(),
                    Convert.ToString(nv["HoTen"]).Trim(),
                    StringComparison.CurrentCultureIgnoreCase))
            {
                AppMessage.Show(
                    "Vui lòng chọn nhân viên.");

                cboNV.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUser.Text))
            {
                AppMessage.Show(
                    "Vui lòng nhập tên đăng nhập.");

                txtUser.Focus();
                return;
            }

            if (cboRole.SelectedValue == null)
            {
                AppMessage.Show(
                    "Vui lòng chọn vai trò.");

                cboRole.Focus();
                return;
            }

            string password = txtPassword.Text;

            if (!KiemTraMatKhau(password))
            {
                txtPassword.Focus();
                return;
            }

            try
            {
                string username =
                    txtUser.Text.Trim().ToLowerInvariant();

                Db.Execute(@"
INSERT INTO TAIKHOAN
(
    TenDangNhap,
    MatKhau,
    TrangThai,
    MaNV,
    MaVaiTro
)
VALUES
(
    @u,
    @p,
    N'Hoạt động',
    @nv,
    @r
)",
                    new SqlParameter("@u", username),

                    new SqlParameter(
                        "@p",
                        Security.HashPassword(password)),

                    new SqlParameter(
                        "@nv",
                        Convert.ToString(nv["MaNV"]).Trim()),

                    new SqlParameter(
                        "@r", cboRole.SelectedValue)
                );

                Db.Log(
                    "Tạo tài khoản",
                    username,
                    "Cấp tài khoản và mật khẩu tạm thời.");

                AppMessage.Show(
                    "Tạo tài khoản thành công.\n\n" +
                    "Tên đăng nhập: " + username + "\n" +
                    "Mật khẩu khởi tạo: " + password + "\n\n" +
                    "Hãy bàn giao thông tin đăng nhập an toàn " +
                    "cho nhân viên.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                AppMessage.Show(
                    ErrorHandler.UserMessage(ex),
                    "Không thể tạo tài khoản");
            }
        }
    }
}
