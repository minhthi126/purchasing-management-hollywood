
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public class FrmChiTietPhieuTra : Form
    {
        private readonly string maPhieu;
        private readonly string maDot;

        private TabControl tabs;
        private Label info;

        public FrmChiTietPhieuTra(string maPhieu)
            : this(maPhieu, null)
        {
        }

        public FrmChiTietPhieuTra(
            string maPhieu, string maDot)
        {
            this.maPhieu = maPhieu;
            this.maDot = maDot;

            var root = TraHangUi.Khung(
                this,
                "Phiếu trả hàng - " + maPhieu,
                1120, 650);

            info = TraHangUi.Nhan("");
            info.BackColor = Color.White;
            info.Dock = DockStyle.Fill;
            info.Padding = new Padding(15);
            info.Margin = new Padding(0, 0, 0, 12);

            root.Controls.Add(info, 0, 1);

            tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F)
            };

            TraHangUi.Tab(tabs);
            root.Controls.Add(tabs, 0, 2);

            var close = TraHangUi.Nut("ĐÓNG", false);

            close.Click += delegate { Close(); };

            root.Controls.Add(
                TraHangUi.ThanhNut(close), 0, 3);

            CancelButton = close;

            Load += delegate
            {
                try
                {
                    TaiHoSo();
                }
                catch (Exception ex)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                        "Không thể tải hồ sơ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();
                }
            };
        }

        private SqlParameter PT()
        {
            return new SqlParameter("@p", maPhieu);
        }

        private void TaiHoSo()
        {
            var head = Db.Query(@"
                SELECT p.MaPhieuTra,
                       p.NgayTra,
                       p.LyDoTra,
                       p.GhiChu,
                       nv.HoTen
                FROM PHIEUTRAHANG p
                JOIN NHANVIEN nv
                    ON nv.MaNV = p.MaNV
                WHERE p.MaPhieuTra = @p", PT());

            if (head.Rows.Count == 0)
                throw new Exception(
                    "Không tìm thấy phiếu trả " + maPhieu);

            DataRow h = head.Rows[0];

            var dt = Db.Query(@"
                SELECT
                    c.MaNVL,
                    v.TenNVL,
                    v.DonViTinh,
                    c.MaKiemTra,
                    dg.MaDonDatMua,
                    n.TenNCC,
                    c.SoLuongTra,
                    ISNULL(b.DaBu,0) AS DaBu,
                    CASE
                        WHEN c.PhuongAnKhacPhuc = N'Giao bù'
                        THEN
                            CASE WHEN c.SoLuongTra >
                                      ISNULL(b.DaBu,0)
                            THEN c.SoLuongTra-ISNULL(b.DaBu,0)
                            ELSE 0 END
                        ELSE NULL
                    END AS ConLai,
                    c.PhuongAnKhacPhuc,
                    ct.LyDoKhongDat
                FROM CHITIETPHIEUTRAHANG c
                JOIN CHITIETKIEMTRACHATLUONG ct
                    ON ct.MaKiemTra = c.MaKiemTra
                   AND ct.MaNVL = c.MaNVL
                JOIN NGUYENVATLIEU v
                    ON v.MaNVL = c.MaNVL
                JOIN KIEMTRACHATLUONG k
                    ON k.MaKiemTra = c.MaKiemTra
                JOIN DOTGIAOHANG dg
                    ON dg.MaDotGiao = k.MaDotGiao
                JOIN DONDATMUA d
                    ON d.MaDonDatMua = dg.MaDonDatMua
                JOIN HOPDONGMUA hd
                    ON hd.MaHopDong = d.MaHopDong
                JOIN NHACUNGCAP n
                    ON n.MaNCC = hd.MaNCC
                OUTER APPLY
                (
                    SELECT SUM(g.SoLuongBu) AS DaBu
                    FROM VW_GIAOBUTHEOPHIEUTRA g
                    WHERE g.MaPhieuTra = c.MaPhieuTra
                      AND g.MaKiemTra = c.MaKiemTra
                      AND g.MaNVL = c.MaNVL
                ) b
                WHERE c.MaPhieuTra = @p
                ORDER BY c.MaNVL", PT());

            info.Text =
                "Hồ sơ nghiệp vụ - Chỉ đọc\n\n" +
                "Nhà cung cấp: " +
                NoiGiaTri(dt, "TenNCC") + "\n" +
                "Đơn đặt mua: " +
                NoiGiaTri(dt, "MaDonDatMua") +
                "     |     Mã kiểm tra: " +
                NoiGiaTri(dt, "MaKiemTra") + "\n" +
                "Ngày trả: " +
                Convert.ToDateTime(h["NgayTra"])
                    .ToString("dd/MM/yyyy") +
                "     |     Người lập: " +
                h["HoTen"] + "\n" +
                "Lý do trả: " + Convert.ToString(h["LyDoTra"]).Replace("QC", "chất lượng") + "\n" +
                "Ghi chú: " + Convert.ToString(h["GhiChu"]).Replace("kiểm tra QC", "kiểm tra chất lượng");

            ThemTab(
                "Chi tiết vật tư trả",
                dt,
                "MaNVL|Mã NVL|75|L",
                "TenNVL|Nguyên vật liệu|140|L",
                "DonViTinh|ĐVT|45|C",
                "MaKiemTra|Mã kiểm tra|80|C",
                "SoLuongTra|SL trả hàng|75|C",
                "PhuongAnKhacPhuc|Khắc phục|90|C",
                "LyDoKhongDat|Lý do không đạt|180|L");

            ThemTab(
                "Theo dõi giao bù",
                dt,
                "MaNVL|Mã NVL|75|L",
                "TenNVL|Nguyên vật liệu|150|L",
                "DonViTinh|ĐVT|50|C",
                "SoLuongTra|SL trả hàng|80|C",
                "DaBu|SL giao bù|80|C",
                "ConLai|SL chờ bù|80|C",
                "PhuongAnKhacPhuc|Khắc phục|110|C");

            var bu = Db.Query(@"
                SELECT
                    g.MaDotGiao,
                    dg.NgayGiao,
                    dg.SoPhieuGiaoHang,
                    g.MaNVL,
                    v.TenNVL,
                    v.DonViTinh,
                    g.SoLuongBu,
                    k.MaKiemTra AS MaQC,
                    CASE
                        WHEN k.MaKiemTra IS NULL
                        THEN N'Chưa kiểm tra'
                        WHEN EXISTS
                        (
                            SELECT 1
                            FROM CHITIETKIEMTRACHATLUONG ct
                            WHERE ct.MaKiemTra = k.MaKiemTra
                              AND ct.SoLuongKhongDat > 0
                        )
                        THEN N'Có hàng không đạt'
                        WHEN NOT EXISTS
                        (
                            SELECT 1
                            FROM CHITIETKIEMTRACHATLUONG ct
                            WHERE ct.MaKiemTra = k.MaKiemTra
                              AND ct.MaNVL = g.MaNVL
                        )
                        THEN N'Chưa có chi tiết kiểm tra'
                        ELSE N'Đạt toàn bộ'
                    END AS KetQuaQC
                FROM VW_GIAOBUTHEOPHIEUTRA g
                JOIN DOTGIAOHANG dg
                    ON dg.MaDotGiao = g.MaDotGiao
                JOIN NGUYENVATLIEU v
                    ON v.MaNVL = g.MaNVL
                LEFT JOIN KIEMTRACHATLUONG k
                    ON k.MaDotGiao = g.MaDotGiao
                WHERE g.MaPhieuTra = @p
                ORDER BY g.MaDotGiao DESC",
                PT());

            var gridBu = ThemTab(
                "Lịch sử giao bù",
                bu,
                "MaDotGiao|Mã đợt giao|85|C",
                "NgayGiao|Ngày giao bù|100|C",
                "SoPhieuGiaoHang|Số phiếu giao|115|L",
                "TenNVL|Nguyên vật liệu|130|L",
                "DonViTinh|ĐVT|45|C",
                "SoLuongBu|SL giao bù|75|C",
                "MaQC|Mã kiểm tra|80|C",
                "KetQuaQC|Kết quả kiểm tra|125|C");

            if (!string.IsNullOrWhiteSpace(maDot))
            {
                tabs.SelectedIndex = 2;

                foreach (DataGridViewRow row in gridBu.Rows)
                {
                    if (Convert.ToString(
                        row.Cells["MaDotGiao"].Value)
                        .Trim() == maDot)
                    {
                        gridBu.CurrentCell =
                            row.Cells["MaDotGiao"];

                        row.Selected = true;
                        break;
                    }
                }
            }
        }

        private static string NoiGiaTri(
            DataTable dt, string name)
        {
            var list = new List<string>();

            foreach (DataRow r in dt.Rows)
            {
                string value =
                    Convert.ToString(r[name]).Trim();

                if (value != "" &&
                    !list.Contains(value))
                    list.Add(value);
            }

            return list.Count == 0
                ? "—"
                : string.Join(", ", list);
        }

        private DataGridView ThemTab(
     string title,
     DataTable dt,
     params string[] specs)
        {
            var page = new TabPage(title)
            {
                BackColor = Color.White,
                Padding = new Padding(4)
            };

            var g = TraHangUi.Bang();

            page.Controls.Add(g);
            tabs.TabPages.Add(page);

            g.BindingContext = new BindingContext();
            g.DataSource = dt.Copy();

            TraHangUi.Cot(g, specs);

            return g;
        }
    }

    // Hỗ trợ giao diện dùng riêng cho nhóm trả hàng.
    internal static class TraHangUi
    {
        internal static readonly Color Forest =
            Color.FromArgb(23, 76, 60);

        internal static readonly Color Canvas =
            Color.FromArgb(245, 247, 243);

        internal static readonly Color Pale =
            Color.FromArgb(231, 240, 234);

        internal static readonly Color Input =
            Color.FromArgb(220, 239, 226);

        internal static readonly CultureInfo Vi =
            CultureInfo.GetCultureInfo("vi-VN");

        internal static TableLayoutPanel Khung(
            Form f, string title, int w, int h)
        {
            Theme.Apply(f);

            f.Text = title;
            f.Font = new Font("Segoe UI", 10F);
            f.BackColor = Canvas;
            f.ClientSize = new Size(w, h);
            f.MinimumSize = new Size(600, 440);
            f.StartPosition = FormStartPosition.CenterParent;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Canvas,
                Padding = new Padding(24),
                ColumnCount = 1,
                RowCount = 4
            };

            root.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            root.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            root.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            root.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            var lbl = Nhan(title);

            lbl.Font =
                new Font("Segoe UI Semibold", 22F);

            lbl.Margin = new Padding(0, 0, 0, 18);

            root.Controls.Add(lbl, 0, 0);

            f.Controls.Add(root);

            f.Shown += delegate
            {
                Rectangle work =
                    Screen.FromControl(f).WorkingArea;

                if (f.Width > work.Width ||
                    f.Height > work.Height)
                    f.WindowState =
                        FormWindowState.Maximized;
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
                ForeColor = Forest,
                Margin = new Padding(0, 5, 0, 5)
            };
        }

        internal static Button Nut(
            string text, bool primary)
        {
            var b = new Button
            {
                Text = text,
                AutoSize = true,
                MinimumSize = new Size(
                    primary ? 190 : 100, 40),
                Margin = new Padding(8, 0, 0, 0),
                Padding = new Padding(12, 0, 12, 0)
            };

            if (primary)
                Theme.StylePrimary(b);
            else
                Theme.StyleSecondary(b);

            return b;
        }

        internal static FlowLayoutPanel ThanhNut(
            params Button[] buttons)
        {
            var p = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection =
                    FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = new Padding(0, 12, 0, 0)
            };

            foreach (Button b in buttons)
                p.Controls.Add(b);

            return p;
        }

        internal static DataGridView Bang()
        {
            var g = new DataGridView();

            Theme.StyleGrid(g);

            g.Dock = DockStyle.Fill;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.RowHeadersVisible = false;
            g.AutoGenerateColumns = true;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            g.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            g.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            g.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            return g;
        }

        internal static void Cot(
            DataGridView g, params string[] specs)
        {
            foreach (DataGridViewColumn c in g.Columns)
                c.Visible = false;

            int index = 0;

            foreach (string spec in specs)
            {
                string[] s = spec.Split('|');

                if (!g.Columns.Contains(s[0]))
                    continue;

                var c = g.Columns[s[0]];

                c.Visible = true;
                c.DisplayIndex = index++;
                c.HeaderText = s[1];

                c.AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;

                c.FillWeight =
                    float.Parse(s[2],
                        CultureInfo.InvariantCulture);

                c.MinimumWidth = 40;

                var alignment = s[3] == "C"
                    ? DataGridViewContentAlignment.MiddleCenter
                    : DataGridViewContentAlignment.MiddleLeft;

                c.HeaderCell.Style.Alignment = alignment;
                c.DefaultCellStyle.Alignment = alignment;

                c.HeaderCell.Style.WrapMode =
                    DataGridViewTriState.True;

                c.DefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;

                c.DefaultCellStyle.FormatProvider = Vi;

                if (c.ValueType == typeof(DateTime))
                    c.DefaultCellStyle.Format = "dd/MM/yyyy";

                else if (c.ValueType == typeof(decimal))
                    c.DefaultCellStyle.Format = "#,##0.##";

                foreach (DataGridViewRow row in g.Rows)
                    row.Cells[c.Index].Style.Alignment =
                        alignment;
            }
        }

        internal static void Tab(TabControl tabs)
        {
            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabs.Padding = new Point(12, 6);

            tabs.DrawItem += delegate (
                object sender, DrawItemEventArgs e)
            {
                Rectangle rect =
                    tabs.GetTabRect(e.Index);

                bool selected =
                    tabs.SelectedIndex == e.Index;

                using (var brush = new SolidBrush(
                    selected ? Forest : Pale))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    tabs.TabPages[e.Index].Text,
                    tabs.Font,
                    rect,
                    selected ? Color.White : Forest,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.NoPrefix);
            };

            tabs.SelectedIndexChanged += delegate
            {
                tabs.Invalidate();
            };
        }
    }
}
