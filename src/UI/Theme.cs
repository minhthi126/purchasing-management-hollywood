using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyMuaHangHollyWoodFurniture.UI
{
    /// <summary>
    /// Design system dùng chung cho toàn bộ hệ thống Holly Wood.
    /// Màu sắc và khoảng cách được đối chiếu từ bản web demo.
    /// </summary>
    public static class Theme
    {
        public static readonly Color Forest = Color.FromArgb(23, 76, 60);      // #174C3C
        public static readonly Color Forest2 = Color.FromArgb(35, 100, 77);    // #23644D
        public static readonly Color Leaf = Forest2;
        public static readonly Color Accent = Color.FromArgb(75, 126, 93);
        public static readonly Color Mint = Color.FromArgb(233, 242, 236);      // #E9F2EC
        public static readonly Color Canvas = Color.FromArgb(245, 247, 243);    // #F5F7F3
        public static readonly Color Border = Color.FromArgb(230, 235, 230);    // #E6EBE6
        public static readonly Color Ink = Color.FromArgb(32, 55, 47);          // #20372F
        public static readonly Color Muted = Color.FromArgb(122, 135, 128);     // #7A8780
        public static readonly Color Soft = Color.FromArgb(250, 251, 248);
        public static readonly Color Amber = Color.FromArgb(166, 107, 21);
        public static readonly Color AmberBg = Color.FromArgb(255, 242, 217);
        public static readonly Color Red = Color.FromArgb(188, 81, 73);
        public static readonly Color RedBg = Color.FromArgb(252, 236, 231);
        public static readonly Color Blue = Color.FromArgb(69, 121, 138);
        public static readonly Color BlueBg = Color.FromArgb(237, 243, 245);

        public static readonly Font Font = new Font("Segoe UI", 9.25F);
        public static readonly Font Title = new Font("Segoe UI Semibold", 18F);
        public static readonly Font PageTitle = new Font("Segoe UI Semibold", 20F);
        public static readonly Font SubTitle = new Font("Segoe UI Semibold", 11F);
        public static readonly Font Section = new Font("Segoe UI Semibold", 8.2F);

        public static void Apply(Form f)
        {
            f.Font = Font;
            f.BackColor = Canvas;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.AutoScaleMode = AutoScaleMode.Dpi;
        }

        // ==========================================
        // ĐỊNH DẠNG TAB DÙNG CHUNG TOÀN HỆ THỐNG
        // ==========================================

        public static void StyleTabs(TabControl tabs)
        {
            if (tabs == null) return;

            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabs.SizeMode = TabSizeMode.Normal;

            tabs.Padding = new Point(22, 8);
            tabs.ItemSize = new Size(150, 38);

            tabs.Font = new Font(
                "Segoe UI", 10F, FontStyle.Regular);

            tabs.DrawItem -= Tabs_DrawItem;
            tabs.DrawItem += Tabs_DrawItem;

            tabs.SelectedIndexChanged -= Tabs_SelectedIndexChanged;
            tabs.SelectedIndexChanged += Tabs_SelectedIndexChanged;

            tabs.Invalidate();
        }

        private static void Tabs_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            TabControl tabs = sender as TabControl;

            if (tabs != null)
                tabs.Invalidate();
        }

        private static void Tabs_DrawItem(
            object sender, DrawItemEventArgs e)
        {
            TabControl tabs = sender as TabControl;

            if (tabs == null ||
                e.Index < 0 ||
                e.Index >= tabs.TabCount)
                return;

            bool selected =
                tabs.SelectedIndex == e.Index;

            Rectangle rect = tabs.GetTabRect(e.Index);

            // Tạo khoảng cách giữa các tab.
            rect.Inflate(-3, -3);

            if (rect.Width <= 0 || rect.Height <= 0)
                return;

            Color backColor = selected
                ? Color.FromArgb(23, 76, 60)
                : Color.FromArgb(229, 237, 231);

            Color textColor = selected
                ? Color.White
                : Color.FromArgb(23, 76, 60);

            Color borderColor = selected
                ? Color.FromArgb(23, 76, 60)
                : Color.FromArgb(209, 221, 213);

            using (SolidBrush brush =
                new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(brush, rect);
            }

            using (Pen pen = new Pen(borderColor))
            {
                e.Graphics.DrawRectangle(
                    pen,
                    rect.X,
                    rect.Y,
                    rect.Width - 1,
                    rect.Height - 1);
            }

            TextRenderer.DrawText(
                e.Graphics,
                tabs.TabPages[e.Index].Text,
                tabs.Font,
                rect,
                textColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis);
        }

        // Tự động tìm và định dạng tất cả TabControl
        // nằm bên trong một form hoặc panel.

        public static void StyleAllTabs(Control parent)
        {
            if (parent == null) return;

            foreach (Control child in parent.Controls)
            {
                TabControl tabs = child as TabControl;

                if (tabs != null)
                    StyleTabs(tabs);

                if (child.HasChildren)
                    StyleAllTabs(child);
            }
        }


        // Tính theo font và DPI thực tế thay vì đặt hai dòng tại tọa độ cố định.
        public static void LayoutPageHeading(Panel host, Label title, Label subtitle)
        {
            bool arranging = false;
            Action arrange = delegate
            {
                if (arranging) return;
                arranging = true;
                try
                {
                    int left = host.Padding.Left;
                    int top = host.Padding.Top;
                    int available = Math.Max(80, host.ClientSize.Width - host.Padding.Horizontal);
                    title.MaximumSize = new Size(available, 0);
                    subtitle.MaximumSize = new Size(available, 0);
                    title.Location = new Point(left, top);
                    subtitle.Location = new Point(left, title.Bottom + 6);
                    int needed = subtitle.Bottom + Math.Max(12, host.Padding.Bottom);
                    if (host.Height != needed) host.Height = needed;
                }
                finally { arranging = false; }
            };
            host.SizeChanged += delegate { arrange(); };
            title.SizeChanged += delegate { arrange(); };
            subtitle.SizeChanged += delegate { arrange(); };
            arrange();
        }

        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.RowHeadersVisible = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            g.AllowUserToResizeRows = false;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Soft;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(136, 148, 138);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Soft;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(136, 148, 138);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 8.7F);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 2, 5, 2);
            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 9.1F);
            g.DefaultCellStyle.ForeColor = Color.FromArgb(83, 103, 89);
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.SelectionBackColor = Mint;
            g.DefaultCellStyle.SelectionForeColor = Forest;
            g.DefaultCellStyle.Padding = new Padding(5, 2, 5, 2);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            g.GridColor = Color.FromArgb(224, 230, 224);
            g.RowTemplate.Height = 32;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect = false;
            g.ShowCellToolTips = true;
            g.DataBindingComplete -= Grid_BindingComplete;
            g.DataBindingComplete += Grid_BindingComplete;
            g.CellFormatting -= Grid_CellFormatting;
            g.CellFormatting += Grid_CellFormatting;
        }

        private static void Grid_BindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // Formatting once after binding (not on each paint or scroll).
            if (e.ListChangedType == System.ComponentModel.ListChangedType.Reset ||
                e.ListChangedType == System.ComponentModel.ListChangedType.PropertyDescriptorAdded)
                GridPresentation.Apply((DataGridView)sender);
        }

        private static void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView g = sender as DataGridView;
            if (g == null || e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string column = g.Columns[e.ColumnIndex].DataPropertyName;
            if (string.IsNullOrEmpty(column)) column = g.Columns[e.ColumnIndex].Name;
            if (string.IsNullOrEmpty(column)) return;

            if (column.Equals("BoPhan",StringComparison.OrdinalIgnoreCase) && Convert.ToString(e.Value)=="QC") { e.Value="Kiểm soát chất lượng"; e.FormattingApplied=true; }
            if (column.Equals("ChucVu",StringComparison.OrdinalIgnoreCase) && Convert.ToString(e.Value)=="Nhân viên QC") { e.Value="Nhân viên kiểm soát chất lượng"; e.FormattingApplied=true; }
            if (column.IndexOf("TrangThai", StringComparison.OrdinalIgnoreCase) >= 0 ||
                column.IndexOf("KetQua", StringComparison.OrdinalIgnoreCase) >= 0 ||
                column.Equals("Trạng thái", StringComparison.OrdinalIgnoreCase) ||
                column.IndexOf("TinhTrang", StringComparison.OrdinalIgnoreCase) >= 0 ||
                column.IndexOf("Tình trạng", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                string s = (Convert.ToString(e.Value) ?? string.Empty).Trim().ToLowerInvariant();
                Color fore = Muted;
                if (s.Contains("từ chối") || s.Contains("không đạt") || s.Contains("quá hạn") || s.Contains("chênh") || s.Contains("không khớp"))
                    fore = Red;
                else if (s.Contains("ngừng") || s.Contains("không hoạt động") || s.Contains("nháp") || s.Contains("khóa"))
                    fore = Muted;
                else if (s.Contains("chờ") || s.Contains("trình") || s.Contains("chưa"))
                    fore = Amber;
                else if (s == "đang giao dịch" || s == "đang sử dụng" || s == "đang hợp tác" ||
                         s == "đang hoạt động" || s == "đang áp dụng" || s == "đã tính nhu cầu" ||
                         s == "đã xác nhận" || s == "đã thanh toán đủ" || s == "đã trả đủ")
                    fore = Color.FromArgb(58, 115, 66);
                else if (s.Contains("đang") || s.Contains("một phần"))
                    fore = Blue;
                else if (s.Contains("đạt") || s.Contains("hoàn") || s.Contains("duyệt") ||
                         s.Contains("hoạt động") || s.Contains("đã gửi") || s.Contains("khớp") || s.Contains("đã chốt"))
                    fore = Color.FromArgb(58, 115, 66);

                // Chỉ đổi màu chữ. Giữ nền và nền chọn dòng của DataGridView
                // để đường kẻ ngang và hiệu ứng chọn dòng đồng nhất với các cột khác.
                e.CellStyle.ForeColor = fore;
                e.CellStyle.SelectionForeColor = fore;
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        public static void StylePrimary(Button b)
        {
            b.UseMnemonic = false;
            b.BackColor = Forest;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Forest2;
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(18, 62, 49);
            b.Cursor = Cursors.Hand;
            b.Font = new Font("Segoe UI Semibold", 9F);
            UiKit.WireRounded(b, 7);
        }

        public static void StyleSecondary(Button b)
        {
            b.UseMnemonic = false;
            b.BackColor = Color.White;
            b.ForeColor = Color.FromArgb(82, 104, 90);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = Border;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 245, 241);
            b.FlatAppearance.MouseDownBackColor = Mint;
            b.Cursor = Cursors.Hand;
            b.Font = new Font("Segoe UI Semibold", 9F);
            UiKit.WireRounded(b, 7);
        }

        public static Panel Card()
        {
            Panel p = new Panel
            {
                BackColor = Color.White,
                Padding = new Padding(18),
                Margin = new Padding(8)
            };
            UiKit.WireRounded(p, 9);
            return p;
        }
    }
}
