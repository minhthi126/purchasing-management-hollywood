using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Net.Mail;

namespace QuanLyMuaHangHollyWoodFurniture.Forms
{
    public partial class FrmRecordEditor : Form
    {
        private string table;
        private DataRow source;
        private List<ColumnInfo> cols;
        private readonly Dictionary<string, Control> editors = new Dictionary<string, Control>(StringComparer.OrdinalIgnoreCase);

        // Danh sách tra cứu riêng của biểu mẫu báo giá.
        private readonly Dictionary<string, DataTable> quoteLookups =
            new Dictionary<string, DataTable>(StringComparer.OrdinalIgnoreCase);

        private bool IsQuoteTable
        {
            get { return string.Equals(table, "BAOGIANHACUNGCAP", StringComparison.OrdinalIgnoreCase); }
        }

        private bool IsContractTable
        {
            get { return string.Equals(table, "HOPDONGMUA", StringComparison.OrdinalIgnoreCase); }
        }

        private static readonly Dictionary<string, Tuple<string, int>> CodeRules =
            new Dictionary<string, Tuple<string, int>>(StringComparer.OrdinalIgnoreCase)
            {
                {"NHANVIEN", Tuple.Create("NV",3)},
                {"NHACUNGCAP", Tuple.Create("NCC",3)}, {"NGUYENVATLIEU", Tuple.Create("NVL",3)},
                {"SANPHAM", Tuple.Create("SP",3)}, {"KHACHHANG", Tuple.Create("KH",3)},
                {"DONHANGKHACH", Tuple.Create("DHK",3)}, {"DINHMUCNGUYENVATLIEU", Tuple.Create("BIEU",3)},
                {"NHUCAUMUA", Tuple.Create("NC",3)}, {"YEUCAUMAU", Tuple.Create("YCM",3)},
                {"MAUNGUYENVATLIEU", Tuple.Create("MAU",3)}, {"BAOGIANHACUNGCAP", Tuple.Create("GM",4)},
                {"HOPDONGMUA", Tuple.Create("HD",3)}, {"DONDATMUA", Tuple.Create("DDM",3)},
                {"DOTGIAOHANG", Tuple.Create("GH",3)}, {"KIEMTRACHATLUONG", Tuple.Create("KT",3)},
                {"PHIEUNHAPKHO", Tuple.Create("PN",3)}, {"PHIEUTRAHANG", Tuple.Create("PT",3)},
                {"DOICHIEUCONGNO", Tuple.Create("DC",3)}, {"CHITIETDOICHIEUCONGNO", Tuple.Create("DCD",4)},
                {"HOADONNHACUNGCAP", Tuple.Create("HDON",3)}, {"THANHTOANHOADON", Tuple.Create("TT",3)}
            };

        // Danh mục bộ phận và chức vụ theo dữ liệu NHANVIEN hiện tại.
        private static readonly Dictionary<string, string[]> EmployeePositions =
            new Dictionary<string, string[]>(StringComparer.Ordinal)
            {
                {"Ban Giám đốc", new[] {"Giám đốc"}},
                {"CNTT", new[] {"Nhân viên CNTT", "Quản trị hệ thống"}},
                {"Kế hoạch", new[] {"Nhân viên kế hoạch"}},
                {"Kế toán", new[] {"Kế toán công nợ"}},
                {"Kho", new[] {"Nhân viên kho"}},
                {"QC", new[] {"Nhân viên QC"}},
                {"Thu mua", new[] {"Nhân viên thu mua", "Trưởng phòng thu mua"}}
            };

        private bool IsEmployeeTable
        {
            get { return string.Equals(table, "NHANVIEN", StringComparison.OrdinalIgnoreCase); }
        }

        public FrmRecordEditor()
        {
            table = string.Empty;
            source = null;
            cols = new List<ColumnInfo>();
            InitializeComponent();
            Theme.Apply(this);
            UiKit.WireRounded(pnlFields, 9);
            Theme.StylePrimary(btnSave);
            Theme.StyleSecondary(btnCancel);
        }

        public FrmRecordEditor(string tableName, DataRow sourceRow = null) : this()
        {
            table = tableName;
            source = sourceRow;
            cols = TableSchema.Get(tableName);
            ConfigureScreen();
            BuildFields();
        }

        private void ConfigureScreen()
        {
            string title = FriendlyTableName(table);
            string mode = source == null ? "Thêm mới - " : "Cập nhật - ";
            Text = mode + title;
            if (IsEmployeeTable)
            {
                Text = source == null ? "Thêm nhân viên" : "Cập nhật nhân viên";
                btnSave.Text = "Lưu";
            }
            lblTitle.Text = Text;
            int desiredHeight = 220 + (cols.Count * 52);

            if (table.Equals("DONHANGKHACH",
                StringComparison.OrdinalIgnoreCase))
            {
                ClientSize = new Size(780, 480);
            }
            else if (IsQuoteTable)
            {
                ClientSize = new Size(900, 650);
            }
            else if (IsContractTable)
            {
                ClientSize = new Size(900, 720);
            }
            else
            {
                ClientSize = new Size(
                    780,
                    Math.Min(820, Math.Max(560, desiredHeight)));
            }
        }

        private static string FriendlyTableName(string t)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {"NHANVIEN","Nhân viên"},
                {"NHACUNGCAP","Nhà cung cấp"},{"NGUYENVATLIEU","Nguyên vật liệu"},{"SANPHAM","Sản phẩm"},
                {"KHACHHANG","Khách hàng"},{"DONHANGKHACH","Đơn hàng khách"},{"DINHMUCNGUYENVATLIEU","Phiên bản BOM"},
                {"CHITIETDINHMUC","Định mức vật tư"},{"NHUCAUMUA","Nhu cầu mua"},{"YEUCAUMAU","Yêu cầu mẫu"},
                {"MAUNGUYENVATLIEU","Mẫu nguyên vật liệu"},{"BAOGIANHACUNGCAP","Báo giá nhà cung cấp"},{"HOPDONGMUA","Hợp đồng mua"},
                {"DONDATMUA","Đơn đặt mua"},{"DOTGIAOHANG","Đợt giao hàng"},{"KIEMTRACHATLUONG","Kiểm tra chất lượng"},
                {"PHIEUNHAPKHO","Phiếu nhập kho"},{"PHIEUTRAHANG","Phiếu trả hàng"},{"HOADONNHACUNGCAP","Hóa đơn nhà cung cấp"},
                {"THANHTOANHOADON","Thanh toán hóa đơn"},{"DOICHIEUCONGNO","Đối chiếu công nợ"}
            };
            string v; return map.TryGetValue(t ?? "", out v) ? v : t;
        }


        // ==========================================
        // KHỞI TẠO CÁC TRƯỜNG NHẬP LIỆU
        // ==========================================

        private void BuildFields()
        {
            pnlFields.Controls.Clear();
            editors.Clear();
            quoteLookups.Clear();
            int y = 18;

            bool isCustomerOrder = table.Equals(
                "DONHANGKHACH",
                StringComparison.OrdinalIgnoreCase);

            var displayCols = cols.ToList();

            if (isCustomerOrder)
            {
                string[] fieldOrder =
                {
        "MaDHK",
        "MaKH",
        "NgayTiepNhan",
        "NgayGiaoYeuCau",
        "GhiChu"
    };

                displayCols = displayCols
                    .OrderBy(c =>
                    {
                        int index = Array.FindIndex(
                            fieldOrder,
                            name => string.Equals(
                                name, c.Name,
                                StringComparison.OrdinalIgnoreCase));

                        return index < 0 ? int.MaxValue : index;
                    })
                    .ToList();
            }

            if (IsQuoteTable)
            {
                string[] order = { "MaGiaMua", "MaNCC", "MaNVL", "DonGia",
                    "NgayApDung", "NgayKetThuc", "GhiChu" };
                displayCols = displayCols.OrderBy(c =>
                {
                    int index = Array.FindIndex(order, name =>
                        string.Equals(name, c.Name, StringComparison.OrdinalIgnoreCase));
                    return index < 0 ? int.MaxValue : index;
                }).ToList();
            }

            if (IsContractTable)
            {
                string[] order = { "MaHopDong", "SoHopDong", "MaNCC",
                    "LoaiHopDong", "NgayKy", "NgayHieuLuc", "NgayHetHan",
                    "DieuKhoanGiaoHang", "SoNgayThanhToan" };
                displayCols = displayCols.OrderBy(c =>
                {
                    int index = Array.FindIndex(order, name =>
                        string.Equals(name, c.Name, StringComparison.OrdinalIgnoreCase));
                    return index < 0 ? int.MaxValue : index;
                }).ToList();
            }

            foreach (ColumnInfo column in displayCols)
            {
                Label label = new Label
                {
                    Text = (isCustomerOrder &&
        column.Name.Equals("MaKH",
            StringComparison.OrdinalIgnoreCase)
        ? "Khách hàng"
        : GridPresentation.Header(column.Name))
    + (column.Nullable ? string.Empty : " *"),

                    Location = new Point(18, y + 7),
                    Width = 210,
                    ForeColor = Theme.Ink
                };

                if (IsQuoteTable)
                {
                    if (column.Name.Equals("MaNCC", StringComparison.OrdinalIgnoreCase))
                        label.Text = "Nhà cung cấp" + (column.Nullable ? "" : " *");
                    else if (column.Name.Equals("MaNVL", StringComparison.OrdinalIgnoreCase))
                        label.Text = "Nguyên vật liệu" + (column.Nullable ? "" : " *");
                }

                if (IsContractTable && column.Name.Equals("MaNCC", StringComparison.OrdinalIgnoreCase))
                    label.Text = "Nhà cung cấp" + (column.Nullable ? "" : " *");

                pnlFields.Controls.Add(label);

                Control editor = CreateEditor(column, y);

                if (IsQuoteTable)
                {
                    editor.Width = 580;
                    if (column.Name.Equals("GhiChu", StringComparison.OrdinalIgnoreCase)
                        && editor is TextBox)
                    {
                        var note = (TextBox)editor;
                        note.Multiline = true;
                        note.WordWrap = true;
                        note.Height = 90;
                        note.ScrollBars = ScrollBars.Vertical;
                    }
                }

                if (IsContractTable)
                {
                    editor.Width = 580;
                    if (column.Name.Equals("DieuKhoanGiaoHang", StringComparison.OrdinalIgnoreCase)
                        && editor is TextBox)
                    {
                        var note = (TextBox)editor;
                        note.Multiline = true;
                        note.WordWrap = true;
                        note.Height = 85;
                        note.ScrollBars = ScrollBars.Vertical;
                    }
                }

                if (isCustomerOrder)
                {
                    editor.Width = 430;

                    if (column.Name.Equals("GhiChu",
                        StringComparison.OrdinalIgnoreCase)
                        && editor is TextBox)
                    {
                        TextBox txt = (TextBox)editor;
                        txt.Multiline = true;
                        txt.WordWrap = true;
                        txt.Height = 100;
                        txt.ScrollBars = ScrollBars.Vertical;
                    }
                }

                editor.Name = "ed_" + column.Name;

                ComboBox combo = editor as ComboBox;

                // Thiết lập liên kết riêng cho từng ComboBox.
                if (combo != null &&
                    combo.DataSource is DataTable)
                {
                    PrepareBoundLookup(column, combo);
                }

                pnlFields.Controls.Add(editor);

                editors[column.Name] = editor;

                if (combo != null && quoteLookups.ContainsKey(column.Name))
                {
                    RestoreQuoteLookup(column, combo);
                }
                else if (combo != null &&
                    combo.DataSource is DataTable)
                {
                    RestoreLookupValue(column, combo);
                }
                else
                {
                    SetInitialValue(column, editor);
                }

                // Không cho thay đổi khóa chính khi sửa.
                if (source != null && column.IsPrimaryKey)
                {
                    editor.Enabled = false;
                }

                y += Math.Max(50, editor.Height + 14);
            }

            if (IsEmployeeTable)
                WireEmployeeFields();

            if (table.Equals(
                "HOADONNHACUNGCAP",
                StringComparison.OrdinalIgnoreCase))
            {
                WireInvoiceTotal();
            }
        }


        // ==========================================
        // CHUẨN BỊ DỮ LIỆU CHO COMBOBOX
        // ==========================================

        private void PrepareBoundLookup(
            ColumnInfo column,
            ComboBox combo)
        {
            DataTable lookup = combo.DataSource as DataTable;

            if (lookup == null)
                return;

            combo.DataSource = null;

            // Mỗi ComboBox sử dụng BindingContext riêng.
            combo.BindingContext = new BindingContext();

            // Giữ giá trị liên kết đã lưu nếu danh sách
            // bị giới hạn bởi điều kiện nghiệp vụ.
            if (source != null)
            {
                if (!source.Table.Columns.Contains(column.Name))
                {
                    throw new Exception(
                        "Thiếu dữ liệu gốc của trường " +
                        GridPresentation.Header(column.Name) + ".");
                }

                object oldValue = source[column.Name];

                if (oldValue != DBNull.Value)
                {
                    bool exists = lookup.Rows
                        .Cast<DataRow>()
                        .Any(r => SameLookupValue(
                            r["Value"], oldValue));

                    if (!exists)
                    {
                        bool filteredLookup =
                            column.Name.StartsWith(
                                "MaNV",
                                StringComparison.OrdinalIgnoreCase)
                            ||
                            (
                                table.Equals(
                                    "HOADONNHACUNGCAP",
                                    StringComparison.OrdinalIgnoreCase)
                                &&
                                column.Name.Equals(
                                    "MaDoiChieu",
                                    StringComparison.OrdinalIgnoreCase)
                            );

                        if (!filteredLookup)
                        {
                            throw new Exception(
                                "Không tìm thấy giá trị đã lưu của trường " +
                                GridPresentation.Header(column.Name) +
                                ". Không thể mở hồ sơ để tránh lưu sai dữ liệu.");
                        }

                        // Giữ liên kết cũ của nhân viên
                        // hoặc hồ sơ đối chiếu công nợ.
                        DataRow oldRow = lookup.NewRow();

                        oldRow["Value"] = oldValue;

                        oldRow["Display"] =
                            Convert.ToString(oldValue).Trim()
                            + " - Giá trị đã lưu";

                        lookup.Rows.Add(oldRow);
                    }
                }
            }

            combo.DisplayMember = "Display";
            combo.ValueMember = "Value";
            combo.DataSource = lookup;
        }


        // ==========================================
        // SO SÁNH GIÁ TRỊ LIÊN KẾT
        // ==========================================

        private static bool SameLookupValue(
            object first,
            object second)
        {
            bool firstNull =
                first == null || first == DBNull.Value;

            bool secondNull =
                second == null || second == DBNull.Value;

            if (firstNull || secondNull)
                return firstNull && secondNull;

            return string.Equals(
                Convert.ToString(first).Trim(),
                Convert.ToString(second).Trim(),
                StringComparison.OrdinalIgnoreCase);
        }


        // ==========================================
        // KHÔI PHỤC ĐÚNG GIÁ TRỊ COMBOBOX
        // ==========================================

        private void RestoreLookupValue(
            ColumnInfo column,
            ComboBox combo)
        {
            if (combo == null || combo.DataSource == null)
                return;

            combo.SelectedIndex = -1;

            object expectedValue = DBNull.Value;

            if (source != null)
            {
                if (!source.Table.Columns.Contains(column.Name))
                {
                    throw new Exception(
                        "Không tìm thấy dữ liệu gốc của trường " +
                        GridPresentation.Header(column.Name) + ".");
                }

                expectedValue = source[column.Name];
            }
            else if (!column.Nullable)
            {
                // Thêm mới: người dùng phải chủ động
                // chọn các trường liên kết bắt buộc.
                return;
            }

            for (int i = 0; i < combo.Items.Count; i++)
            {
                DataRowView item =
                    combo.Items[i] as DataRowView;

                if (item == null)
                    continue;

                object itemValue = item["Value"];

                if (SameLookupValue(
                    itemValue, expectedValue))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }

            if (source != null &&
                expectedValue != DBNull.Value)
            {
                throw new Exception(
                    "Không thể khôi phục giá trị đã lưu của trường " +
                    GridPresentation.Header(column.Name) + ".");
            }
        }


        // ==========================================
        // KIỂM TRA LẠI COMBOBOX KHI FORM ĐƯỢC TẢI
        // ==========================================

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            foreach (ColumnInfo column in cols)
            {
                Control editor;

                if (!editors.TryGetValue(
                    column.Name, out editor))
                {
                    continue;
                }

                ComboBox combo = editor as ComboBox;

                if (combo == null ||
                    !(combo.DataSource is DataTable))
                {
                    continue;
                }

                RestoreLookupValue(column, combo);
            }
        }



        private bool IsDocumentAuthor(string name)
        {
            return (name.Equals("MaNVLap", StringComparison.OrdinalIgnoreCase) && table.Equals("DOICHIEUCONGNO", StringComparison.OrdinalIgnoreCase))
                || (name.Equals("MaNV", StringComparison.OrdinalIgnoreCase) && new[] { "NHUCAUMUA", "YEUCAUMAU", "DONDATMUA", "PHIEUNHAPKHO", "PHIEUTRAHANG", "THANHTOANHOADON" }.Contains(table, StringComparer.OrdinalIgnoreCase));
        }

        private Control CreateEditor(ColumnInfo column, int y)
        {
            if (IsDocumentAuthor(column.Name))
            {
                return new TextBox
                {
                    Location = new Point(235, y),
                    Width = 430,
                    ReadOnly = true,
                    BackColor = Color.FromArgb(240, 240, 240)
                };
            }
            if (column.IsDate)
            {
                return new DateTimePicker
                {
                    Format = DateTimePickerFormat.Custom,
                    CustomFormat = "dd/MM/yyyy",
                    Location = new Point(235, y),
                    Width = 430,
                    ShowCheckBox = column.Nullable,
                    Checked = !column.Nullable
                };
            }
            if (column.IsBool)
            {
                return new CheckBox { Location = new Point(235, y + 5), AutoSize = true };
            }

            // Khóa chính tự sinh mã không sử dụng ComboBox
            if (column.IsPrimaryKey && column.IsText
                && CodeRules.ContainsKey(table)
                && cols.Count(c => c.IsPrimaryKey) == 1)
            {
                return new TextBox
                {
                    Location = new Point(235, y),
                    Width = 430,
                    ReadOnly = true
                };
            }

            // Các trường danh mục riêng của nhân viên không phải khóa ngoại.
            if (IsEmployeeTable)
            {
                string name = column.Name;
                if (name.Equals("BoPhan", StringComparison.OrdinalIgnoreCase))
                    return CreateEmployeeCombo(y, EmployeePositions.Keys
                        .OrderBy(x => x, StringComparer.Create(CultureInfo.GetCultureInfo("vi-VN"), false))
                        .ToArray());
                if (name.Equals("ChucVu", StringComparison.OrdinalIgnoreCase))
                    return CreateEmployeeCombo(y, new string[0]);
                if (name.Equals("TrangThai", StringComparison.OrdinalIgnoreCase))
                    return CreateEmployeeCombo(y, new[] { "Đang làm việc", "Nghỉ việc" });
            }

            if (column.Name.Equals("TrangThai", StringComparison.OrdinalIgnoreCase))
            {
                string[] values = null;
                switch (table.ToUpperInvariant())
                {
                    case "NHACUNGCAP": values = new[] { "Đang hợp tác", "Ngừng hợp tác" }; break;
                    case "NGUYENVATLIEU": values = new[] { "Đang sử dụng", "Ngừng sử dụng" }; break;
                    case "KHACHHANG": values = new[] { "Đang hoạt động", "Ngừng hoạt động" }; break;
                }
                if (values != null) return CreateEmployeeCombo(y, values);
            }
            if (column.Name.Equals("LoaiHopDong", StringComparison.OrdinalIgnoreCase))
            {
                var types = Db.Query("SELECT DISTINCT LoaiHopDong FROM HOPDONGMUA ORDER BY LoaiHopDong");
                return CreateEmployeeCombo(y, types.Rows.Cast<DataRow>().Select(r => Convert.ToString(r[0])).ToArray());
            }
            if (column.Name.Equals("NhomVatTu", StringComparison.OrdinalIgnoreCase))
            {
                var groups = Db.Query("SELECT DISTINCT NhomVatTu FROM NGUYENVATLIEU WHERE NhomVatTu IS NOT NULL ORDER BY NhomVatTu");
                return CreateEmployeeCombo(y, groups.Rows.Cast<DataRow>().Select(r => Convert.ToString(r[0])).ToArray());
            }
            DataTable lookup = GetLookup(column.Name);

            if (((IsQuoteTable || IsContractTable) &&
                 column.Name.Equals("MaNCC", StringComparison.OrdinalIgnoreCase)) ||
                (IsQuoteTable && column.Name.Equals("MaNVL", StringComparison.OrdinalIgnoreCase)))
            {
                if (lookup == null)
                    throw new Exception("Không thể tải danh sách " + GridPresentation.Header(column.Name) + ".");
                return CreateQuoteLookup(column, y, lookup);
            }

            if (lookup != null)
            {
                var combo = new ComboBox
                {
                    Location = new Point(235, y),
                    Width = 430,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    MaxDropDownItems = 10,
                    DropDownWidth = 600,
                    AutoCompleteSource = AutoCompleteSource.ListItems,
                    AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                    DataSource = lookup,
                    DisplayMember = "Display",
                    ValueMember = "Value"
                };
                if (column.Nullable)
                {
                    DataRow row = lookup.NewRow(); row["Value"] = DBNull.Value; row["Display"] = "— Không chọn —";
                    lookup.Rows.InsertAt(row, 0);
                }
                return combo;
            }

            if (column.Name.Equals("DonViTinh", StringComparison.OrdinalIgnoreCase))
            {
                var c = new ComboBox { Location = new Point(235, y), Width = 430, DropDownStyle = ComboBoxStyle.DropDownList, MaxDropDownItems = 10 };
                var units = Db.Query("SELECT DonViTinh FROM NGUYENVATLIEU UNION SELECT DonViTinh FROM SANPHAM ORDER BY DonViTinh");
                c.Items.AddRange(units.Rows.Cast<DataRow>().Select(r => Convert.ToString(r[0])).Concat(new[] { "Cái", "Bộ", "Tấm", "Mét", "Kg", "Hộp", "Cuộn", "Lít" }).Distinct().Cast<object>().ToArray());
                return c;
            }
            if (column.Name.Equals("HinhThuc", StringComparison.OrdinalIgnoreCase))
            {
                var c = new ComboBox { Location = new Point(235, y), Width = 430, DropDownStyle = ComboBoxStyle.DropDownList };
                c.Items.AddRange(new object[] { "Chuyển khoản", "Tiền mặt", "Bù trừ công nợ" });
                return c;
            }

            bool multiline = new[] { "GhiChu", "MoTa", "YeuCauMau", "DienGiai", "DienGiaiNCC", "NoiDungPhanHoi", "NoiDungXuLy", "LyDo", "LyDoTra", "LyDoKhongDat", "DieuKhoanGiaoHang", "QuyCach" }.Contains(column.Name, StringComparer.OrdinalIgnoreCase);
            return new TextBox { Location = new Point(235, y), Width = 485, Multiline = multiline, Height = multiline ? 70 : 28, ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None };
        }

        // ComboBox riêng cho báo giá: tìm theo mã, tên hoặc một phần nội dung.
        // Danh sách gốc được giữ nguyên để kiểm tra đúng mã khi lưu.
        private ComboBox CreateQuoteLookup(ColumnInfo column, int y, DataTable lookup)
        {
            quoteLookups[column.Name] = lookup;
            var combo = new ComboBox
            {
                Location = new Point(235, y),
                Width = 580,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.None,
                AutoCompleteSource = AutoCompleteSource.None,
                MaxDropDownItems = 10,
                DropDownWidth = 640,
                IntegralHeight = true
            };

            Action<string> refill = delegate (string term)
            {
                combo.BeginUpdate();
                try
                {
                    combo.Items.Clear();
                    foreach (DataRow row in lookup.Rows)
                    {
                        string display = Convert.ToString(row["Display"]).Trim();
                        if (term.Length == 0 ||
                            display.IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                            Convert.ToString(row["Value"]).Trim().IndexOf(term,
                                StringComparison.OrdinalIgnoreCase) >= 0)
                            combo.Items.Add(display);
                    }
                }
                finally { combo.EndUpdate(); }
            };

            refill("");
            combo.SelectedIndex = -1;
            combo.Text = "";

            bool updating = false;
            combo.TextUpdate += delegate
            {
                if (updating) return;
                updating = true;
                try
                {
                    string typed = combo.Text;
                    int caret = combo.SelectionStart;
                    refill(typed.Trim());
                    combo.SelectedIndex = -1;
                    combo.Text = typed;
                    combo.DroppedDown = combo.Items.Count > 0;
                    // Một số phiên bản WinForms tự bôi đen chữ khi mở danh sách.
                    combo.Text = typed;
                    combo.SelectionStart = Math.Min(caret, typed.Length);
                    combo.SelectionLength = 0;
                }
                finally { updating = false; }
            };
            return combo;
        }

        private void RestoreQuoteLookup(ColumnInfo column, ComboBox combo)
        {
            combo.SelectedIndex = -1;
            combo.Text = "";
            if (source == null) return;
            if (!source.Table.Columns.Contains(column.Name))
                throw new Exception("Thiếu dữ liệu gốc của trường " + GridPresentation.Header(column.Name) + ".");
            object expected = source[column.Name];
            if (expected == DBNull.Value && column.Nullable) return;
            foreach (DataRow row in quoteLookups[column.Name].Rows)
            {
                if (!SameLookupValue(row["Value"], expected)) continue;
                string display = Convert.ToString(row["Display"]).Trim();
                combo.SelectedIndex = combo.Items.IndexOf(display);
                if (combo.SelectedIndex < 0) combo.Text = display;
                return;
            }
            throw new Exception("Không thể khôi phục giá trị đã lưu của trường " + GridPresentation.Header(column.Name) + ".");
        }

        private object GetQuoteLookupValue(ColumnInfo column, ComboBox combo)
        {
            string typed = combo.Text.Trim();
            string label = column.Name.Equals("MaNCC", StringComparison.OrdinalIgnoreCase)
                ? "nhà cung cấp" : "nguyên vật liệu";
            if (typed.Length == 0)
            {
                if (column.Nullable) return DBNull.Value;
                combo.Focus();
                throw new Exception("Vui lòng chọn " + label + ".");
            }
            foreach (DataRow row in quoteLookups[column.Name].Rows)
            {
                string code = Convert.ToString(row["Value"]).Trim();
                string display = Convert.ToString(row["Display"]).Trim();
                if (string.Equals(typed, code, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(typed, display, StringComparison.CurrentCultureIgnoreCase))
                    return row["Value"];
            }
            combo.Focus();
            throw new Exception("Vui lòng chọn " + label + " hợp lệ trong danh sách.");
        }

        private ComboBox CreateEmployeeCombo(int y, string[] items)
        {
            var combo = new ComboBox
            {
                Location = new Point(235, y),
                Width = 430,
                DropDownStyle = ComboBoxStyle.DropDownList,
                MaxDropDownItems = 10
            };
            combo.Items.AddRange(items);
            combo.SelectedIndex = -1;
            return combo;
        }

        private void WireEmployeeFields()
        {
            var department = editors["BoPhan"] as ComboBox;
            var position = editors["ChucVu"] as ComboBox;
            var status = editors["TrangThai"] as ComboBox;

            // Khôi phục dữ liệu gốc khi sửa; không tự đổi chức vụ đã lưu.
            string originalDepartment = source == null ? null : Convert.ToString(source["BoPhan"]);
            string originalPosition = source == null ? null : Convert.ToString(source["ChucVu"]);
            string originalStatus = source == null ? "Đang làm việc" : Convert.ToString(source["TrangThai"]);

            department.SelectedIndex = originalDepartment == null
                ? -1 : department.Items.IndexOf(originalDepartment);

            Action<string> refreshPositions = delegate (string selectedPosition)
            {
                position.BeginUpdate();
                try
                {
                    position.Items.Clear();
                    string[] choices;
                    bool validDepartment = EmployeePositions.TryGetValue(department.Text, out choices);
                    if (validDepartment)
                        position.Items.AddRange(choices);
                    position.Enabled = validDepartment;
                    position.SelectedIndex = selectedPosition == null
                        ? -1 : position.Items.IndexOf(selectedPosition);
                }
                finally { position.EndUpdate(); }
            };

            refreshPositions(originalPosition);
            department.SelectedIndexChanged += delegate { refreshPositions(null); };
            status.SelectedIndex = status.Items.IndexOf(originalStatus);
        }

        private void ValidateEmployeeFields()
        {
            if (!IsEmployeeTable) return;

            string department = editors["BoPhan"].Text.Trim();
            string position = editors["ChucVu"].Text.Trim();
            string status = editors["TrangThai"].Text.Trim();
            string[] choices;
            if (!EmployeePositions.TryGetValue(department, out choices) ||
                !choices.Contains(position, StringComparer.Ordinal))
            {
                editors["ChucVu"].Focus();
                throw new Exception("Vui lòng chọn chức vụ phù hợp với bộ phận.");
            }
            if (status != "Đang làm việc" && status != "Nghỉ việc")
            {
                editors["TrangThai"].Focus();
                throw new Exception("Vui lòng chọn trạng thái nhân viên hợp lệ.");
            }
        }

        private void SetInitialValue(ColumnInfo column, Control editor)
        {

            if (IsDocumentAuthor(column.Name))
            {
                string maNV = source == null
                    ? Convert.ToString(Session.MaNV).Trim()
                    : Convert.ToString(source[column.Name]).Trim();

                editor.Tag = null;

                if (string.IsNullOrWhiteSpace(maNV))
                {
                    editor.Text = "Không xác định được người lập";
                    return;
                }

                DataTable nv = Db.Query(
                    @"SELECT MaNV, HoTen
          FROM NHANVIEN
          WHERE MaNV = @ma",
                    new SqlParameter("@ma", maNV));

                if (nv.Rows.Count > 0)
                {
                    editor.Text = maNV + " - " +
                        Convert.ToString(nv.Rows[0]["HoTen"]);

                    editor.Tag = maNV;
                }
                else
                {
                    editor.Text = maNV + " - Không tìm thấy nhân viên";
                }

                return;
            }

            if (source != null && source.Table.Columns.Contains(column.Name) && source[column.Name] != DBNull.Value)
            {
                object value = source[column.Name];
                var picker = editor as DateTimePicker;
                var checkBox = editor as CheckBox;
                var combo = editor as ComboBox;
                if (picker != null) { picker.Value = Convert.ToDateTime(value); picker.Checked = true; }
                else if (checkBox != null) checkBox.Checked = Convert.ToBoolean(value);
                else if (combo != null && combo.DataSource != null) combo.SelectedValue = value;
                else if (combo != null) combo.Text = Convert.ToString(value);
                else if (IsQuoteTable && column.Name.Equals("DonGia", StringComparison.OrdinalIgnoreCase))
                    editor.Text = Convert.ToDecimal(value).ToString("0", CultureInfo.InvariantCulture);
                else editor.Text = CurrencyFormat.IsMoneyColumn(column.Name) ? Convert.ToDecimal(value).ToString("N0") : Convert.ToString(value);
            }
            else if (source == null)
            {
                if (column.IsPrimaryKey && CodeRules.ContainsKey(table) && column.IsText)
                {
                    try
                    {
                        Tuple<string, int> rule = CodeRules[table];
                        using (var c = Db.Open()) editor.Text = CodeGenerator.Next(c, null, table, column.Name, rule.Item1, rule.Item2);
                        editor.Enabled = false;
                    }
                    catch { }
                }
                if (IsDocumentAuthor(column.Name) && !string.IsNullOrWhiteSpace(Session.MaNV))
                {
                    var combo = editor as ComboBox;
                    if (combo != null) combo.SelectedValue = Session.MaNV; else editor.Text = Session.MaNV;
                    editor.Enabled = false;
                }
                if (column.Name.Equals("TrangThai", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(editor.Text))
                {
                    string def = null;
                    if (table.Equals("NHACUNGCAP", StringComparison.OrdinalIgnoreCase)) def = "Đang hợp tác";
                    else if (table.Equals("NGUYENVATLIEU", StringComparison.OrdinalIgnoreCase)) def = "Đang sử dụng";
                    else if (table.Equals("KHACHHANG", StringComparison.OrdinalIgnoreCase)) def = "Đang hoạt động";
                    else if (table.Equals("DINHMUCNGUYENVATLIEU", StringComparison.OrdinalIgnoreCase)) def = "Đang áp dụng";
                    if (def != null) editor.Text = def;
                }
            }

            if (source != null && column.IsPrimaryKey) editor.Enabled = false;
        }

        private DataTable GetLookup(string column)
        {
            try
            {
                string sql = null;

                if (column.Equals("MaNCC", StringComparison.OrdinalIgnoreCase))
                    sql = "SELECT MaNCC Value, RTRIM(MaNCC) + N' - ' + RTRIM(TenNCC) Display FROM NHACUNGCAP"
                        + (source == null ? " WHERE TrangThai=N'Đang hợp tác'" : "")
                        + " ORDER BY MaNCC";

                else if (column.Equals("MaKH", StringComparison.OrdinalIgnoreCase))
                    sql = "SELECT MaKH Value, RTRIM(MaKH) + N' - ' + RTRIM(TenKH) Display FROM KHACHHANG"
                        + (source == null ? " WHERE TrangThai=N'Đang hoạt động'" : "")
                        + " ORDER BY MaKH";

                else if (column.Equals("MaSP", StringComparison.OrdinalIgnoreCase))
                    sql = "SELECT MaSP Value, RTRIM(MaSP) + N' - ' + RTRIM(TenSP) Display FROM SANPHAM ORDER BY MaSP";

                else if (column.Equals("MaNVL", StringComparison.OrdinalIgnoreCase))
                    sql = "SELECT MaNVL Value, RTRIM(MaNVL) + N' - ' + RTRIM(TenNVL) Display FROM NGUYENVATLIEU"
                        + (source == null ? " WHERE TrangThai=N'Đang sử dụng'" : "")
                        + " ORDER BY MaNVL";

                else if (column.Equals("MaDHK", StringComparison.OrdinalIgnoreCase))
                    sql = "SELECT d.MaDHK Value, RTRIM(d.MaDHK) + N' - ' + RTRIM(ISNULL(k.TenKH,N'')) + N' - ' + CONVERT(nvarchar(10),d.NgayGiaoYeuCau,103) Display FROM DONHANGKHACH d LEFT JOIN KHACHHANG k ON k.MaKH=d.MaKH ORDER BY d.NgayTiepNhan DESC";

                else if (column.Equals("MaDinhMuc", StringComparison.OrdinalIgnoreCase))
                    sql = "SELECT b.MaDinhMuc Value, RTRIM(b.MaDinhMuc) + N' - ' + RTRIM(s.TenSP) + N' - R' + CONVERT(nvarchar(10),b.PhienBan) Display FROM DINHMUCNGUYENVATLIEU b JOIN SANPHAM s ON s.MaSP=b.MaSP ORDER BY s.TenSP,b.PhienBan DESC";

                else if (column.Equals("MaNhuCau", StringComparison.OrdinalIgnoreCase))
                    sql = "SELECT MaNhuCau Value, RTRIM(MaNhuCau) + N' - ' + RTRIM(MaDHK) Display FROM NHUCAUMUA ORDER BY NgayLap DESC";

                else if (column.Equals("MaHopDong", StringComparison.OrdinalIgnoreCase))
                    sql = "SELECT h.MaHopDong Value, RTRIM(h.SoHopDong) + N' - ' + RTRIM(n.TenNCC) Display FROM HOPDONGMUA h JOIN NHACUNGCAP n ON n.MaNCC=h.MaNCC ORDER BY h.NgayKy DESC";

                else if (column.Equals("MaDonDatMua", StringComparison.OrdinalIgnoreCase))
                    sql = "SELECT MaDonDatMua Value, RTRIM(MaDonDatMua) Display FROM DONDATMUA ORDER BY NgayLap DESC";

                else if (column.Equals("MaDoiChieu", StringComparison.OrdinalIgnoreCase))
                    sql = table.Equals("HOADONNHACUNGCAP", StringComparison.OrdinalIgnoreCase)
                        ? "SELECT d.MaDoiChieu Value, RTRIM(d.MaDoiChieu) + N' - ' + RTRIM(n.TenNCC) + N' - ' + CONVERT(nvarchar(10),d.TuNgay,103) + N'–' + CONVERT(nvarchar(10),d.DenNgay,103) Display FROM DOICHIEUCONGNO d JOIN NHACUNGCAP n ON n.MaNCC=d.MaNCC WHERE d.NgayHoanTatChot IS NOT NULL AND NOT EXISTS(SELECT 1 FROM HOADONNHACUNGCAP h WHERE h.MaDoiChieu=d.MaDoiChieu) ORDER BY d.DenNgay DESC"
                        : "SELECT d.MaDoiChieu Value, RTRIM(d.MaDoiChieu) + N' - ' + RTRIM(n.TenNCC) + N' - ' + CONVERT(nvarchar(10),d.TuNgay,103) + N'–' + CONVERT(nvarchar(10),d.DenNgay,103) Display FROM DOICHIEUCONGNO d JOIN NHACUNGCAP n ON n.MaNCC=d.MaNCC ORDER BY d.DenNgay DESC";

                else if (column.Equals("MaHoaDon", StringComparison.OrdinalIgnoreCase))
                    sql = "SELECT h.MaHoaDon Value, RTRIM(h.SoHoaDon) + N' - ' + RTRIM(n.TenNCC) Display FROM HOADONNHACUNGCAP h JOIN DOICHIEUCONGNO d ON d.MaDoiChieu=h.MaDoiChieu JOIN NHACUNGCAP n ON n.MaNCC=d.MaNCC ORDER BY h.NgayHoaDon DESC";

                else if (column.StartsWith("MaNV", StringComparison.OrdinalIgnoreCase))
                    sql = "SELECT MaNV Value, RTRIM(MaNV) + N' - ' + RTRIM(HoTen) Display FROM NHANVIEN WHERE TrangThai=N'Đang làm việc' ORDER BY MaNV";

                else if (column.Equals("MaVaiTro", StringComparison.OrdinalIgnoreCase))
                    sql = "SELECT MaVaiTro Value, TenVaiTro Display FROM VAITRO ORDER BY MaVaiTro";

                return sql == null ? null : Db.Query(sql);
            }
            catch
            {
                return null;
            }
        }

        private void WireInvoiceTotal()
        {
            if (!editors.ContainsKey("TienTruocThue") || !editors.ContainsKey("TienThue") || !editors.ContainsKey("TongThanhToan")) return;
            TextBox before = editors["TienTruocThue"] as TextBox;
            TextBox tax = editors["TienThue"] as TextBox;
            TextBox total = editors["TongThanhToan"] as TextBox;
            if (before == null || tax == null || total == null) return;
            Action calc = delegate
            {
                decimal a, b;
                decimal.TryParse(before.Text.Replace(",", ""), out a);
                decimal.TryParse(tax.Text.Replace(",", ""), out b);
                total.Text = (a + b).ToString("0");
            };
            before.TextChanged += delegate { calc(); };
            tax.TextChanged += delegate { calc(); };
            total.ReadOnly = true;
        }


        private object GetValue(ColumnInfo column)
        {
            Control editor = editors[column.Name];

            // Kiểm tra và lưu đúng mã người lập chứng từ.
            if (IsDocumentAuthor(column.Name))
            {
                // Khi cập nhật, giữ nguyên người lập ban đầu.
                if (source != null)
                {
                    return source[column.Name];
                }

                // Khi thêm mới, lấy nhân viên đang đăng nhập.
                string maNV = Convert.ToString(Session.MaNV).Trim();

                if (string.IsNullOrWhiteSpace(maNV) ||
                    !string.Equals(
                        Convert.ToString(editor.Tag),
                        maNV,
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception(
                        "Không xác định được người lập chứng từ. " +
                        "Vui lòng đăng nhập lại.");
                }

                return maNV;
            }


            DateTimePicker picker = editor as DateTimePicker;
            CheckBox checkBox = editor as CheckBox;
            ComboBox combo = editor as ComboBox;

            string key = column.Name.ToLowerInvariant();
            string label = GridPresentation.Header(column.Name);

            // Kiểm tra trường ngày tháng.
            if (picker != null)
            {
                if (column.Nullable && !picker.Checked)
                    return DBNull.Value;

                return picker.Value.Date;
            }

            // Kiểm tra trường Boolean.
            if (checkBox != null)
                return checkBox.Checked;

            // Tra cứu riêng của báo giá: không dùng SelectedValue của ComboBox tự lọc.
            if (combo != null && quoteLookups.ContainsKey(column.Name))
                return GetQuoteLookupValue(column, combo);

            // Kiểm tra ComboBox liên kết dữ liệu.
            if (combo != null && combo.DataSource != null)
            {
                object value = combo.SelectedValue;

                if (value == null || value == DBNull.Value)
                {
                    if (column.Nullable)
                        return DBNull.Value;

                    editor.Focus();

                    throw new Exception(
                        label + " không được để trống.");
                }

                if (value is DataRowView)
                {
                    editor.Focus();

                    throw new Exception(
                        "Vui lòng chọn " + label +
                        " hợp lệ trong danh sách.");
                }

                return value;
            }

            string text = editor.Text.Trim();

            // Kiểm tra trường bắt buộc.
            if (string.IsNullOrWhiteSpace(text))
            {
                if (column.Nullable)
                    return DBNull.Value;

                editor.Focus();

                throw new Exception(
                    label + " không được để trống.");
            }

            // ==========================================
            // KIỂM TRA MÃ SỐ THUẾ
            // ==========================================

            if (key == "masothue")
            {
                if (!Regex.IsMatch(
                    text,
                    @"\A[0-9]{10}(-[0-9]{3})?\z"))
                {
                    editor.Focus();

                    throw new Exception(
                        "Mã số thuế không hợp lệ.\n" +
                        "Vui lòng nhập 10 chữ số hoặc dạng " +
                        "XXXXXXXXXX-XXX.");
                }
            }

            // ==========================================
            // KIỂM TRA SỐ ĐIỆN THOẠI
            // ==========================================

            if (key == "dienthoai" ||
                key == "sodienthoai" ||
                key == "sdt")
            {
                if (!IsValidPhone(text))
                {
                    editor.Focus();

                    throw new Exception(
                        "Số điện thoại không hợp lệ.\n" +
                        "Vui lòng nhập số điện thoại Việt Nam " +
                        "có 10 hoặc 11 chữ số, " +
                        "hoặc sử dụng đầu số +84.");
                }
            }

            // ==========================================
            // KIỂM TRA EMAIL
            // ==========================================

            if (key == "email")
            {
                if (!IsValidEmail(text))
                {
                    editor.Focus();

                    throw new Exception(
                        "Email không đúng định dạng.\n" +
                        "Ví dụ: kinhdoanh@example.com");
                }
            }


            // ==========================================
            // KIỂM TRA ĐIỀU KHOẢN THANH TOÁN
            // ==========================================

            if (key == "songaythanhtoanmacdinh" ||
                key == "songaythanhtoan" ||
                key == "dieukhoanngay")
            {
                int days;

                bool limit180 =
                    table.Equals("NHACUNGCAP",
                        StringComparison.OrdinalIgnoreCase) ||
                    table.Equals("HOADONNHACUNGCAP",
                        StringComparison.OrdinalIgnoreCase);

                if (!int.TryParse(
                        text,
                        NumberStyles.None,
                        CultureInfo.InvariantCulture,
                        out days) ||
                    days < 0 ||
                    (limit180 && days > 180))
                {
                    editor.Focus();

                    throw new Exception(
                        limit180
                        ? "Điều khoản thanh toán phải là số nguyên từ 0 đến 180 ngày."
                        : "Điều khoản thanh toán phải là số nguyên không âm.");
                }

                return days;
            }

            // ==========================================
            // KIỂM TRA CÁC TRƯỜNG SỐ KHÁC
            // ==========================================

            if (IsQuoteTable && key == "dongia")
            {
                // Đơn giá VND là số nguyên theo kiểu DECIMAL(18,0).
                // Chấp nhận số liền hoặc dấu phân nhóm hàng nghìn nhất quán.
                string digits = text;
                if (Regex.IsMatch(text, @"\A[0-9]{1,3}(\.[0-9]{3})+\z"))
                    digits = text.Replace(".", "");
                else if (Regex.IsMatch(text, @"\A[0-9]{1,3}(,[0-9]{3})+\z"))
                    digits = text.Replace(",", "");

                decimal quotePrice;
                if (!Regex.IsMatch(digits, @"\A[0-9]+\z") ||
                    !decimal.TryParse(digits, NumberStyles.None,
                        CultureInfo.InvariantCulture, out quotePrice) ||
                    quotePrice > 999999999999999999m)
                {
                    editor.Focus();
                    throw new Exception("Đơn giá phải là số nguyên hợp lệ (VNĐ).");
                }
                return quotePrice;
            }

            if (column.IsNumber)
            {
                decimal value;

                if (!decimal.TryParse(
                        text.Replace(",", ""), out value))
                {
                    editor.Focus();

                    throw new Exception(
                        label + " phải là số.");
                }

                return value;
            }

            return text;
        }


        // ==========================================
        // HÀM KIỂM TRA SỐ ĐIỆN THOẠI
        // ==========================================

        private static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Bỏ dấu cách và ký tự phân cách thông dụng.
            string value = Regex.Replace(
                phone.Trim(), @"[\s().-]", "");

            // Chuyển đầu số quốc tế về dạng nội địa.
            if (value.StartsWith("+84",
                StringComparison.Ordinal))
            {
                value = "0" + value.Substring(3);
            }

            // Kiểm tra cấu trúc số điện thoại nội địa.
            return Regex.IsMatch(
                value, @"\A0[0-9]{9,10}\z");
        }


        // ==========================================
        // HÀM KIỂM TRA EMAIL
        // ==========================================

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                MailAddress address = new MailAddress(email);

                if (!string.Equals(
                    address.Address,
                    email,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                return Regex.IsMatch(
                    email,
                    @"\A[^\s@]+@[^\s@.]+(?:\.[^\s@.]+)+\z");
            }
            catch (FormatException)
            {
                return false;
            }
        }


        // ==========================================
        // KIỂM TRA TRÙNG MÃ SỐ THUẾ
        // ==========================================

        private void ValidateDuplicateTaxCode()
        {
            string tableName;
            string primaryKey;

            if (table.Equals(
                "NHACUNGCAP",
                StringComparison.OrdinalIgnoreCase))
            {
                tableName = "NHACUNGCAP";
                primaryKey = "MaNCC";
            }
            else if (table.Equals(
                "KHACHHANG",
                StringComparison.OrdinalIgnoreCase))
            {
                tableName = "KHACHHANG";
                primaryKey = "MaKH";
            }
            else
            {
                return;
            }

            if (!editors.ContainsKey("MaSoThue"))
                return;

            ColumnInfo taxColumn = cols.FirstOrDefault(
                x => x.Name.Equals(
                    "MaSoThue",
                    StringComparison.OrdinalIgnoreCase));

            if (taxColumn == null)
                return;

            object value = GetValue(taxColumn);

            if (value == DBNull.Value)
                return;

            string taxCode = Convert.ToString(value)
                .Replace("-", "");

            string sql =
                "SELECT COUNT(*) FROM [" + tableName + "] " +
                "WHERE REPLACE(LTRIM(RTRIM(MaSoThue)), '-', '') = @mst";

            List<SqlParameter> parameters =
                new List<SqlParameter>();

            parameters.Add(
                new SqlParameter("@mst", taxCode));

            // Khi sửa, không kiểm tra trùng với chính hồ sơ đó.
            if (source != null)
            {
                sql += " AND [" + primaryKey + "] <> @old";

                parameters.Add(
                    new SqlParameter(
                        "@old",
                        source[primaryKey]));
            }

            int count = Convert.ToInt32(
                Db.Scalar(sql, parameters.ToArray()));

            if (count > 0)
            {
                editors["MaSoThue"].Focus();

                throw new Exception(
                    "Mã số thuế đã tồn tại trong hệ thống.\n" +
                    "Vui lòng kiểm tra lại hồ sơ " +
                    FriendlyTableName(tableName).ToLowerInvariant() +
                    ".");
            }
        }



        // ==========================================
        // KIỂM TRA HIỆU LỰC BÁO GIÁ NHÀ CUNG CẤP
        // ==========================================

        private void ValidatePurchasePrice()
        {
            // Chỉ áp dụng cho bảng báo giá.
            if (!table.Equals(
                "BAOGIANHACUNGCAP",
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            object maNCC = GetValue(
                cols.First(x => x.Name == "MaNCC"));

            object maNVL = GetValue(
                cols.First(x => x.Name == "MaNVL"));

            decimal donGia = Convert.ToDecimal(
                GetValue(
                    cols.First(x => x.Name == "DonGia")));

            DateTime ngayApDung = Convert.ToDateTime(
                GetValue(
                    cols.First(x => x.Name == "NgayApDung"))).Date;

            object ngayKetThuc = GetValue(
                cols.First(x => x.Name == "NgayKetThuc"));

            if (ngayKetThuc == null)
                ngayKetThuc = DBNull.Value;

            // Kiểm tra đơn giá.
            if (donGia <= 0)
            {
                editors["DonGia"].Focus();

                throw new Exception(
                    "Đơn giá phải lớn hơn 0 đồng. " +
                    "Vui lòng kiểm tra lại.");
            }

            // Kiểm tra thời gian hiệu lực.
            if (ngayKetThuc != DBNull.Value &&
                Convert.ToDateTime(ngayKetThuc).Date
                    < ngayApDung)
            {
                editors["NgayKetThuc"].Focus();

                throw new Exception(
                    "Ngày kết thúc không được trước " +
                    "ngày áp dụng. Vui lòng kiểm tra lại.");
            }

            // Kiểm tra báo giá bị trùng thời gian hiệu lực.
            string sql = @"
                SELECT COUNT(*)
                FROM dbo.BAOGIANHACUNGCAP
                WHERE MaNCC = @ncc
                  AND MaNVL = @nvl
                  AND
                  (
                      NgayKetThuc IS NULL
                      OR NgayKetThuc >= @tuNgay
                  )
                  AND
                  (
                      @denNgay IS NULL
                      OR NgayApDung <= @denNgay
                  )";

            List<SqlParameter> parameters =
                new List<SqlParameter>();

            parameters.Add(
                new SqlParameter("@ncc", maNCC));

            parameters.Add(
                new SqlParameter("@nvl", maNVL));

            parameters.Add(
                new SqlParameter("@tuNgay", SqlDbType.Date)
                {
                    Value = ngayApDung
                });

            parameters.Add(
                new SqlParameter("@denNgay", SqlDbType.Date)
                {
                    Value = ngayKetThuc
                });

            // Khi sửa, loại trừ chính báo giá đang sửa.
            if (source != null)
            {
                sql += " AND MaGiaMua <> @maCu";

                parameters.Add(
                    new SqlParameter(
                        "@maCu",
                        source["MaGiaMua"]));
            }

            int count = Convert.ToInt32(
                Db.Scalar(sql, parameters.ToArray()));

            if (count > 0)
            {
                editors["NgayApDung"].Focus();

                throw new Exception(
                    "Nhà cung cấp đã có báo giá cho " +
                    "nguyên vật liệu này trong khoảng " +
                    "thời gian hiệu lực được chọn.\n\n" +
                    "Vui lòng kiểm tra lại thời gian " +
                    "áp dụng của báo giá.");
            }
        }


        // ==========================================
        // KIỂM TRA DỮ LIỆU TRƯỚC KHI LƯU
        // ==========================================

        private void ValidateContractDates()
        {
            if (!IsContractTable) return;

            DateTime signed = Convert.ToDateTime(GetValue(
                cols.First(c => c.Name.Equals("NgayKy", StringComparison.OrdinalIgnoreCase)))).Date;
            DateTime effective = Convert.ToDateTime(GetValue(
                cols.First(c => c.Name.Equals("NgayHieuLuc", StringComparison.OrdinalIgnoreCase)))).Date;
            object expiry = GetValue(
                cols.First(c => c.Name.Equals("NgayHetHan", StringComparison.OrdinalIgnoreCase)));

            if (effective < signed)
            {
                editors["NgayHieuLuc"].Focus();
                throw new Exception("Ngày hiệu lực không được trước ngày ký hợp đồng.");
            }
            if (expiry != null && expiry != DBNull.Value && Convert.ToDateTime(expiry).Date < effective)
            {
                editors["NgayHetHan"].Focus();
                throw new Exception("Ngày hết hạn không được trước ngày hiệu lực hợp đồng.");
            }
        }

        private void ValidateBeforeSave()
        {
            foreach (ColumnInfo column in cols)
            {
                // Mã tự sinh được tạo khi lưu dữ liệu.
                if (source == null &&
                    column.IsPrimaryKey &&
                    column.IsText &&
                    CodeRules.ContainsKey(table) &&
                    cols.Count(x => x.IsPrimaryKey) == 1)
                {
                    continue;
                }

                GetValue(column);
            }

            // Chỉ kiểm tra danh mục bộ phận, chức vụ và trạng thái ở NHANVIEN.
            ValidateEmployeeFields();

            // Giữ nguyên kiểm tra trùng mã số thuế.
            ValidateDuplicateTaxCode();

            // Bổ sung kiểm tra báo giá nhà cung cấp.
            ValidatePurchasePrice();
            ValidateContractDates();
        }




        private void btnSave_Click(object sender, EventArgs e) { SaveRecord(); }
        private void btnCancel_Click(object sender, EventArgs e) { Close(); }

        private void SaveRecord()
        {
            if (string.IsNullOrWhiteSpace(table)) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Không xác định được bảng dữ liệu."); return; }
            try
            {
                // Kiểm tra toàn bộ dữ liệu trước khi lưu.
                ValidateBeforeSave();
                if (source == null)
                {
                    string obj;
                    using (SqlConnection c = Db.Open())
                    using (SqlTransaction tx = c.BeginTransaction())
                    {
                        try
                        {
                            ColumnInfo primaryKey = cols.FirstOrDefault(x => x.IsPrimaryKey);
                            Tuple<string, int> rule;
                            if (primaryKey != null && primaryKey.IsText && CodeRules.TryGetValue(table, out rule))
                            {
                                string finalCode = CodeGenerator.Next(c, tx, table, primaryKey.Name, rule.Item1, rule.Item2);
                                editors[primaryKey.Name].Text = finalCode;
                            }

                            string names = string.Join(",", cols.Select(x => "[" + x.Name + "]"));
                            string parameterNames = string.Join(",", cols.Select(x => "@" + x.Name));
                            using (SqlCommand command = new SqlCommand(
                                "INSERT INTO [" + table + "] (" + names + ") VALUES (" + parameterNames + ")", c, tx))
                            {
                                foreach (ColumnInfo column in cols)
                                    command.Parameters.Add(new SqlParameter("@" + column.Name, GetValue(column)));
                                command.ExecuteNonQuery();
                            }

                            obj = primaryKey == null ? table : Convert.ToString(GetValue(primaryKey));
                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                    Db.Log("Thêm " + FriendlyTableName(table), obj, "Tạo hồ sơ mới.");
                }
                else
                {
                    List<ColumnInfo> keys = cols.Where(c => c.IsPrimaryKey).ToList();
                    if (keys.Count == 0) throw new Exception("Bảng không có khóa chính.");
                    List<ColumnInfo> editable = cols.Where(c => !c.IsPrimaryKey).ToList();
                    string setClause = string.Join(",", editable.Select(c => "[" + c.Name + "] = @" + c.Name));
                    string whereClause = string.Join(" AND ", keys.Select(c => "[" + c.Name + "] = @OLD_" + c.Name));
                    List<SqlParameter> parameters = new List<SqlParameter>();
                    foreach (ColumnInfo column in editable) parameters.Add(new SqlParameter("@" + column.Name, GetValue(column)));
                    foreach (ColumnInfo column in keys) parameters.Add(new SqlParameter("@OLD_" + column.Name, source[column.Name]));
                    Db.Execute("UPDATE [" + table + "] SET " + setClause + " WHERE " + whereClause, parameters.ToArray());
                    Db.Log("Cập nhật " + FriendlyTableName(table), string.Join("/", keys.Select(k => Convert.ToString(source[k.Name]))), "Cập nhật hồ sơ.");
                }

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đã lưu dữ liệu thành công.", "HOLLY WOOD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không thể lưu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
