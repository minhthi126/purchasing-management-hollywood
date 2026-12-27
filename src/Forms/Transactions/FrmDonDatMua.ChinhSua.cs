using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    // Add this file to the existing project, and call KhoiTaoNutChinhSua()
    // once at the end of the FrmDonDatMua constructor (after SetHint).
    public partial class FrmDonDatMua
    {
        private void KhoiTaoNutChinhSua()
        {
            if (DesignMode || System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime) return;
            var actions = btnOpen.Parent as FlowLayoutPanel;
            if (actions == null)
            {
                // Keep the existing form working if its toolbar differs.
                // In this case, use a context menu on the existing Open button.
                var menu = btnOpen.ContextMenuStrip ?? new ContextMenuStrip();
                menu.Items.Add("Chỉnh sửa đơn đặt mua", null, delegate { MoChinhSuaDon(); });
                btnOpen.ContextMenuStrip = menu;
                return;
            }

            var edit = new Button { Name = "btnChinhSuaDon", Text = "Chỉnh sửa" };
            Theme.StyleSecondary(edit);
            DdmCompactButton(edit, 106);
            DdmCompactButton(btnNew, 100);
            DdmCompactButton(btnOpen, 112);
            DdmCompactButton(btnAction, 218);
            DdmCompactButton(btnRefresh, 104);
            DdmCompactButton(btnPrint, 68);
            edit.Enabled = Security.HasRole("VT001", "VT002", "VT008");
            edit.Click += delegate { MoChinhSuaDon(); };
            actions.Controls.Add(edit);
            actions.Controls.SetChildIndex(edit, Math.Min(actions.Controls.GetChildIndex(btnOpen) + 1,
                actions.Controls.Count - 1));
            var tools = actions.Parent as TableLayoutPanel;
            if (tools != null && tools.ColumnStyles.Count == 2 &&
                tools.ColumnStyles[0].SizeType == SizeType.Percent &&
                tools.ColumnStyles[1].SizeType == SizeType.Percent)
            {
                tools.ColumnStyles[0].Width = 28F;
                tools.ColumnStyles[1].Width = 72F;
            }
            actions.AutoScroll = true;
        }

        private static void DdmCompactButton(Button b, int width)
        {
            b.AutoSize = true;
            b.AutoSizeMode = AutoSizeMode.GrowOnly;
            b.MaximumSize = Size.Empty;
            b.MinimumSize = new Size(width, 36);
            b.Size = new Size(width, 36);
            b.Padding = new Padding(8, 0, 8, 0);
            b.Margin = new Padding(5, 0, 0, 0);
        }

        private void MoChinhSuaDon()
        {
            if (!Security.HasRole("VT001", "VT002", "VT008"))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Chỉ bộ phận Thu mua hoặc Quản trị hệ thống được chỉnh sửa đơn.");
                return;
            }
            DataRow row = CurrentRow();
            if (row == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Chọn đơn đặt mua cần chỉnh sửa.");
                return;
            }
            string status = Convert.ToString(row["TrangThai"]).Trim();
            if (status != "Nháp" && status != "Bị từ chối")
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Chỉ được chỉnh sửa đơn ở trạng thái Nháp hoặc Bị từ chối.",
                    "Không thể chỉnh sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var f = new DdmEditDialog(Convert.ToString(row["MaDonDatMua"]).Trim()))
                    if (f.ShowDialog(this) == DialogResult.OK) LoadData();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không thể mở đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private sealed class DdmEditDialog : Form
        {
            private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
            private readonly string ma;
            private readonly DataGridView gridEdit = new DataGridView();
            private readonly DateTimePicker delivery = new DateTimePicker();
            private readonly TextBox note = new TextBox();
            private readonly Label titleEdit = new Label();
            private readonly Label info = new Label();
            private readonly TextBox reason = new TextBox();
            private readonly Label total = new Label();
            private readonly Button save = new Button();
            private DataRow original;
            private DataTable originalLines;
            private bool savingEdit;

            private const string HeaderSql = @"
                SELECT d.MaDonDatMua, d.TrangThai, d.LanTrinh, d.NgayLap,
                       d.NgayGiaoYeuCau, d.NgayGuiNCC, d.GhiChu, d.MaHopDong,
                       d.MaNV, h.SoHopDong, n.TenNCC,
                       r.LyDo AS LyDoTuChoi
                FROM DONDATMUA d WITH (UPDLOCK,HOLDLOCK)
                JOIN HOPDONGMUA h ON h.MaHopDong=d.MaHopDong
                JOIN NHACUNGCAP n ON n.MaNCC=h.MaNCC
                OUTER APPLY (SELECT TOP 1 p.LyDo FROM LICHSUPHEDUYETDONMUA p
                    WHERE p.MaDonDatMua=d.MaDonDatMua AND p.LanTrinh=d.LanTrinh
                      AND p.KetQua=N'Từ chối'
                    ORDER BY p.CapDuyet DESC, p.ThoiDiemXuLy DESC, p.MaLanDuyet DESC) r
                WHERE d.MaDonDatMua=@m";

            // Available quantity includes the current order's allocation, but not
            // any quantity allocated to OTHER orders (including draft orders).
            private const string EditLinesSql = @"
                SELECT d.MaNVL, v.TenNVL, v.DonViTinh, d.SoLuongDatMua,
                       d.DonGiaDatMua, p.MaNhuCau, p.SoLuongPhanBo,
                       n.TrangThai AS TrangThaiNhuCau,
                       nc.SoLuongCanMua - ISNULL(a.SL,0) AS ToiDa
                FROM CHITIETDONDATMUA d
                JOIN NGUYENVATLIEU v ON v.MaNVL=d.MaNVL
                LEFT JOIN VW_NHUCAUDATMUA p ON p.MaDonDatMua=d.MaDonDatMua AND p.MaNVL=d.MaNVL
                LEFT JOIN CHITIETNHUCAUMUA nc ON nc.MaNhuCau=p.MaNhuCau AND nc.MaNVL=p.MaNVL
                LEFT JOIN NHUCAUMUA n ON n.MaNhuCau=p.MaNhuCau
                OUTER APPLY (SELECT SUM(x.SoLuongPhanBo) AS SL
                    FROM VW_NHUCAUDATMUA x
                    WHERE x.MaNhuCau=p.MaNhuCau AND x.MaNVL=p.MaNVL
                      AND x.MaDonDatMua<>@m) a
                WHERE d.MaDonDatMua=@m
                ORDER BY d.MaNVL,p.MaNhuCau";

            public DdmEditDialog(string code)
            {
                ma = code;
                BuildUi();
                LoadOriginal();
            }

            private static string S(DataRow r, string col) { return Convert.ToString(r[col]).Trim(); }
            private static decimal D(DataRow r, string col) { return Convert.ToDecimal(r[col]); }
            private static DateTime Date(DataRow r, string col) { return Convert.ToDateTime(r[col]).Date; }
            private static string Q(decimal d) { return d.ToString("0.##", Vi); }
            private static SqlParameter Id(string code) { return new SqlParameter("@m", SqlDbType.VarChar, 20) { Value = code }; }

            private static DataTable Read(SqlConnection c, SqlTransaction tx, string sql, string code)
            {
                var data = new DataTable();
                using (var cmd = new SqlCommand(sql, c, tx))
                using (var da = new SqlDataAdapter(cmd))
                {
                    cmd.Parameters.Add(Id(code));
                    da.Fill(data); Db.TrimFixedCodes(data);
                }
                return data;
            }

            private static DataRow CheckHeader(DataTable table)
            {
                if (table.Rows.Count != 1) throw new InvalidOperationException("Không tìm thấy đơn đặt mua.");
                DataRow r = table.Rows[0];
                if ((S(r, "TrangThai") != "Nháp" && S(r, "TrangThai") != "Bị từ chối") ||
                    r["NgayGuiNCC"] != DBNull.Value)
                    throw new InvalidOperationException("Đơn không còn ở trạng thái được chỉnh sửa.");
                return r;
            }

            private static void CheckLines(DataTable table)
            {
                if (table.Rows.Count == 0) throw new InvalidOperationException("Đơn chưa có dòng vật tư.");
                var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow r in table.Rows)
                {
                    string code = S(r, "MaNVL");
                    if (!codes.Add(code))
                        throw new InvalidOperationException("Vật tư " + code + " được phân bổ cho nhiều nhu cầu. Chức năng này chỉ sửa dòng liên kết một nhu cầu.");
                    if (S(r, "MaNhuCau") == "" || r["SoLuongPhanBo"] == DBNull.Value ||
                        r["ToiDa"] == DBNull.Value || S(r, "TrangThaiNhuCau") != "Đã xác nhận" ||
                        D(r, "SoLuongPhanBo") != D(r, "SoLuongDatMua"))
                        throw new InvalidOperationException("Phân bổ hoặc trạng thái nhu cầu không hợp lệ đối với " + code + ". Cần kiểm tra dữ liệu trước khi sửa.");
                }
            }

            private void LoadOriginal()
            {
                using (var c = Db.Open())
                using (var tx = c.BeginTransaction(IsolationLevel.Serializable))
                {
                    original = CheckHeader(Read(c, tx, HeaderSql, ma));
                    originalLines = Read(c, tx, EditLinesSql, ma);
                    CheckLines(originalLines);
                    tx.Commit();
                }
                titleEdit.Text = "Chỉnh sửa đơn đặt mua " + ma;
                info.Text = "Trạng thái: " + S(original, "TrangThai") + "   |   Lần trình: " + S(original, "LanTrinh") +
                    "\nHợp đồng: " + S(original, "SoHopDong") + "   |   NCC: " + S(original, "TenNCC") +
                    "\nNgày lập: " + Date(original, "NgayLap").ToString("dd/MM/yyyy");
                reason.Text = S(original, "TrangThai") == "Bị từ chối"
                    ? (S(original, "LyDoTuChoi") == "" ? "Không có lý do từ chối trong lịch sử lần trình hiện tại." : S(original, "LyDoTuChoi"))
                    : "Đơn nháp chưa trình duyệt.";
                delivery.MinDate = Date(original, "NgayLap");
                delivery.Value = Date(original, "NgayGiaoYeuCau");
                note.Text = Convert.ToString(original["GhiChu"]);
                foreach (DataRow r in originalLines.Rows)
                    gridEdit.Rows.Add(S(r, "MaNVL"), S(r, "TenNVL"), S(r, "DonViTinh"), S(r, "MaNhuCau"),
                        Q(D(r, "SoLuongDatMua")), Q(D(r, "ToiDa")), Q(D(r, "SoLuongDatMua")),
                        D(r, "DonGiaDatMua").ToString("N0", Vi), "");
                Recalculate();
            }

            private void BuildUi()
            {
                SuspendLayout();
                Theme.Apply(this);
                Text = "Chỉnh sửa đơn đặt mua";
                StartPosition = FormStartPosition.CenterParent;
                ClientSize = new Size(1180, 680);
                MinimumSize = new Size(800, 530);
                var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 1, RowCount = 7 };
                root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                for (int i = 0; i < 5; i++) root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                titleEdit.AutoSize = true; titleEdit.Font = Theme.PageTitle; titleEdit.ForeColor = Theme.Forest;
                titleEdit.Margin = new Padding(0, 0, 0, 10);
                info.AutoSize = true; info.Margin = new Padding(0, 0, 0, 8);
                var reasonPanel = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2, RowCount = 1 };
                reasonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
                reasonPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                reasonPanel.Controls.Add(new Label { Text = "Lý do từ chối:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
                reason.ReadOnly = true; reason.Multiline = true; reason.Height = 48; reason.ScrollBars = ScrollBars.Vertical; reason.Dock = DockStyle.Fill;
                reasonPanel.Controls.Add(reason, 1, 0);
                var editPanel = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 4, RowCount = 1, Margin = new Padding(0, 8, 0, 8) };
                editPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
                editPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
                editPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86));
                editPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                editPanel.Controls.Add(new Label { Text = "Ngày giao yêu cầu:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
                delivery.Format = DateTimePickerFormat.Custom; delivery.CustomFormat = "dd/MM/yyyy"; delivery.Dock = DockStyle.Fill;
                editPanel.Controls.Add(delivery, 1, 0);
                editPanel.Controls.Add(new Label { Text = "Ghi chú:", AutoSize = true, Anchor = AnchorStyles.Left }, 2, 0);
                note.MaxLength = 500; note.Multiline = true; note.Height = 48; note.ScrollBars = ScrollBars.Vertical; note.Dock = DockStyle.Fill;
                editPanel.Controls.Add(note, 3, 0);
                var hint = new Label { AutoSize = true, Text = "Nhập số lượng mới (số nguyên dương) ở cột xanh. Giữ nguyên vật tư, đơn giá, hợp đồng và nhu cầu.", Margin = new Padding(0, 4, 0, 6) };
                Theme.StyleGrid(gridEdit);
                gridEdit.Dock = DockStyle.Fill; gridEdit.AutoGenerateColumns = false; gridEdit.ReadOnly = false;
                gridEdit.AllowUserToAddRows = false; gridEdit.AllowUserToDeleteRows = false; gridEdit.AllowUserToOrderColumns = false;
                gridEdit.SelectionMode = DataGridViewSelectionMode.CellSelect; gridEdit.EditMode = DataGridViewEditMode.EditOnEnter;
                gridEdit.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                AddColumn("Code", "Mã NVL", 72, false); AddColumn("Name", "Nguyên vật liệu", 165, false);
                AddColumn("Unit", "ĐVT", 45, false); AddColumn("Need", "Nhu cầu", 82, false);
                AddColumn("Old", "SL cũ", 64, false); AddColumn("Max", "SL tối đa", 74, false);
                AddColumn("NewQty", "SL mới", 68, true); AddColumn("Price", "Đơn giá (VNĐ)", 110, false);
                AddColumn("Amount", "Thành tiền (VNĐ)", 120, false);
                gridEdit.SizeChanged += delegate { DdmFitColumns(gridEdit); };
                DdmFitColumns(gridEdit);
                gridEdit.CellValueChanged += delegate { Recalculate(); };
                gridEdit.CellEndEdit += delegate { Recalculate(); };
                var footer = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 3, Margin = new Padding(0, 12, 0, 0) };
                footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                total.AutoSize = true; total.Font = new Font(Font, FontStyle.Bold); total.Anchor = AnchorStyles.Left;
                var cancel = new Button { Text = "Hủy", Size = new Size(100, 40), DialogResult = DialogResult.Cancel, CausesValidation = false };
                save.Text = "LƯU CHỈNH SỬA"; save.Size = new Size(175, 40);
                Theme.StyleSecondary(cancel); Theme.StylePrimary(save); save.Click += SaveEdit;
                footer.Controls.Add(total, 0, 0); footer.Controls.Add(cancel, 1, 0); footer.Controls.Add(save, 2, 0);
                CancelButton = cancel;
                root.Controls.Add(titleEdit, 0, 0); root.Controls.Add(info, 0, 1); root.Controls.Add(reasonPanel, 0, 2);
                root.Controls.Add(editPanel, 0, 3); root.Controls.Add(hint, 0, 4); root.Controls.Add(gridEdit, 0, 5); root.Controls.Add(footer, 0, 6);
                Controls.Add(root);
                Shown += delegate { var work = Screen.FromControl(this).WorkingArea; if (Width > work.Width || Height > work.Height) WindowState = FormWindowState.Maximized; };
                ResumeLayout(true);
            }

            private void AddColumn(string name, string heading, float weight, bool editable)
            {
                var col = new DataGridViewTextBoxColumn { Name = name, HeaderText = heading, FillWeight = weight, ReadOnly = !editable, SortMode = DataGridViewColumnSortMode.NotSortable };
                if (editable) col.DefaultCellStyle.BackColor = Theme.Mint;
                gridEdit.Columns.Add(col);
                var align = name == "Name" ? DataGridViewContentAlignment.MiddleLeft :
                    (name == "Price" || name == "Amount") ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleCenter;
                DdmColumn(gridEdit, col, (int)weight, align, name == "Name");
            }

            private static bool TryQuantity(object value, decimal old, out decimal qty)
            {
                string text = Convert.ToString(value).Trim();
                // New quantities follow the existing create-form's integer rule.
                // An unchanged legacy fractional quantity is also accepted.
                if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, Vi, out qty) || qty <= 0) return false;
                return qty == decimal.Truncate(qty) || qty == old;
            }

            private bool recalculating;
            private void Recalculate()
            {
                if (recalculating || originalLines == null || gridEdit.Rows.Count != originalLines.Rows.Count) return;
                recalculating = true;
                try
                {
                    decimal sum = 0; bool valid = true;
                    for (int i = 0; i < gridEdit.Rows.Count; i++)
                    {
                        var row = gridEdit.Rows[i]; var old = originalLines.Rows[i]; decimal qty;
                        if (!TryQuantity(row.Cells["NewQty"].Value, D(old, "SoLuongDatMua"), out qty) || qty > D(old, "ToiDa"))
                        {
                            row.Cells["NewQty"].ErrorText = "Nhập số lượng dương, tối đa " + Q(D(old, "ToiDa"));
                            row.Cells["Amount"].Value = "—"; valid = false; continue;
                        }
                        row.Cells["NewQty"].ErrorText = "";
                        decimal amount = decimal.Round(qty * D(old, "DonGiaDatMua"), 0, MidpointRounding.AwayFromZero);
                        row.Cells["Amount"].Value = amount.ToString("N0", Vi); sum += amount;
                    }
                    total.Text = valid ? "Tổng tiền: " + sum.ToString("N0", Vi) + " VNĐ" : "Kiểm tra số lượng mới trước khi lưu.";
                }
                catch (OverflowException) { total.Text = "Giá trị vượt giới hạn tính toán."; }
                finally { recalculating = false; }
            }

            private static bool Same(DataRow a, DataRow b, params string[] columns)
            {
                foreach (string col in columns) if (!object.Equals(a[col], b[col])) return false;
                return true;
            }

            private static void UpdateQty(SqlConnection c, SqlTransaction tx, string sql, string ma, string material, string need, decimal qty)
            {
                using (var cmd = new SqlCommand(sql + "; SELECT @@ROWCOUNT;", c, tx))
                {
                    cmd.Parameters.Add(Id(ma));
                    cmd.Parameters.Add("@v", SqlDbType.VarChar, 20).Value = material;
                    cmd.Parameters.Add("@nc", SqlDbType.VarChar, 20).Value = need;
                    var p = cmd.Parameters.Add("@sl", SqlDbType.Decimal); p.Precision = 18; p.Scale = 2; p.Value = qty;
                    if (Convert.ToInt32(cmd.ExecuteScalar()) != 1) throw new InvalidOperationException("Dòng vật tư hoặc phân bổ đã thay đổi: " + material);
                }
            }

            private void SaveEdit(object sender, EventArgs e)
            {
                if (savingEdit || !Security.HasRole("VT001", "VT002", "VT008")) return;
                if (!gridEdit.EndEdit()) return;
                if (delivery.Value.Date < Date(original, "NgayLap")) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Ngày giao yêu cầu không được trước ngày lập."); return; }
                var quantities = new decimal[originalLines.Rows.Count];
                var changes = new StringBuilder();
                bool changed = delivery.Value.Date != Date(original, "NgayGiaoYeuCau") || note.Text != Convert.ToString(original["GhiChu"]);
                for (int i = 0; i < quantities.Length; i++)
                {
                    DataRow r = originalLines.Rows[i]; decimal old = D(r, "SoLuongDatMua");
                    if (!TryQuantity(gridEdit.Rows[i].Cells["NewQty"].Value, old, out quantities[i]) || quantities[i] > D(r, "ToiDa"))
                    {
                        QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Số lượng không hợp lệ: " + S(r, "MaNVL") + ". Tối đa " + Q(D(r, "ToiDa")) + "."); return;
                    }
                    if (quantities[i] != old)
                    {
                        changed = true;
                        changes.Append(S(r, "MaNVL")).Append(": ").Append(Q(old)).Append(" -> ").Append(Q(quantities[i])).Append("; ");
                    }
                }
                if (!changed) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Chưa có thông tin nào thay đổi."); return; }
                if (QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Lưu chỉnh sửa đơn " + ma + "? Trạng thái và lần trình chưa thay đổi. Sau khi lưu, hãy trình duyệt lại.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                savingEdit = true; save.Enabled = false;
                try
                {
                    using (var c = Db.Open())
                    using (var tx = c.BeginTransaction(IsolationLevel.Serializable))
                    {
                        var freshHeader = CheckHeader(Read(c, tx, HeaderSql, ma));
                        if (!Same(original, freshHeader, "TrangThai", "LanTrinh", "NgayLap", "NgayGiaoYeuCau", "NgayGuiNCC", "GhiChu", "MaHopDong", "MaNV"))
                            throw new InvalidOperationException("Đơn đã thay đổi. Đóng cửa sổ và mở lại để kiểm tra dữ liệu mới.");
                        var fresh = Read(c, tx, EditLinesSql, ma); CheckLines(fresh);
                        if (fresh.Rows.Count != originalLines.Rows.Count) throw new InvalidOperationException("Chi tiết đơn đã thay đổi. Hãy mở lại đơn.");
                        for (int i = 0; i < quantities.Length; i++)
                        {
                            DataRow r = fresh.Rows[i]; DataRow before = originalLines.Rows[i]; decimal qty = quantities[i];
                            if (!Same(before, r, "MaNVL", "MaNhuCau", "SoLuongDatMua", "SoLuongPhanBo", "DonGiaDatMua"))
                                throw new InvalidOperationException("Chi tiết hoặc phân bổ đã thay đổi. Hãy mở lại đơn.");
                            if (qty > D(r, "ToiDa")) throw new InvalidOperationException("Nhu cầu còn lại đã thay đổi đối với " + S(r, "MaNVL") + ". Tối đa hiện tại " + Q(D(r, "ToiDa")) + ". Hãy mở lại đơn.");
                        }
                        const string updateDetail = "UPDATE CHITIETDONDATMUA SET SoLuongDatMua=@sl WHERE MaDonDatMua=@m AND MaNVL=@v AND MaNhuCau=@nc";
                        for (int i = 0; i < quantities.Length; i++)
                        {
                            DataRow r = fresh.Rows[i]; decimal qty = quantities[i], old = D(r, "SoLuongDatMua");
                            if (qty == old) continue;
                            string material = S(r, "MaNVL"), need = S(r, "MaNhuCau");
                            UpdateQty(c, tx, updateDetail, ma, material, need, qty);
                        }
                        using (var cmd = new SqlCommand(@"UPDATE DONDATMUA SET NgayGiaoYeuCau=@ng,GhiChu=@gc
                            WHERE MaDonDatMua=@m AND TrangThai IN(N'Nháp',N'Bị từ chối') AND NgayGuiNCC IS NULL
                            AND LanTrinh=@lan; SELECT @@ROWCOUNT;", c, tx))
                        {
                            cmd.Parameters.Add(Id(ma)); cmd.Parameters.Add("@ng", SqlDbType.Date).Value = delivery.Value.Date;
                            cmd.Parameters.Add("@gc", SqlDbType.NVarChar, 500).Value = note.Text;
                            cmd.Parameters.Add("@lan", SqlDbType.Int).Value = Convert.ToInt32(original["LanTrinh"]);
                            if (Convert.ToInt32(cmd.ExecuteScalar()) != 1) throw new InvalidOperationException("Trạng thái đơn đã thay đổi.");
                        }
                        tx.Commit();
                    }
                }
                catch (Exception ex)
                {
                    savingEdit = false; save.Enabled = true;
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không thể lưu chỉnh sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Transaction already committed. Logging must not cause the UI to report a false rollback.
                string warning = "";
                try
                {
                    if (delivery.Value.Date != Date(original, "NgayGiaoYeuCau")) changes.Append("Ngày giao: ").Append(Date(original, "NgayGiaoYeuCau").ToString("dd/MM/yyyy")).Append(" -> ").Append(delivery.Value.ToString("dd/MM/yyyy")).Append("; ");
                    if (note.Text != Convert.ToString(original["GhiChu"])) changes.Append("Đã sửa ghi chú; ");
                    string log = "Lần trình " + S(original, "LanTrinh") + "; " + changes;
                    Db.Log("Chỉnh sửa PO", ma, log);
                }
                catch (Exception ex) { warning = "\nĐã lưu đơn nhưng không ghi được nhật ký: " + QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex); }
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Đã lưu chỉnh sửa đơn " + ma + ". Hãy trình duyệt lại từ cấp 1." + warning, "HOLLY WOOD", MessageBoxButtons.OK, warning == "" ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                DialogResult = DialogResult.OK; Close();
            }
        }
    }
}
