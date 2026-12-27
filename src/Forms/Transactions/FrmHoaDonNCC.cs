
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.ComponentModel;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmHoaDonNCC :
        QuanLyMuaHangHollyWoodFurniture.Forms.WorkflowFormBase
    {
        private readonly CultureInfo culture =
            CultureInfo.GetCultureInfo("vi-VN");

        private readonly Font tableFont =
            new Font("Segoe UI", 9F, FontStyle.Regular);

        private readonly Font headerFont =
            new Font("Segoe UI", 9F, FontStyle.Bold);

        public FrmHoaDonNCC()
        {
            InitializeComponent();

            Configure("Hóa đơn & thanh toán", @"
SELECT
    h.MaHoaDon,
    h.SoHoaDon,
    h.KyHieu,
    n.TenNCC,
    h.NgayHoaDon,
    h.HanThanhToan,
    h.TongThanhToan,
    ISNULL(t.DaTra, 0) AS DaThanhToan,
    h.TongThanhToan - ISNULL(t.DaTra, 0) AS ConPhaiTra,
    CASE
        WHEN h.TongThanhToan = ISNULL(t.DaTra, 0)
            THEN N'Đã trả đủ'
        WHEN h.HanThanhToan < CAST(GETDATE() AS date)
            THEN N'Quá hạn'
        WHEN ISNULL(t.DaTra, 0) > 0
            THEN N'Thanh toán một phần'
        ELSE N'Chưa thanh toán'
    END AS TinhTrang
FROM HOADONNHACUNGCAP h
JOIN DOICHIEUCONGNO d
    ON d.MaDoiChieu = h.MaDoiChieu
JOIN NHACUNGCAP n
    ON n.MaNCC = d.MaNCC
OUTER APPLY
(
    SELECT SUM(SoTien) AS DaTra
    FROM THANHTOANHOADON t0
    WHERE t0.MaHoaDon = h.MaHoaDon
) t
ORDER BY h.MaHoaDon DESC",
                "GHI NHẬN THANH TOÁN");

            btnNew.Text = "GHI NHẬN HÓA ĐƠN";

            SetHint(
                "Theo dõi hóa đơn, hạn thanh toán, số đã trả " +
                "và công nợ còn lại theo nhà cung cấp.");

            lblCount.Width = 510;

            btnRefresh.Click += delegate
            {
                lblCount.Text += "  |  Cập nhật: " +
                    DateTime.Now.ToString("HH:mm:ss");
            };
        }

        protected override void LoadData()
        {
            base.LoadData();

            if (data == null || grid.Columns.Count == 0)
                return;

            grid.SuspendLayout();

            try
            {
                // Thiết lập lại giao diện riêng của form hóa đơn.
                grid.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.None;

                grid.AutoSizeRowsMode =
                    DataGridViewAutoSizeRowsMode.None;

                grid.Font = tableFont;

                grid.DefaultCellStyle.Font = tableFont;

                grid.DefaultCellStyle.Padding =
                    new Padding(2, 0, 2, 0);

                grid.DefaultCellStyle.WrapMode =
                    DataGridViewTriState.False;

                grid.DefaultCellStyle.FormatProvider = culture;

                grid.RowsDefaultCellStyle.Font = tableFont;

                grid.AlternatingRowsDefaultCellStyle.Font =
                    tableFont;

                grid.RowsDefaultCellStyle.WrapMode =
                    DataGridViewTriState.NotSet;

                grid.AlternatingRowsDefaultCellStyle.WrapMode =
                    DataGridViewTriState.NotSet;

                grid.ColumnHeadersDefaultCellStyle.Font =
                    headerFont;

                grid.ColumnHeadersDefaultCellStyle.Padding =
                    new Padding(2, 2, 2, 2);

                grid.ColumnHeadersDefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;

                grid.ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.AutoSize;

                grid.RowHeadersVisible = false;

                grid.AllowUserToResizeRows = false;

                grid.ScrollBars = ScrollBars.Both;

                // Xóa cấu hình kích thước cột cũ.
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    col.AutoSizeMode =
                        DataGridViewAutoSizeColumnMode.None;

                    col.MinimumWidth = 30;
                }

                // Cân chỉnh độ rộng và căn lề từng cột.
                SetColumn(
                    "MaHoaDon", "Mã hóa đơn",
                    68, 8F,
                    DataGridViewContentAlignment.MiddleCenter);

                SetColumn(
                    "SoHoaDon", "Số hóa đơn",
                    68, 8F,
                    DataGridViewContentAlignment.MiddleCenter);

                SetColumn(
                    "KyHieu", "Ký hiệu",
                    65, 7F,
                    DataGridViewContentAlignment.MiddleCenter);

                SetColumn(
                    "TenNCC", "Nhà cung cấp",
                    125, 19F,
                    DataGridViewContentAlignment.MiddleLeft,
                    null, true);

                SetColumn(
                    "NgayHoaDon", "Ngày hóa đơn",
                    78, 8F,
                    DataGridViewContentAlignment.MiddleCenter,
                    "dd/MM/yyyy");

                SetColumn(
                    "HanThanhToan", "Hạn thanh toán",
                    78, 8F,
                    DataGridViewContentAlignment.MiddleCenter,
                    "dd/MM/yyyy");

                SetColumn(
                    "TongThanhToan", "Tổng thanh toán (VNĐ)",
                    85, 11F,
                    DataGridViewContentAlignment.MiddleRight,
                    "N0");

                SetColumn(
                    "DaThanhToan", "Đã thanh toán (VNĐ)",
                    85, 10F,
                    DataGridViewContentAlignment.MiddleRight,
                    "N0");

                SetColumn(
                    "ConPhaiTra", "Còn phải trả (VNĐ)",
                    85, 10F,
                    DataGridViewContentAlignment.MiddleRight,
                    "N0");

                SetColumn(
                    "TinhTrang", "Tình trạng",
                    95, 11F,
                    DataGridViewContentAlignment.MiddleCenter,
                    null, true);

                // Cho các cột tự giãn theo chiều rộng bảng.
                grid.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                // Sắp xếp mã hóa đơn giảm dần.
                data.DefaultView.Sort = "MaHoaDon DESC";

                DataGridViewColumn code =
                    FindColumn("MaHoaDon");

                if (code != null)
                {
                    grid.Sort(
                        code,
                        ListSortDirection.Descending);
                }

                // Thống nhất chiều cao dòng.
                int rowHeight =
                    Math.Max(48, tableFont.Height * 3 + 6);

                grid.RowTemplate.Height = rowHeight;

                foreach (DataGridViewRow row in grid.Rows)
                {
                    row.Height = rowHeight;
                }

                // Đưa danh sách về dòng đầu tiên.
                if (grid.Rows.Count > 0)
                {
                    grid.ClearSelection();

                    if (code != null && code.Visible)
                    {
                        grid.CurrentCell =
                            grid.Rows[0].Cells[code.Index];
                    }

                    grid.Rows[0].Selected = true;

                    grid.FirstDisplayedScrollingRowIndex = 0;

                    grid.HorizontalScrollingOffset = 0;
                }
            }
            finally
            {
                grid.ResumeLayout(true);
            }
        }

        private DataGridViewColumn FindColumn(string field)
        {
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.DataPropertyName == field ||
                    col.Name == field)
                {
                    return col;
                }
            }

            return null;
        }

        private void SetColumn(
            string field,
            string header,
            int minWidth,
            float weight,
            DataGridViewContentAlignment align,
            string format = null,
            bool wrap = false)
        {
            DataGridViewColumn col = FindColumn(field);

            if (col == null)
                return;

            col.HeaderText = header;

            col.HeaderCell.Style.Font = headerFont;

            col.HeaderCell.Style.Alignment = align;

            col.HeaderCell.Style.WrapMode =
                DataGridViewTriState.True;

            col.HeaderCell.Style.Padding =
                new Padding(2, 2, 2, 2);

            col.DefaultCellStyle.Font = tableFont;

            col.DefaultCellStyle.Alignment = align;

            col.DefaultCellStyle.Padding =
                new Padding(2, 0, 2, 0);

            col.DefaultCellStyle.WrapMode = wrap
                ? DataGridViewTriState.True
                : DataGridViewTriState.False;

            col.DefaultCellStyle.FormatProvider = culture;

            if (!string.IsNullOrEmpty(format))
                col.DefaultCellStyle.Format = format;

            // Đảm bảo mã, ngày tháng và số tiền
            // không bị cắt hoặc xuống dòng.
            if (!wrap && data != null &&
                data.Columns.Contains(field))
            {
                foreach (DataRow row in data.Rows)
                {
                    if (row[field] == DBNull.Value)
                        continue;

                    string value;

                    if (format == "N0")
                    {
                        value = Convert.ToDecimal(row[field])
                            .ToString("N0", culture);
                    }
                    else if (format == "dd/MM/yyyy")
                    {
                        value = Convert.ToDateTime(row[field])
                            .ToString("dd/MM/yyyy");
                    }
                    else
                    {
                        value = Convert.ToString(row[field])
                            .Trim();
                    }

                    int requiredWidth = TextRenderer.MeasureText(
                        value,
                        tableFont,
                        Size.Empty,
                        TextFormatFlags.NoPadding |
                        TextFormatFlags.SingleLine
                    ).Width + 12;

                    minWidth = Math.Max(
                        minWidth, requiredWidth);
                }
            }

            col.MinimumWidth = minWidth;

            col.FillWeight = weight;

            // Thiết lập Fill trực tiếp cho từng cột,
            // tránh giữ chế độ kích thước cũ của lớp cha.
            col.AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            col.SortMode =
                DataGridViewColumnSortMode.Automatic;
        }

        protected override void OnNew()
        {
            if (!Security.HasRole("VT006", "VT008"))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Chỉ Kế toán hoặc Quản trị hệ thống " +
                    "được ghi nhận hóa đơn.");

                return;
            }

            using (var f = new FrmGhiNhanHoaDon())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    LoadData();
            }
        }

        protected override void OnOpen()
        {
            DataRow r = CurrentRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Chọn hóa đơn cần xem.");

                return;
            }

            using (var f = new FrmChiTietHoaDonNCC(
                r["MaHoaDon"].ToString()))
            {
                f.ShowDialog(this);
            }

            LoadData();
        }

        protected override void OnAction()
        {
            if (!Security.HasRole("VT006", "VT008"))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Chỉ Kế toán hoặc Quản trị hệ thống " +
                    "được ghi nhận thanh toán.");

                return;
            }

            DataRow r = CurrentRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Chọn hóa đơn cần thanh toán.");

                return;
            }

            if (Convert.ToDecimal(r["ConPhaiTra"]) <= 0)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Hóa đơn đã được thanh toán đủ.");

                return;
            }

            using (var f = new FrmThanhToanHoaDon(
                Convert.ToString(r["MaHoaDon"])))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    LoadData();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            tableFont.Dispose();
            headerFont.Dispose();
        }
    }
}
