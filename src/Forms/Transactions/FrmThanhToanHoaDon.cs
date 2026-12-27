
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;
using System.Globalization;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public class FrmThanhToanHoaDon : Form
    {
        private readonly string maHoaDon;

        private decimal conNo;
        private DateTime invoiceDate;
        private bool infoLoaded = false;

        private Label lblInfo;
        private DateTimePicker dtNgay;
        private TextBox txtTien, txtChungTu, txtGhiChu;
        private ComboBox cboHinhThuc;
        private Button btnSave;

        public FrmThanhToanHoaDon(string id)
        {
            maHoaDon = id;

            Theme.Apply(this);

            Text = "Ghi nhận thanh toán";
            ClientSize = new Size(650, 525);
            StartPosition = FormStartPosition.CenterParent;

            var title = new Label
            {
                Text = "Ghi nhận thanh toán",
                Font = Theme.PageTitle,
                ForeColor = Theme.Ink,
                AutoSize = true,
                Location = new Point(28, 22)
            };

            Controls.Add(title);

            lblInfo = new Label
            {
                Location = new Point(30, 70),
                Size = new Size(590, 76),
                ForeColor = Theme.Muted
            };

            Controls.Add(lblInfo);

            int y = 155;

            AddLabel("Ngày thanh toán", 30, y);

            dtNgay = new DateTimePicker
            {
                Location = new Point(230, y - 4),
                Width = 370,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",

                // Không cho chọn ngày trong tương lai
                MaxDate = DateTime.Today,
                Value = DateTime.Today
            };

            Controls.Add(dtNgay);

            y += 52;

            AddLabel("Số tiền (VNĐ)", 30, y);

            txtTien = new TextBox
            {
                Location = new Point(230, y - 4),
                Width = 370
            };

            txtTien.TextAlign = HorizontalAlignment.Left;
            txtTien.TextChanged += TxtTien_TextChanged;

            Controls.Add(txtTien);

            y += 52;

            AddLabel("Hình thức", 30, y);

            cboHinhThuc = new ComboBox
            {
                Location = new Point(230, y - 4),
                Width = 370,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cboHinhThuc.Items.AddRange(new object[]
            {
                "Chuyển khoản",
                "Tiền mặt",
                "Bù trừ công nợ"
            });

            cboHinhThuc.SelectedIndex = -1;

            Controls.Add(cboHinhThuc);

            y += 52;

            AddLabel("Số chứng từ", 30, y);

            txtChungTu = new TextBox
            {
                Location = new Point(230, y - 4),
                Width = 370
            };

            Controls.Add(txtChungTu);

            y += 52;

            AddLabel("Ghi chú", 30, y);

            txtGhiChu = new TextBox
            {
                Location = new Point(230, y - 4),
                Width = 370
            };

            Controls.Add(txtGhiChu);

            btnSave = new Button
            {
                Text = "LƯU THANH TOÁN",
                Location = new Point(410, 455),
                Size = new Size(190, 40)
            };

            Theme.StylePrimary(btnSave);

            // Chỉ cho lưu khi đã tải được hóa đơn
            btnSave.Enabled = false;

            btnSave.Click += delegate
            {
                Save();
            };

            Controls.Add(btnSave);

            var btnClose = new Button
            {
                Text = "Đóng",
                Location = new Point(310, 455),
                Size = new Size(90, 40)
            };

            Theme.StyleSecondary(btnClose);

            btnClose.Click += delegate
            {
                Close();
            };

            Controls.Add(btnClose);

            Shown += delegate
            {
                LoadInfo();
            };
        }

        private void TxtTien_TextChanged(object sender, EventArgs e)
        {
            string raw = txtTien.Text.Replace(".", "");

            if (string.IsNullOrWhiteSpace(raw))
                return;

            decimal amount;

            if (!decimal.TryParse(
                raw,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out amount))
                return;

            string formatted = amount.ToString(
                "N0",
                CultureInfo.GetCultureInfo("vi-VN"));

            if (txtTien.Text != formatted)
            {
                txtTien.Text = formatted;
                txtTien.SelectionStart = txtTien.Text.Length;
            }
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                Width = 185,
                ForeColor = Theme.Ink
            });
        }

        private void LoadInfo()
        {
            infoLoaded = false;
            btnSave.Enabled = false;

            try
            {
                DataTable dt = Db.Query(@"
                    SELECT
                        h.SoHoaDon,
                        n.TenNCC,
                        h.NgayHoaDon,
                        h.TongThanhToan,
                        ISNULL(SUM(t.SoTien), 0) AS DaTra
                    FROM HOADONNHACUNGCAP h
                    JOIN DOICHIEUCONGNO d
                        ON d.MaDoiChieu = h.MaDoiChieu
                    JOIN NHACUNGCAP n
                        ON n.MaNCC = d.MaNCC
                    LEFT JOIN THANHTOANHOADON t
                        ON t.MaHoaDon = h.MaHoaDon
                    WHERE h.MaHoaDon = @m
                    GROUP BY
                        h.SoHoaDon,
                        n.TenNCC,
                        h.NgayHoaDon,
                        h.TongThanhToan",
                    new SqlParameter("@m", maHoaDon));

                if (dt.Rows.Count == 0)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Không tìm thấy hóa đơn.",
                        "Không thể ghi nhận thanh toán",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();
                    return;
                }

                DataRow r = dt.Rows[0];

                conNo =
                    Convert.ToDecimal(r["TongThanhToan"])
                    - Convert.ToDecimal(r["DaTra"]);

                lblInfo.Text =
                    "Hóa đơn " + Convert.ToString(r["SoHoaDon"]).Trim()
                    + " - " + Convert.ToString(r["TenNCC"]).Trim()
                    + Environment.NewLine
                    + "Còn phải trả: "
                    + CurrencyFormat.Vnd(conNo);

                invoiceDate =
                    Convert.ToDateTime(r["NgayHoaDon"]).Date;

                // Kiểm tra hóa đơn có ngày không hợp lệ
                if (invoiceDate > DateTime.Today)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Ngày hóa đơn lớn hơn ngày hiện tại.\n\n"
                        + "Vui lòng kiểm tra lại thông tin hóa đơn "
                        + "trước khi ghi nhận thanh toán.",
                        "Không thể ghi nhận thanh toán",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    Close();
                    return;
                }

                // Giới hạn khoảng ngày thanh toán hợp lệ
                dtNgay.MaxDate = DateTime.Today;
                dtNgay.Value = DateTime.Today;
                dtNgay.MinDate = invoiceDate;

                txtTien.Clear();

                // Không cho thanh toán thêm nếu đã trả đủ
                if (conNo <= 0)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Hóa đơn này đã được thanh toán đủ.\n\n"
                        + "Không thể ghi nhận thêm khoản thanh toán.",
                        "Hóa đơn đã thanh toán",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Close();
                    return;
                }

                infoLoaded = true;
                btnSave.Enabled = true;
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không tải được thông tin hóa đơn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Save()
        {
            try
            {
                if (!Security.HasRole("VT006", "VT008"))
                {
                    throw new Exception(
                        "Chỉ Kế toán hoặc Quản trị hệ thống "
                        + "được ghi nhận thanh toán.");
                }

                if (!infoLoaded)
                {
                    throw new Exception(
                        "Chưa tải được thông tin hóa đơn.");
                }

                DateTime paymentDate = dtNgay.Value.Date;

                // Kiểm tra ngày thanh toán trước ngày hóa đơn
                if (paymentDate < invoiceDate)
                {
                    throw new Exception(
                        "Ngày thanh toán không được trước "
                        + "ngày hóa đơn.");
                }

                // Kiểm tra ngày thanh toán trong tương lai
                if (paymentDate > DateTime.Today)
                {
                    throw new Exception(
                        "Ngày thanh toán không được lớn hơn "
                        + "ngày hiện tại.");
                }

                decimal amount;

                if (!decimal.TryParse(
        txtTien.Text.Replace(".", ""),
        NumberStyles.None,
        CultureInfo.InvariantCulture,
        out amount)
    || amount <= 0
    || amount != decimal.Truncate(amount))
                {
                    throw new Exception(
                        "Số tiền thanh toán không hợp lệ.");
                }

                if (amount > conNo)
                {
                    throw new Exception(
                        "Số tiền thanh toán không được vượt quá "
                        + "số còn phải trả.");
                }

                if (cboHinhThuc.SelectedIndex < 0)
                    throw new Exception("Vui lòng chọn hình thức thanh toán.");

                string code;

                using (var c = Db.Open())
                using (var tx = c.BeginTransaction())
                {
                    try
                    {
                        code = CodeGenerator.Next(
                            c,
                            tx,
                            "THANHTOANHOADON",
                            "MaThanhToan",
                            "TT",
                            3);

                        using (var cmd = new SqlCommand(@"
                            INSERT INTO THANHTOANHOADON
                            (
                                MaThanhToan,
                                MaHoaDon,
                                NgayThanhToan,
                                SoTien,
                                HinhThuc,
                                SoChungTu,
                                GhiChu,
                                MaNV
                            )
                            VALUES
                            (
                                @m,
                                @h,
                                @n,
                                @s,
                                @ht,
                                @ct,
                                @g,
                                @nv
                            )", c, tx))
                        {
                            cmd.Parameters.AddWithValue(
                                "@m", code);

                            cmd.Parameters.AddWithValue(
                                "@h", maHoaDon);

                            cmd.Parameters.AddWithValue(
                                "@n", paymentDate);

                            cmd.Parameters.AddWithValue(
                                "@s", amount);

                            cmd.Parameters.AddWithValue(
                                "@ht", cboHinhThuc.Text);

                            cmd.Parameters.AddWithValue(
                                "@ct",
                                string.IsNullOrWhiteSpace(
                                    txtChungTu.Text)
                                ? (object)DBNull.Value
                                : txtChungTu.Text.Trim());

                            cmd.Parameters.AddWithValue(
                                "@g",
                                string.IsNullOrWhiteSpace(
                                    txtGhiChu.Text)
                                ? (object)DBNull.Value
                                : txtGhiChu.Text.Trim());

                            cmd.Parameters.AddWithValue(
                                "@nv", Session.MaNV);

                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        try
                        {
                            tx.Rollback();
                        }
                        catch (InvalidOperationException)
                        {
                        }

                        throw;
                    }
                }

                Db.Log(
                    "Ghi nhận thanh toán",
                    code,
                    "Hóa đơn " + maHoaDon
                    + ", số tiền "
                    + amount.ToString("N0")
                    + " VNĐ.");

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Đã ghi nhận thanh toán.",
                    "HOLLY WOOD",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể ghi nhận thanh toán",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
