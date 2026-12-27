using System;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms
{
    public partial class FrmDangNhap : Form
    {
        public FrmDangNhap()
        {
            InitializeComponent();
            UiKit.WireRounded(pnlCard, 10);
            UiKit.WireRounded(btnLogin, 7);
            UiKit.SetCue(txtUser, "Tên đăng nhập");
            UiKit.SetCue(txtPass, "Mật khẩu");
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            if (string.IsNullOrWhiteSpace(user))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Vui lòng nhập tên đăng nhập.", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUser.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtPass.Text))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Vui lòng nhập mật khẩu.", "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPass.Focus();
                return;
            }

            string err;
            if (Security.Login(user, txtPass.Text, out err))
            {
                Hide();
                if(Session.BatBuocDoiMatKhau)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Bạn cần đặt mật khẩu cá nhân mới trước khi sử dụng hệ thống.","Bảo mật tài khoản");
                    using(var change=new Admin.FrmDoiMatKhau()) change.ShowDialog(this);
                }
                if(!Session.BatBuocDoiMatKhau) using (FrmMain f = new FrmMain()) f.ShowDialog();
                Session.Clear();
                txtUser.Clear();
                txtPass.Clear();
                chkShow.Checked = false;
                Show();
                txtUser.Focus();
            }
            else QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(err, "Đăng nhập không thành công", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e) { txtPass.UseSystemPasswordChar = !chkShow.Checked; }
        private void FrmDangNhap_Shown(object sender, EventArgs e) { LayoutLoginCard(); txtUser.Clear(); txtPass.Clear(); txtUser.Focus(); }
        private void FrmDangNhap_Resize(object sender, EventArgs e) { LayoutLoginCard(); }

        private void LayoutLoginCard()
        {
            int areaWidth = ClientSize.Width - pnlLeft.Width;
            int left = pnlLeft.Width + Math.Max(28, (areaWidth - pnlCard.Width) / 2);
            int top = Math.Max(28, (ClientSize.Height - pnlCard.Height) / 2);
            pnlCard.Left = left; pnlCard.Top = top;
        }
    }
}
