using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Forms;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Catalog
{
    public partial class FrmGiaMua : BaseListForm
    {
        private bool applyingLayout;
        private bool pendingRows;
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        public FrmGiaMua()
        {
            InitializeComponent();
            Configure("BAOGIANHACUNGCAP", "Báo giá nhà cung cấp");
            lblSubtitle.Text = "Đơn giá theo nhà cung cấp và thời gian hiệu lực, dùng làm căn cứ lập đơn đặt mua.";

            grid.ColumnWidthChanged += delegate { QueueRowLayout(); };
            grid.DataBindingComplete += delegate { QueueRowLayout(); };
            grid.SizeChanged += delegate { QueueRowLayout(); };
        }

        protected override string SelectSql
        {
            get
            {
                return @"SELECT g.MaGiaMua,n.TenNCC,v.TenNVL,v.QuyCach,v.DonViTinh,
                                g.DonGia,g.NgayApDung,g.NgayKetThuc,g.GhiChu
                         FROM BAOGIANHACUNGCAP g
                         JOIN NHACUNGCAP n ON n.MaNCC=g.MaNCC
                         JOIN NGUYENVATLIEU v ON v.MaNVL=g.MaNVL
                         ORDER BY g.MaGiaMua ASC";
            }
        }

        protected override void LoadData()
        {
            base.LoadData();
            ApplyQuoteGridLayout();
        }

        private int Px(int logical)
        {
            return (int)Math.Ceiling(logical * grid.DeviceDpi / 96.0);
        }

        private DataGridViewColumn FindColumn(string name)
        {
            foreach (DataGridViewColumn col in grid.Columns)
                if (string.Equals(col.DataPropertyName, name, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(col.Name, name, StringComparison.OrdinalIgnoreCase))
                    return col;
            return null;
        }

        private void ApplyQuoteGridLayout()
        {
            if (grid.Columns.Count == 0) return;
            applyingLayout = true;
            grid.SuspendLayout();
            try
            {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                grid.RowHeadersVisible = false;
                grid.AllowUserToResizeRows = false;
                grid.ScrollBars = ScrollBars.Both;
                grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;

                foreach (DataGridViewColumn col in grid.Columns)
                {
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    col.MinimumWidth = Px(30);
                    col.DefaultCellStyle.Padding = new Padding(Px(4), Px(3), Px(4), Px(3));
                    col.HeaderCell.Style.Padding = new Padding(Px(4), Px(4), Px(4), Px(4));
                    col.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                }

                var center = DataGridViewContentAlignment.MiddleCenter;
                var right = DataGridViewContentAlignment.MiddleRight;

                SetFixed("MaGiaMua", "Mã báo\ngiá", 70, center, null);
                SetFixed("DonViTinh", "Đơn vị\ntính", 58, center, null);
                SetFixed("DonGia", "Đơn giá\n(VNĐ)", 90, right, "N0");
                SetFixed("NgayApDung", "Ngày áp\ndụng", 86, center, "dd/MM/yyyy");
                SetFixed("NgayKetThuc", "Ngày kết\nthúc", 86, center, "dd/MM/yyyy");

                SetFlexible("TenNCC", "Nhà cung cấp", 122, 30);
                SetFlexible("TenNVL", "Nguyên vật liệu", 115, 26);
                SetFlexible("QuyCach", "Quy cách", 105, 20);
                SetFlexible("GhiChu", "Ghi chú", 90, 24);

                grid.RowTemplate.Height = Px(32);
                grid.HorizontalScrollingOffset = 0;
            }
            finally
            {
                grid.ResumeLayout(true);
                applyingLayout = false;
            }
            QueueRowLayout();
        }

        private void SetFixed(string name, string header, int min,
            DataGridViewContentAlignment alignment, string format)
        {
            DataGridViewColumn col = FindColumn(name);
            if (col == null) return;
            col.HeaderText = header;
            col.DefaultCellStyle.Alignment = alignment;
            col.HeaderCell.Style.Alignment = alignment;
            col.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            col.DefaultCellStyle.FormatProvider = Vi;
            if (format != null) col.DefaultCellStyle.Format = format;

            int width = Px(min);
            Font font = col.DefaultCellStyle.Font ?? grid.DefaultCellStyle.Font ?? grid.Font;
            Font headerFont = col.HeaderCell.InheritedStyle.Font ?? grid.Font;
            foreach (string line in header.Split('\n'))
                width = Math.Max(width, TextRenderer.MeasureText(line, headerFont).Width
                    + col.HeaderCell.Style.Padding.Horizontal + Px(13));

            if (data != null && data.Columns.Contains(name))
            {
                foreach (DataRow row in data.Rows)
                {
                    if (row[name] == DBNull.Value) continue;
                    string text;
                    if (format != null && row[name] is IFormattable)
                        text = ((IFormattable)row[name]).ToString(format, Vi);
                    else text = Convert.ToString(row[name]).Trim();
                    width = Math.Max(width, TextRenderer.MeasureText(text, font).Width
                        + col.DefaultCellStyle.Padding.Horizontal + Px(5));
                }
            }
            if (format == "dd/MM/yyyy")
                width = Math.Max(width, TextRenderer.MeasureText("00/00/0000", font).Width
                    + col.DefaultCellStyle.Padding.Horizontal + Px(5));
            col.MinimumWidth = width;
            col.Width = width;
        }

        private void SetFlexible(string name, string header, int min, float weight)
        {
            DataGridViewColumn col = FindColumn(name);
            if (col == null) return;
            col.HeaderText = header;
            col.MinimumWidth = Px(min);
            col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            col.FillWeight = weight;
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private void QueueRowLayout()
        {
            if (applyingLayout || pendingRows || grid.IsDisposed ||
                grid.Disposing || !grid.IsHandleCreated) return;
            pendingRows = true;
            grid.BeginInvoke(new Action(delegate
            {
                pendingRows = false;
                if (!grid.IsDisposed && !grid.Disposing && !applyingLayout)
                    SetUniformRowHeight();
            }));
        }

        private void SetUniformRowHeight()
        {
            int height = Px(32);
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow || !row.Visible) continue;
                height = Math.Max(height, row.GetPreferredHeight(row.Index,
                    DataGridViewAutoSizeRowMode.AllCellsExceptHeader, true));
            }
            grid.SuspendLayout();
            try
            {
                grid.RowTemplate.Height = height;
                foreach (DataGridViewRow row in grid.Rows)
                    if (!row.IsNewRow && row.Visible && row.Height != height)
                        row.Height = height;
            }
            finally { grid.ResumeLayout(); }
        }
    }
}
