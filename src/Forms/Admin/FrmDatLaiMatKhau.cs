using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;
namespace QuanLyMuaHangHollyWoodFurniture.Forms.Admin
{
    public partial class FrmDatLaiMatKhau:Form
    {
        private readonly string selectedAccount;
        public FrmDatLaiMatKhau() : this(null) { }
        public FrmDatLaiMatKhau(string username){selectedAccount=username;InitializeComponent();Load+=(s,e)=>LoadAccounts();}
        void LoadAccounts(){try{var dt=Db.Query("SELECT tk.TenDangNhap,tk.MaNV,nv.HoTen,tk.MaNV+N' - '+nv.HoTen+N' ('+tk.TenDangNhap+N')' AS Display FROM TAIKHOAN tk JOIN NHANVIEN nv ON nv.MaNV=tk.MaNV WHERE tk.MaVaiTro<>'VT009' ORDER BY tk.MaNV");cbo.DataSource=dt;cbo.DisplayMember="Display";cbo.ValueMember="TenDangNhap";cbo.SelectedIndex=-1;if(!string.IsNullOrEmpty(selectedAccount)){cbo.SelectedValue=selectedAccount;cbo.Enabled=false;}cbo.DropDownWidth=600;cbo.MaxDropDownItems=10;}catch(Exception ex){AppMessage.Show(ErrorHandler.UserMessage(ex));}}
        private void btnReset_Click(object s,EventArgs e)
        {
            if(!Security.HasRole("VT008")){AppMessage.Show("Bạn không có quyền thực hiện chức năng này.");return;}
            if(cbo.SelectedValue==null){AppMessage.Show("Vui lòng chọn tài khoản.");return;}
            string u=Convert.ToString(cbo.SelectedValue);
            if(u==Session.TenDangNhap){AppMessage.Show("Vui lòng dùng chức năng Đổi mật khẩu cho tài khoản đang đăng nhập.");return;}
            if(AppMessage.Show("Đặt lại mật khẩu cho "+cbo.Text+"?", "Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
            try {
                var pass=Security.TemporaryPassword();
                int n=Db.Execute("UPDATE TAIKHOAN SET MatKhau=@p,BatBuocDoiMatKhau=1 WHERE TenDangNhap=@u",new SqlParameter("@p",Security.HashPassword(pass)),new SqlParameter("@u",u));
                if(n!=1){AppMessage.Show("Không tìm thấy tài khoản.");return;}
                Db.Log("Đặt lại mật khẩu",u,"Quản trị viên cấp mật khẩu tạm thời.");
                AppMessage.Show("Đã đặt lại mật khẩu. Bàn giao riêng cho nhân viên: "+pass);Close();
            }catch(Exception ex){AppMessage.Show(ErrorHandler.UserMessage(ex));}
        }
    }
}
