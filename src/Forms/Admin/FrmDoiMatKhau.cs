using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;
namespace QuanLyMuaHangHollyWoodFurniture.Forms.Admin
{
    public partial class FrmDoiMatKhau:Form
    {
        public FrmDoiMatKhau()
        {
            InitializeComponent();
            var show=new CheckBox {Text="Hiện mật khẩu",AutoSize=true,Location=new System.Drawing.Point(330,316)};
            Controls.Add(show); show.CheckedChanged+=delegate {txtOld.UseSystemPasswordChar=txtNew.UseSystemPasswordChar=txtConfirm.UseSystemPasswordChar=!show.Checked;};
            btnSave.Text="Lưu mật khẩu mới";
        }
        private void btnSave_Click(object s,EventArgs e)
        {
            if(string.IsNullOrEmpty(txtOld.Text)||string.IsNullOrEmpty(txtNew.Text)||string.IsNullOrEmpty(txtConfirm.Text)){AppMessage.Show("Vui lòng nhập đầy đủ thông tin.");return;}
            if(txtNew.Text.Length<12){AppMessage.Show("Mật khẩu mới tối thiểu 12 ký tự.");return;}
            if(txtNew.Text==txtOld.Text){AppMessage.Show("Mật khẩu mới phải khác mật khẩu hiện tại.");return;}
            if(txtNew.Text!=txtConfirm.Text){AppMessage.Show("Xác nhận mật khẩu chưa khớp.");return;}
            try {
                object value=Db.Scalar("SELECT MatKhau FROM TAIKHOAN WHERE TenDangNhap=@u AND TrangThai=N'Hoạt động'",new SqlParameter("@u",Session.TenDangNhap));
                string old=Convert.ToString(value);
                if(!Security.VerifyPassword(txtOld.Text,old)){AppMessage.Show("Mật khẩu hiện tại không đúng.");return;}
                int count=Db.Execute("UPDATE TAIKHOAN SET MatKhau=@m,BatBuocDoiMatKhau=0 WHERE TenDangNhap=@u AND MatKhau=@old AND TrangThai=N'Hoạt động'",new SqlParameter("@m",Security.HashPassword(txtNew.Text)),new SqlParameter("@u",Session.TenDangNhap),new SqlParameter("@old",old));
                if(count!=1){AppMessage.Show("Tài khoản đã thay đổi. Vui lòng đăng nhập lại.");return;}
                Session.BatBuocDoiMatKhau=false; Db.Log("Đổi mật khẩu",Session.TenDangNhap,"Người dùng đổi mật khẩu cá nhân.");
                txtOld.Clear();txtNew.Clear();txtConfirm.Clear();AppMessage.Show("Đổi mật khẩu thành công."); if(Modal){DialogResult=DialogResult.OK;Close();}
            }catch(Exception ex){AppMessage.Show(ErrorHandler.UserMessage(ex),"Không thể đổi mật khẩu");}
        }
    }
}
