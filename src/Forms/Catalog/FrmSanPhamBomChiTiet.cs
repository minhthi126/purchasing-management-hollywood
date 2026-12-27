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

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Catalog
{
    public class FrmSanPhamBomChiTiet : Form
    {
        private const string Nhap = "Nháp";
        private const string DangApDung = "Đang áp dụng";
        private readonly string maSP;
        private Label lblTitle, lblInfo, lblBom;
        private DataGridView grid;
        private ComboBox cboVersion;
        private Button btnAdd, btnEdit, btnDelete, btnApply;
        private string maBieu;
        private bool loading;

        public FrmSanPhamBomChiTiet(string maSanPham)
        {
            maSP = maSanPham;
            Theme.Apply(this);
            Text = "Chi tiết sản phẩm & BOM";
            ClientSize = new Size(1040, 700);
            MinimumSize = new Size(900, 620);
            StartPosition = FormStartPosition.CenterParent;

            var head = new Panel
            {
                Dock = DockStyle.Top,
                Height = 105,
                BackColor = Color.White,
                Padding = new Padding(28, 18, 28, 8)
            };
            lblTitle = new Label
            {
                Font = Theme.PageTitle,
                ForeColor = Theme.Ink,
                AutoSize = true,
                Location = new Point(28, 18),
                UseMnemonic = false
            };
            lblInfo = new Label
            {
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(30, 62),
                UseMnemonic = false
            };
            head.Controls.Add(lblTitle);
            head.Controls.Add(lblInfo);
            Theme.LayoutPageHeading(head, lblTitle, lblInfo);

            var tools = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                BackColor = Theme.Canvas,
                Padding = new Padding(24, 12, 24, 10)
            };
            tools.Controls.Add(Btn("Sửa sản phẩm", false, EditProduct));
            tools.Controls.Add(Btn("+ Phiên bản", true, NewVersion));
            btnAdd = Btn("+ Thêm vật tư", false, () => EditMaterial(true));
            btnEdit = Btn("Sửa định mức", false, () => EditMaterial(false));
            btnDelete = Btn("Xóa vật tư", false, DeleteLine);
            btnApply = Btn("Áp dụng BOM", true, ApplyVersion);
            tools.Controls.Add(btnAdd);
            tools.Controls.Add(btnEdit);
            tools.Controls.Add(btnDelete);
            tools.Controls.Add(btnApply);

            var versionPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = new Padding(24, 5, 24, 5),
                BackColor = Theme.Canvas
            };
            versionPanel.Controls.Add(new Label
            {
                Text = "Phiên bản BOM:",
                AutoSize = true,
                Margin = new Padding(3, 6, 8, 3)
            });
            cboVersion = new ComboBox
            {
                Width = 280,
                DropDownStyle = ComboBoxStyle.DropDownList,
                IntegralHeight = false,
                DropDownHeight = 180,
                MaxDropDownItems = 10
            };
            versionPanel.Controls.Add(cboVersion);
            cboVersion.SelectedIndexChanged += (s, e) => { if (!loading) LoadVersion(); };
            lblBom = new Label
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(28, 10, 0, 0),
                Font = Theme.SubTitle,
                ForeColor = Theme.Ink,
                BackColor = Theme.Canvas,
                UseMnemonic = false
            };

            var host = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 0, 24, 24),
                BackColor = Theme.Canvas
            };
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(1)
            };
            UiKit.WireRounded(card, 9);
            host.Controls.Add(card);
            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };
            Theme.StyleGrid(grid);
            card.Controls.Add(grid);

            Controls.Add(host);
            Controls.Add(lblBom);
            Controls.Add(versionPanel);
            Controls.Add(tools);
            Controls.Add(head);
            UpdateButtons(false, false);
            Shown += (s, e) => Run(() => LoadData(null));
        }

        private Button Btn(string text, bool primary, Action action)
        {
            var b = new Button
            {
                Text = text,
                AutoSize = true,
                MinimumSize = new Size(110, 36),
                Padding = new Padding(9, 0, 9, 0),
                Margin = new Padding(3, 3, 6, 3)
            };
            if (primary) Theme.StylePrimary(b); else Theme.StyleSecondary(b);
            b.Click += (s, e) => Run(action);
            return b;
        }

        private void Run(Action action)
        {
            try { action(); }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không thể thực hiện",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateButtons(bool editable, bool hasLines)
        {
            btnAdd.Enabled = editable;
            btnEdit.Enabled = editable && hasLines;
            btnDelete.Enabled = editable && hasLines;
            btnApply.Enabled = editable && hasLines;
        }

        private void LoadData(string selected)
        {
            loading = true;
            try
            {
                var sp = Db.Query("SELECT * FROM SANPHAM WHERE MaSP=@s", P("@s", maSP));
                if (sp.Rows.Count == 0) { Close(); return; }
                var r = sp.Rows[0];
                lblTitle.Text = Convert.ToString(r["TenSP"]);
                lblInfo.Text = maSP + "  •  " + r["QuyCach"] + "  •  ĐVT: " + r["DonViTinh"];
                var versions = Db.Query(@"SELECT MaDinhMuc, PhienBan, TrangThai,
                    N'R' + CONVERT(nvarchar(12), PhienBan) + N' · ' + TrangThai AS Display
                    FROM DINHMUCNGUYENVATLIEU WHERE MaSP=@s
                    ORDER BY CASE WHEN TrangThai=N'Nháp' THEN 0
                                  WHEN TrangThai=N'Đang áp dụng' THEN 1 ELSE 2 END,
                             PhienBan DESC", P("@s", maSP));
                cboVersion.DataSource = versions;
                cboVersion.DisplayMember = "Display";
                cboVersion.ValueMember = "MaDinhMuc";
                if (!string.IsNullOrEmpty(selected)) cboVersion.SelectedValue = selected;
                if (cboVersion.SelectedIndex < 0 && versions.Rows.Count > 0)
                    cboVersion.SelectedIndex = 0;
            }
            finally { loading = false; }
            LoadVersion();
        }

        private void LoadVersion()
        {
            try
            {
                maBieu = null;
                UpdateButtons(false, false);
                grid.DataSource = null;
                var row = cboVersion.SelectedItem as DataRowView;
                if (row == null) { lblBom.Text = "Chưa có BOM. Hãy tạo phiên bản đầu tiên."; return; }
                maBieu = Convert.ToString(row["MaDinhMuc"]);
                var b = Db.Query(@"SELECT PhienBan, NgayLap, TrangThai FROM DINHMUCNGUYENVATLIEU
                    WHERE MaSP=@s AND MaDinhMuc=@b", P("@s", maSP), P("@b", maBieu));
                if (b.Rows.Count == 0) { lblBom.Text = "Không tìm thấy phiên bản."; return; }
                var r = b.Rows[0];
                var lines = Db.Query(@"SELECT c.MaNVL,v.TenNVL,v.QuyCach,v.DonViTinh,
                    c.SoLuongSuDung AS DinhMucMoiSanPham
                    FROM CHITIETDINHMUC c JOIN NGUYENVATLIEU v ON v.MaNVL=c.MaNVL
                    WHERE c.MaDinhMuc=@b ORDER BY v.MaNVL", P("@b", maBieu));
                grid.DataSource = lines;
                GridPresentation.Apply(grid);
                if (grid.Columns.Contains("DinhMucMoiSanPham"))
                    grid.Columns["DinhMucMoiSanPham"].DefaultCellStyle.Format = "#,##0.##";
                string status = Convert.ToString(r["TrangThai"]);
                lblBom.Text = "BOM R" + r["PhienBan"] + "  •  " + status + "  •  Ngày lập "
                    + Convert.ToDateTime(r["NgayLap"]).ToString("dd/MM/yyyy");
                bool editable = status == Nhap && !Used(maBieu);
                UpdateButtons(editable, lines.Rows.Count > 0);
                if (status == DangApDung && lines.Rows.Count == 0)
                    lblBom.Text += "  •  BOM rỗng: bấm + Phiên bản để xử lý";
            }
            catch (Exception ex)
            {
                UpdateButtons(false, false); QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                "Không tải được BOM", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static SqlParameter P(string name, object value)
        { return new SqlParameter(name, value ?? DBNull.Value); }

        private static object Scalar(SqlConnection c, SqlTransaction tx, string sql, params SqlParameter[] ps)
        {
            using (var cmd = new SqlCommand(sql, c, tx))
            { cmd.Parameters.AddRange(ps); return cmd.ExecuteScalar(); }
        }

        private static void Exec(SqlConnection c, SqlTransaction tx, string sql, params SqlParameter[] ps)
        {
            using (var cmd = new SqlCommand(sql, c, tx))
            { cmd.Parameters.AddRange(ps); cmd.ExecuteNonQuery(); }
        }

        private void Transaction(Action<SqlConnection, SqlTransaction> action)
        {
            using (var c = Db.Open())
            using (var tx = c.BeginTransaction(IsolationLevel.Serializable))
            {
                // Các thao tác BOM trong form này được tuần tự hóa theo sản phẩm.
                if (Scalar(c, tx, "SELECT MaSP FROM SANPHAM WITH (UPDLOCK,HOLDLOCK) WHERE MaSP=@s",
                    P("@s", maSP)) == null) throw new Exception("Không tìm thấy sản phẩm.");
                action(c, tx);
                tx.Commit();
            }
        }

        private bool Used(string code)
        {
            return Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM NHUCAUDINHMUC WHERE MaDinhMuc=@b", P("@b", code))) > 0;
        }

        private int CountLines(SqlConnection c, SqlTransaction tx, string code)
        {
            return Convert.ToInt32(Scalar(c, tx, "SELECT COUNT(*) FROM CHITIETDINHMUC WHERE MaDinhMuc=@b", P("@b", code)));
        }

        private void EnsureUnused(SqlConnection c, SqlTransaction tx, string code)
        {
            if (Convert.ToInt32(Scalar(c, tx, "SELECT COUNT(*) FROM NHUCAUDINHMUC WHERE MaDinhMuc=@b", P("@b", code))) > 0)
                throw new Exception("BOM đã được dùng để lập nhu cầu mua, không được chỉnh sửa.");
        }

        private void EnsureDraft(SqlConnection c, SqlTransaction tx, string code)
        {
            string status = Convert.ToString(Scalar(c, tx, @"SELECT TrangThai FROM DINHMUCNGUYENVATLIEU WITH (UPDLOCK,HOLDLOCK)
                WHERE MaDinhMuc=@b AND MaSP=@s", P("@b", code), P("@s", maSP)));
            if (status != Nhap) throw new Exception("Chỉ được chỉnh sửa BOM nháp.");
            EnsureUnused(c, tx, code);
        }

        private void EditProduct()
        {
            var dt = Db.Query("SELECT * FROM SANPHAM WHERE MaSP=@s", P("@s", maSP));
            if (dt.Rows.Count == 0) return;
            using (var f = new FrmRecordEditor("SANPHAM", dt.Rows[0]))
                if (f.ShowDialog(this) == DialogResult.OK) LoadData(maBieu);
        }

        private bool Confirm(string message)
        {
            return QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, message, "Xác nhận", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private void NewVersion()
        {
            var existing = Convert.ToString(Db.Scalar(@"SELECT TOP 1 MaDinhMuc FROM DINHMUCNGUYENVATLIEU
                WHERE MaSP=@s AND TrangThai=N'Nháp' ORDER BY PhienBan DESC", P("@s", maSP)));
            if (!string.IsNullOrEmpty(existing))
            {
                LoadData(existing);
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Đã có BOM nháp. Hãy hoàn thiện và áp dụng phiên bản này trước.");
                return;
            }
            if (!Confirm("Tạo BOM nháp mới?\nNếu BOM đang áp dụng bị rỗng và chưa được sử dụng, hệ thống sẽ chuyển chính BOM đó về Nháp thay vì tạo thêm.")) return;
            string code = null;
            string action = "Tạo phiên bản BOM";
            Transaction((c, tx) =>
            {
                string draft = Convert.ToString(Scalar(c, tx, @"SELECT TOP 1 MaDinhMuc FROM DINHMUCNGUYENVATLIEU
                    WHERE MaSP=@s AND TrangThai=N'Nháp' ORDER BY PhienBan DESC", P("@s", maSP)));
                if (!string.IsNullOrEmpty(draft)) { code = draft; action = null; return; }
                string active = Convert.ToString(Scalar(c, tx, @"SELECT MaDinhMuc FROM DINHMUCNGUYENVATLIEU
                    WHERE MaSP=@s AND TrangThai=N'Đang áp dụng'", P("@s", maSP)));
                if (!string.IsNullOrEmpty(active) && CountLines(c, tx, active) == 0)
                {
                    EnsureUnused(c, tx, active);
                    Exec(c, tx, "UPDATE DINHMUCNGUYENVATLIEU SET TrangThai=N'Nháp' WHERE MaDinhMuc=@b", P("@b", active));
                    code = active;
                    action = "Chuyển BOM rỗng về nháp";
                    return;
                }
                int next = Convert.ToInt32(Scalar(c, tx, @"SELECT ISNULL(MAX(PhienBan),0)+1
                    FROM DINHMUCNGUYENVATLIEU WHERE MaSP=@s", P("@s", maSP)));
                code = CodeGenerator.Next(c, tx, "DINHMUCNGUYENVATLIEU", "MaDinhMuc", "BIEU", 3);
                Exec(c, tx, @"INSERT INTO DINHMUCNGUYENVATLIEU(MaDinhMuc,PhienBan,NgayLap,TrangThai,GhiChu,MaSP)
                    VALUES(@b,@v,CAST(GETDATE() AS date),N'Nháp',N'Phiên bản BOM mới.',@s)",
                    P("@b", code), P("@v", next), P("@s", maSP));
                if (!string.IsNullOrEmpty(active))
                    Exec(c, tx, @"INSERT INTO CHITIETDINHMUC(MaDinhMuc,MaNVL,SoLuongSuDung)
                        SELECT @new,MaNVL,SoLuongSuDung FROM CHITIETDINHMUC WHERE MaDinhMuc=@old",
                        P("@new", code), P("@old", active));
            });
            if (action != null) Db.Log(action, code, "Sản phẩm " + maSP);
            LoadData(code);
            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "BOM nháp đã sẵn sàng. Hãy kiểm tra định mức rồi bấm Áp dụng BOM.");
        }

        private string SelectedMaterial()
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains("MaNVL")) return null;
            return Convert.ToString(grid.CurrentRow.Cells["MaNVL"].Value);
        }

        // Tìm vật tư theo mã, tên hoặc quy cách; hỗ trợ tiếng Việt không dấu.
        private static string NormalizeSearch(string value)
        {
            var result = new StringBuilder();
            foreach (char ch in (value ?? "").Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    result.Append(ch);
            }
            return result.ToString().Replace('đ', 'd').Replace('Đ', 'D').ToLowerInvariant();
        }

        private sealed class MaterialChoice
        {
            public string Code { get; private set; }
            public string Display { get; private set; }
            public string SearchText { get; private set; }

            public MaterialChoice(DataRow row)
            {
                Code = Convert.ToString(row["MaNVL"]);
                Display = Convert.ToString(row["Display"]);
                SearchText = NormalizeSearch(Display);
            }

            public override string ToString() { return Display; }
        }

        // Gõ trực tiếp trong ComboBox hoặc bấm mũi tên để xem danh sách.
        private static void SetupMaterialCombo(ComboBox cbo, List<MaterialChoice> all)
        {
            bool updating = false;
            cbo.Items.AddRange(all.ToArray());
            cbo.SelectedIndex = -1;
            cbo.Text = "";

            cbo.TextUpdate += (s, e) =>
            {
                if (updating) return;
                string typed = cbo.Text;
                int caret = cbo.SelectionStart;
                string key = NormalizeSearch(typed.Trim());
                var matches = all.FindAll(item => item.SearchText.Contains(key));
                updating = true;
                try
                {
                    cbo.BeginUpdate();
                    try
                    {
                        cbo.Items.Clear();
                        cbo.Items.AddRange(matches.ToArray());
                        cbo.SelectedIndex = -1;
                    }
                    finally { cbo.EndUpdate(); }

                    cbo.DropDownHeight = cbo.ItemHeight * Math.Max(1, Math.Min(10, matches.Count)) + 4;
                    cbo.Text = typed;
                    cbo.DroppedDown = matches.Count > 0;
                    // Giữ nguyên nội dung và vị trí con trỏ khi danh sách thay đổi.
                    cbo.Text = typed;
                    cbo.SelectionStart = Math.Min(caret, cbo.Text.Length);
                    cbo.SelectionLength = 0;
                }
                finally { updating = false; }
            };

            // Sau khi đã chọn một vật tư, mở mũi tên lần nữa sẽ thấy toàn bộ danh sách.
            // Nếu đang gõ từ khóa thì tiếp tục hiển thị danh sách đã lọc.
            cbo.DropDown += (s, e) =>
            {
                if (updating) return;
                var selected = cbo.SelectedItem as MaterialChoice;
                bool showAll = string.IsNullOrWhiteSpace(cbo.Text)
                    || (selected != null && cbo.Text == selected.Display);
                if (!showAll) return;

                updating = true;
                try
                {
                    cbo.BeginUpdate();
                    try
                    {
                        cbo.Items.Clear();
                        cbo.Items.AddRange(all.ToArray());
                        cbo.SelectedItem = selected;
                        if (selected == null) cbo.Text = "";
                        cbo.DropDownHeight = cbo.ItemHeight * Math.Max(1, Math.Min(10, all.Count)) + 4;
                    }
                    finally { cbo.EndUpdate(); }
                }
                finally { updating = false; }
            };
            cbo.DropDownHeight = cbo.ItemHeight * Math.Max(1, Math.Min(10, all.Count)) + 4;
        }

        private static MaterialChoice ResolveMaterial(ComboBox cbo, List<MaterialChoice> all)
        {
            string text = cbo.Text.Trim();
            var selected = cbo.SelectedItem as MaterialChoice;
            if (selected != null && string.Equals(text, selected.Display.Trim(), StringComparison.Ordinal))
                return selected;
            // Chấp nhận mã chính xác hoặc tên hiển thị đầy đủ; không lưu từ khóa tìm kiếm mơ hồ.
            return all.Find(item => string.Equals(text, item.Code, StringComparison.OrdinalIgnoreCase)
                || string.Equals(text, item.Display.Trim(), StringComparison.Ordinal));
        }

        private void EditMaterial(bool adding)
        {
            string code = maBieu;

            if (string.IsNullOrEmpty(code))
                return;

            string material = adding ? null : SelectedMaterial();

            if (!adding && string.IsNullOrEmpty(material))
                return;

            DataTable choices = Db.Query(
                adding ? @"
            SELECT MaNVL,
                   RTRIM(MaNVL) + N' - '
                   + RTRIM(TenNVL) + N' - '
                   + RTRIM(ISNULL(QuyCach,N'')) AS Display
            FROM NGUYENVATLIEU v
            WHERE TrangThai = N'Đang sử dụng'
              AND NOT EXISTS
              (
                  SELECT 1
                  FROM CHITIETDINHMUC d
                  WHERE d.MaDinhMuc = @b
                    AND d.MaNVL = v.MaNVL
              )
            ORDER BY MaNVL"
                : @"
            SELECT MaNVL,
                   RTRIM(MaNVL) + N' - '
                   + RTRIM(TenNVL) + N' - '
                   + RTRIM(ISNULL(QuyCach,N'')) AS Display
            FROM NGUYENVATLIEU
            WHERE MaNVL = @v",
                adding ? P("@b", code) : P("@v", material));

            if (choices.Rows.Count == 0)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this, "Không còn vật tư phù hợp.");

                return;
            }

            var materials = new List<MaterialChoice>();

            foreach (DataRow row in choices.Rows)
                materials.Add(new MaterialChoice(row));

            using (var f = new Form
            {
                Text = adding ? "Thêm vật tư vào BOM" : "Sửa định mức",
                ClientSize = new Size(700, 195),
                StartPosition = FormStartPosition.CenterParent,
                Font = Theme.Font,
                BackColor = Theme.Canvas,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false
            })
            {
                var lblMaterial = new Label
                {
                    Text = "Vật tư *",
                    AutoSize = true,
                    ForeColor = Theme.Ink,
                    Location = new Point(25, 40)
                };

                var lblQty = new Label
                {
                    Text = "Định mức/SP *",
                    AutoSize = true,
                    ForeColor = Theme.Ink,
                    Location = new Point(25, 95)
                };

                var cbo = new ComboBox
                {
                    Location = new Point(170, 35),
                    Width = 500,
                    DropDownWidth = 570,
                    DropDownStyle = adding
                        ? ComboBoxStyle.DropDown
                        : ComboBoxStyle.DropDownList,

                    AutoCompleteMode = AutoCompleteMode.None,
                    IntegralHeight = false,
                    MaxDropDownItems = 10,
                    Enabled = adding,
                    Sorted = false,
                    TabIndex = 0
                };

                var qtyBox = new TextBox
                {
                    Location = new Point(170, 90),
                    Width = 500,
                    TabIndex = 1,

                    Text = adding
                        ? string.Empty
                        : Convert.ToDecimal(
                            grid.CurrentRow.Cells[
                                "DinhMucMoiSanPham"].Value)
                            .ToString("0.##",
                                CultureInfo.CurrentCulture)
                };

                var ok = new Button
                {
                    Text = adding ? "Thêm vật tư" : "Lưu",
                    Location = new Point(510, 140),
                    Size = new Size(160, 36),
                    TabIndex = 2
                };

                var cancel = new Button
                {
                    Text = "Hủy",
                    Location = new Point(390, 140),
                    Size = new Size(110, 36),
                    DialogResult = DialogResult.Cancel,
                    TabIndex = 3
                };

                Theme.StylePrimary(ok);
                Theme.StyleSecondary(cancel);

                f.Controls.AddRange(new Control[]
                {
            lblMaterial,
            lblQty,
            cbo,
            qtyBox,
            ok,
            cancel
                });

                f.AcceptButton = ok;
                f.CancelButton = cancel;

                // THIẾT LẬP DANH SÁCH VẬT TƯ
                if (adding)
                {
                    SetupMaterialCombo(cbo, materials);

                    f.Shown += (s, e) =>
                    {
                        cbo.SelectedIndex = -1;
                        cbo.Text = string.Empty;
                        cbo.Focus();
                    };
                }
                else
                {
                    cbo.Items.AddRange(materials.ToArray());
                    cbo.SelectedIndex = 0;

                    f.Shown += (s, e) =>
                    {
                        qtyBox.Focus();
                        qtyBox.SelectAll();
                    };
                }

                // KIỂM TRA VÀ LƯU DỮ LIỆU
                ok.Click += (s, e) =>
                {
                    MaterialChoice chosen =
                        ResolveMaterial(cbo, materials);

                    if (chosen == null)
                    {
                        QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                            f,
                            "Vui lòng chọn vật tư trong danh sách "
                            + "hoặc nhập đúng mã vật tư.");

                        cbo.Focus();
                        return;
                    }

                    decimal qty;

                    if (!decimal.TryParse(
                            qtyBox.Text.Trim(),
                            NumberStyles.AllowDecimalPoint,
                            CultureInfo.CurrentCulture,
                            out qty)
                        || qty <= 0
                        || qty > 9999999999999999.99m
                        || qty != decimal.Round(qty, 2))
                    {
                        QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                            f,
                            "Định mức không hợp lệ. "
                            + "Nhập số dương, tối đa 2 chữ số "
                            + "thập phân, theo dấu thập phân của Windows.");

                        qtyBox.Focus();
                        qtyBox.SelectAll();
                        return;
                    }

                    string v = chosen.Code;

                    if (string.IsNullOrEmpty(v))
                        return;

                    try
                    {
                        Transaction((c, tx) =>
                        {
                            EnsureDraft(c, tx, code);

                            if (adding)
                            {
                                if (Convert.ToInt32(
                                    Scalar(c, tx, @"
                                SELECT COUNT(*)
                                FROM NGUYENVATLIEU
                                WHERE MaNVL = @v
                                  AND TrangThai = N'Đang sử dụng'",
                                        P("@v", v))) == 0)
                                {
                                    throw new Exception(
                                        "Vật tư không còn sử dụng.");
                                }

                                if (Convert.ToInt32(
                                    Scalar(c, tx, @"
                                SELECT COUNT(*)
                                FROM CHITIETDINHMUC
                                WHERE MaDinhMuc = @b
                                  AND MaNVL = @v",
                                        P("@b", code),
                                        P("@v", v))) > 0)
                                {
                                    throw new Exception(
                                        "Vật tư đã có trong BOM.");
                                }
                            }
                            else if (Convert.ToInt32(
                                Scalar(c, tx, @"
                            SELECT COUNT(*)
                            FROM CHITIETDINHMUC
                            WHERE MaDinhMuc = @b
                              AND MaNVL = @v",
                                    P("@b", code),
                                    P("@v", v))) == 0)
                            {
                                throw new Exception(
                                    "Dòng vật tư không còn tồn tại.");
                            }

                            var pQty = new SqlParameter(
                                "@q", SqlDbType.Decimal)
                            {
                                Precision = 18,
                                Scale = 2,
                                Value = qty
                            };

                            Exec(c, tx,
                                adding ? @"
                            INSERT INTO CHITIETDINHMUC
                            (
                                MaDinhMuc,
                                MaNVL,
                                SoLuongSuDung
                            )
                            VALUES (@b, @v, @q)"
                                : @"
                            UPDATE CHITIETDINHMUC
                            SET SoLuongSuDung = @q
                            WHERE MaDinhMuc = @b
                              AND MaNVL = @v",

                                P("@b", code),
                                P("@v", v),
                                pQty);
                        });

                        Db.Log(
                            adding
                                ? "Thêm vật tư BOM"
                                : "Sửa định mức BOM",
                            code,
                            v + " · " + qty);

                        f.DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex)
                    {
                        QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                            f,
                            QuanLyMuaHangHollyWoodFurniture.Core
                                .ErrorHandler.UserMessage(ex),
                            "Không thể lưu",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                };

                if (f.ShowDialog(this) == DialogResult.OK)
                    LoadData(code);
            }
        }
        private void DeleteLine()
        {
            string code = maBieu, v = SelectedMaterial();
            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(v)) return;
            if (!Confirm("Xóa vật tư " + v + " khỏi BOM nháp?")) return;
            Transaction((c, tx) =>
            {
                EnsureDraft(c, tx, code);
                Exec(c, tx, "DELETE FROM CHITIETDINHMUC WHERE MaDinhMuc=@b AND MaNVL=@v", P("@b", code), P("@v", v));
            });
            Db.Log("Xóa vật tư BOM", code, v);
            LoadData(code);
        }

        private void ApplyVersion()
        {
            string code = maBieu;
            if (string.IsNullOrEmpty(code)) return;
            if (!Confirm("Áp dụng BOM đã kiểm tra đầy đủ?\nBOM đang áp dụng trước đó sẽ ngừng áp dụng; dữ liệu lịch sử được giữ nguyên.")) return;
            Transaction((c, tx) =>
            {
                EnsureDraft(c, tx, code);
                if (CountLines(c, tx, code) == 0) throw new Exception("BOM phải có ít nhất một vật tư.");
                if (Convert.ToInt32(Scalar(c, tx, @"SELECT COUNT(*) FROM CHITIETDINHMUC d
                    JOIN NGUYENVATLIEU v ON v.MaNVL=d.MaNVL WHERE d.MaDinhMuc=@b
                    AND (d.SoLuongSuDung<=0 OR v.TrangThai<>N'Đang sử dụng')", P("@b", code))) > 0)
                    throw new Exception("BOM có định mức không hợp lệ hoặc vật tư ngừng sử dụng.");
                Exec(c, tx, @"UPDATE DINHMUCNGUYENVATLIEU SET TrangThai=N'Ngừng áp dụng'
                    WHERE MaSP=@s AND TrangThai=N'Đang áp dụng'", P("@s", maSP));
                Exec(c, tx, "UPDATE DINHMUCNGUYENVATLIEU SET TrangThai=N'Đang áp dụng' WHERE MaDinhMuc=@b", P("@b", code));
            });
            Db.Log("Áp dụng BOM", code, "Sản phẩm " + maSP);
            LoadData(code);
            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Đã áp dụng BOM. Phiên bản này được khóa chỉnh sửa.");
        }
    }
}
