
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Forms;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Catalog
{
    public partial class FrmNguyenVatLieu : BaseListForm
    {
        private bool adjustingLayout;
        private bool pendingRowLayout;

        public FrmNguyenVatLieu()
        {
            InitializeComponent();

            Configure("NGUYENVATLIEU", "Nguyên vật liệu");

            lblSubtitle.Text = "";
            lblSubtitle.Visible = false;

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
                            v.MaNVL,
                            v.TenNVL,
                            v.QuyCach,
                            v.NhomVatTu,
                            v.DonViTinh,
                            CASE
                                WHEN v.YeuCauXacNhanMau = 1
                                THEN N'Cần xác nhận mẫu'
                                ELSE N'Mua thông thường'
                            END AS YeuCauMau,
                            v.TrangThai
                         FROM NGUYENVATLIEU v
                         ORDER BY v.MaNVL ASC";
            }
        }

        protected override void LoadData()
        {
            base.LoadData();
            ApplyMaterialGridLayout();
        }

        // Điều chỉnh kích thước theo DPI màn hình.
        private int ScaleSize(int value)
        {
            return (int)Math.Ceiling(
                value * grid.DeviceDpi / 96.0);
        }

        // Thiết lập riêng giao diện nguyên vật liệu.
        private void ApplyMaterialGridLayout()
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
                            ScaleSize(5),
                            ScaleSize(3),
                            ScaleSize(5),
                            ScaleSize(3));

                    col.HeaderCell.Style.Padding =
                        new Padding(
                            ScaleSize(5),
                            ScaleSize(5),
                            ScaleSize(5),
                            ScaleSize(5));

                    col.HeaderCell.Style.WrapMode =
                        DataGridViewTriState.True;
                }

                // Các cột có chiều rộng vừa đủ nội dung.
                SetFixedColumn(
                    "MaNVL", "Mã nguyên\nvật liệu", 100, true);

                SetFixedColumn(
                    "NhomVatTu", "Nhóm vật tư", 105, false);

                SetFixedColumn(
                    "DonViTinh", "Đơn vị\ntính", 75, true);

                SetFixedColumn(
                    "YeuCauMau", "Yêu cầu mẫu", 140, true);

                SetFixedColumn(
                    "TrangThai", "Trạng thái", 115, true);

                // Tên và quy cách tự co giãn.
                SetFlexibleColumn(
                    "TenNVL", "Nguyên vật liệu", 150, 55);

                SetFlexibleColumn(
                    "QuyCach", "Quy cách", 140, 45);

                grid.RowTemplate.Height = ScaleSize(34);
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
                        col.DataPropertyName,
                        name,
                        StringComparison.OrdinalIgnoreCase)
                    || string.Equals(
                        col.Name,
                        name,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return col;
                }
            }

            return null;
        }

        // Các cột hiển thị nội dung trên một dòng.
        private void SetFixedColumn(
            string name,
            string header,
            int minimumWidth,
            bool centered)
        {
            DataGridViewColumn col = FindColumn(name);

            if (col == null)
                return;

            col.HeaderText = header;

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

            Font headerFont = col.HeaderCell.InheritedStyle.Font
                              ?? grid.Font;

            // Đảm bảo tiêu đề không bị cắt chữ.
            foreach (string line in header.Split('\n'))
            {
                int headerWidth =
                    TextRenderer.MeasureText(
                        line, headerFont).Width
                    + col.HeaderCell.Style.Padding.Horizontal
                    + ScaleSize(18);

                width = Math.Max(width, headerWidth);
            }

            // Đo chiều rộng theo dữ liệu thực tế.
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
                        + ScaleSize(6);

                    width = Math.Max(width, requiredWidth);
                }
            }

            col.MinimumWidth = width;
            col.Width = width;
        }

        // Các cột có nội dung dài tự co giãn.
        private void SetFlexibleColumn(
            string name,
            string header,
            int minimumWidth,
            float weight)
        {
            DataGridViewColumn col = FindColumn(name);

            if (col == null)
                return;

            col.HeaderText = header;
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

        // Cập nhật chiều cao khi thay đổi kích thước bảng.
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

        // Đảm bảo các dòng có chiều cao đồng đều.
        private void SetUniformRowHeight()
        {
            if (grid.Rows.Count == 0)
                return;

            int height = ScaleSize(34);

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
