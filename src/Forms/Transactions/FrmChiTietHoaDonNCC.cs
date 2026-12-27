
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.Forms;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmChiTietHoaDonNCC : Form
    {
        private string maHoaDon;
        private DataTable lineData;
        private DataTable paymentData;

        private readonly CultureInfo culture =
            CultureInfo.GetCultureInfo("vi-VN");

        public FrmChiTietHoaDonNCC()
        {
            InitializeComponent();
            ApplyStyle();
        }

        public FrmChiTietHoaDonNCC(string id) : this()
        {
            maHoaDon = id;
        }

        private void ApplyStyle()
        {
            StyleGrid(gridLines);
            StyleGrid(gridPayments);

            AddColumn(gridLines, "VatTu",
                "Nguyên vật liệu", 210);

            AddColumn(gridLines, "SoLuongNCC",
                "Số lượng", 95, "#,0.####", true);

            AddColumn(gridLines, "DonGiaNCC",
                "Đơn giá (VNĐ)", 125, "N0", true);

            AddColumn(gridLines, "ThanhTienNCC",
                "Thành tiền (VNĐ)", 145, "N0", true);

            AddColumn(gridLines, "KetQuaDoiChieu",
                "Kết quả", 125);

            AddColumn(gridLines, "NoiDungXuLy",
                "Nội dung xử lý", 220, null, false, true);

            AddColumn(gridPayments, "SoChungTu",
                "Số chứng từ", 135);

            AddColumn(gridPayments, "NgayThanhToan",
                "Ngày thanh toán", 125, "dd/MM/yyyy");

            AddColumn(gridPayments, "SoTien",
                "Số tiền (VNĐ)", 150, "N0", true);

            AddColumn(gridPayments, "HinhThuc",
                "Hình thức", 130);

            AddColumn(gridPayments, "NguoiLap",
                "Người lập", 170);

            AddColumn(gridPayments, "GhiChu",
                "Ghi chú", 220, null, false, true);

            gridLines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridLines.CellFormatting += GridLines_CellFormatting;
        }

        private void StyleGrid(DataGridView g)
        {
            g.Dock = DockStyle.Fill;
            g.AutoGenerateColumns = false;
            g.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None;

            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Color.FromArgb(224, 231, 226);

            g.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            g.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            g.EnableHeadersVisualStyles = false;

            g.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(245, 248, 245);

            g.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(24, 69, 55);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor =
    Color.FromArgb(245, 248, 245);

            g.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.FromArgb(24, 69, 55);

            g.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI Semibold", 10F);

            g.ColumnHeadersDefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            g.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            g.DefaultCellStyle.BackColor = Color.White;

            g.DefaultCellStyle.ForeColor =
                Color.FromArgb(32, 65, 54);

            g.DefaultCellStyle.Font =
                new Font("Segoe UI", 10F);

            g.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(226, 239, 231);

            g.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(24, 69, 55);

            g.DefaultCellStyle.Padding = new Padding(5);

            g.DefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            g.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(250, 252, 250);

            g.RowTemplate.Height = 34;

            g.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            g.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            g.RowHeadersVisible = false;
            g.MultiSelect = false;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;

            g.ScrollBars = ScrollBars.Both;
        }

        private void AddColumn(
            DataGridView g,
            string field,
            string header,
            int width,
            string format = null,
            bool numeric = false,
            bool fill = false)
        {
            var col = new DataGridViewTextBoxColumn();

            col.Name = field;
            col.DataPropertyName = field;
            col.HeaderText = header;

            col.Width = width;
            col.MinimumWidth = Math.Max(75, (int)(width * 0.65f));
            col.FillWeight = width;
            col.ReadOnly = true;

            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            col.DefaultCellStyle.FormatProvider = culture;

            bool center = field == "SoChungTu" || field == "NgayThanhToan"
                || field == "KetQuaDoiChieu" || field == "HinhThuc" || field == "SoLuongNCC";
            var align = center ? DataGridViewContentAlignment.MiddleCenter :
                numeric ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft;
            col.DefaultCellStyle.Alignment = align;
            col.HeaderCell.Style.Alignment = align;
            col.DefaultCellStyle.WrapMode = (numeric || field == "NgayThanhToan" || field == "SoChungTu")
                ? DataGridViewTriState.False : DataGridViewTriState.True;

            if (!string.IsNullOrEmpty(format))
                col.DefaultCellStyle.Format = format;

            g.Columns.Add(col);
        }

        private void GridLines_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (gridLines.Columns[e.ColumnIndex].Name
                != "KetQuaDoiChieu")
                return;

            string value = Convert.ToString(e.Value);

            if (value == "Khớp")
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(36, 120, 72);
            }
            else if (value == "Chênh lệch")
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(190, 65, 55);
            }
            else
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(180, 115, 25);
            }

            e.CellStyle.SelectionForeColor =
                e.CellStyle.ForeColor;
        }

        private void FrmChiTietHoaDonNCC_Shown(
            object sender, EventArgs e)
        {
            btnPrint.Enabled = false;

            if (string.IsNullOrWhiteSpace(maHoaDon))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Chưa xác định được hóa đơn cần xem.",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }

            lblTitle.Text =
                "Hóa đơn nhà cung cấp · " + maHoaDon;

            try
            {
                DataTable dt = Db.Query(@"
SELECT
    h.MaHoaDon,
    h.SoHoaDon,
    h.KyHieu,
    h.NgayHoaDon,
    h.TienTruocThue,
    h.TienThue,
    h.TongThanhToan,
    h.SoNgayThanhToan,
    h.HanThanhToan,
    d.MaDoiChieu,
    d.TuNgay,
    d.DenNgay,
    d.NgayHoanTatChot,
    n.TenNCC,
    ISNULL((
        SELECT SUM(t.SoTien)
        FROM THANHTOANHOADON t
        WHERE t.MaHoaDon = h.MaHoaDon
    ), 0) AS DaThanhToan
FROM HOADONNHACUNGCAP h
JOIN DOICHIEUCONGNO d
    ON d.MaDoiChieu = h.MaDoiChieu
JOIN NHACUNGCAP n
    ON n.MaNCC = d.MaNCC
WHERE h.MaHoaDon = @m",
                    new SqlParameter("@m", maHoaDon));

                if (dt.Rows.Count == 0)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Không tìm thấy hóa đơn " + maHoaDon + ".",
                        "Không tìm thấy dữ liệu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();
                    return;
                }

                DataRow r = dt.Rows[0];

                decimal total =
                    Convert.ToDecimal(r["TongThanhToan"]);

                decimal paid =
                    Convert.ToDecimal(r["DaThanhToan"]);

                decimal remaining = total - paid;

                DateTime due =
                    Convert.ToDateTime(r["HanThanhToan"]);

                int days =
                    Convert.ToInt32(r["SoNgayThanhToan"]);

                string status;

                if (remaining <= 0)
                    status = "Đã trả đủ";
                else if (due.Date < DateTime.Today)
                    status = "Quá hạn";
                else if (paid > 0)
                    status = "Thanh toán một phần";
                else
                    status = "Chưa thanh toán";

                lblSub.Text =
                    "Số hóa đơn: " +
                    Convert.ToString(r["SoHoaDon"]) +
                    "   |   Ký hiệu: " +
                    Convert.ToString(r["KyHieu"]) +
                    "   |   " + status;

                lblSupplier.Text =
                    "Nhà cung cấp\n" +
                    Convert.ToString(r["TenNCC"]);

                lblRecon.Text =
                    "Kỳ đối chiếu\n" +
                    Convert.ToString(r["MaDoiChieu"]) + "\n" +
                    Convert.ToDateTime(r["TuNgay"])
                        .ToString("dd/MM/yyyy") +
                    " – " +
                    Convert.ToDateTime(r["DenNgay"])
                        .ToString("dd/MM/yyyy");

                lblInvoiceDate.Text =
                    "Ngày hóa đơn\n" +
                    Convert.ToDateTime(r["NgayHoaDon"])
                        .ToString("dd/MM/yyyy");

                lblDue.Text =
                    "Hạn thanh toán\n" +
                    due.ToString("dd/MM/yyyy") +
                    " (" + days + " ngày)";

                lblBeforeTax.Text =
                    "Tiền trước thuế\n" +
                    CurrencyFormat.Vnd(r["TienTruocThue"]);

                lblTax.Text =
                    "Tiền thuế\n" +
                    CurrencyFormat.Vnd(r["TienThue"]);

                lblTotal.Text =
                    "Tổng thanh toán\n" +
                    CurrencyFormat.Vnd(total);

                lblPaid.Text =
                    "Đã thanh toán\n" +
                    CurrencyFormat.Vnd(paid);

                lblRemaining.Text =
                    "Còn phải trả\n" +
                    CurrencyFormat.Vnd(remaining);

                lineData = Db.Query(@"
SELECT
    ISNULL(v.TenNVL, c.DienGiaiNCC) AS VatTu,
    c.SoLuongNCC,
    c.DonGiaNCC,
    c.ThanhTienNCC,
    c.KetQuaDoiChieu,
    c.NoiDungXuLy
FROM CHITIETDOICHIEUCONGNO c
LEFT JOIN VW_PHIEUNHAPDOICHIEU dp
    ON dp.MaDongDoiChieu = c.MaDongDoiChieu
LEFT JOIN NGUYENVATLIEU v
    ON v.MaNVL = dp.MaNVL
WHERE c.MaDoiChieu = @d
GROUP BY
    v.TenNVL,
    c.DienGiaiNCC,
    c.SoLuongNCC,
    c.DonGiaNCC,
    c.ThanhTienNCC,
    c.KetQuaDoiChieu,
    c.NoiDungXuLy,
    c.MaDongDoiChieu
ORDER BY c.MaDongDoiChieu",
                    new SqlParameter("@d", r["MaDoiChieu"]));

                gridLines.DataSource = lineData;

                lblLines.Text =
                    "Chi tiết vật tư theo kỳ đối chiếu · " +
                    lineData.Rows.Count + " dòng";

                paymentData = Db.Query(@"
SELECT
    t.SoChungTu,
    t.NgayThanhToan,
    t.SoTien,
    t.HinhThuc,
    nv.HoTen AS NguoiLap,
    t.GhiChu
FROM THANHTOANHOADON t
JOIN NHANVIEN nv
    ON nv.MaNV = t.MaNV
WHERE t.MaHoaDon = @m
ORDER BY t.MaThanhToan DESC",
                    new SqlParameter("@m", maHoaDon));

                gridPayments.DataSource = paymentData;

                lblPayments.Text =
                    paymentData.Rows.Count == 0
                    ? "Chưa phát sinh thanh toán."
                    : "Lịch sử thanh toán · " +
                      paymentData.Rows.Count + " chứng từ";

                btnPrint.Enabled = lineData.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                lblSub.Text =
                    "Không tải được đầy đủ dữ liệu hóa đơn.";

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Không thể tải hồ sơ hóa đơn " +
                    maHoaDon +
                    ".\n\nVui lòng kiểm tra dữ liệu và kết nối hệ thống.",
                    "Không tải được chi tiết hóa đơn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(
            object sender, EventArgs e)
        {
            Close();
        }

        private void btnPrint_Click(
            object sender, EventArgs e)
        {
            FrmBaoCaoPreview.ShowGrid(
                this,
                lblTitle.Text,
                gridLines,
                string.Join(" | ", new[]
                {
                    lblSub.Text,
                    lblSupplier.Text,
                    lblRecon.Text,
                    lblInvoiceDate.Text,
                    lblDue.Text,
                    lblBeforeTax.Text,
                    lblTax.Text,
                    lblTotal.Text,
                    lblPaid.Text,
                    lblRemaining.Text
                }).Replace("\n", ": "));
        }
    }
}
