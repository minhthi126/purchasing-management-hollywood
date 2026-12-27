
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Collections.Generic;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public class FrmLapPhieuTra : Form
    {
        private ComboBox cboQC;
        private Label lblInfo;
        private DataGridView grid;
        private Button btnSave;
        private DataTable data;

        private bool loading = true;
        private bool saving;

        private string loadedQC;

        private const string LinesSql = @"
            SELECT
                c.MaNVL,
                v.TenNVL,
                v.DonViTinh,
                c.SoLuongKhongDat,
                ISNULL(t.DaTra,0) AS DaTra,
                CAST(c.SoLuongKhongDat -
                     ISNULL(t.DaTra,0)
                     AS DECIMAL(18,2)) AS ConLai,
                c.LyDoKhongDat

            FROM CHITIETKIEMTRACHATLUONG c

            JOIN NGUYENVATLIEU v
                ON v.MaNVL = c.MaNVL

            OUTER APPLY
            (
                SELECT SUM(p.SoLuongTra) AS DaTra
                FROM CHITIETPHIEUTRAHANG p
                WHERE p.MaKiemTra = c.MaKiemTra
                  AND p.MaNVL = c.MaNVL
            ) t

            WHERE c.MaKiemTra = @k
              AND c.SoLuongKhongDat > ISNULL(t.DaTra,0)

            ORDER BY c.MaNVL";

        public FrmLapPhieuTra()
        {
            var root = TraHangUi.Khung(
                this, "Lập phiếu trả hàng", 1120, 650);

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

            cboQC = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle =
                    ComboBoxStyle.DropDownList,
                DropDownWidth = 850
            };

            lblInfo = TraHangUi.Nhan(
                "Vui lòng chọn kết quả kiểm tra.");

            top.Controls.Add(
                TraHangUi.Nhan(
                    "Kết quả kiểm tra còn vật tư cần trả"),
                0, 0);

            top.Controls.Add(cboQC, 0, 1);
            top.Controls.Add(lblInfo, 0, 2);

            root.Controls.Add(top, 0, 1);

            grid = TraHangUi.Bang();

            grid.ReadOnly = false;

            grid.SelectionMode =
                DataGridViewSelectionMode.CellSelect;

            grid.EditMode =
                DataGridViewEditMode.EditOnEnter;

            root.Controls.Add(grid, 0, 2);

            btnSave = TraHangUi.Nut(
                "LƯU PHIẾU TRẢ HÀNG", true);

            btnSave.Enabled = false;

            var close = TraHangUi.Nut("Hủy", false);

            close.CausesValidation = false;
            close.DialogResult = DialogResult.Cancel;

            root.Controls.Add(
                TraHangUi.ThanhNut(btnSave, close),
                0, 3);

            CancelButton = close;

            cboQC.SelectedIndexChanged += delegate
            {
                if (!loading && !saving)
                    LoadLines();
            };

            grid.CellValidating += ValidateCell;
            grid.CellParsing += ParseCell;

            grid.DataError += delegate (
                object sender,
                DataGridViewDataErrorEventArgs e)
            {
                e.ThrowException = false;
                e.Cancel = true;
            };

            btnSave.Click += delegate { Save(); };

            Load += delegate { LoadOptions(); };
        }

        private static bool CanWarehouse()
        {
            return Security.HasRole("VT005", "VT008");
        }

        private string MaQC()
        {
            var r = cboQC.SelectedItem as DataRowView;

            return r == null
                ? ""
                : Convert.ToString(
                    r["MaKiemTra"]).Trim();
        }

        private void LoadOptions()
        {
            loading = true;
            btnSave.Enabled = false;

            try
            {
                if (!CanWarehouse())
                    throw new Exception(
                        "Tài khoản không có quyền lập phiếu trả.");

                var dt = Db.Query(@"
                    SELECT
                        k.MaKiemTra,
                        k.NgayKiemTra,
                        k.SoPhieuKhongDat,

                        RTRIM(k.MaKiemTra) + N' - ' +
                        RTRIM(dg.MaDotGiao) + N' - ' +
                        RTRIM(dg.MaDonDatMua) + N' - ' +
                        n.TenNCC AS HienThi

                    FROM KIEMTRACHATLUONG k

                    JOIN DOTGIAOHANG dg
                        ON dg.MaDotGiao = k.MaDotGiao

                    JOIN DONDATMUA d
                        ON d.MaDonDatMua = dg.MaDonDatMua

                    JOIN HOPDONGMUA h
                        ON h.MaHopDong = d.MaHopDong

                    JOIN NHACUNGCAP n
                        ON n.MaNCC = h.MaNCC

                    WHERE EXISTS
                    (
                        SELECT 1
                        FROM CHITIETKIEMTRACHATLUONG c
                        WHERE c.MaKiemTra = k.MaKiemTra
                          AND c.SoLuongKhongDat >
                          ISNULL(
                          (
                              SELECT SUM(t.SoLuongTra)
                              FROM CHITIETPHIEUTRAHANG t
                              WHERE t.MaKiemTra = c.MaKiemTra
                                AND t.MaNVL = c.MaNVL
                          ),0)
                    )

                    ORDER BY k.NgayKiemTra DESC,
                             k.MaKiemTra DESC");

                cboQC.DisplayMember = "HienThi";
                cboQC.ValueMember = "MaKiemTra";
                cboQC.DataSource = dt;
                cboQC.SelectedIndex = -1;

                cboQC.Enabled = dt.Rows.Count > 0;

                lblInfo.Text = dt.Rows.Count == 0

                    ? "Không còn vật tư không đạt cần trả hàng."

                    : "Chọn kết quả kiểm tra. " +
                      "Nhập số lượng trả tại cột xanh. " +
                      "Phương án khắc phục: Giao bù.";
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể tải dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
            }
            finally
            {
                loading = false;
            }
        }

        private void LoadLines()
        {
            loading = true;
            btnSave.Enabled = false;
            loadedQC = null;
            data = null;

            try
            {
                grid.CancelEdit();
                grid.DataSource = null;

                string ma = MaQC();

                if (ma == "")
                    return;

                data = Db.Query(
                    LinesSql,
                    new SqlParameter("@k", ma));

                data.Columns.Add(
                    "TraLanNay", typeof(decimal));

                foreach (DataRow r in data.Rows)
                    r["TraLanNay"] = 0M;

                grid.DataSource = data;

                TraHangUi.Cot(
                    grid,
                    "MaNVL|Mã NVL|75|L",
                    "TenNVL|Nguyên vật liệu|145|L",
                    "DonViTinh|ĐVT|45|C",
                    "SoLuongKhongDat|SL không đạt|80|C",
                    "DaTra|SL đã trả|65|C",
                    "ConLai|SL còn phải trả|90|C",
                    "TraLanNay|SL trả hàng|90|C",
                    "LyDoKhongDat|Lý do không đạt|180|L");

                foreach (DataGridViewColumn col
                    in grid.Columns)
                {
                    col.ReadOnly =
                        col.Name != "TraLanNay";
                }

                var edit = grid.Columns["TraLanNay"];

                edit.DefaultCellStyle.BackColor =
                    TraHangUi.Input;

                edit.HeaderCell.Style.BackColor =
                    TraHangUi.Input;

                edit.DefaultCellStyle.Format = "0.##";

                loadedQC = ma;

                btnSave.Enabled = data.Rows.Count > 0;

                lblInfo.Text = data.Rows.Count == 0

                    ? "Kết quả kiểm tra này đã được trả đủ."

                    : "Nhập số lượng trả tại cột xanh. " +
                      "Phương án khắc phục: Giao bù.";
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể tải chi tiết");
            }
            finally
            {
                loading = false;
            }
        }

        private static bool ReadQty(
            object value, out decimal q)
        {
            return decimal.TryParse(
                Convert.ToString(
                    value, TraHangUi.Vi).Trim(),

                NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowLeadingSign,

                TraHangUi.Vi, out q);
        }

        private void ValidateCell(
            object sender,
            DataGridViewCellValidatingEventArgs e)
        {
            if (loading || saving ||
                e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                grid.Columns[e.ColumnIndex].Name
                    != "TraLanNay")
                return;

            decimal max = Convert.ToDecimal(
                grid.Rows[e.RowIndex]
                    .Cells["ConLai"].Value);

            decimal q;

            if (!ReadQty(e.FormattedValue, out q) ||
                q < 0 || q > max ||
                decimal.Round(q, 2) != q)
            {
                e.Cancel = true;

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Số lượng trả phải từ 0 đến " +
                    max.ToString("0.##", TraHangUi.Vi) +
                    " và tối đa 2 chữ số thập phân.",
                    "Số lượng không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void ParseCell(
            object sender,
            DataGridViewCellParsingEventArgs e)
        {
            if (e.ColumnIndex < 0 ||
                grid.Columns[e.ColumnIndex].Name
                    != "TraLanNay")
                return;

            decimal q;

            if (ReadQty(e.Value, out q))
            {
                e.Value = q;
                e.ParsingApplied = true;
            }
        }

        private void Save()
        {
            if (loading || saving)
                return;

            if (!CanWarehouse())
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Tài khoản không có quyền lập phiếu trả.");
                return;
            }

            string ma = MaQC();

            if (ma == "" || ma != loadedQC ||
                data == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Vui lòng chọn kết quả kiểm tra.");
                return;
            }

            var quantities =
                new Dictionary<string, decimal>(
                    StringComparer.OrdinalIgnoreCase);

            string confirm =
                "Xác nhận lập phiếu trả hàng cho " +
                ma + "?\n\n";

            try
            {
                if (!grid.EndEdit())
                    return;

                grid.BindingContext[data].EndCurrentEdit();

                foreach (DataRow r in data.Rows)
                {
                    decimal q =
                        Convert.ToDecimal(r["TraLanNay"]);

                    decimal max =
                        Convert.ToDecimal(r["ConLai"]);

                    if (q < 0 || q > max ||
                        decimal.Round(q, 2) != q)
                        throw new Exception(
                            "Số lượng trả không hợp lệ.");

                    if (q == 0)
                        continue;

                    quantities.Add(
                        Convert.ToString(
                            r["MaNVL"]).Trim(), q);

                    confirm +=
                        r["TenNVL"] + ": " +
                        q.ToString("0.##", TraHangUi.Vi) +
                        " " + r["DonViTinh"] + "\n";
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex));
                return;
            }

            if (quantities.Count == 0)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Cần nhập số lượng trả lớn hơn 0 " +
                    "cho ít nhất một vật tư.");
                return;
            }

            confirm += "\nPhương án khắc phục: Giao bù.";

            if (QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                this, confirm,
                "Xác nhận lập phiếu trả",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2)
                != DialogResult.Yes)
                return;

            saving = true;
            btnSave.Enabled = false;
            cboQC.Enabled = false;

            string code = null;

            try
            {
                using (var c = Db.Open())
                using (var tx = c.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    using (var cmd = new SqlCommand(@"
                        SELECT CASE
                            WHEN NgayKiemTra <=
                                 CAST(GETDATE() AS DATE)
                            THEN 1 ELSE 0 END
                        FROM KIEMTRACHATLUONG
                            WITH (UPDLOCK,HOLDLOCK)
                        WHERE MaKiemTra = @k",
                        c, tx))
                    {
                        cmd.Parameters.AddWithValue("@k", ma);

                        object result = cmd.ExecuteScalar();

                        if (result == null ||
                            result == DBNull.Value ||
                            Convert.ToInt32(result) != 1)
                            throw new Exception(
                                "Kết quả kiểm tra hoặc ngày lập " +
                                "phiếu trả không hợp lệ.");
                    }

                    var fresh = new DataTable();

                    using (var cmd = new SqlCommand(
                        LinesSql, c, tx))
                    using (var da =
                        new SqlDataAdapter(cmd))
                    {
                        cmd.Parameters.AddWithValue("@k", ma);
                        da.Fill(fresh); Db.TrimFixedCodes(fresh);
                    }

                    var verified =
                        new HashSet<string>(
                            StringComparer.OrdinalIgnoreCase);

                    foreach (DataRow r in fresh.Rows)
                    {
                        string v = Convert.ToString(
                            r["MaNVL"]).Trim();

                        decimal q;

                        if (!quantities.TryGetValue(v, out q))
                            continue;

                        if (q > Convert.ToDecimal(r["ConLai"]))
                            throw new Exception(
                                "Số lượng còn lại đã thay đổi.");

                        verified.Add(v);
                    }

                    if (verified.Count != quantities.Count)
                        throw new Exception(
                            "Dữ liệu đã thay đổi. " +
                            "Vui lòng kiểm tra lại.");

                    code = CodeGenerator.Next(
                        c, tx,
                        "PHIEUTRAHANG",
                        "MaPhieuTra", "PT", 3);

                    using (var cmd = new SqlCommand(@"
                        INSERT INTO PHIEUTRAHANG
                        (
                            MaPhieuTra, NgayTra,
                            LyDoTra, GhiChu, MaNV
                        )
                        VALUES
                        (
                            @p, CAST(GETDATE() AS DATE),
                            N'Hàng không đạt QC đầu vào',
                            N'Lập từ kết quả kiểm tra QC.',
                            @nv
                        )", c, tx))
                    {
                        cmd.Parameters.AddWithValue("@p", code);

                        cmd.Parameters.AddWithValue(
                            "@nv", Session.MaNV);

                        cmd.ExecuteNonQuery();
                    }

                    foreach (var item in quantities)
                    {
                        using (var cmd = new SqlCommand(@"
                            INSERT INTO CHITIETPHIEUTRAHANG
                            (
                                MaPhieuTra, MaKiemTra,
                                MaNVL, SoLuongTra,
                                PhuongAnKhacPhuc
                            )
                            VALUES
                            (
                                @p,@k,@v,@q,N'Giao bù'
                            )", c, tx))
                        {
                            cmd.Parameters.AddWithValue(
                                "@p", code);

                            cmd.Parameters.AddWithValue(
                                "@k", ma);

                            cmd.Parameters.AddWithValue(
                                "@v", item.Key);

                            cmd.Parameters.Add(
                                new SqlParameter(
                                    "@q", SqlDbType.Decimal)
                                {
                                    Precision = 18,
                                    Scale = 2,
                                    Value = item.Value
                                });

                            cmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể lập phiếu trả",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                saving = false;
                cboQC.Enabled = true;
                LoadLines();
                return;
            }

            string warning = "";

            try
            {
                Db.Log(
                    "Lập phiếu trả NCC",
                    code,
                    "Trả hàng theo QC " + ma +
                    "; phương án giao bù");
            }
            catch (Exception ex)
            {
                warning =
                    "\n\nKhông ghi được nhật ký: " +
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex);
            }

            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                "Đã lập phiếu trả hàng thành công.\n\n" +
                "Mã phiếu trả: " + code + "\n" +
                "Mã kiểm tra: " + ma + "\n" +
                "Bước tiếp theo: Theo dõi nhà cung cấp giao bù." +
                warning,
                "Ghi nhận thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
