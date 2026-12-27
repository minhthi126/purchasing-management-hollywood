using System;
using System.Data;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;
using QuanLyMuaHangHollyWoodFurniture.Forms;
namespace QuanLyMuaHangHollyWoodFurniture.Forms.Admin
{
    public partial class FrmPhanQuyen : BaseListForm
    {
        private readonly ComboBox roleFilter = new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList, Width=230, MaxDropDownItems=10 };
        public FrmPhanQuyen()
        {
            InitializeComponent();
            Configure("VAITRO", "Tra cứu chức năng theo vai trò");
            lblSubtitle.Text = "Tra cứu quyền mở màn hình theo vai trò; thao tác nghiệp vụ được kiểm tra riêng.";
            btnAdd.Visible = btnEdit.Visible = btnDelete.Visible = false;
            btnAdd.Parent.Controls.Add(roleFilter);
            roleFilter.SelectedIndexChanged += delegate { ApplyFilter(); UpdateCount(); };
            btnRefresh.Click += delegate { roleFilter.SelectedIndex=0; };
            Shown += delegate {
                try {
                    var roles=Db.Query("SELECT MaVaiTro,TenVaiTro FROM VAITRO WHERE MaVaiTro<>'VT009' ORDER BY MaVaiTro");
                    var all=roles.NewRow();all["MaVaiTro"]="";all["TenVaiTro"]="Tất cả vai trò";roles.Rows.InsertAt(all,0);
                    roleFilter.DisplayMember="TenVaiTro";roleFilter.ValueMember="MaVaiTro";roleFilter.DataSource=roles;roleFilter.SelectedIndex=0;
                }catch(Exception ex){AppMessage.Show(ErrorHandler.UserMessage(ex));}
            };
        }
        protected override void ApplyFilter()
        {
            base.ApplyFilter();
            if(data==null || roleFilter.SelectedValue==null || roleFilter.SelectedValue is DataRowView)return;
            string role=Convert.ToString(roleFilter.SelectedValue);
            if(role.Length==0)return;
            string old=data.DefaultView.RowFilter;
            data.DefaultView.RowFilter=(string.IsNullOrEmpty(old)?"":"("+old+") AND ")+"MaVaiTro='"+role.Replace("'","''")+"'";
        }
        protected override void LoadData()
        {
            try {
                var roles=Db.Query("SELECT MaVaiTro,TenVaiTro FROM VAITRO ORDER BY MaVaiTro");
                data=new DataTable();
                foreach(string col in new[]{"MaVaiTro","TenVaiTro","MaChucNang","TenChucNang"}) data.Columns.Add(col,typeof(string));
                foreach(DataRow role in roles.Rows)
                    foreach(var entry in Security.MenuEntries)
                        if(entry.Allows(Convert.ToString(role["MaVaiTro"])))
                            data.Rows.Add(role["MaVaiTro"],role["TenVaiTro"],entry.Code,entry.Title);
                grid.DataSource=data; GridPresentation.Apply(grid); ApplyFilter(); UpdateCount();
            }catch(Exception ex){AppMessage.Show(ErrorHandler.UserMessage(ex)); return;}
            if(grid.Columns.Count!=4)return;
            grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            foreach(DataGridViewColumn c in grid.Columns){c.MinimumWidth=75;c.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;c.FillWeight=(c.Name=="MaVaiTro"||c.Name=="MaChucNang")?65:165;}
        }
        protected override void AddRecord() { }
        protected override void EditRecord() { }
        protected override void DeleteRecord() { }
    }
}
