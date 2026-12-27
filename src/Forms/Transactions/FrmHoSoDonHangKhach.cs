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
    public class FrmHoSoDonHangKhach : Form
    {
        readonly string maDhk;
        Label lblTitle, lblInfo;
        DataGridView grid;
        DataTable data;

        public FrmHoSoDonHangKhach(string ma)
        {
            maDhk = ma;

            Theme.Apply(this);

            Text = "Chi tiết đơn hàng khách";
            ClientSize = new Size(980, 650);
            StartPosition = FormStartPosition.CenterParent;

            // PHẦN TIÊU ĐỀ
            var head = new Panel
            {
                Dock = DockStyle.Top,
                Height = 108,
                BackColor = Color.White,
                Padding = new Padding(28, 18, 28, 8)
            };

            Controls.Add(head);

            lblTitle = new Label
            {
                Font = Theme.PageTitle,
                ForeColor = Theme.Ink,
                AutoSize = true,
                Location = new Point(28, 18)
            };

            lblInfo = new Label
            {
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(30, 62)
            };

            head.Controls.Add(lblTitle);
            head.Controls.Add(lblInfo);

            Theme.LayoutPageHeading(head, lblTitle, lblInfo);

            // THANH CHỨC NĂNG
            var tools = new Panel
            {
                Dock = DockStyle.Top,
                Height = 74,
                BackColor = Theme.Canvas,
                Padding = new Padding(24, 12, 24, 10)
            };

            Controls.Add(tools);
            tools.BringToFront();

            var b1 = Btn("Sửa đơn", false, 100);
            b1.Location = new Point(24, 14);
            b1.Click += (s, e) => EditHeader();
            tools.Controls.Add(b1);

            var b2 = Btn("+ Thêm sản phẩm", true, 230);
            b2.AutoSize = false;
            b2.Width = 230;
            b2.Location = new Point(134, 14);
            b2.Click += (s, e) => AddLine();
            tools.Controls.Add(b2);

            var b3 = Btn("Sửa số lượng", false, 130);
            b3.Location = new Point(374, 14);
            b3.Click += (s, e) => EditLine();
            tools.Controls.Add(b3);

            var b4 = Btn("Xóa dòng", false, 110);
            b4.Location = new Point(514, 14);
            b4.Click += (s, e) => DeleteLine();
            tools.Controls.Add(b4);

            // KHUNG HIỂN THỊ DỮ LIỆU
            var host = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24, 0, 24, 24),
                BackColor = Theme.Canvas
            };

            Controls.Add(host);
            host.BringToFront();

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
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            Theme.StyleGrid(grid);

            grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    EditLine();
            };

            card.Controls.Add(grid);

            Shown += (s, e) => LoadData();
        }

        // TẠO NÚT CHỨC NĂNG
        Button Btn(string text, bool primary, int width)
        {
            var b = new Button
            {
                Text = text,
                Size = new Size(width, 36)
            };

            if (primary)
                Theme.StylePrimary(b);
            else
                Theme.StyleSecondary(b);

            return b;
        }

        // TẢI THÔNG TIN ĐƠN HÀNG
        void LoadData()
        {
            try
            {
                var h = Db.Query(@"
                    SELECT d.MaDHK,
                           k.TenKH,
                           d.NgayTiepNhan,
                           d.NgayGiaoYeuCau,
                           d.GhiChu
                    FROM DONHANGKHACH d
                    JOIN KHACHHANG k
                        ON k.MaKH = d.MaKH
                    WHERE d.MaDHK = @m",
                    new SqlParameter("@m", maDhk));

                if (h.Rows.Count == 0)
                {
                    Close();
                    return;
                }

                var r = h.Rows[0];

                lblTitle.Text = "Đơn hàng khách · " + maDhk;

                lblInfo.Text =
                    Convert.ToString(r["TenKH"])
                    + "  •  Tiếp nhận "
                    + Convert.ToDateTime(r["NgayTiepNhan"])
                        .ToString("dd/MM/yyyy")
                    + "  •  Hạn cần "
                    + Convert.ToDateTime(r["NgayGiaoYeuCau"])
                        .ToString("dd/MM/yyyy");

                data = Db.Query(@"
                    SELECT c.MaSP,
                           s.TenSP,
                           s.QuyCach,
                           s.DonViTinh,
                           c.SoLuongDat
                    FROM CHITIETDONHANGKHACH c
                    JOIN SANPHAM s
                        ON s.MaSP = c.MaSP
                    WHERE c.MaDHK = @m
                    ORDER BY s.MaSP ASC",
                    new SqlParameter("@m", maDhk));

                grid.DataSource = data;

                GridPresentation.Apply(grid);

                // Định dạng số lượng nguyên
                if (grid.Columns.Contains("SoLuongDat"))
                {
                    grid.Columns["SoLuongDat"]
                        .DefaultCellStyle.Format = "#,##0.##";

                    grid.Columns["SoLuongDat"]
                        .DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không tải được đơn hàng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // KIỂM TRA ĐƠN HÀNG ĐÃ PHÁT SINH NHU CẦU
        bool DaPhatSinhNhuCau()
        {
            return Convert.ToInt32(
                Db.Scalar(@"
                    SELECT COUNT(*)
                    FROM NHUCAUMUA
                    WHERE MaDHK = @d",
                    new SqlParameter("@d", maDhk))) > 0;
        }

        // KIỂM TRA ĐIỀU KIỆN CHỈNH SỬA
        bool KiemTraChoPhepSua()
        {
            if (!DaPhatSinhNhuCau())
                return true;

            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                "Đơn hàng đã phát sinh nhu cầu mua nên "
                + "không được thay đổi thông tin hoặc "
                + "số lượng sản phẩm.\n\n"
                + "Nếu nhu cầu thay đổi, hãy thực hiện "
                + "theo quy trình điều chỉnh.",
                "Không thể chỉnh sửa",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return false;
        }

        // SỬA THÔNG TIN ĐƠN HÀNG
        void EditHeader()
        {
            try
            {
                if (!KiemTraChoPhepSua())
                    return;

                var dt = Db.Query(@"
                    SELECT *
                    FROM DONHANGKHACH
                    WHERE MaDHK = @m",
                    new SqlParameter("@m", maDhk));

                if (dt.Rows.Count == 0)
                    return;

                using (var f = new FrmRecordEditor(
                    "DONHANGKHACH", dt.Rows[0]))
                {
                    if (f.ShowDialog(this) == DialogResult.OK)
                        LoadData();
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể sửa đơn hàng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // LẤY SẢN PHẨM ĐANG CHỌN
        string SelectedProduct()
        {
            if (grid.CurrentRow == null)
                return null;

            return Convert.ToString(
                grid.CurrentRow.Cells["MaSP"].Value);
        }

        // KIỂM TRA SỐ LƯỢNG NGUYÊN DƯƠNG
        bool KiemTraSoLuong(string value, out decimal qty)
        {
            return decimal.TryParse(
                       value,
                       NumberStyles.Integer,
                       CultureInfo.CurrentCulture,
                       out qty)
                   && qty > 0;
        }

        // NHẬP SỐ LƯỢNG CẦN CẬP NHẬT
        decimal AskQty(string title, decimal current)
        {
            using (var f = new Form
            {
                Text = title,
                ClientSize = new Size(450, 150),
                StartPosition = FormStartPosition.CenterParent,
                Font = Theme.Font,
                BackColor = Theme.Canvas,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false
            })
            {
                var lblQty = new Label
                {
                    Text = "Số lượng *",
                    Location = new Point(24, 35),
                    Width = 120,
                    ForeColor = Theme.Ink
                };

                var txtQty = new TextBox
                {
                    Location = new Point(150, 30),
                    Width = 275,
                    Text = current.ToString(
                        "0.##", CultureInfo.CurrentCulture)
                };

                var btnCancel = new Button
                {
                    Text = "Hủy",
                    Location = new Point(195, 88),
                    Size = new Size(100, 36),
                    DialogResult = DialogResult.Cancel
                };

                Theme.StyleSecondary(btnCancel);

                var btnSave = new Button
                {
                    Text = "Lưu",
                    Location = new Point(305, 88),
                    Size = new Size(120, 36)
                };

                Theme.StylePrimary(btnSave);

                f.Controls.AddRange(new Control[]
                {
            lblQty,
            txtQty,
            btnCancel,
            btnSave
                });

                f.AcceptButton = btnSave;
                f.CancelButton = btnCancel;

                decimal qty = 0;

                btnSave.Click += (s, e) =>
                {
                    if (!KiemTraSoLuong(txtQty.Text, out qty))
                    {
                        QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                            f,
                            "Số lượng phải là số nguyên lớn hơn 0.",
                            "Số lượng không hợp lệ",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        txtQty.Focus();
                        txtQty.SelectAll();
                        return;
                    }

                    f.DialogResult = DialogResult.OK;
                };

                f.Shown += (s, e) =>
                {
                    txtQty.Focus();
                    txtQty.SelectAll();
                };

                return f.ShowDialog(this) == DialogResult.OK
                    ? qty
                    : -1;
            }
        }

        // THÊM SẢN PHẨM VÀO ĐƠN HÀNG
        void AddLine()
        {
            try
            {
                if (!KiemTraChoPhepSua())
                    return;

                var dt = Db.Query(@"
                    SELECT s.MaSP,
                           RTRIM(s.MaSP) + N' - ' + RTRIM(s.TenSP) AS Display
                    FROM SANPHAM s
                    WHERE NOT EXISTS
                    (
                        SELECT 1
                        FROM CHITIETDONHANGKHACH c
                        WHERE c.MaDHK = @m
                          AND c.MaSP = s.MaSP
                    )
                    ORDER BY s.MaSP ASC",
                    new SqlParameter("@m", maDhk));

                if (dt.Rows.Count == 0)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Không còn sản phẩm mới để thêm.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                using (var f = new Form
                {
                    Text = "Thêm sản phẩm vào đơn",
                    ClientSize = new Size(590, 230),
                    StartPosition = FormStartPosition.CenterParent,
                    Font = Theme.Font,
                    BackColor = Theme.Canvas,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    ShowInTaskbar = false
                })
                {
                    var lblSP = new Label
                    {
                        Text = "Sản phẩm *",
                        Location = new Point(25, 40),
                        Width = 120
                    };

                    var lblQty = new Label
                    {
                        Text = "Số lượng *",
                        Location = new Point(25, 95),
                        Width = 120
                    };


                    // DANH SÁCH SẢN PHẨM CÓ TÌM KIẾM
                    var c = new ComboBox
                    {
                        Location = new Point(150, 35),
                        Width = 410,
                        DropDownWidth = 440,
                        DropDownStyle = ComboBoxStyle.DropDown,
                        AutoCompleteMode = AutoCompleteMode.None,
                        Sorted = false,
                        IntegralHeight = false,
                        MaxDropDownItems = 10,
                        DataSource = dt,
                        DisplayMember = "Display",
                        ValueMember = "MaSP"
                    };

                    // Mặc định chưa chọn sản phẩm
                    c.SelectedIndex = -1;
                    c.Text = string.Empty;

                    // Tránh xử lý lặp khi cập nhật danh sách
                    bool filtering = false;

                    // Tìm kiếm theo mã hoặc tên sản phẩm
                    c.TextUpdate += (s, e) =>
                    {
                        if (filtering)
                            return;

                        filtering = true;

                        try
                        {
                            string keyword = c.Text;
                            int cursorPosition = c.SelectionStart;

                            DataTable filtered = dt.Clone();

                            foreach (DataRow row in dt.Rows)
                            {
                                string display =
                                    Convert.ToString(row["Display"]);

                                if (string.IsNullOrWhiteSpace(keyword) ||
                                    display.IndexOf(
                                        keyword.Trim(),
                                        StringComparison.CurrentCultureIgnoreCase) >= 0)
                                {
                                    filtered.ImportRow(row);
                                }
                            }

                            c.DroppedDown = false;

                            c.DataSource = null;
                            c.DisplayMember = "Display";
                            c.ValueMember = "MaSP";
                            c.DataSource = filtered;

                            c.SelectedIndex = -1;
                            c.Text = keyword;

                            if (filtered.Rows.Count > 0 && c.Focused)
                            {
                                c.DroppedDown = true;
                            }

                            c.SelectedIndex = -1;
                            c.Text = keyword;

                            c.SelectionStart =
                                Math.Min(cursorPosition, c.Text.Length);

                            c.SelectionLength = 0;
                        }
                        finally
                        {
                            filtering = false;
                        }
                    };

                    // Giới hạn chiều cao danh sách xổ xuống
                    c.DropDown += (s, e) =>
                    {
                        int soDong = Math.Min(
                            10, Math.Max(1, c.Items.Count));

                        c.DropDownHeight =
                            c.ItemHeight * soDong + 2;
                    };
                    var q = new TextBox
                    {
                        Location = new Point(150, 90),
                        Width = 410,
                        Text = string.Empty
                    };


                    var ok = new Button
                    {
                        Text = "Thêm",
                        Location = new Point(430, 170),
                        Size = new Size(130, 36)
                    };

                    Theme.StylePrimary(ok);

                    var cancel = new Button
                    {
                        Text = "Hủy",
                        DialogResult = DialogResult.Cancel,
                        Location = new Point(310, 170),
                        Size = new Size(110, 36)
                    };

                    Theme.StyleSecondary(cancel);

                    f.Controls.Add(lblSP);
                    f.Controls.Add(lblQty);
                    f.Controls.Add(c);
                    f.Controls.Add(q);
                    f.Controls.Add(ok);
                    f.Controls.Add(cancel);

                    f.AcceptButton = ok;
                    f.CancelButton = cancel;

                    f.Shown += (s, e) =>
                    {
                        c.SelectedIndex = -1;
                        c.Text = string.Empty;
                        c.Focus();
                    };

                    decimal qty = 0;
                    string maSP = null;

                    ok.Click += (s, e) =>
                    {
                        string entered = c.Text.Trim();
                        DataRow selectedProduct = null;

                        foreach (DataRow row in dt.Rows)
                        {
                            string code =
                                Convert.ToString(row["MaSP"]).Trim();

                            string display =
                                Convert.ToString(row["Display"]).Trim();

                            if (string.Equals(
                                    entered, code,
                                    StringComparison.OrdinalIgnoreCase)
                                || string.Equals(
                                    entered, display,
                                    StringComparison.OrdinalIgnoreCase))
                            {
                                selectedProduct = row;
                                break;
                            }
                        }

                        if (selectedProduct == null)
                        {
                            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                                f,
                                "Vui lòng chọn sản phẩm hợp lệ trong danh sách.",
                                "Sản phẩm không hợp lệ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            c.Focus();
                            return;
                        }

                        if (!KiemTraSoLuong(q.Text, out qty))
                        {
                            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                                f,
                                "Số lượng đặt phải là số nguyên "
                                + "lớn hơn 0.",
                                "Số lượng không hợp lệ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            q.Focus();
                            q.SelectAll();
                            return;
                        }

                        maSP = Convert.ToString(selectedProduct["MaSP"]);

                        f.DialogResult = DialogResult.OK;
                    };

                    if (f.ShowDialog(this) != DialogResult.OK)
                        return;

                    // Kiểm tra lại trước khi lưu
                    if (!KiemTraChoPhepSua())
                        return;

                    Db.Execute(@"
                        INSERT INTO CHITIETDONHANGKHACH
                        (
                            MaDHK,
                            MaSP,
                            SoLuongDat
                        )
                        VALUES
                        (
                            @d,
                            @s,
                            @q
                        )",
                        new SqlParameter("@d", maDhk),
                        new SqlParameter("@s", maSP),
                        new SqlParameter("@q", qty));

                    Db.Log(
                        "Thêm sản phẩm vào đơn khách",
                        maDhk,
                        maSP + " · SL " + qty);

                    LoadData();
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể thêm sản phẩm",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // CẬP NHẬT SỐ LƯỢNG SẢN PHẨM
        void EditLine()
        {
            try
            {
                if (!KiemTraChoPhepSua())
                    return;

                string sp = SelectedProduct();

                if (string.IsNullOrEmpty(sp))
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Vui lòng chọn sản phẩm cần cập nhật.");

                    return;
                }

                decimal cur = Convert.ToDecimal(
                    grid.CurrentRow.Cells["SoLuongDat"].Value);

                decimal q = AskQty("Sửa số lượng", cur);

                if (q <= 0)
                    return;

                if (!KiemTraChoPhepSua())
                    return;

                Db.Execute(@"
                    UPDATE CHITIETDONHANGKHACH
                    SET SoLuongDat = @q
                    WHERE MaDHK = @d
                      AND MaSP = @s",
                    new SqlParameter("@q", q),
                    new SqlParameter("@d", maDhk),
                    new SqlParameter("@s", sp));

                Db.Log(
                    "Cập nhật dòng đơn khách",
                    maDhk,
                    sp + " · SL " + q);

                LoadData();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể cập nhật số lượng",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // XÓA SẢN PHẨM KHỎI ĐƠN HÀNG
        void DeleteLine()
        {
            try
            {
                if (!KiemTraChoPhepSua())
                    return;

                string sp = SelectedProduct();

                if (string.IsNullOrEmpty(sp))
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Vui lòng chọn sản phẩm cần xóa.");

                    return;
                }

                if (QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Bạn có chắc chắn muốn xóa sản phẩm "
                    + sp + " khỏi đơn hàng?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2)
                    != DialogResult.Yes)
                {
                    return;
                }

                if (!KiemTraChoPhepSua())
                    return;

                Db.Execute(@"
                    DELETE FROM CHITIETDONHANGKHACH
                    WHERE MaDHK = @d
                      AND MaSP = @s",
                    new SqlParameter("@d", maDhk),
                    new SqlParameter("@s", sp));

                Db.Log(
                    "Xóa dòng đơn khách",
                    maDhk,
                    sp);

                LoadData();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể xóa sản phẩm",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
