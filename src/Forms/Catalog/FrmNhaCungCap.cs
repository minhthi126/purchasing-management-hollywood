
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Forms;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Catalog
{
    public partial class FrmNhaCungCap : BaseListForm
    {
        private bool adjustingLayout;
        private bool pendingRowLayout;

        public FrmNhaCungCap()
        {
            InitializeComponent();

            Configure("NHACUNGCAP", "Nhà cung cấp");

            lblSubtitle.Text =
                "Hồ sơ nhà cung cấp, thông tin liên hệ và điều khoản thanh toán mặc định.";

            grid.ColumnWidthChanged += delegate
            {
                QueueRowLayout();
            };

            grid.DataBindingComplete += delegate
            {
                QueueRowLayout();
            };

            grid.SizeChanged += delegate
            {
                QueueRowLayout();
            };
        }

        protected override string SelectSql
        {
            get
            {
                return @"SELECT
                    MaNCC,
                    TenNCC,
                    MaSoThue,
                    DiaChi,
                    DienThoai,
                    Email,
                    SoNgayThanhToanMacDinh,
                    TrangThai
                    FROM NHACUNGCAP
                    ORDER BY MaNCC ASC";
            }
        }

        protected override void LoadData()
        {
            base.LoadData();
            ApplySupplierGridLayout();
        }

        // Tính kích thước phù hợp với DPI của màn hình.
        private int ScaleSize(int value)
        {
            return (int)Math.Ceiling(
                value * grid.DeviceDpi / 96.0);
        }

        // Thiết lập riêng giao diện bảng nhà cung cấp.
        private void ApplySupplierGridLayout()
        {
            if (grid.Columns.Count == 0)
                return;

            adjustingLayout = true;
            grid.SuspendLayout();

            try
            {
                grid.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.None;

                grid.AutoSizeRowsMode =
                    DataGridViewAutoSizeRowsMode.None;

                grid.RowHeadersVisible = false;
                grid.AllowUserToResizeRows = false;
                grid.ScrollBars = ScrollBars.Both;

                grid.ColumnHeadersDefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;

                grid.ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.AutoSize;

                foreach (DataGridViewColumn col in grid.Columns)
                {
                    col.AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.None;

                    col.MinimumWidth = ScaleSize(35);
                    col.DefaultCellStyle.Padding =
                        new Padding(
                            ScaleSize(6),
                            ScaleSize(3),
                            ScaleSize(6),
                            ScaleSize(3));

                    col.HeaderCell.Style.Padding =
                        new Padding(
                            ScaleSize(6),
                            ScaleSize(5),
                            ScaleSize(6),
                            ScaleSize(5));

                    col.HeaderCell.Style.WrapMode =
                        DataGridViewTriState.True;
                }

                // Các cột có nội dung ngắn: căn giữa.
                SetFixedColumn("MaNCC", 78, true);
                SetFixedColumn("MaSoThue", 100, true);
                SetFixedColumn("DienThoai", 100, true);

                SetFixedColumn(
                    "SoNgayThanhToanMacDinh", 78, true);

                SetFixedColumn("TrangThai", 105, true);

                // Email luôn hiển thị trên một dòng.
                SetFixedColumn("Email", 200, false);

                // Tên và địa chỉ tự co giãn.
                SetFlexibleColumn("TenNCC", 150, 55);
                SetFlexibleColumn("DiaChi", 125, 45);

                grid.RowTemplate.Height = ScaleSize(36);
            }
            finally
            {
                grid.ResumeLayout();
                adjustingLayout = false;
            }

            QueueRowLayout();
        }

        // Tìm cột theo tên trường dữ liệu.
        private DataGridViewColumn FindColumn(string name)
        {
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (string.Equals(
                        col.DataPropertyName, name,
                        StringComparison.OrdinalIgnoreCase)
                    || string.Equals(
                        col.Name, name,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return col;
                }
            }

            return null;
        }

        // Cột một dòng, đủ chiều rộng theo dữ liệu thực tế.
        private void SetFixedColumn(
            string name, int minimumWidth, bool centered)
        {
            DataGridViewColumn col = FindColumn(name);

            if (col == null)
                return;

            col.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.None;

            col.DefaultCellStyle.WrapMode =
                DataGridViewTriState.False;

            DataGridViewContentAlignment alignment =
                centered
                ? DataGridViewContentAlignment.MiddleCenter
                : DataGridViewContentAlignment.MiddleLeft;

            col.DefaultCellStyle.Alignment = alignment;
            col.HeaderCell.Style.Alignment = alignment;

            int width = ScaleSize(minimumWidth);

            Font font = col.DefaultCellStyle.Font
                        ?? grid.DefaultCellStyle.Font
                        ?? grid.Font;

            // Đo toàn bộ dữ liệu để không cắt mất email,
            // số điện thoại hoặc mã số thuế.
            if (data != null && data.Columns.Contains(name))
            {
                foreach (DataRow row in data.Rows)
                {
                    string text =
                        Convert.ToString(row[name]).TrimEnd();

                    int textWidth =
                        TextRenderer.MeasureText(
                            text, font).Width;

                    int requiredWidth = textWidth
                        + col.DefaultCellStyle.Padding.Horizontal
                        + ScaleSize(8);

                    width = Math.Max(width, requiredWidth);
                }
            }

            col.MinimumWidth = width;
            col.Width = width;
        }

        // Cột văn bản dài tự tận dụng khoảng trống.
        private void SetFlexibleColumn(
            string name, int minimumWidth, float weight)
        {
            DataGridViewColumn col = FindColumn(name);

            if (col == null)
                return;

            col.MinimumWidth = ScaleSize(minimumWidth);

            col.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            col.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            col.HeaderCell.Style.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            col.FillWeight = weight;

            col.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;
        }

        // Điều chỉnh chiều cao sau khi các cột đã ổn định.
        private void QueueRowLayout()
        {
            if (adjustingLayout ||
                pendingRowLayout ||
                grid.IsDisposed ||
                !grid.IsHandleCreated)
                return;

            pendingRowLayout = true;

            grid.BeginInvoke(new Action(delegate
            {
                pendingRowLayout = false;

                if (!grid.IsDisposed && !adjustingLayout)
                    SetUniformRowHeight();
            }));
        }

        // Các dòng có chiều cao bằng nhau,
        // đủ chỗ cho tên và địa chỉ xuống dòng.
        private void SetUniformRowHeight()
        {
            if (grid.Rows.Count == 0)
                return;

            int height = ScaleSize(36);

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow || !row.Visible)
                    continue;

                int preferredHeight = row.GetPreferredHeight(
                    row.Index,
                    DataGridViewAutoSizeRowMode.AllCellsExceptHeader,
                    true);

                height = Math.Max(height, preferredHeight);
            }

            grid.SuspendLayout();

            try
            {
                grid.RowTemplate.Height = height;

                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (!row.IsNewRow && row.Visible)
                        row.Height = height;
                }
            }
            finally
            {
                grid.ResumeLayout();
            }
        }
    }
}
