
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public class FrmGhiNhanGiaoBu : Form
    {
        private ComboBox cbo;
        private DateTimePicker dtNgay;
        private TextBox txtQty;
        private TextBox txtPhieu;
        private Label lblInfo;
        private Button btnSave;

        private readonly string initialPT;
        private readonly string initialKT;
        private readonly string initialNVL;

        private bool loading = true;
        private bool saving;

        public FrmGhiNhanGiaoBu()
            : this(null, null, null)
        {
        }

        public FrmGhiNhanGiaoBu(
            string maPhieuTra,
            string maKiemTra,
            string maNVL)
        {
            initialPT = maPhieuTra;
            initialKT = maKiemTra;
            initialNVL = maNVL;

            var root = TraHangUi.Khung(
                this, "Ghi nhận giao bù", 960, 540);

            var top = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.White,
                Padding = new Padding(16),
                Margin = new Padding(0, 0, 0, 14)
            };

            top.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            top.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            top.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            top.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            cbo = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle =
                    ComboBoxStyle.DropDownList,
                DropDownWidth = 850
            };

            lblInfo = TraHangUi.Nhan(
                "Vui lòng chọn vật tư đang chờ giao bù.");

            top.Controls.Add(
                TraHangUi.Nhan(
                    "Phiếu trả hàng / Nguyên vật liệu"),
                0, 0);

            top.Controls.Add(cbo, 0, 1);
            top.Controls.Add(lblInfo, 0, 2);

            root.Controls.Add(top, 0, 1);

            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16),
                ColumnCount = 2,
                RowCount = 4
            };

            body.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 180));

            body.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            for (int i = 0; i < 4; i++)
                body.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));

            dtNgay = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Width = 200,
                MaxDate = DateTime.Today,
                Value = DateTime.Today
            };

            txtQty = new TextBox
            {
                Width = 200,
                BackColor = TraHangUi.Input
            };

            txtPhieu = new TextBox
            {
                Dock = DockStyle.Fill
            };

            body.Controls.Add(
                TraHangUi.Nhan("Ngày giao bù"), 0, 0);

            body.Controls.Add(dtNgay, 1, 0);

            body.Controls.Add(
                TraHangUi.Nhan("Số lượng giao bù"), 0, 1);

            body.Controls.Add(txtQty, 1, 1);

            body.Controls.Add(
                TraHangUi.Nhan("Số phiếu giao hàng"), 0, 2);

            body.Controls.Add(txtPhieu, 1, 2);

            var hint = TraHangUi.Nhan(
                "Nếu để trống số phiếu giao hàng, " +
                "hệ thống tự sinh mã.\n" +
                "Vật tư giao bù phải được kiểm tra chất lượng trước khi nhập kho.");

            hint.Margin = new Padding(0, 18, 0, 0);

            body.Controls.Add(hint, 0, 3);
            body.SetColumnSpan(hint, 2);

            root.Controls.Add(body, 0, 2);

            btnSave = TraHangUi.Nut(
                "GHI NHẬN GIAO BÙ", true);

            btnSave.Enabled = false;

            var close = TraHangUi.Nut("Hủy", false);

            close.DialogResult = DialogResult.Cancel;

            root.Controls.Add(
                TraHangUi.ThanhNut(btnSave, close),
                0, 3);

            CancelButton = close;

            cbo.SelectedIndexChanged += delegate
            {
                if (!loading && !saving)
                    BindSelected();
            };

            btnSave.Click += delegate { Save(); };

            Load += delegate { LoadOptions(); };
        }

        private static bool CanReceive()
        {
            return Security.HasRole(
                "VT001", "VT002", "VT005", "VT008");
        }

        private void LoadOptions()
        {
            loading = true;
            btnSave.Enabled = false;

            try
            {
                if (!CanReceive())
                    throw new Exception(
                        "Tài khoản không có quyền ghi nhận giao bù.");

                var options = Db.Query(@"
                    SELECT
                        pt.MaPhieuTra,
                        pt.NgayTra,
                        c.MaKiemTra,
                        c.MaNVL,
                        v.TenNVL,
                        v.DonViTinh,
                        dg.MaDonDatMua,
                        n.TenNCC,
                        c.SoLuongTra,
                        ISNULL(b.DaBu,0) AS DaBu,

                        CAST(c.SoLuongTra -
                             ISNULL(b.DaBu,0)
                             AS DECIMAL(18,2)) AS ConLai,

                        RTRIM(pt.MaPhieuTra) + N' - ' +
                        RTRIM(c.MaKiemTra) + N' - ' +
                        v.TenNVL + N' - ' +
                        n.TenNCC AS HienThi

                    FROM CHITIETPHIEUTRAHANG c

                    JOIN PHIEUTRAHANG pt
                        ON pt.MaPhieuTra = c.MaPhieuTra

                    JOIN KIEMTRACHATLUONG k
                        ON k.MaKiemTra = c.MaKiemTra

                    JOIN DOTGIAOHANG dg
                        ON dg.MaDotGiao = k.MaDotGiao

                    JOIN DONDATMUA d
                        ON d.MaDonDatMua = dg.MaDonDatMua

                    JOIN HOPDONGMUA h
                        ON h.MaHopDong = d.MaHopDong

                    JOIN NHACUNGCAP n
                        ON n.MaNCC = h.MaNCC

                    JOIN NGUYENVATLIEU v
                        ON v.MaNVL = c.MaNVL

                    OUTER APPLY
                    (
                        SELECT SUM(g.SoLuongBu) AS DaBu
                        FROM VW_GIAOBUTHEOPHIEUTRA g
                        WHERE g.MaPhieuTra = c.MaPhieuTra
                          AND g.MaKiemTra = c.MaKiemTra
                          AND g.MaNVL = c.MaNVL
                    ) b

                    WHERE c.PhuongAnKhacPhuc = N'Giao bù'
                      AND c.SoLuongTra > ISNULL(b.DaBu,0)

                    ORDER BY pt.MaPhieuTra DESC,
                             c.MaNVL");

                cbo.DisplayMember = "HienThi";
                cbo.ValueMember = "MaPhieuTra";
                cbo.DataSource = options;
                cbo.SelectedIndex = -1;

                cbo.Enabled = options.Rows.Count > 0;

                if (!string.IsNullOrWhiteSpace(initialPT))
                {
                    int index = -1;

                    for (int i = 0;
                         i < options.Rows.Count; i++)
                    {
                        DataRow r = options.Rows[i];

                        if (Convert.ToString(
                                r["MaPhieuTra"]).Trim()
                                == initialPT &&
                            Convert.ToString(
                                r["MaKiemTra"]).Trim()
                                == initialKT &&
                            Convert.ToString(
                                r["MaNVL"]).Trim()
                                == initialNVL)
                        {
                            index = i;
                            break;
                        }
                    }

                    if (index < 0)
                    {
                        QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                            "Vật tư đã được giao bù đủ " +
                            "hoặc dữ liệu đã thay đổi.");

                        Close();
                        return;
                    }

                    cbo.SelectedIndex = index;
                    cbo.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể tải dữ liệu giao bù",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }
            finally
            {
                loading = false;
            }

            BindSelected();
        }

        private DataRow Current()
        {
            var view = cbo.SelectedItem as DataRowView;

            return view == null ? null : view.Row;
        }

        private void BindSelected()
        {
            btnSave.Enabled = false;

            DataRow r = Current();

            if (r == null)
            {
                lblInfo.Text = cbo.Items.Count == 0

                    ? "Không có vật tư nào đang chờ giao bù."

                    : "Vui lòng chọn vật tư đang chờ giao bù.";

                txtQty.Text = "";
                txtQty.Enabled = false;
                txtPhieu.Enabled = false;
                dtNgay.Enabled = false;
                return;
            }

            decimal remain =
                Convert.ToDecimal(r["ConLai"]);

            DateTime ngayTra =
                Convert.ToDateTime(r["NgayTra"]).Date;

            string dvt =
                Convert.ToString(r["DonViTinh"]);

            lblInfo.Text =
                "Đơn đặt mua: " + r["MaDonDatMua"] +
                "     |     Ngày trả: " +
                ngayTra.ToString("dd/MM/yyyy") + "\n" +

                "Số lượng đã trả: " +
                Convert.ToDecimal(r["SoLuongTra"])
                    .ToString("0.##", TraHangUi.Vi) +
                " " + dvt +

                "     |     Đã giao bù: " +
                Convert.ToDecimal(r["DaBu"])
                    .ToString("0.##", TraHangUi.Vi) +
                " " + dvt +

                "\nSL chờ bù: " +
                remain.ToString("0.##", TraHangUi.Vi) +
                " " + dvt;

            if (ngayTra > DateTime.Today)
            {
                lblInfo.Text +=
                    "\nNgày trả hàng không hợp lệ.";

                txtQty.Enabled = false;
                txtPhieu.Enabled = false;
                dtNgay.Enabled = false;
                return;
            }

            dtNgay.MinDate = ngayTra;

            if (dtNgay.Value.Date < ngayTra)
                dtNgay.Value = ngayTra;

            txtQty.Text = "";

            txtPhieu.Text = "";

            txtQty.Enabled = true;
            txtPhieu.Enabled = true;
            dtNgay.Enabled = true;

            btnSave.Enabled =
                CanReceive() && remain > 0;
        }

        private void Save()
        {
            if (loading || saving)
                return;

            if (!CanReceive())
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Tài khoản không có quyền ghi nhận giao bù.");
                return;
            }

            DataRow r = Current();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Vui lòng chọn vật tư cần giao bù.");
                return;
            }

            string pt = Convert.ToString(
                r["MaPhieuTra"]).Trim();

            string kt = Convert.ToString(
                r["MaKiemTra"]).Trim();

            string v = Convert.ToString(
                r["MaNVL"]).Trim();

            decimal remain =
                Convert.ToDecimal(r["ConLai"]);

            decimal q;

            bool valid = decimal.TryParse(
                txtQty.Text.Trim(),

                NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowLeadingSign,

                TraHangUi.Vi, out q);

            if (!valid || q <= 0 ||
                q > remain ||
                decimal.Round(q, 2) != q)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Số lượng giao bù phải lớn hơn 0, " +
                    "không vượt quá " +
                    remain.ToString("0.##", TraHangUi.Vi) +
                    " " + r["DonViTinh"] +
                    " và tối đa 2 chữ số thập phân.",
                    "Số lượng không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtQty.Focus();
                return;
            }

            DateTime ngay = dtNgay.Value.Date;

            if (ngay <
                Convert.ToDateTime(r["NgayTra"]).Date)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Ngày giao bù không được trước ngày trả.");
                return;
            }

            if (QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                this,

                "Xác nhận ghi nhận giao bù?\n\n" +
                "Phiếu trả: " + pt + "\n" +
                "Vật tư: " + r["TenNVL"] + "\n" +
                "Số lượng: " +
                q.ToString("0.##", TraHangUi.Vi) +
                " " + r["DonViTinh"] + "\n\n" +
                "Lô giao bù phải được kiểm tra chất lượng lại.",

                "Xác nhận giao bù",

                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2)
                != DialogResult.Yes)
                return;

            saving = true;
            btnSave.Enabled = false;
            cbo.Enabled = false;

            string dg = null;

            try
            {
                using (var c = Db.Open())
                using (var tx = c.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    var fresh = new DataTable();

                    using (var cmd = new SqlCommand(@"
                        SELECT
                            ct.SoLuongTra,
                            pt.NgayTra,
                            dg.MaDonDatMua,

                            CAST(GETDATE() AS DATE)
                                AS NgayHeThong,

                            ct.SoLuongTra -
                            ISNULL(
                            (
                                SELECT SUM(g.SoLuongBu)
                                FROM VW_GIAOBUTHEOPHIEUTRA g
                                WHERE g.MaPhieuTra =
                                      ct.MaPhieuTra
                                  AND g.MaKiemTra =
                                      ct.MaKiemTra
                                  AND g.MaNVL = ct.MaNVL
                            ),0) AS ConLai

                        FROM CHITIETPHIEUTRAHANG ct
                            WITH (UPDLOCK,HOLDLOCK)

                        JOIN PHIEUTRAHANG pt
                            ON pt.MaPhieuTra = ct.MaPhieuTra

                        JOIN KIEMTRACHATLUONG k
                            ON k.MaKiemTra = ct.MaKiemTra

                        JOIN DOTGIAOHANG dg
                            ON dg.MaDotGiao = k.MaDotGiao

                        WHERE ct.MaPhieuTra = @pt
                          AND ct.MaKiemTra = @kt
                          AND ct.MaNVL = @v
                          AND ct.PhuongAnKhacPhuc =
                              N'Giao bù'", c, tx))
                    using (var da =
                        new SqlDataAdapter(cmd))
                    {
                        cmd.Parameters.AddWithValue("@pt", pt);
                        cmd.Parameters.AddWithValue("@kt", kt);
                        cmd.Parameters.AddWithValue("@v", v);

                        da.Fill(fresh); Db.TrimFixedCodes(fresh);
                    }

                    if (fresh.Rows.Count != 1)
                        throw new Exception(
                            "Không tìm thấy dòng phiếu trả hợp lệ.");

                    DataRow current = fresh.Rows[0];

                    if (q > Convert.ToDecimal(
                        current["ConLai"]))
                        throw new Exception(
                            "Số lượng còn phải giao bù đã thay đổi.");

                    if (ngay <
                        Convert.ToDateTime(
                            current["NgayTra"]).Date ||
                        ngay >
                        Convert.ToDateTime(
                            current["NgayHeThong"]).Date)
                        throw new Exception(
                            "Ngày giao bù phải từ ngày trả " +
                            "đến ngày hiện tại.");

                    string po = Convert.ToString(
                        current["MaDonDatMua"]).Trim();

                    dg = CodeGenerator.Next(
                        c, tx,
                        "DOTGIAOHANG",
                        "MaDotGiao", "DG", 3);

                    string slip =
                        string.IsNullOrWhiteSpace(txtPhieu.Text)

                        ? "GB/" + dg + "/" + ngay.Year

                        : txtPhieu.Text.Trim();

                    using (var cmd = new SqlCommand(@"
                        INSERT INTO DOTGIAOHANG
                        (
                            MaDotGiao,
                            NgayGiao,
                            SoPhieuGiaoHang,
                            GhiChu,
                            MaDonDatMua
                        )
                        VALUES
                        (
                            @d,@n,@p,
                            N'Giao bù theo phiếu trả '+@pt,
                            @po
                        );

                        INSERT INTO CHITIETGIAOHANG
                        (MaDotGiao, MaNVL, SoLuongGiao, MaPhieuTra, MaKiemTra, SoLuongBu)
                        VALUES (@d,@v,@q,@pt,@kt,@q);", c, tx))
                    {
                        cmd.Parameters.AddWithValue("@d", dg);
                        cmd.Parameters.AddWithValue("@n", ngay);
                        cmd.Parameters.AddWithValue("@p", slip);
                        cmd.Parameters.AddWithValue("@pt", pt);
                        cmd.Parameters.AddWithValue("@kt", kt);
                        cmd.Parameters.AddWithValue("@po", po);
                        cmd.Parameters.AddWithValue("@v", v);

                        cmd.Parameters.Add(
                            new SqlParameter(
                                "@q", SqlDbType.Decimal)
                            {
                                Precision = 18,
                                Scale = 2,
                                Value = q
                            });

                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể ghi nhận giao bù",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                saving = false;
                LoadOptions();
                return;
            }

            string warning = "";

            try
            {
                Db.Log(
                    "Ghi nhận giao bù",
                    dg,
                    "Phiếu trả " + pt +
                    "; vật tư " + v +
                    "; số lượng " + q);
            }
            catch (Exception ex)
            {
                warning =
                    "\n\nKhông ghi được nhật ký: " +
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex);
            }

            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                "Đã ghi nhận giao bù thành công.\n\n" +
                "Mã đợt giao: " + dg + "\n" +
                "Phiếu trả: " + pt + "\n" +
                "Bước tiếp theo: Kiểm tra chất lượng lô giao bù." +
                warning,

                "Ghi nhận thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
