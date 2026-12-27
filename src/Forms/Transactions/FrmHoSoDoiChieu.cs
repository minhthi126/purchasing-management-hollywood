using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public class FrmHoSoDoiChieu : Form
    {
        readonly string _ma;
        readonly Label lblHeader = new Label();
        readonly Label lblInfo = new Label();
        readonly DataGridView grid = new DataGridView();
        readonly Button btnEdit = new Button();
        readonly Button btnRefresh = new Button();
        bool _daChot;

        public FrmHoSoDoiChieu(string ma)
        {
            _ma = ma.Trim();
            var root = DoiChieuUi.Khung(this, "Hồ sơ đối chiếu công nợ", 1250, 760, false);
            lblHeader.AutoSize = true;
            lblHeader.Font = Theme.PageTitle;
            lblHeader.ForeColor = Theme.Ink;
            lblHeader.Margin = new Padding(0, 0, 0, 12);
            root.Controls.Add(lblHeader, 0, 0);
            lblInfo.AutoSize = true;
            lblInfo.Dock = DockStyle.Top;
            lblInfo.BackColor = Color.White;
            lblInfo.ForeColor = Theme.Ink;
            lblInfo.Padding = new Padding(14);
            lblInfo.Margin = new Padding(0, 0, 0, 10);
            root.Controls.Add(lblInfo, 0, 1);
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                BackColor = Color.White,
                Padding = new Padding(8)
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            btnEdit.Text = "CẬP NHẬT";
            btnEdit.AutoSize = true;
            btnEdit.MinimumSize = new Size(180, 38);
            Theme.StylePrimary(btnEdit);
            btnEdit.Click += (s, e) => EditLine();
            btnRefresh.Text = "Làm mới";
            btnRefresh.AutoSize = true;
            btnRefresh.MinimumSize = new Size(100, 38);
            Theme.StyleSecondary(btnRefresh);
            btnRefresh.Click += (s, e) => LoadData();
            var btnPrint = DoiChieuUi.Nut("In", false);
            btnPrint.Click += (s, e) => FrmBaoCaoPreview.ShowGrid(this, lblHeader.Text, grid, lblInfo.Text);
            var tools = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = false,
                Margin = new Padding(0, 0, 0, 8)
            };
            tools.Controls.AddRange(new Control[] { btnEdit, btnRefresh, btnPrint });
            panel.Controls.Add(tools, 0, 0);
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            Theme.StyleGrid(grid);
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditLine(); };
            grid.DataBindingComplete += delegate { DinhDangBang(); };
            panel.Controls.Add(grid, 0, 1);
            root.Controls.Add(panel, 0, 2);
            Load += (s, e) => LoadData();
        }

        private void DinhDangBang()
        {
            if (grid.Columns.Contains("MaDongDoiChieu")) grid.Columns["MaDongDoiChieu"].Visible = false;
            DoiChieuUi.Bang(grid,
                "PO|Mã đơn đặt mua|85|C", "VatTu|Nguyên vật liệu|150|L",
                "SLNoiBo|SL nội bộ|65|C", "GiaPO|Đơn giá nội bộ|95|R",
                "ThanhTienNoiBo|Thành tiền nội bộ|115|R", "SLNCC|SL NCC|65|C",
                "GiaNCC|Đơn giá NCC|95|R", "ThanhTienNCC|Thành tiền NCC|115|R",
                "ChenhLechSL|Chênh lệch SL|65|C", "ChenhLechGia|Chênh lệch đơn giá|95|R",
                "ChenhLechTien|Chênh lệch tiền|105|R", "KetQuaDoiChieu|Kết quả|85|C",
                "NoiDungXuLy|Nội dung xử lý|150|L");
        }

        void LoadData()
        {
            try
            {
                var h = Db.Query(@"SELECT d.MaDoiChieu,n.TenNCC,d.TuNgay,d.DenNgay,d.TrangThai,d.NgayThuMuaXacNhan,d.NgayHoanTatChot,
                    SUM(CASE WHEN c.KetQuaDoiChieu=N'Khớp' THEN 1 ELSE 0 END) DongKhop, COUNT(c.MaDongDoiChieu) TongDong,
                    SUM(ISNULL(c.ThanhTienNCC,0)) TongGiaTri
                    FROM DOICHIEUCONGNO d JOIN NHACUNGCAP n ON n.MaNCC=d.MaNCC
                    LEFT JOIN CHITIETDOICHIEUCONGNO c ON c.MaDoiChieu=d.MaDoiChieu WHERE d.MaDoiChieu=@m
                    GROUP BY d.MaDoiChieu,n.TenNCC,d.TuNgay,d.DenNgay,d.TrangThai,d.NgayThuMuaXacNhan,d.NgayHoanTatChot", new SqlParameter("@m", _ma));
                if (h.Rows.Count == 0) return;
                var r = h.Rows[0];
                lblHeader.Text = "Đối chiếu công nợ - " + _ma;
                lblInfo.Text = string.Format("Nhà cung cấp: {0}\nKỳ đối chiếu: {1:dd/MM/yyyy} - {2:dd/MM/yyyy}    |    Trạng thái: {3}    |    Dòng khớp: {4}/{5}",
                    r["TenNCC"], r["TuNgay"], r["DenNgay"],
                    TrangThaiHienThi(Convert.ToString(r["TrangThai"])), r["DongKhop"], r["TongDong"]);
                var st = Convert.ToString(r["TrangThai"]);
                _daChot = string.Equals(st, "Đã chốt", StringComparison.OrdinalIgnoreCase) || string.Equals(st, "Đã hoàn tất chốt", StringComparison.OrdinalIgnoreCase);
                _daChot = _daChot || r["NgayThuMuaXacNhan"] != DBNull.Value;
                DoiChieuUi.NutChinh(btnEdit, !_daChot && Security.HasRole("VT001", "VT002", "VT008"));
                btnEdit.Text = _daChot ? "ĐÃ KHÓA" : "CẬP NHẬT";

                grid.DataSource = Db.Query(@"SELECT c.MaDongDoiChieu,
                    CASE WHEN MIN(dg.MaDonDatMua)=MAX(dg.MaDonDatMua) THEN MAX(dg.MaDonDatMua) ELSE N'Nhiều đơn' END AS PO, CASE WHEN MIN(v.TenNVL)=MAX(v.TenNVL) THEN MAX(v.TenNVL) ELSE N'Nhiều vật tư' END AS VatTu,
                    CAST(SUM(ISNULL(dp.SoLuongDoiChieu,0)) AS DECIMAL(18,2)) AS SLNoiBo,
                    CASE WHEN MIN(dd.DonGiaDatMua)=MAX(dd.DonGiaDatMua) THEN MAX(dd.DonGiaDatMua) ELSE NULL END AS GiaPO,
                    SUM(ROUND(ISNULL(dp.SoLuongDoiChieu,0)*ISNULL(dd.DonGiaDatMua,0),0)) AS ThanhTienNoiBo,
                    c.SoLuongNCC AS SLNCC,c.DonGiaNCC AS GiaNCC,c.ThanhTienNCC,
                    c.SoLuongNCC-SUM(ISNULL(dp.SoLuongDoiChieu,0)) AS ChenhLechSL,
                    CASE WHEN MIN(dd.DonGiaDatMua)=MAX(dd.DonGiaDatMua) THEN c.DonGiaNCC-MAX(dd.DonGiaDatMua) ELSE NULL END AS ChenhLechGia,
                    c.ThanhTienNCC-SUM(ROUND(ISNULL(dp.SoLuongDoiChieu,0)*ISNULL(dd.DonGiaDatMua,0),0)) AS ChenhLechTien,
                    c.KetQuaDoiChieu,c.NoiDungXuLy
                    FROM CHITIETDOICHIEUCONGNO c
                    LEFT JOIN VW_PHIEUNHAPDOICHIEU dp ON dp.MaDongDoiChieu=c.MaDongDoiChieu
                    LEFT JOIN CHITIETPHIEUNHAPKHO pn ON pn.MaPhieuNhap=dp.MaPhieuNhap AND pn.MaKiemTra=dp.MaKiemTra AND pn.MaNVL=dp.MaNVL
                    LEFT JOIN KIEMTRACHATLUONG kt ON kt.MaKiemTra=dp.MaKiemTra
                    LEFT JOIN DOTGIAOHANG dg ON dg.MaDotGiao=kt.MaDotGiao
                    LEFT JOIN CHITIETDONDATMUA dd ON dd.MaDonDatMua=dg.MaDonDatMua AND dd.MaNVL=dp.MaNVL
                    LEFT JOIN NGUYENVATLIEU v ON v.MaNVL=dp.MaNVL
                    WHERE c.MaDoiChieu=@m
                    GROUP BY c.MaDongDoiChieu,c.SoLuongNCC,c.DonGiaNCC,c.ThanhTienNCC,c.KetQuaDoiChieu,c.NoiDungXuLy
                    ORDER BY c.MaDongDoiChieu", new SqlParameter("@m", _ma));
                GridPresentation.Apply(grid); CurrencyFormat.Apply(grid);
                DinhDangBang();
                var detail = (DataTable)grid.DataSource;
                decimal internalTotal = detail.Rows.Cast<DataRow>().Sum(x => Convert.ToDecimal(x["ThanhTienNoiBo"]));
                decimal supplierTotal = detail.Rows.Cast<DataRow>().Sum(x => Convert.ToDecimal(x["ThanhTienNCC"]));
                lblInfo.Text += Environment.NewLine + "Giá trị nội bộ: " + CurrencyFormat.Vnd(internalTotal) + "   |   Giá trị NCC: " + CurrencyFormat.Vnd(supplierTotal) + "   |   Chênh lệch (NCC - nội bộ): " + CurrencyFormat.Vnd(supplierTotal - internalTotal);
                DoiChieuUi.VeDauBang(grid);
            }
            catch (Exception ex) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private static string TrangThaiHienThi(string trangThai)
        {
            switch ((trangThai ?? "").Trim())
            {
                case "Đã xác nhận thu mua":
                    return "Thu mua đã xác nhận";
                default:
                    return trangThai;
            }
        }

        void EditLine()
        {
            if (!Security.HasRole("VT001", "VT002", "VT008")) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chỉ Thu mua được cập nhật số liệu NCC."); return; }
            if (_daChot) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Kỳ đối chiếu đã được xác nhận hoặc chốt nên không thể sửa chi tiết. Nếu có sai sót, cần lập chứng từ điều chỉnh theo quy trình kế toán."); return; }
            if (grid.CurrentRow == null) return;
            var ma = Convert.ToString(grid.CurrentRow.Cells["MaDongDoiChieu"].Value);
            using (var f = new FrmCapNhatDoiChieuDong(ma)) if (f.ShowDialog(this) == DialogResult.OK) LoadData();
        }
    }

    // Bố cục dùng riêng cho nhóm đối chiếu công nợ.
    internal static class DoiChieuUi
    {
        internal static TableLayoutPanel Khung(Form form, string title, int w, int h, bool showTitle = true)
        {
            Theme.Apply(form);
            form.Text = title;
            form.ClientSize = new Size(w, h);
            form.MinimumSize = new Size(Math.Min(w, 720), Math.Min(h, 320));
            form.StartPosition = FormStartPosition.CenterParent;
            form.BackColor = Theme.Canvas;
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(24),
                BackColor = Theme.Canvas
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            if (showTitle)
            {
                var heading = Nhan(title);
                heading.Font = Theme.PageTitle;
                heading.Margin = new Padding(0, 0, 0, 14);
                root.Controls.Add(heading, 0, 0);
            }
            form.Controls.Add(root);
            form.Shown += delegate
            {
                Rectangle work = Screen.FromControl(form).WorkingArea;
                if (form.Width > work.Width || form.Height > work.Height)
                    form.WindowState = FormWindowState.Maximized;
            };
            return root;
        }
        internal static Label Nhan(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                UseMnemonic = false,
                ForeColor = Theme.Ink,
                Margin = new Padding(0, 6, 8, 0)
            };
        }
        internal static TableLayoutPanel Fields(int rows)
        {
            var p = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = rows,
                BackColor = Color.White,
                Padding = new Padding(16),
                Margin = new Padding(0)
            };
            p.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < rows; i++) p.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            return p;
        }
        internal static void Field(TableLayoutPanel p, string title, Control control, int row)
        {
            var label = Nhan(title);
            label.Margin = new Padding(0, 8, 22, 12);
            control.Margin = new Padding(0, 4, 0, 12);
            control.Dock = DockStyle.Fill;
            p.Controls.Add(label, 0, row);
            p.Controls.Add(control, 1, row);
        }
        internal static Button Nut(string title, bool primary)
        {
            var b = new Button
            {
                Text = title,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowOnly,
                MinimumSize = new Size(primary ? 160 : 90, 38),
                Padding = new Padding(12, 0, 12, 0),
                Margin = new Padding(8, 0, 0, 0)
            };
            if (primary) Theme.StylePrimary(b); else Theme.StyleSecondary(b);
            return b;
        }
        internal static FlowLayoutPanel NhomNut(params Button[] buttons)
        {
            var p = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = false,
                FlowDirection = FlowDirection.RightToLeft,
                Margin = new Padding(0, 12, 0, 0)
            };
            p.Controls.AddRange(buttons);
            return p;
        }
        internal static void NutChinh(Button b, bool enabled)
        {
            b.Enabled = enabled;
            b.BackColor = enabled ? Theme.Forest : Color.FromArgb(225, 230, 225);
            b.ForeColor = enabled ? Color.White : Color.FromArgb(95, 105, 99);
        }
        internal static void Bang(DataGridView g, params string[] specs)
        {
            if (g.Columns.Count == 0) return;
            g.SuspendLayout();
            try
            {
                // Không sửa cách trình bày của các chức năng khác.
                g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                g.ColumnHeadersDefaultCellStyle.Padding = new Padding(3, 3, 3, 3);
                g.DefaultCellStyle.Padding = new Padding(3, 2, 3, 2);
                g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                g.ScrollBars = ScrollBars.Both;
                foreach (var spec in specs)
                {
                    var a = spec.Split('|');
                    if (!g.Columns.Contains(a[0])) continue;
                    var c = g.Columns[a[0]];
                    c.HeaderText = a[1];
                    c.Frozen = false;
                    var align = a[3] == "R" ? DataGridViewContentAlignment.MiddleRight :
                        a[3] == "C" ? DataGridViewContentAlignment.MiddleCenter : DataGridViewContentAlignment.MiddleLeft;
                    c.HeaderCell.Style.Alignment = align;
                    c.DefaultCellStyle.Alignment = align;
                    c.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                    c.DefaultCellStyle.WrapMode = a[3] == "L" || a[0] == "TrangThai" || a[0] == "KetQuaDoiChieu"
                        ? DataGridViewTriState.True : DataGridViewTriState.False;
                    c.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
                    bool date = a[0] == "TuNgay" || a[0] == "DenNgay" || a[0].StartsWith("Ngay");
                    c.DefaultCellStyle.Format = date ? "dd/MM/yyyy" : a[3] == "R" ? "N0" :
                        c.ValueType == typeof(decimal) || c.ValueType == typeof(int) ? "#,##0.##" : "";
                    int weight = int.Parse(a[2]);
                    int min = Math.Max(48, (int)(weight * 0.72));
                    Font font = c.InheritedStyle.Font ?? g.Font;
                    if (date) min = Math.Max(min, TextRenderer.MeasureText("00/00/0000", font).Width + 12);
                    if (c.DefaultCellStyle.WrapMode == DataGridViewTriState.False)
                    {
                        foreach (DataGridViewRow row in g.Rows)
                        {
                            object value = row.Cells[c.Index].Value;
                            if (value == null || value == DBNull.Value) continue;
                            var f = value as IFormattable;
                            string text = f == null ? Convert.ToString(value).Trim() : f.ToString(c.DefaultCellStyle.Format, c.DefaultCellStyle.FormatProvider);
                            min = Math.Max(min, TextRenderer.MeasureText(text, font).Width + 12);
                        }
                    }
                    c.MinimumWidth = min;
                    c.FillWeight = weight;
                    c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
            finally { g.ResumeLayout(); }
        }
        internal static void VeDauBang(DataGridView g)
        {
            if (g.Rows.Count == 0) return;
            foreach (DataGridViewColumn c in g.Columns)
                if (c.Visible) { g.CurrentCell = g.Rows[0].Cells[c.Index]; break; }
            g.FirstDisplayedScrollingRowIndex = 0;
            g.HorizontalScrollingOffset = 0;
        }
    }

}
