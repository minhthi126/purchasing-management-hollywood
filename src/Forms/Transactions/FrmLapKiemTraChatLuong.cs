
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmLapKiemTraChatLuong : Form
    {
        private DataTable lines;

        private bool loading = true;
        private bool saving = false;

        private readonly string initialDot;
        private string loadedDot;

        private static readonly CultureInfo Vi =
            CultureInfo.GetCultureInfo("vi-VN");

        private static readonly Color InputColor =
            Color.FromArgb(220, 239, 226);

        private static readonly Color InputSelectedColor =
            Color.FromArgb(184, 218, 199);

        public FrmLapKiemTraChatLuong() : this(null)
        {
        }

        public FrmLapKiemTraChatLuong(string maDotGiao)
        {
            initialDot = maDotGiao;

            InitializeComponent();

            Theme.StyleGrid(grid);

            grid.AutoGenerateColumns = true;
            grid.ReadOnly = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;

            grid.SelectionMode =
                DataGridViewSelectionMode.CellSelect;

            grid.EditMode =
                DataGridViewEditMode.EditOnEnter;

            grid.CellValidating += Grid_CellValidating;
            grid.CellEndEdit += Grid_CellEndEdit;

            grid.DataError += delegate (
                object sender,
                DataGridViewDataErrorEventArgs e)
            {
                e.ThrowException = false;
                e.Cancel = true;

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,
                    "Dữ liệu nhập không hợp lệ.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            };

            Shown += delegate
            {
                Rectangle work =
                    Screen.FromControl(this).WorkingArea;

                if (Width > work.Width ||
                    Height > work.Height)
                {
                    WindowState =
                        FormWindowState.Maximized;
                }
            };

            Load += Frm_Load;
        }

        private static bool CanQC()
        {
            return Security.HasRole(
                "VT004", "VT002", "VT008");
        }

        // Lấy đúng mã đợt giao, không truyền DataRowView vào SQL.
        private string CurrentDot()
        {
            var row = cboDot.SelectedItem as DataRowView;

            if (row != null &&
                row.Row.Table.Columns.Contains("MaDotGiao"))
            {
                return Convert.ToString(
                    row["MaDotGiao"]).Trim();
            }

            return cboDot.SelectedValue is string
                ? ((string)cboDot.SelectedValue).Trim()
                : string.Empty;
        }

        private void Frm_Load(object s, EventArgs e)
        {
            loading = true;
            btnSave.Enabled = false;

            try
            {
                if (!CanQC())
                {
                    throw new InvalidOperationException(
                        "Tài khoản không có quyền kiểm tra chất lượng.");
                }

                var dt = Db.Query(@"
            SELECT d.MaDotGiao,
                   d.NgayGiao,
                   d.MaDonDatMua,
                   n.TenNCC,
                   (
                       RTRIM(d.MaDotGiao) + N' - ' +
                       RTRIM(d.MaDonDatMua) + N' - ' +
                       RTRIM(n.TenNCC) + N' - ' +
                       CONVERT(NVARCHAR(10), d.NgayGiao, 103)
                   ) AS HienThi
            FROM DOTGIAOHANG d
            JOIN DONDATMUA po
                ON po.MaDonDatMua = d.MaDonDatMua
            JOIN HOPDONGMUA h
                ON h.MaHopDong = po.MaHopDong
            JOIN NHACUNGCAP n
                ON n.MaNCC = h.MaNCC
            WHERE NOT EXISTS
            (
                SELECT 1
                FROM KIEMTRACHATLUONG k
                WHERE k.MaDotGiao = d.MaDotGiao
            )
            ORDER BY d.MaDotGiao DESC");

                cboDot.DisplayMember = "HienThi";
                cboDot.ValueMember = "MaDotGiao";
                cboDot.DataSource = dt;

                dtNgay.Value = DateTime.Today;

                if (!string.IsNullOrWhiteSpace(initialDot))
                {
                    cboDot.SelectedValue = initialDot.Trim();

                    if (!string.Equals(
                        CurrentDot(),
                        initialDot.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException(
                            "Đợt giao " + initialDot +
                            " không tồn tại hoặc đã được kiểm tra chất lượng.");
                    }

                    cboDot.Enabled = false;
                }
                else
                {
                    cboDot.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không tải được đợt giao",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            finally
            {
                loading = false;
            }

            LoadLines();
        }

        private void cboDot_SelectedIndexChanged(
            object s, EventArgs e)
        {
            if (loading || saving)
                return;

            LoadLines();
        }

        private const string LinesSql = @"
            SELECT g.MaNVL,
                   v.TenNVL,
                   v.DonViTinh,
                   g.SoLuongGiao,

                   CAST(
                       g.SoLuongGiao AS DECIMAL(18,2)
                   ) AS SoLuongDat,

                   CAST(
                       0 AS DECIMAL(18,2)
                   ) AS SoLuongKhongDat,

                   CAST(
                       N'' AS NVARCHAR(500)
                   ) AS LyDoKhongDat

            FROM CHITIETGIAOHANG g

            JOIN NGUYENVATLIEU v
                ON v.MaNVL = g.MaNVL

            WHERE g.MaDotGiao = @d

            ORDER BY g.MaNVL";

        private static SqlParameter DotParameter(string ma)
        {
            return new SqlParameter(
                "@d", SqlDbType.VarChar, 20)
            {
                Value = ma
            };
        }

        private void LoadLines()
        {
            if (loading || saving)
                return;

            btnSave.Enabled = false;
            loadedDot = null;

            grid.CancelEdit();
            grid.DataSource = null;
            lines = null;

            string ma = CurrentDot();

            if (string.IsNullOrWhiteSpace(ma))
            {
                lblHint.Text =
                    "Không có đợt giao hàng cần kiểm tra QC.";
                return;
            }

            try
            {
                lines = Db.Query(
                    LinesSql,
                    DotParameter(ma));

                grid.DataSource = lines;

                FormatQCGrid();

                loadedDot = ma;

                lblHint.Text =
                    "Nhập số lượng không đạt và lý do ở cột xanh; " +
                    "số lượng đạt được tính tự động.";

                btnSave.Enabled = lines.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                grid.DataSource = null;
                lines = null;

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không tải được vật tư",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void FormatQCGrid()
        {
            grid.EnableHeadersVisualStyles = false;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            grid.RowHeadersVisible = false;

            foreach (DataGridViewColumn col in grid.Columns)
            {
                col.ReadOnly = true;

                col.SortMode =
                    DataGridViewColumnSortMode.NotSortable;

                col.HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleLeft;

                col.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleLeft;
            }

            SetColumn("MaNVL", "Mã nguyên vật liệu", 90);
            SetColumn("TenNVL", "Nguyên vật liệu", 140);
            SetColumn("DonViTinh", "ĐVT", 45);
            SetColumn("SoLuongGiao", "SL giao", 65);
            SetColumn("SoLuongDat", "SL đạt", 65);
            SetColumn("SoLuongKhongDat", "SL không đạt", 80);
            SetColumn("LyDoKhongDat", "Lý do không đạt", 350);

            foreach (string key in new[]
            {
                "DonViTinh",
                "SoLuongGiao",
                "SoLuongDat",
                "SoLuongKhongDat"
            })
            {
                if (!grid.Columns.Contains(key))
                    continue;

                var col = grid.Columns[key];

                col.HeaderCell.Style.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                col.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                if (key != "DonViTinh")
                {
                    col.DefaultCellStyle.Format = "#,##0.##";
                    col.DefaultCellStyle.FormatProvider = Vi;
                }
            }

            // Chỉ cho nhập số lượng không đạt và lý do.
            StyleInputColumn("SoLuongKhongDat");
            StyleInputColumn("LyDoKhongDat");

            grid.Columns["SoLuongKhongDat"]
                .DefaultCellStyle.Format = "0.##";

            grid.Columns["LyDoKhongDat"]
                .DefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;

            var reasonColumn =
                grid.Columns["LyDoKhongDat"]
                    as DataGridViewTextBoxColumn;

            if (reasonColumn != null)
                reasonColumn.MaxInputLength = 500;

            grid.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void SetColumn(
            string name,
            string header,
            float weight)
        {
            if (!grid.Columns.Contains(name))
                return;

            var col = grid.Columns[name];

            col.HeaderText = header;
            col.FillWeight = weight;
            col.MinimumWidth = 55;
        }

        private void StyleInputColumn(string name)
        {
            if (!grid.Columns.Contains(name))
                return;

            var col = grid.Columns[name];

            col.ReadOnly = false;

            col.HeaderCell.Style.BackColor =
                InputColor;

            col.DefaultCellStyle.BackColor =
                InputColor;

            col.DefaultCellStyle.SelectionBackColor =
                InputSelectedColor;

            col.DefaultCellStyle.ForeColor =
                Color.FromArgb(23, 76, 60);

            col.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(23, 76, 60);
        }

        private void Grid_CellValidating(
            object sender,
            DataGridViewCellValidatingEventArgs e)
        {
            if (loading ||
                e.RowIndex < 0 ||
                e.ColumnIndex < 0)
                return;

            string field =
                grid.Columns[e.ColumnIndex].DataPropertyName;

            if (field != "SoLuongKhongDat")
                return;

            decimal bad;

            string value =
                Convert.ToString(e.FormattedValue).Trim();

            decimal giao = Convert.ToDecimal(
                grid.Rows[e.RowIndex]
                    .Cells["SoLuongGiao"].Value);

            bool valid = decimal.TryParse(
                value,
                NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowLeadingSign,
                Vi,
                out bad);

            if (!valid ||
                bad < 0 ||
                bad > giao ||
                decimal.Round(bad, 2) != bad)
            {
                grid.Rows[e.RowIndex]
                    .Cells[e.ColumnIndex].ErrorText =
                    "Số lượng không đạt phải từ 0 đến " +
                    giao.ToString("0.##", Vi) +
                    ", tối đa 2 chữ số thập phân.";

                e.Cancel = true;

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,
                    grid.Rows[e.RowIndex]
                        .Cells[e.ColumnIndex].ErrorText,
                    "Số lượng không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            grid.Rows[e.RowIndex]
                .Cells[e.ColumnIndex].ErrorText = "";
        }

        private void Grid_CellEndEdit(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (loading ||
                e.RowIndex < 0 ||
                e.ColumnIndex < 0)
                return;

            if (grid.Columns[e.ColumnIndex].DataPropertyName
                != "SoLuongKhongDat")
                return;

            var view = grid.Rows[e.RowIndex]
                .DataBoundItem as DataRowView;

            if (view == null)
                return;

            view.EndEdit();

            decimal giao = Convert.ToDecimal(
                view["SoLuongGiao"]);

            decimal bad = Convert.ToDecimal(
                view["SoLuongKhongDat"]);

            view["SoLuongDat"] = giao - bad;

            view.EndEdit();

            grid.InvalidateRow(e.RowIndex);
        }

        private static SqlParameter QuantityParameter(
            string name, decimal amount)
        {
            return new SqlParameter(
                name, SqlDbType.Decimal)
            {
                Precision = 18,
                Scale = 2,
                Value = amount
            };
        }

        private void btnSave_Click(object s, EventArgs e)
        {
            if (loading || saving)
                return;

            if (!CanQC())
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Chỉ QC, Trưởng phòng thu mua hoặc " +
                    "Quản trị hệ thống được ghi nhận kết quả QC.");
                return;
            }

            if (lines == null || lines.Rows.Count == 0)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Đợt giao chưa có chi tiết.");
                return;
            }

            string maDot = CurrentDot();

            if (string.IsNullOrWhiteSpace(maDot) ||
                !string.Equals(
                    maDot,
                    loadedDot,
                    StringComparison.OrdinalIgnoreCase))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Đợt giao đã thay đổi. Vui lòng tải lại dữ liệu.");
                return;
            }

            if (!grid.EndEdit())
                return;

            BindingContext[lines].EndCurrentEdit();

            DateTime ngayKT = dtNgay.Value.Date;

            bool fail = false;

            // Kiểm tra toàn bộ số liệu trước khi lưu.
            foreach (DataRow r in lines.Rows)
            {
                decimal giao;
                decimal bad;

                if (r["SoLuongGiao"] == DBNull.Value ||
                    r["SoLuongKhongDat"] == DBNull.Value)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Số lượng không được để trống.");
                    return;
                }

                giao = Convert.ToDecimal(r["SoLuongGiao"]);
                bad = Convert.ToDecimal(r["SoLuongKhongDat"]);

                if (bad < 0 ||
                    bad > giao ||
                    decimal.Round(bad, 2) != bad)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Số lượng không đạt không hợp lệ ở " +
                        r["MaNVL"]);
                    return;
                }

                r["SoLuongDat"] = giao - bad;

                if (bad > 0)
                {
                    fail = true;

                    string reason = Convert.ToString(
                        r["LyDoKhongDat"]).Trim();

                    if (string.IsNullOrWhiteSpace(reason))
                    {
                        QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                            "Vui lòng nhập lý do không đạt cho " +
                            r["MaNVL"] + ".",
                            "Thiếu thông tin",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    if (reason.Length > 500)
                    {
                        QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                            "Lý do không đạt không được vượt 500 ký tự.");
                        return;
                    }

                    r["LyDoKhongDat"] = reason;
                }
            }

            if (QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                this,
                "Xác nhận lưu kết quả kiểm tra chất lượng " +
                "cho đợt giao " + maDot + "?\n\n" +
                (fail
                    ? "Đợt giao có nguyên vật liệu không đạt."
                    : "Toàn bộ nguyên vật liệu đạt yêu cầu."),
                "Xác nhận kết quả QC",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2)
                != DialogResult.Yes)
            {
                return;
            }

            saving = true;
            btnSave.Enabled = false;

            string code = null;
            bool committed = false;

            try
            {
                using (var c = Db.Open())
                using (var tx = c.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    // Khóa đợt giao trong thời gian ghi nhận QC.
                    DateTime ngayGiao;

                    using (var cmd = new SqlCommand(@"
                        SELECT NgayGiao
                        FROM DOTGIAOHANG
                            WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaDotGiao = @d",
                        c, tx))
                    {
                        cmd.Parameters.Add(
                            DotParameter(maDot));

                        object result = cmd.ExecuteScalar();

                        if (result == null ||
                            result == DBNull.Value)
                        {
                            throw new InvalidOperationException(
                                "Không tìm thấy đợt giao hàng.");
                        }

                        ngayGiao =
                            Convert.ToDateTime(result).Date;
                    }

                    if (ngayKT < ngayGiao)
                    {
                        throw new InvalidOperationException(
                            "Ngày kiểm tra không được trước ngày giao hàng.");
                    }

                    // Ngăn ghi nhận QC trùng đợt giao.
                    using (var cmd = new SqlCommand(@"
                        SELECT COUNT(*)
                        FROM KIEMTRACHATLUONG
                            WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaDotGiao = @d",
                        c, tx))
                    {
                        cmd.Parameters.Add(
                            DotParameter(maDot));

                        if (Convert.ToInt32(
                            cmd.ExecuteScalar()) > 0)
                        {
                            throw new InvalidOperationException(
                                "Đợt giao đã được kiểm tra QC. " +
                                "Không thể ghi nhận lần nữa.");
                        }
                    }

                    // Đọc lại chi tiết giao hàng trong transaction.
                    var fresh = new DataTable();

                    using (var cmd = new SqlCommand(
                        LinesSql, c, tx))
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        cmd.Parameters.Add(
                            DotParameter(maDot));

                        da.Fill(fresh); Db.TrimFixedCodes(fresh);
                    }

                    if (fresh.Rows.Count != lines.Rows.Count)
                    {
                        throw new InvalidOperationException(
                            "Chi tiết đợt giao đã thay đổi. " +
                            "Vui lòng mở lại form QC.");
                    }

                    foreach (DataRow r in lines.Rows)
                    {
                        DataRow current = null;

                        foreach (DataRow item in fresh.Rows)
                        {
                            if (string.Equals(
                                Convert.ToString(item["MaNVL"]).Trim(),
                                Convert.ToString(r["MaNVL"]).Trim(),
                                StringComparison.OrdinalIgnoreCase))
                            {
                                current = item;
                                break;
                            }
                        }

                        if (current == null ||
                            Convert.ToDecimal(
                                current["SoLuongGiao"]) !=
                            Convert.ToDecimal(
                                r["SoLuongGiao"]))
                        {
                            throw new InvalidOperationException(
                                "Số lượng giao đã thay đổi ở vật tư " +
                                r["MaNVL"] +
                                ". Vui lòng mở lại form QC.");
                        }
                    }

                    code = CodeGenerator.Next(
                        c,
                        tx,
                        "KIEMTRACHATLUONG",
                        "MaKiemTra",
                        "KT",
                        3);

                    // Lưu thông tin lần kiểm tra chất lượng.
                    using (var cmd = new SqlCommand(@"
                        INSERT INTO KIEMTRACHATLUONG
                        (
                            MaKiemTra,
                            NgayKiemTra,
                            SoPhieuKhongDat,
                            GhiChu,
                            MaDotGiao,
                            MaNV
                        )
                        VALUES
                        (
                            @m,
                            @n,
                            @p,
                            N'Kiểm tra đầu vào trên hệ thống.',
                            @d,
                            @nv
                        )", c, tx))
                    {
                        cmd.Parameters.AddWithValue(
                            "@m", code);

                        cmd.Parameters.Add(
                            "@n", SqlDbType.Date).Value =
                            ngayKT;

                        cmd.Parameters.Add(
                            "@p", SqlDbType.NVarChar, 50).Value =
                            fail
                                ? (object)("PKD/" + code)
                                : DBNull.Value;

                        cmd.Parameters.Add(
                            DotParameter(maDot));

                        cmd.Parameters.AddWithValue(
                            "@nv", Session.MaNV);

                        cmd.ExecuteNonQuery();
                    }

                    // Lưu kết quả QC từng nguyên vật liệu.
                    foreach (DataRow r in lines.Rows)
                    {
                        decimal ok = Convert.ToDecimal(
                            r["SoLuongDat"]);

                        decimal bad = Convert.ToDecimal(
                            r["SoLuongKhongDat"]);

                        using (var cmd = new SqlCommand(@"
                            INSERT INTO CHITIETKIEMTRACHATLUONG
                            (
                                MaKiemTra,
                                MaNVL,
                                SoLuongDat,
                                SoLuongKhongDat,
                                LyDoKhongDat
                            )
                            VALUES
                            (
                                @k,
                                @v,
                                @ok,
                                @bad,
                                @ly
                            )", c, tx))
                        {
                            cmd.Parameters.AddWithValue(
                                "@k", code);

                            cmd.Parameters.AddWithValue(
                                "@v", r["MaNVL"]);

                            cmd.Parameters.Add(
                                QuantityParameter("@ok", ok));

                            cmd.Parameters.Add(
                                QuantityParameter("@bad", bad));

                            cmd.Parameters.Add(
                                "@ly",
                                SqlDbType.NVarChar,
                                500).Value =
                                bad > 0
                                    ? (object)Convert.ToString(
                                        r["LyDoKhongDat"])
                                    : DBNull.Value;

                            cmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                    committed = true;
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể lưu QC",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                saving = false;

                if (!committed)
                    btnSave.Enabled = true;
            }

            if (!committed)
                return;

            // Ghi nhật ký sau khi transaction đã commit.
            string logWarning = "";

            try
            {
                Db.Log(
                    "Hoàn tất QC",
                    code,
                    "Đợt giao " + maDot +
                    (fail
                        ? "; có hàng không đạt"
                        : "; đạt toàn bộ"));
            }
            catch (Exception ex)
            {
                logWarning =
                    "\n\nLưu ý: Không ghi được nhật ký: " +
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex);
            }

            string message =
                "Đã lưu kết quả kiểm tra chất lượng.\n\n" +
                "Mã kiểm tra: " + code + "\n" +
                "Đợt giao: " + maDot + "\n" +
                "Kết quả: " +
                (fail
                    ? "Có nguyên vật liệu không đạt."
                    : "Đạt toàn bộ.") +
                "\n\n" +
                (fail
                    ? "Bước tiếp theo: Nhập kho phần đạt " +
                      "và xử lý trả hàng không đạt."
                    : "Bước tiếp theo: Ghi nhận nhập kho.") +
                logWarning;

            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                this,
                message,
                "Ghi nhận QC thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
