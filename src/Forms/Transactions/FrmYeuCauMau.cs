using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmYeuCauMau : WorkflowFormBase
    {
        public FrmYeuCauMau()
        {
            InitializeComponent();
            SampleUi.WireGrid(grid, false);

            Configure("Yêu cầu làm mẫu", @"
                SELECT y.MaYeuCauMau,
                       y.NgayYeuCau,
                       n.TenNCC,
                       y.MaNVL,
                       v.TenNVL,
                       y.YeuCauMau,
                       nv.HoTen AS NguoiLap,
                       y.TrangThai
                FROM YEUCAUMAU y
                JOIN NHACUNGCAP n ON n.MaNCC = y.MaNCC
                JOIN NGUYENVATLIEU v ON v.MaNVL = y.MaNVL
                JOIN NHANVIEN nv ON nv.MaNV = y.MaNV
                ORDER BY y.MaYeuCauMau ASC",
                "GHI NHẬN MẪU");

            SetHint("Lập yêu cầu mẫu, ghi nhận mẫu nhà cung cấp gửi và theo dõi kết quả xác nhận của QC.");
        }

        protected override void LoadData()
        {
            base.LoadData();
            SampleUi.ApplyGridLayout(grid, false);
        }

        // ==========================================
        // TẠO YÊU CẦU MẪU
        // ==========================================

        protected override void OnNew()
        {
            if (!CanPurchase())
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Bạn không có quyền lập yêu cầu mẫu.");
                return;
            }

            try
            {
                string maNV = Convert.ToString(Session.MaNV).Trim();

                string hoTen = Convert.ToString(Db.Scalar(
                    "SELECT HoTen FROM NHANVIEN WHERE MaNV=@nv",
                    new SqlParameter("@nv", maNV)));

                if (string.IsNullOrWhiteSpace(hoTen))
                    throw new Exception(
                        "Không xác định được người lập. Vui lòng đăng nhập lại.");

                var ncc = SampleUi.Lookup(Db.Query(@"
                    SELECT MaNCC AS Value,
                           RTRIM(MaNCC) + N' - ' + RTRIM(TenNCC) AS Display
                    FROM NHACUNGCAP
                    WHERE TrangThai=N'Đang hợp tác'
                    ORDER BY MaNCC"));

                var nvl = SampleUi.Lookup(Db.Query(@"
                    SELECT MaNVL AS Value,
                           RTRIM(MaNVL) + N' - ' + RTRIM(TenNVL) AS Display
                    FROM NGUYENVATLIEU
                    WHERE TrangThai=N'Đang sử dụng'
                    ORDER BY MaNVL"));

                var ngay = SampleUi.DateInput();

                var noiDung = SampleUi.Note("");

                string maMoi = "";

                DialogResult result = SampleUi.Show(
                    this,
                    "Thêm mới yêu cầu mẫu",
                    "LƯU YÊU CẦU",
                    new[]
                    {
                        SampleUi.Field("Mã yêu cầu mẫu",
                            SampleUi.ReadOnlyText("Tự động sinh khi lưu")),

                        SampleUi.Field("Ngày yêu cầu *", ngay),
                        SampleUi.Field("Nhà cung cấp *", ncc),
                        SampleUi.Field("Nguyên vật liệu *", nvl),
                        SampleUi.Field("Nội dung yêu cầu *", noiDung),

                        SampleUi.Field("Người lập",
                            SampleUi.ReadOnlyText(hoTen)),

                        SampleUi.Field("Trạng thái",
                            SampleUi.ReadOnlyText("Chờ nhận mẫu"))
                    },
                    delegate
                    {
                        string maNCC = SampleUi.LookupValue(ncc);
                        string maNVL = SampleUi.LookupValue(nvl);

                        if (string.IsNullOrWhiteSpace(maNCC))
                            throw new Exception(
                                "Vui lòng chọn nhà cung cấp.");

                        if (string.IsNullOrWhiteSpace(maNVL))
                            throw new Exception(
                                "Vui lòng chọn nguyên vật liệu.");

                        if (string.IsNullOrWhiteSpace(noiDung.Text))
                        {
                            noiDung.Focus();

                            throw new Exception(
                                "Vui lòng nhập nội dung yêu cầu mẫu.");
                        }

                        using (var c = Db.Open())
                        using (var tx = c.BeginTransaction(
                            IsolationLevel.Serializable))
                        {
                            maMoi = CodeGenerator.Next(
                                c, tx, "YEUCAUMAU",
                                "MaYeuCauMau", "YCM", 4);

                            SampleUi.Execute(c, tx, @"
                                INSERT INTO YEUCAUMAU
                                (
                                    MaYeuCauMau,
                                    NgayYeuCau,
                                    YeuCauMau,
                                    TrangThai,
                                    MaNCC,
                                    MaNVL,
                                    MaNV
                                )
                                VALUES
                                (
                                    @ma,@ngay,@nd,
                                    N'Chờ nhận mẫu',
                                    @ncc,@nvl,@nv
                                )",
                                new SqlParameter("@ma", maMoi),
                                new SqlParameter("@ngay", ngay.Value.Date),
                                new SqlParameter("@nd", noiDung.Text.Trim()),
                                new SqlParameter("@ncc", maNCC),
                                new SqlParameter("@nvl", maNVL),
                                new SqlParameter("@nv", maNV));

                            tx.Commit();
                        }
                    });

                if (result == DialogResult.OK)
                {
                    SampleUi.Saved(
                        "Lập yêu cầu mẫu",
                        maMoi,
                        "Đã tạo yêu cầu mẫu " + maMoi + ".");

                    LoadData();
                }
            }
            catch (Exception ex)
            {
                SampleUi.Error(ex);
            }
        }

        // ==========================================
        // XEM CHI TIẾT YÊU CẦU
        // ==========================================

        protected override void OnOpen()
        {
            DataRow r = CurrentRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Vui lòng chọn yêu cầu mẫu.");
                return;
            }

            SampleUi.Show(
                this,
                "Chi tiết yêu cầu mẫu",
                null,
                new[]
                {
                    SampleUi.Field("Mã yêu cầu mẫu",
                        SampleUi.ReadOnlyText(r["MaYeuCauMau"])),

                    SampleUi.Field("Ngày yêu cầu",
                        SampleUi.ReadOnlyText(
                            SampleUi.DateText(r["NgayYeuCau"]))),

                    SampleUi.Field("Nhà cung cấp",
                        SampleUi.ReadOnlyText(r["TenNCC"])),

                    SampleUi.Field("Nguyên vật liệu",
                        SampleUi.ReadOnlyText(
                            Convert.ToString(r["MaNVL"]).Trim() + " - " +
                            Convert.ToString(r["TenNVL"]).Trim())),

                    SampleUi.Field("Nội dung yêu cầu",
                        SampleUi.Note(
                            Convert.ToString(r["YeuCauMau"]), true)),

                    SampleUi.Field("Người lập",
                        SampleUi.ReadOnlyText(r["NguoiLap"])),

                    SampleUi.Field("Trạng thái",
                        SampleUi.ReadOnlyText(r["TrangThai"]))
                },
                null);
        }

        // ==========================================
        // GHI NHẬN MẪU NHÀ CUNG CẤP GỬI
        // ==========================================

        protected override void OnAction()
        {
            if (!CanPurchase())
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Chỉ bộ phận Thu mua hoặc Quản trị hệ thống được ghi nhận mẫu.");
                return;
            }

            DataRow r = CurrentRow();

            if (r == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Vui lòng chọn yêu cầu mẫu.");
                return;
            }

            string maYC = Convert.ToString(r["MaYeuCauMau"]);

            try
            {
                string status = Convert.ToString(r["TrangThai"]).Trim();

                CheckStatus(status);

                DataTable last = Db.Query(@"
                    SELECT TOP 1 LanGuiMau,
                           KetQuaXacNhan,
                           NgayXacNhan
                    FROM MAUNGUYENVATLIEU
                    WHERE MaYeuCauMau=@ma
                    ORDER BY LanGuiMau DESC",
                    new SqlParameter("@ma", maYC));

                int lanGui = NextAttempt(last);

                var ngayNhan = SampleUi.DateInput();

                string maMau = "";

                DialogResult result = SampleUi.Show(
                    this,
                    "Ghi nhận mẫu từ nhà cung cấp",
                    "GHI NHẬN MẪU",
                    new[]
                    {
                        SampleUi.Field("Mã mẫu",
                            SampleUi.ReadOnlyText("Tự động sinh khi lưu")),

                        SampleUi.Field("Mã yêu cầu mẫu",
                            SampleUi.ReadOnlyText(maYC)),

                        SampleUi.Field("Nhà cung cấp",
                            SampleUi.ReadOnlyText(r["TenNCC"])),

                        SampleUi.Field("Nguyên vật liệu",
                            SampleUi.ReadOnlyText(
                                Convert.ToString(r["MaNVL"]).Trim() + " - " +
                            Convert.ToString(r["TenNVL"]).Trim())),

                        SampleUi.Field("Lần gửi mẫu",
                            SampleUi.ReadOnlyText(lanGui)),

                        SampleUi.Field("Ngày nhận mẫu *",
                            ngayNhan),

                        SampleUi.Field("Trạng thái sau khi lưu",
                            SampleUi.ReadOnlyText("Chờ xác nhận"))
                    },
                    delegate
                    {
                        using (var c = Db.Open())
                        using (var tx = c.BeginTransaction(
                            IsolationLevel.Serializable))
                        {
                            DataTable yc = SampleUi.Query(c, tx, @"
                                SELECT NgayYeuCau, TrangThai
                                FROM YEUCAUMAU WITH (UPDLOCK,HOLDLOCK)
                                WHERE MaYeuCauMau=@ma",
                                new SqlParameter("@ma", maYC));

                            if (yc.Rows.Count == 0)
                                throw new Exception(
                                    "Không tìm thấy yêu cầu mẫu.");

                            CheckStatus(Convert.ToString(
                                yc.Rows[0]["TrangThai"]).Trim());

                            if (ngayNhan.Value.Date <
                                Convert.ToDateTime(
                                    yc.Rows[0]["NgayYeuCau"]).Date)
                                throw new Exception(
                                    "Ngày nhận mẫu không được trước ngày yêu cầu.");

                            DataTable latest = SampleUi.Query(c, tx, @"
                                SELECT TOP 1 LanGuiMau,
                                       KetQuaXacNhan,
                                       NgayXacNhan
                                FROM MAUNGUYENVATLIEU
                                     WITH (UPDLOCK,HOLDLOCK)
                                WHERE MaYeuCauMau=@ma
                                ORDER BY LanGuiMau DESC",
                                new SqlParameter("@ma", maYC));

                            int lanMoi = NextAttempt(latest);

                            if (lanMoi != lanGui)
                                throw new Exception(
                                    "Dữ liệu đã thay đổi. Vui lòng đóng và mở lại form.");

                            if (latest.Rows.Count > 0 &&
                                latest.Rows[0]["NgayXacNhan"] != DBNull.Value &&
                                ngayNhan.Value.Date <
                                Convert.ToDateTime(
                                    latest.Rows[0]["NgayXacNhan"]).Date)
                                throw new Exception(
                                    "Ngày nhận mẫu mới không được trước ngày xác nhận mẫu cũ.");

                            maMau = CodeGenerator.Next(
                                c, tx, "MAUNGUYENVATLIEU",
                                "MaMau", "MAU", 4);

                            SampleUi.Execute(c, tx, @"
                                INSERT INTO MAUNGUYENVATLIEU
                                (
                                    MaMau,
                                    LanGuiMau,
                                    NgayNhanMau,
                                    NgayXacNhan,
                                    KetQuaXacNhan,
                                    NoiDungPhanHoi,
                                    MaYeuCauMau,
                                    MaNV
                                )
                                VALUES
                                (
                                    @m,@lan,@ngay,
                                    NULL,NULL,NULL,@yc,NULL
                                )",
                                new SqlParameter("@m", maMau),
                                new SqlParameter("@lan", lanMoi),
                                new SqlParameter("@ngay", ngayNhan.Value.Date),
                                new SqlParameter("@yc", maYC));

                            SampleUi.Execute(c, tx, @"
                                UPDATE YEUCAUMAU
                                SET TrangThai=N'Chờ xác nhận'
                                WHERE MaYeuCauMau=@ma",
                                new SqlParameter("@ma", maYC));

                            tx.Commit();
                        }
                    });

                if (result == DialogResult.OK)
                {
                    SampleUi.Saved(
                        "Ghi nhận mẫu",
                        maMau,
                        "Đã ghi nhận mẫu " + maMau +
                        ", lần gửi " + lanGui +
                        ".\nBước tiếp theo: QC xác nhận mẫu.");

                    LoadData();
                }
            }
            catch (Exception ex)
            {
                SampleUi.Error(ex);
            }
        }

        private static bool CanPurchase()
        {
            return Security.HasRole("VT001", "VT002", "VT008");
        }

        private static void CheckStatus(string status)
        {
            if (status != "Chờ nhận mẫu" &&
                status != "Cần gửi lại mẫu")
            {
                throw new Exception(
                    "Yêu cầu đang ở trạng thái " + status +
                    ". Không thể ghi nhận thêm mẫu.");
            }
        }

        private static int NextAttempt(DataTable last)
        {
            if (last.Rows.Count == 0)
                return 1;

            DataRow row = last.Rows[0];

            string ketQua = Convert.ToString(
                row["KetQuaXacNhan"]).Trim();

            if (ketQua != "Không đạt" ||
                row["NgayXacNhan"] == DBNull.Value)
            {
                throw new Exception(
                    "Chỉ được gửi mẫu tiếp theo khi mẫu trước đã được QC xác nhận không đạt.");
            }

            return Convert.ToInt32(row["LanGuiMau"]) + 1;
        }
    }

    // ==========================================
    // HỖ TRỢ GIAO DIỆN MẪU DÙNG CHUNG
    // ==========================================

    internal static class SampleUi
    {
        internal static void Header(
            DataGridView grid, string name, string title)
        {
            if (grid.Columns.Contains(name))
                grid.Columns[name].HeaderText = title;
        }

        internal static Tuple<string, Control> Field(
            string label, Control control)
        {
            return Tuple.Create(label, control);
        }

        internal static TextBox ReadOnlyText(object value)
        {
            return new TextBox
            {
                Text = Convert.ToString(value),
                ReadOnly = true,
                BackColor = Color.FromArgb(240, 243, 240),
                ForeColor = Theme.Ink
            };
        }

        internal static TextBox Note(
            string value, bool readOnly = false)
        {
            return new TextBox
            {
                Text = value,
                Multiline = true,
                WordWrap = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 500,
                Height = 115,
                ReadOnly = readOnly,
                BackColor = readOnly
                    ? Color.FromArgb(240, 243, 240)
                    : Color.White
            };
        }

        internal static DateTimePicker DateInput()
        {
            return new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Value = DateTime.Today,
                MaxDate = DateTime.Today
            };
        }

        internal static string DateText(object value)
        {
            if (value == null || value == DBNull.Value)
                return "";

            return Convert.ToDateTime(value)
                .ToString("dd/MM/yyyy");
        }

        // Chỉ áp dụng cho hai bảng yêu cầu mẫu và QC.
        internal static void WireGrid(DataGridView grid, bool qc)
        {
            grid.DataBindingComplete += delegate (object sender, DataGridViewBindingCompleteEventArgs e)
            {
                if (e.ListChangedType == System.ComponentModel.ListChangedType.Reset ||
                    e.ListChangedType == System.ComponentModel.ListChangedType.PropertyDescriptorAdded)
                    ApplyGridLayout(grid, qc);
            };
        }

        internal static void ApplyGridLayout(DataGridView grid, bool qc)
        {
            if (grid == null || grid.IsDisposed || grid.Columns.Count == 0)
                return;

            grid.SuspendLayout();
            try
            {
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                grid.RowHeadersVisible = false;
                grid.AllowUserToResizeRows = false;
                grid.ScrollBars = ScrollBars.Both;
                grid.ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;

                foreach (DataGridViewColumn col in grid.Columns)
                {
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    col.MinimumWidth = 24;
                    col.DefaultCellStyle.Padding = new Padding(4, 3, 4, 3);
                    col.HeaderCell.Style.Padding = new Padding(4, 4, 4, 4);
                    col.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                }

                FixedColumn(grid, "MaYeuCauMau", "Mã yêu cầu mẫu", 82);
                FixedColumn(grid, "MaNVL", "Mã nguyên vật liệu", 78);

                if (qc)
                {
                    FixedColumn(grid, "MaMau", "Mã mẫu", 76);
                    FixedColumn(grid, "LanGuiMau", "Lần gửi mẫu", 52);
                    FixedColumn(grid, "NgayNhanMau", "Ngày nhận mẫu", 88);
                    FixedColumn(grid, "NgayXacNhan", "Ngày xác nhận", 88);
                    FixedColumn(grid, "KetQuaXacNhan", "Kết quả kiểm tra mẫu", 95);
                    FlexibleColumn(grid, "TenNCC", "Nhà cung cấp", 115, 25);
                    FlexibleColumn(grid, "TenNVL", "Nguyên vật liệu", 105, 23);
                    FlexibleColumn(grid, "NoiDungPhanHoi", "Nội dung phản hồi", 145, 34);
                    FlexibleColumn(grid, "NguoiXacNhan", "Người xác nhận", 95, 18);
                }
                else
                {
                    FixedColumn(grid, "NgayYeuCau", "Ngày yêu cầu", 88);
                    FixedColumn(grid, "TrangThai", "Trạng thái", 108);
                    FlexibleColumn(grid, "TenNCC", "Nhà cung cấp", 135, 25);
                    FlexibleColumn(grid, "TenNVL", "Nguyên vật liệu", 125, 22);
                    FlexibleColumn(grid, "YeuCauMau", "Nội dung yêu cầu mẫu", 190, 37);
                    FlexibleColumn(grid, "NguoiLap", "Người lập", 95, 16);
                }

                // Nội dung dài được xuống dòng đầy đủ thay vì cắt mất chữ.
                grid.RowTemplate.Height = Math.Max(32, grid.Font.Height + 12);
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            }
            finally
            {
                grid.ResumeLayout(true);
            }
        }

        private static DataGridViewColumn FindColumn(DataGridView grid, string name)
        {
            foreach (DataGridViewColumn col in grid.Columns)
                if (string.Equals(col.DataPropertyName, name, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(col.Name, name, StringComparison.OrdinalIgnoreCase))
                    return col;
            return null;
        }

        private static int ScaleWidth(DataGridView grid, int width)
        {
            return (int)Math.Ceiling(width * grid.DeviceDpi / 96.0);
        }

        private static void FixedColumn(DataGridView grid, string name, string title, int minimum)
        {
            DataGridViewColumn col = FindColumn(grid, name);
            if (col == null) return;

            col.HeaderText = title;
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            col.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            int width = ScaleWidth(grid, minimum);
            Font font = col.DefaultCellStyle.Font ?? grid.DefaultCellStyle.Font ?? grid.Font;
            DataTable table = grid.DataSource as DataTable;
            if (table != null && table.Columns.Contains(name))
            {
                foreach (DataRow row in table.Rows)
                {
                    object value = row[name];
                    string text = value is DateTime
                        ? ((DateTime)value).ToString("dd/MM/yyyy")
                        : Convert.ToString(value).Trim();
                    width = Math.Max(width, TextRenderer.MeasureText(text, font).Width + 14);
                }
            }
            col.MinimumWidth = width;
            col.Width = width;
        }

        private static void FlexibleColumn(DataGridView grid, string name, string title,
            int minimum, float weight)
        {
            DataGridViewColumn col = FindColumn(grid, name);
            if (col == null) return;
            col.HeaderText = title;
            col.MinimumWidth = ScaleWidth(grid, minimum);
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            col.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            col.FillWeight = weight;
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }

        private sealed class LookupChoice
        {
            public string Code;
            public string Display;
            public override string ToString() { return Display; }
        }

        private static string NormalizeLookup(string value)
        {
            var builder = new StringBuilder();
            foreach (char ch in (value ?? "").Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    builder.Append(ch);
            return builder.ToString().Normalize(NormalizationForm.FormC)
                .Replace('đ', 'd').Replace('Đ', 'D').ToLowerInvariant().Trim();
        }

        // Chỉ chấp nhận mã hoặc nội dung đầy đủ của một bản ghi trong nguồn hợp lệ.
        internal static string LookupValue(ComboBox combo)
        {
            var choices = combo.Tag as List<LookupChoice>;
            if (choices == null) return null;
            string text = combo.Text.Trim();
            var selected = choices.Find(x =>
                string.Equals(x.Code, text, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.Display, text, StringComparison.OrdinalIgnoreCase));
            return selected == null ? null : selected.Code;
        }

        internal static ComboBox Lookup(DataTable data)
        {
            var choices = new List<LookupChoice>();
            foreach (DataRow row in data.Rows)
            {
                choices.Add(new LookupChoice
                {
                    Code = Convert.ToString(row["Value"]).Trim(),
                    Display = Convert.ToString(row["Display"]).Trim()
                });
            }

            var combo = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.None,
                AutoCompleteSource = AutoCompleteSource.None,
                MaxDropDownItems = 10,
                IntegralHeight = false,
                Sorted = false,
                Tag = choices
            };

            bool updating = false;
            Action<List<LookupChoice>, string, int, int, bool> setItems =
                delegate (List<LookupChoice> items, string text, int caret, int selectionLength, bool show)
                {
                    updating = true;
                    combo.BeginUpdate();
                    try
                    {
                        combo.Items.Clear();
                        combo.Items.AddRange(items.ToArray());
                        combo.SelectedIndex = -1;
                        combo.Text = text;
                        if (show && combo.Focused)
                        {
                            combo.DropDownWidth = Math.Max(combo.Width, 650);
                            combo.DropDownHeight = combo.ItemHeight * Math.Max(1, Math.Min(10, items.Count)) + 4;
                            combo.DroppedDown = items.Count > 0;
                        }
                        if (combo.Text != text) combo.Text = text;
                        combo.SelectionStart = Math.Min(caret, combo.Text.Length);
                        combo.SelectionLength = Math.Min(selectionLength, combo.Text.Length - combo.SelectionStart);
                    }
                    finally
                    {
                        combo.EndUpdate();
                        updating = false;
                    }
                };

            combo.TextUpdate += delegate
            {
                if (updating) return;
                string text = combo.Text;
                int caret = combo.SelectionStart;
                int selectionLength = combo.SelectionLength;
                string key = NormalizeLookup(text);
                var matches = choices.FindAll(x => NormalizeLookup(x.Display).Contains(key));
                setItems(matches, text, caret, selectionLength, true);
            };

            combo.DropDown += delegate
            {
                if (updating) return;
                string text = combo.Text;
                if ((string.IsNullOrWhiteSpace(text) || LookupValue(combo) != null) &&
                    combo.Items.Count != choices.Count)
                    setItems(choices, text, text.Length, 0, false);

                int width = Math.Max(combo.Width, 650);
                foreach (LookupChoice item in choices)
                    width = Math.Max(width, TextRenderer.MeasureText(item.Display, combo.Font).Width + 36);
                combo.DropDownWidth = Math.Min(width, Math.Max(combo.Width, Screen.FromControl(combo).WorkingArea.Width - 24));
                combo.DropDownHeight = combo.ItemHeight * Math.Max(1, Math.Min(10, combo.Items.Count)) + 4;
            };

            setItems(choices, "", 0, 0, false);
            return combo;
        }

        internal static DialogResult Show(
            Form owner,
            string title,
            string saveText,
            Tuple<string, Control>[] fields,
            Action save)
        {
            using (var f = new Form())
            {
                Theme.Apply(f);

                f.Text = title;
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(900, 650);
                f.MinimumSize = new Size(650, 450);
                f.MaximizeBox = true;
                f.MinimizeBox = false;
                f.BackColor = Theme.Canvas;

                var heading = new Label
                {
                    Text = title,
                    Dock = DockStyle.Top,
                    Height = 80,
                    Font = Theme.PageTitle,
                    ForeColor = Theme.Ink,
                    Padding = new Padding(25, 18, 15, 0)
                };

                var footer = new FlowLayoutPanel
                {
                    Dock = DockStyle.Bottom,
                    Height = 75,
                    FlowDirection = FlowDirection.RightToLeft,
                    Padding = new Padding(20, 15, 20, 10)
                };

                var close = new Button
                {
                    Text = save == null ? "ĐÓNG" : "HỦY",
                    Size = new Size(110, 40),
                    DialogResult = DialogResult.Cancel
                };

                Theme.StyleSecondary(close);
                footer.Controls.Add(close);
                f.CancelButton = close;

                if (save != null)
                {
                    var btn = new Button
                    {
                        Text = saveText,
                        Size = new Size(200, 40)
                    };

                    Theme.StylePrimary(btn);

                    btn.Click += delegate
                    {
                        try
                        {
                            save();
                            f.DialogResult = DialogResult.OK;
                            f.Close();
                        }
                        catch (Exception ex)
                        {
                            Error(ex);
                        }
                    };

                    footer.Controls.Add(btn);
                }

                var host = new Panel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(25, 0, 25, 10),
                    AutoScroll = true
                };

                var layout = new TableLayoutPanel
                {
                    Dock = DockStyle.Top,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    ColumnCount = 2,
                    BackColor = Color.White,
                    Padding = new Padding(18)
                };

                layout.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Absolute, 205));

                layout.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100));

                int i = 0;

                foreach (var field in fields)
                {
                    Control control = field.Item2;
                    TextBox tb = control as TextBox;

                    int height =
                        tb != null && tb.Multiline ? 135 : 47;

                    layout.RowCount = i + 1;

                    layout.RowStyles.Add(
                        new RowStyle(SizeType.Absolute, height));

                    var label = new Label
                    {
                        Text = field.Item1,
                        Dock = DockStyle.Fill,
                        ForeColor = Theme.Ink,
                        TextAlign = ContentAlignment.TopLeft,
                        Padding = new Padding(0, 8, 5, 0)
                    };

                    control.Dock = DockStyle.Top;
                    control.Margin = new Padding(3, 5, 5, 5);

                    layout.Controls.Add(label, 0, i);
                    layout.Controls.Add(control, 1, i);

                    i++;
                }

                host.Controls.Add(layout);

                f.Controls.Add(host);
                f.Controls.Add(footer);
                f.Controls.Add(heading);

                host.BringToFront();

                // Dùng chiều cao vừa đủ nội dung, không vượt vùng làm việc.
                int neededHeight = heading.Height + footer.Height + host.Padding.Vertical + layout.Padding.Vertical;
                foreach (RowStyle style in layout.RowStyles)
                    neededHeight += (int)Math.Ceiling(style.Height);
                Rectangle work = Screen.FromControl(owner).WorkingArea;
                f.ClientSize = new Size(
                    Math.Min(900, Math.Max(650, work.Width - 40)),
                    Math.Min(neededHeight + 8, Math.Max(450, work.Height - 65)));

                return f.ShowDialog(owner);
            }
        }

        internal static DataTable Query(
            SqlConnection c,
            SqlTransaction tx,
            string sql,
            params SqlParameter[] parameters)
        {
            using (var cmd = new SqlCommand(sql, c, tx))
            {
                cmd.Parameters.AddRange(parameters);

                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt); Db.TrimFixedCodes(dt);
                    return dt;
                }
            }
        }

        internal static void Execute(
            SqlConnection c,
            SqlTransaction tx,
            string sql,
            params SqlParameter[] parameters)
        {
            using (var cmd = new SqlCommand(sql, c, tx))
            {
                cmd.Parameters.AddRange(parameters);
                cmd.ExecuteNonQuery();
            }
        }

        internal static void Saved(
            string action, string code, string message)
        {
            try
            {
                Db.Log(action, code, message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    message + "\nChưa ghi được nhật ký thao tác.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                message,
                "HOLLY WOOD",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        internal static void Error(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);

            var sql = ex as SqlException;

            string message = sql == null
                ? QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex)
                : "Không thể lưu hoặc tải dữ liệu. " +
                  "Vui lòng kiểm tra ràng buộc cơ sở dữ liệu. " +
                  "(Mã lỗi: " + sql.Number + ")";

            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                message,
                "Không thể thực hiện",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}
