using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmGhiNhanGiaoHang : Form
    {
        private DataTable lines;
        private bool loading = true;
        private bool saving;
        private string loadedPO;
        private readonly string initialPO;

        public FrmGhiNhanGiaoHang() : this(null) { }

        public FrmGhiNhanGiaoHang(string maDonDatMua)
        {
            initialPO = maDonDatMua;
            InitializeComponent();
            Theme.StyleGrid(grid);
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = false;
            grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            grid.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.EnableHeadersVisualStyles = false;
            lblGuide.Text = "Giao thông thường không bao gồm giao bù. Nhập số lượng tại cột xanh; nhập 0 nếu không giao vật tư đó.";
            Shown += delegate
            {
                System.Drawing.Rectangle work = Screen.FromControl(this).WorkingArea;
                if (Width > work.Width || Height > work.Height)
                    WindowState = FormWindowState.Maximized;
            };
            Load += Frm_Load;
        }

        private static bool CanReceive()
        {
            return Security.HasRole("VT001", "VT002", "VT005", "VT008");
        }

        private string CurrentPO()
        {
            var row = cboPO.SelectedItem as DataRowView;
            if (row != null && row.Row.Table.Columns.Contains("MaDonDatMua"))
                return Convert.ToString(row["MaDonDatMua"]).Trim();
            return cboPO.SelectedValue is string
                ? ((string)cboPO.SelectedValue).Trim() : string.Empty;
        }

        void Frm_Load(object s, EventArgs e)
        {
            loading = true;
            btnSave.Enabled = false;
            try
            {
                if (!CanReceive())
                    throw new InvalidOperationException("Tài khoản không có quyền ghi nhận giao hàng.");

                var dt = Db.Query(@"SELECT d.MaDonDatMua,n.TenNCC,d.NgayGiaoYeuCau,
                    d.MaDonDatMua+N' · '+n.TenNCC+N' · hạn '+
                    CONVERT(NVARCHAR(10),d.NgayGiaoYeuCau,103) AS HienThi
                    FROM DONDATMUA d
                    JOIN HOPDONGMUA h ON h.MaHopDong=d.MaHopDong
                    JOIN NHACUNGCAP n ON n.MaNCC=h.MaNCC
                    WHERE d.NgayGuiNCC IS NOT NULL AND d.TrangThai=N'Đã gửi NCC'
                    ORDER BY d.NgayGiaoYeuCau DESC,d.MaDonDatMua DESC");

                cboPO.DisplayMember = "HienThi";
                cboPO.ValueMember = "MaDonDatMua";
                cboPO.DataSource = dt;
                dtNgay.Value = DateTime.Today;

                if (!string.IsNullOrWhiteSpace(initialPO))
                {
                    cboPO.SelectedValue = initialPO;
                    if (!string.Equals(CurrentPO(), initialPO.Trim(), StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("Đơn " + initialPO + " không còn đủ điều kiện ghi nhận giao hàng.");
                    cboPO.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine(ex.ToString());
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, ex is SqlException
                    ? "Không tải được danh sách đơn đặt mua. Vui lòng kiểm tra kết nối hoặc liên hệ quản trị hệ thống." : QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không tải được đơn đặt mua", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            finally { loading = false; }
            LoadLines();
        }

        private void cboPO_SelectedIndexChanged(object s, EventArgs e)
        {
            if (!loading && !saving) LoadLines();
        }

        // Tổng giao thực tế gồm cả giao bù. Tách riêng phần giao bù
        // theo MaDotGiao + MaNVL, kể cả khi cùng đợt có hàng giao thường.
        // Dùng chung truy vấn cho hiển thị và kiểm tra lại trong transaction.
        private const string LinesSql = @"SELECT
            c.MaNVL, v.TenNVL, v.DonViTinh, c.SoLuongDatMua,
            t.DaGiao AS DaGiao, ISNULL(b.DaGiaoBu,0) AS DaGiaoBu,
            CAST(c.SoLuongDatMua-t.DaGiao AS DECIMAL(18,2)) AS ConLai,
            CAST(c.SoLuongDatMua-t.DaGiao AS DECIMAL(18,2)) AS SoLuongGiaoLanNay
            FROM CHITIETDONDATMUA c
            JOIN NGUYENVATLIEU v ON v.MaNVL=c.MaNVL
            OUTER APPLY (
                SELECT CAST(SUM(x.SoLuongGiao) AS DECIMAL(28,2)) AS DaGiaoTong
                FROM DOTGIAOHANG d
                JOIN CHITIETGIAOHANG x ON x.MaDotGiao=d.MaDotGiao
                WHERE d.MaDonDatMua=c.MaDonDatMua AND x.MaNVL=c.MaNVL
            ) g
            OUTER APPLY (
                SELECT CAST(SUM(x.SoLuongBu) AS DECIMAL(28,2)) AS DaGiaoBu
                FROM DOTGIAOHANG d
                JOIN VW_GIAOBUTHEOPHIEUTRA x ON x.MaDotGiao=d.MaDotGiao
                WHERE d.MaDonDatMua=c.MaDonDatMua AND x.MaNVL=c.MaNVL
            ) b
            CROSS APPLY (
                SELECT ISNULL(g.DaGiaoTong,0)-ISNULL(b.DaGiaoBu,0) AS DaGiao
            ) t
            WHERE c.MaDonDatMua=@m AND c.SoLuongDatMua>t.DaGiao
            ORDER BY c.MaNVL";

        private static SqlParameter POParameter(string ma)
        {
            return new SqlParameter("@m", SqlDbType.VarChar, 20) { Value = ma };
        }

        void LoadLines()
        {
            if (loading || saving) return;
            btnSave.Enabled = false;
            loadedPO = null;
            grid.CancelEdit();
            grid.DataSource = null;
            lines = null;
            string ma = CurrentPO();
            if (string.IsNullOrWhiteSpace(ma)) return;
            try
            {
                lines = Db.Query(LinesSql, POParameter(ma));
                grid.DataSource = lines;
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    string field = string.IsNullOrEmpty(col.DataPropertyName) ? col.Name : col.DataPropertyName;
                    col.ReadOnly = field != "SoLuongGiaoLanNay";
                }
                FormatDeliveryGrid();
                loadedPO = ma;
                btnSave.Enabled = lines.Rows.Count > 0;
                lblGuide.Text = lines.Rows.Count > 0
                    ? "Giao thông thường không bao gồm giao bù. Nhập số lượng tại cột xanh; nhập 0 nếu không giao vật tư đó."
                    : "Đơn không còn vật tư cần giao thông thường. Hàng cần giao bù được xử lý tại Trả hàng & giao bù.";
            }
            catch (Exception ex)
            {
                grid.DataSource = null;
                lines = null;
                System.Diagnostics.Trace.WriteLine(ex.ToString());
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Không tải được danh sách vật tư. Vui lòng kiểm tra kết nối hoặc liên hệ quản trị hệ thống.",
                    "Không tải được vật tư", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Chỉ định dạng giao diện, không thay đổi dữ liệu hoặc nghiệp vụ lưu.
        private void FormatDeliveryGrid()
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.EnableHeadersVisualStyles = false;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                string field = string.IsNullOrEmpty(col.DataPropertyName)
                    ? col.Name : col.DataPropertyName;
                switch (field)
                {
                    case "MaNVL":
                        col.HeaderText = "Mã nguyên vật liệu";
                        col.FillWeight = 16F;
                        col.MinimumWidth = 95;
                        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                        break;
                    case "TenNVL":
                        col.HeaderText = "Nguyên vật liệu";
                        col.FillWeight = 26F;
                        col.MinimumWidth = 125;
                        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                        break;
                    case "DonViTinh":
                        col.HeaderText = "ĐVT";
                        col.FillWeight = 8F;
                        col.MinimumWidth = 50;
                        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        break;
                    case "SoLuongDatMua":
                    case "DaGiao":
                    case "DaGiaoBu":
                    case "ConLai":
                    case "SoLuongGiaoLanNay":
                        col.HeaderText = field == "SoLuongDatMua" ? "SL đặt mua"
                            : field == "DaGiao" ? "Đã giao thường"
                            : field == "DaGiaoBu" ? "Đã giao bù"
                            : field == "ConLai" ? "Còn giao thường" : "Giao lần này";
                        col.FillWeight = field == "SoLuongGiaoLanNay" ? 16F : 14F;
                        col.MinimumWidth = 80;
                        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        col.DefaultCellStyle.Format = "0.##";
                        col.DefaultCellStyle.FormatProvider = CultureInfo.CurrentCulture;
                        if (field == "SoLuongGiaoLanNay")
                        {
                            col.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(215, 237, 224);
                            col.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(23, 76, 60);
                            col.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(188, 222, 202);
                            col.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(23, 76, 60);
                            col.HeaderCell.Style.BackColor = System.Drawing.Color.FromArgb(215, 237, 224);
                        }
                        break;
                }
            }
        }

        private void btnSave_Click(object s, EventArgs e)
        {
            if (loading || saving) return;
            if (!CanReceive())
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Chỉ Thu mua, Trưởng phòng thu mua, Kho hoặc Quản trị hệ thống được ghi nhận giao hàng.");
                return;
            }
            string ma = CurrentPO();
            if (string.IsNullOrWhiteSpace(ma) || ma != loadedPO || lines == null || lines.Rows.Count == 0)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Đơn đã giao đủ hoặc chưa có chi tiết hợp lệ.");
                return;
            }
            if (!grid.EndEdit()) return;
            var manager = BindingContext[lines] as CurrencyManager;
            if (manager != null) manager.EndCurrentEdit();

            // Kiểm tra dữ liệu nhập trước khi mở transaction.
            var quantities = new System.Collections.Generic.Dictionary<string, decimal>();
            foreach (DataRow r in lines.Rows)
            {
                decimal q;
                if (!decimal.TryParse(Convert.ToString(r["SoLuongGiaoLanNay"]), NumberStyles.Number,
                    CultureInfo.CurrentCulture, out q) || q < 0 || q != decimal.Round(q, 2))
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Số lượng giao không hợp lệ: " + r["MaNVL"] + ". Nhập số không âm, tối đa 2 chữ số thập phân.");
                    return;
                }
                if (q == 0) continue;
                if (q > Convert.ToDecimal(r["ConLai"]))
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Số lượng giao vượt số lượng còn lại của " + r["MaNVL"]);
                    return;
                }
                quantities.Add(Convert.ToString(r["MaNVL"]), q);
            }
            if (quantities.Count == 0)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Vui lòng nhập số lượng giao lớn hơn 0 cho ít nhất một vật tư.",
                    "Số lượng giao không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DateTime ngay = dtNgay.Value.Date;
            string phieu = txtPhieu.Text.Trim();
            if (phieu.Length > 50)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Số phiếu giao hàng tối đa 50 ký tự.");
                return;
            }

            bool tuSinhPhieu = string.IsNullOrWhiteSpace(phieu);
            string soPhieuLuu = null;
            string code = null;
            saving = true;
            btnSave.Enabled = false;
            try
            {
                using (var c = Db.Open())
                using (var tx = c.BeginTransaction(IsolationLevel.Serializable))
                {
                    // Khóa đơn và kiểm tra lại trạng thái, ngày gửi, lượng còn giao.
                    using (var cmd = new SqlCommand(@"SELECT NgayGuiNCC FROM DONDATMUA WITH (UPDLOCK,HOLDLOCK)
                        WHERE MaDonDatMua=@m AND TrangThai=N'Đã gửi NCC' AND NgayGuiNCC IS NOT NULL", c, tx))
                    {
                        cmd.Parameters.Add(POParameter(ma));
                        object sent = cmd.ExecuteScalar();
                        if (sent == null || sent == DBNull.Value)
                            throw new InvalidOperationException("Đơn chưa gửi nhà cung cấp hoặc trạng thái đã thay đổi.");
                        if (ngay < Convert.ToDateTime(sent).Date)
                            throw new InvalidOperationException("Ngày giao không được trước ngày gửi nhà cung cấp.");
                    }
                    var fresh = new DataTable();
                    using (var cmd = new SqlCommand(LinesSql, c, tx))
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        cmd.Parameters.Add(POParameter(ma));
                        da.Fill(fresh); Db.TrimFixedCodes(fresh);
                    }
                    foreach (var item in quantities)
                    {
                        DataRow current = null;
                        foreach (DataRow r in fresh.Rows)
                            if (Convert.ToString(r["MaNVL"]) == item.Key) { current = r; break; }
                        if (current == null || item.Value > Convert.ToDecimal(current["ConLai"]))
                            throw new InvalidOperationException("Số lượng còn giao đã thay đổi đối với " + item.Key + ". Hãy đóng form và mở lại để kiểm tra.");
                    }
                    code = CodeGenerator.Next(c, tx, "DOTGIAOHANG", "MaDotGiao", "DG", 3);
                    soPhieuLuu = tuSinhPhieu ? "PGH/" + code + "/" + ngay.Year : phieu;
                    using (var cmd = new SqlCommand(@"INSERT INTO DOTGIAOHANG
                        (MaDotGiao,NgayGiao,SoPhieuGiaoHang,GhiChu,MaDonDatMua)
                        VALUES(@m,@n,@p,N'Ghi nhận từ hệ thống.',@d)", c, tx))
                    {
                        cmd.Parameters.Add("@m", SqlDbType.VarChar, 20).Value = code;
                        cmd.Parameters.Add("@n", SqlDbType.Date).Value = ngay;
                        cmd.Parameters.Add("@p", SqlDbType.NVarChar, 50).Value = soPhieuLuu;
                        cmd.Parameters.Add("@d", SqlDbType.VarChar, 20).Value = ma;
                        cmd.ExecuteNonQuery();
                    }
                    foreach (var item in quantities)
                    {
                        using (var cmd = new SqlCommand(@"INSERT INTO CHITIETGIAOHANG
                            (MaDotGiao,MaNVL,SoLuongGiao) VALUES(@d,@v,@q)", c, tx))
                        {
                            cmd.Parameters.Add("@d", SqlDbType.VarChar, 20).Value = code;
                            cmd.Parameters.Add("@v", SqlDbType.VarChar, 20).Value = item.Key;
                            var p = cmd.Parameters.Add("@q", SqlDbType.Decimal);
                            p.Precision = 18; p.Scale = 2; p.Value = item.Value;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
            }
            catch (Exception ex)
            {
                saving = false;
                btnSave.Enabled = true;
                System.Diagnostics.Trace.WriteLine(ex.ToString());
                var sqlEx = ex as SqlException;
                string message = sqlEx != null
                    ? "Không thể lưu đợt giao hàng do cơ sở dữ liệu từ chối hoặc kết nối gặp lỗi. Vui lòng kiểm tra lại dữ liệu. (Mã lỗi SQL: " + sqlEx.Number + ")"
                    : QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex);
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, message, "Không thể ghi nhận giao hàng",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nhật ký nằm ngoài transaction nghiệp vụ như thiết kế cũ.
            // Nếu nhật ký lỗi, không báo giao hàng thất bại hoặc cho phép lưu trùng.
            string warning = "";
            try
            {
                Db.Log("Ghi nhận giao hàng", code,
                    "Đơn đặt mua " + ma + "; ngày " + ngay.ToString("dd/MM/yyyy") +
                    "; số phiếu giao hàng " + soPhieuLuu +
                    (tuSinhPhieu ? " (tự sinh)" : " (nhập thủ công)"));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine(ex.ToString());
                warning = "\n\nLưu ý: Đợt giao đã lưu thành công nhưng chưa ghi được nhật ký hệ thống.";
            }

            string thongBao = "Đã ghi nhận đợt giao hàng thành công.\n\n" +
                "Mã đợt giao: " + code + "\n" +
                "Đơn đặt mua: " + ma + "\n" +
                "Ngày giao: " + ngay.ToString("dd/MM/yyyy") + "\n" +
                "Số phiếu giao hàng: " + soPhieuLuu + "\n" +
                (tuSinhPhieu
                    ? "Số phiếu giao hàng đã được hệ thống tự động sinh."
                    : "Đã lưu số phiếu giao hàng do người dùng nhập.") +
                "\n\nBước tiếp theo: Nhân viên QC thực hiện kiểm tra chất lượng vật tư trước khi nhập kho." +
                warning;

            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, thongBao, "Ghi nhận giao hàng thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
