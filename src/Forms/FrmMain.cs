using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.Forms.Admin;
using QuanLyMuaHangHollyWoodFurniture.Forms.Catalog;
using QuanLyMuaHangHollyWoodFurniture.Forms.Reports;
using QuanLyMuaHangHollyWoodFurniture.Forms.Transactions;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms
{
    public partial class FrmMain : Form
    {
        private readonly Dictionary<string, Func<Form>> routes = new Dictionary<string, Func<Form>>();
        private bool initialized;
        private Button activeButton;

        public FrmMain() { InitializeComponent(); panelMenu.SizeChanged += delegate { ResizeMenuItems(); }; }

        private void BuildRoutes()
        {
            routes.Clear();
            routes["Khách hàng"] = delegate { return new FrmKhachHang(); };
            routes["Đơn hàng khách"] = delegate { return new FrmDonHangKhach(); };
            routes["Sản phẩm & BOM"] = delegate { return new FrmSanPham(); };
            routes["Nhu cầu mua"] = delegate { return new FrmNhuCauMua(); };
            routes["Nhà cung cấp"] = delegate { return new FrmNhaCungCap(); };
            routes["Nguyên vật liệu"] = delegate { return new FrmNguyenVatLieu(); };
            routes["Mẫu & xác nhận"] = delegate { return new FrmMauVaXacNhan(); };
            routes["Báo giá NCC"] = delegate { return new FrmGiaMua(); };
            routes["Hợp đồng mua"] = delegate { return new FrmHopDongMua(); };
            routes["Đơn đặt mua"] = delegate { return new FrmDonDatMua(); };
            routes["Phê duyệt đơn"] = delegate { return new FrmPheDuyetDonMua(); };
            routes["Theo dõi tiến độ"] = delegate { return new FrmTienDoMua(); };
            routes["Giao hàng & QC"] = delegate { return new FrmGiaoHangQc(); };
            routes["Nhập kho"] = delegate { return new FrmNhapKho(); };
            routes["Trả hàng & giao bù"] = delegate { return new FrmTraHangGiaoBu(); };
            routes["Đối chiếu công nợ"] = delegate { return new FrmDoiChieuCongNo(); };
            routes["Hóa đơn & thanh toán"] = delegate { return new FrmHoaDonNCC(); };
            routes["Báo cáo thống kê"] = delegate { return new FrmBaoCaoThongKe(); };
            routes["Nhân viên"] = delegate { return new FrmNhanVien(); };
            routes["Tài khoản người dùng"] = delegate { return new FrmTaiKhoan(); };
            routes["Phân quyền"] = delegate { return new FrmPhanQuyen(); };
            routes["Nhật ký hệ thống"] = delegate { return new FrmNhatKyHeThong(); };
            routes["Đổi mật khẩu"] = delegate { return new FrmDoiMatKhau(); };
        }

        private void MenuClick(object sender, EventArgs e)
        {
            Button button = sender as Button; if (button == null) return;
            string key = button.Tag as string; if (string.IsNullOrEmpty(key)) return;
            if (!Security.CanOpenMenu(Session.MaVaiTro,key)) { AppMessage.Show("Bạn không có quyền thực hiện chức năng này."); return; }
            SetActiveButton(button);
            if (key == "Tổng quan") { OpenChild(new FrmDashboard()); return; }
            Func<Form> factory; if (routes.TryGetValue(key, out factory)) OpenChild(factory());
        }

        private void SetActiveButton(Button button)
        {
            if (activeButton != null) { activeButton.BackColor = Color.White; activeButton.ForeColor = Color.FromArgb(107, 125, 114); activeButton.Font = new Font("Segoe UI", 9.35F); }
            activeButton = button;
            if (activeButton != null) { activeButton.BackColor = Theme.Mint; activeButton.ForeColor = Theme.Forest; activeButton.Font = new Font("Segoe UI", 9.35F); }
        }

        private void OpenChild(Form child)
        {
            while (panelContent.Controls.Count > 0)
            {
                Control control = panelContent.Controls[0]; panelContent.Controls.RemoveAt(0);
                Form old = control as Form; if (old != null) { old.Close(); old.Dispose(); } else control.Dispose();
            }
            child.TopLevel = false; child.FormBorderStyle = FormBorderStyle.None; child.Dock = DockStyle.Fill;
            panelContent.Controls.Add(child); child.Show();
            lblPage.UseMnemonic = false; lblPage.Text = "Hệ thống mua hàng   /   " + child.Text;
        }

        private int MenuWidth()
        {
            int width = panelMenu.ClientSize.Width - panelMenu.Padding.Left - panelMenu.Padding.Right - 6;
            width -= SystemInformation.VerticalScrollBarWidth;
            return Math.Max(80, width);
        }

        private void ResizeMenuItems()
        {
            int width = MenuWidth();
            foreach (Control c in panelMenu.Controls)
                if (c is Button || c is Label) { c.Width = width; c.Height = Math.Max(c.Height, TextRenderer.MeasureText(c.Text, c.Font, new Size(Math.Max(40, width-30), 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + 12); }
        }

        private Button AddMenu(string icon, string displayText, string routeKey)
        {
            Button button = new Button
            {
                Text = icon + "   " + displayText, Tag = routeKey, Width = MenuWidth(), Height = 42,
                Margin = new Padding(0, 2, 0, 2), TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 8, 0), FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(107, 125, 114), BackColor = Color.White,
                Font = new Font("Segoe UI", 9.35F), Cursor = Cursors.Hand,
                AutoEllipsis = false, UseCompatibleTextRendering = false, UseMnemonic = false
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 245, 241);
            button.FlatAppearance.MouseDownBackColor = Theme.Mint;
            UiKit.WireRounded(button, 7); button.Click += MenuClick; panelMenu.Controls.Add(button); return button;
        }

        private void AddSection(string text)
        {
            Label label = UiKit.CreateSectionLabel(text); label.Width = MenuWidth(); label.Height = 32; label.Margin = new Padding(0, 12, 0, 3); panelMenu.Controls.Add(label);
        }
        private bool IsAdmin() { return Security.HasRole("VT008"); }
        private void AddIf(string icon, string displayText, string routeKey) { if (Security.CanOpenMenu(Session.MaVaiTro, routeKey)) AddMenu(icon, displayText, routeKey); }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            if (initialized) return; initialized = true; BuildRoutes();
            lblUser.Text = Session.HoTen + Environment.NewLine + Session.TenVaiTro;
            panelMenu.SuspendLayout(); panelMenu.Controls.Clear();

            AddSection("Tổng quan");
            Button overview = AddMenu("▦", "Tổng quan", "Tổng quan");

            AddSection("Kế hoạch & nhu cầu");
            AddIf("♙", "Khách hàng", "Khách hàng");
            AddIf("▤", "Đơn hàng khách", "Đơn hàng khách");
            AddIf("◇", "Sản phẩm & BOM", "Sản phẩm & BOM");
            AddIf("☰", "Nhu cầu mua", "Nhu cầu mua");

            AddSection("Mua hàng");
            AddIf("♙", "Nhà cung cấp", "Nhà cung cấp");
            AddIf("◇", "Nguyên vật liệu", "Nguyên vật liệu");
            AddIf("✓", "Mẫu & xác nhận", "Mẫu & xác nhận");
            AddIf("₫", "Báo giá NCC", "Báo giá NCC");
            AddIf("▤", "Hợp đồng mua", "Hợp đồng mua");
            AddIf("▣", "Đơn đặt mua", "Đơn đặt mua");
            AddIf("✓", "Phê duyệt đơn", "Phê duyệt đơn");
            AddIf("◷", "Theo dõi tiến độ", "Theo dõi tiến độ");

            AddSection("Tiếp nhận & chất lượng");
            AddIf("⇩", "Giao hàng và kiểm tra chất lượng", "Giao hàng & QC");
            AddIf("▤", "Nhập kho", "Nhập kho");
            AddIf("↩", "Trả hàng & giao bù", "Trả hàng & giao bù");

            AddSection("Đối chiếu & công nợ");
            AddIf("✓", "Đối chiếu công nợ", "Đối chiếu công nợ");
            AddIf("▤", "Hóa đơn & thanh toán", "Hóa đơn & thanh toán");

            AddSection("Phân tích & báo cáo");
            AddIf("▥", "Báo cáo thống kê", "Báo cáo thống kê");

            if (IsAdmin())
            {
                AddSection("Quản trị hệ thống");
                AddMenu("♙", "Nhân viên", "Nhân viên");
                AddMenu("▣", "Tài khoản người dùng", "Tài khoản người dùng");
                AddMenu("⚙", "Phân quyền", "Phân quyền");
                AddMenu("◷", "Nhật ký hệ thống", "Nhật ký hệ thống");
            }

            AddSection("Cá nhân"); AddMenu("⌁", "Đổi mật khẩu", "Đổi mật khẩu");
            for (int i = panelMenu.Controls.Count - 1; i >= 0; i--)
            {
                if (panelMenu.Controls[i] is Label && (i == panelMenu.Controls.Count-1 || panelMenu.Controls[i+1] is Label)) { var empty = panelMenu.Controls[i]; panelMenu.Controls.RemoveAt(i); empty.Dispose(); }
            }
            ResizeMenuItems(); panelMenu.ResumeLayout(); SetActiveButton(overview); OpenChild(new FrmDashboard());
        }

        private void btnLogout_Click(object sender, EventArgs e) { Db.Log("Đăng xuất", Session.TenDangNhap, "Người dùng đăng xuất hệ thống."); Close(); }
    }
}
