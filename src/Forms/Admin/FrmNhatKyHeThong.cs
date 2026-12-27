using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Admin
{
    public class FrmNhatKyHeThong : Form
    {
        private DataTable data;
        private TextBox txtSearch;
        private DataGridView grid;
        private Label lblCount;

        public FrmNhatKyHeThong()
        {
            Theme.Apply(this);
            Text = "Nhật ký hệ thống";
            ClientSize = new Size(1180,760);

            var head = new Panel { Dock=DockStyle.Top, Height=100, BackColor=Theme.Canvas, Padding=new Padding(28,18,28,8) };
            Controls.Add(head);
            var title = new Label { Text="Nhật ký hệ thống", Font=Theme.PageTitle, ForeColor=Theme.Ink, AutoSize=true, UseMnemonic=false }; head.Controls.Add(title);
            var subtitle = new Label { Text="Theo dõi người dùng, thao tác, chứng từ và nội dung xử lý quan trọng.", ForeColor=Theme.Muted, AutoSize=true, UseMnemonic=false }; head.Controls.Add(subtitle); Theme.LayoutPageHeading(head,title,subtitle);

            var toolsHost = new Panel { Dock=DockStyle.Top, Height=76, BackColor=Theme.Canvas, Padding=new Padding(24,0,24,10) };
            Controls.Add(toolsHost); toolsHost.BringToFront();
            var tools = new Panel { Dock=DockStyle.Fill, BackColor=Color.White, Padding=new Padding(14,12,14,10) };
            UiKit.WireRounded(tools,9); toolsHost.Controls.Add(tools);
            txtSearch = new TextBox { Location=new Point(14,17), Width=420, BorderStyle=BorderStyle.FixedSingle };
            UiKit.SetCue(txtSearch,"Tìm người dùng, thao tác hoặc chứng từ...");
            txtSearch.TextChanged += delegate { Filter(); };
            tools.Controls.Add(txtSearch);
            var btnRefresh = new Button { Text="↻  Làm mới", Size=new Size(128,34), Anchor=AnchorStyles.Top|AnchorStyles.Right, AutoSize=true, AutoSizeMode=AutoSizeMode.GrowOnly, MinimumSize=new Size(128,34), Padding=new Padding(10,0,10,0) };
            Theme.StyleSecondary(btnRefresh); btnRefresh.Click += delegate { txtSearch.Clear(); LoadData(); }; tools.Controls.Add(btnRefresh);
            Action arrangeTools = delegate {
                btnRefresh.Location=new Point(Math.Max(0,tools.ClientSize.Width-btnRefresh.Width-14),12);
                txtSearch.Width=Math.Max(0,Math.Min(420,btnRefresh.Left-txtSearch.Left-18));
            };
            tools.Resize += delegate { arrangeTools(); }; btnRefresh.SizeChanged += delegate { arrangeTools(); }; arrangeTools();

            var host = new Panel { Dock=DockStyle.Fill, BackColor=Theme.Canvas, Padding=new Padding(24,2,24,24) };
            Controls.Add(host); host.BringToFront();
            var card = new Panel { Dock=DockStyle.Fill, BackColor=Color.White, Padding=new Padding(1) };
            UiKit.WireRounded(card,9); host.Controls.Add(card);
            lblCount = new Label { Dock=DockStyle.Bottom, Height=38, Padding=new Padding(14,10,0,0), ForeColor=Theme.Muted };
            card.Controls.Add(lblCount);
            grid = new DataGridView { Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false, AllowUserToDeleteRows=false, SelectionMode=DataGridViewSelectionMode.FullRowSelect };
            Theme.StyleGrid(grid); card.Controls.Add(grid); grid.BringToFront();
            Shown += delegate { LoadData(); };
        }

        private void LoadData()
        {
            try
            {
                data = Db.Query(@"SELECT TOP 1000 ThoiGian,NguoiDung,ThaoTac,DoiTuong,ChiTiet
                                  FROM NHATKYHETHONG ORDER BY ThoiGian DESC,MaNhatKy DESC");
                grid.DataSource=data; GridPresentation.Apply(grid);
                // Dành phần không gian còn lại cho nội dung chi tiết, giữ các cột chính đủ rộng.
                grid.Columns["ChiTiet"].MinimumWidth = Math.Max(180, (int)(180 * grid.DeviceDpi / 96f));
                grid.Columns["ChiTiet"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                grid.Columns["ChiTiet"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                Filter();
            }
            catch(Exception ex){QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),"Không tải được nhật ký",MessageBoxButtons.OK,MessageBoxIcon.Error);}
        }

        private void Filter()
        {
            if(data==null)return;
            string q=GridPresentation.EscapeSearchText(txtSearch.Text);
            if(q.Length==0)data.DefaultView.RowFilter="";
            else data.DefaultView.RowFilter="CONVERT([NguoiDung],'System.String') LIKE '%"+q+"%' OR CONVERT([ThaoTac],'System.String') LIKE '%"+q+"%' OR CONVERT([DoiTuong],'System.String') LIKE '%"+q+"%' OR CONVERT([ChiTiet],'System.String') LIKE '%"+q+"%'";
            int showing=data.DefaultView.Count, total=data.Rows.Count;
            lblCount.Text=(showing==total?total.ToString("N0"):showing.ToString("N0")+" / "+total.ToString("N0"))+" bản ghi"+(total>=1000?" (1.000 bản ghi mới nhất)":"");
        }
    }
}
