using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;
using QuanLyMuaHangHollyWoodFurniture.Forms;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Admin
{
    public partial class FrmTaiKhoan : BaseListForm
    {
        public FrmTaiKhoan()
        {
            InitializeComponent();
            Configure("TAIKHOAN", "Tài khoản người dùng");
            btnAdd.Text = "Tạo tài khoản";
            btnAdd.Width = 132;
            btnEdit.Text = "Đặt lại mật khẩu";
            btnEdit.Width = 155;
            btnDelete.Text = "Khóa / Mở";
            btnDelete.Width = 145;
            grid.SelectionChanged += delegate { UpdateActionButtons(); };
            UpdateActionButtons();
        }

        protected override string SelectSql
        {
            get
            {
                return @"SELECT t.TenDangNhap, t.MaNV, n.HoTen, t.MaVaiTro, v.TenVaiTro, t.TrangThai
                         FROM TAIKHOAN t JOIN NHANVIEN n ON n.MaNV=t.MaNV JOIN VAITRO v ON v.MaVaiTro=t.MaVaiTro
                         ORDER BY t.MaNV";
            }
        }

        private void UpdateActionButtons()
        {
            DataRow row=SelectedRow();
            bool selected=row!=null && row.Table.Columns.Contains("TenDangNhap") && row.Table.Columns.Contains("TrangThai");
            bool isOther=selected && !string.Equals(Convert.ToString(row["TenDangNhap"]),Session.TenDangNhap,StringComparison.OrdinalIgnoreCase);
            btnEdit.Enabled=btnDelete.Enabled=isOther && Security.HasRole("VT008");
            btnDelete.Text=selected && Convert.ToString(row["TrangThai"])=="Khóa" ? "Mở khóa tài khoản" : "Khóa tài khoản";
        }

        protected override void LoadData()
        {
            base.LoadData();
            UpdateActionButtons();
        }

        protected override void AddRecord()
        {
            if (!Security.HasRole("VT008")) { AppMessage.Show("Bạn không có quyền thực hiện chức năng này."); return; }
            using (FrmTaoTaiKhoan f = new FrmTaoTaiKhoan())
                if (f.ShowDialog(this) == DialogResult.OK) LoadData();
        }

        protected override void EditRecord()
        {
            if (!Security.HasRole("VT008")) { AppMessage.Show("Bạn không có quyền thực hiện chức năng này."); return; }
            DataRow row=SelectedRow();
            if(row==null) { AppMessage.Show("Vui lòng chọn tài khoản cần đặt lại mật khẩu."); return; }
            string username=Convert.ToString(row["TenDangNhap"]);
            if(string.Equals(username,Session.TenDangNhap,StringComparison.OrdinalIgnoreCase)) { AppMessage.Show("Vui lòng dùng chức năng Đổi mật khẩu cho tài khoản đang đăng nhập."); return; }
            using (FrmDatLaiMatKhau f = new FrmDatLaiMatKhau(username)) f.ShowDialog(this);
            LoadData();
        }

        protected override void DeleteRecord()
        {
            if (!Security.HasRole("VT008")) { AppMessage.Show("Bạn không có quyền thực hiện chức năng này."); return; }
            DataRow row=SelectedRow();
            if(row==null) { AppMessage.Show("Vui lòng chọn tài khoản cần xử lý."); return; }
            string username=Convert.ToString(row["TenDangNhap"]);
            if(string.Equals(username,Session.TenDangNhap,StringComparison.OrdinalIgnoreCase)) { AppMessage.Show("Không thể khóa tài khoản đang đăng nhập."); return; }
            string previous=Convert.ToString(row["TrangThai"]);
            if(previous!="Hoạt động" && previous!="Khóa") { AppMessage.Show("Trạng thái tài khoản không hợp lệ."); return; }
            string next=previous=="Hoạt động"?"Khóa":"Hoạt động";
            string action=next=="Khóa"?"Khóa tài khoản":"Mở khóa tài khoản";
            string person=Convert.ToString(row["MaNV"])+" - "+Convert.ToString(row["HoTen"])+" ("+username+")";
            if(AppMessage.Show(action+" cho "+person+"?","Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
            try
            {
                int changed=Db.Execute("UPDATE TAIKHOAN SET TrangThai=@new WHERE TenDangNhap=@u AND TrangThai=@old",new SqlParameter("@new",next),new SqlParameter("@u",username),new SqlParameter("@old",previous));
                if(changed!=1){AppMessage.Show("Trạng thái đã thay đổi. Vui lòng làm mới danh sách.");LoadData();return;}
                Db.Log(action,username,next);
                AppMessage.Show(action+" thành công.");
                LoadData();
            }
            catch(Exception ex){AppMessage.Show(ErrorHandler.UserMessage(ex));}
        }
    }
}
