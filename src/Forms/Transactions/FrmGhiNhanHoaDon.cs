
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
    public class FrmGhiNhanHoaDon : Form
    {
        ComboBox cboDc, cboVat;
        TextBox txtSo, txtKyHieu;
        DateTimePicker dtNgay;

        Label lblNcc, lblBefore, lblTax, lblTotal, lblDue;

        Button btnSave;

        decimal before;
        int paymentDays = 30;

        DateTime closeDate = DateTime.Today;

        bool periodLoaded = false;
        bool loadingPeriods = false;
        private DataView periodView;

        readonly CultureInfo culture =
            CultureInfo.GetCultureInfo("vi-VN");

        public FrmGhiNhanHoaDon()
        {
            Theme.Apply(this);

            Text = "Ghi nhận hóa đơn nhà cung cấp";

            ClientSize = new Size(820, 595);

            StartPosition =
                FormStartPosition.CenterParent;

            Controls.Add(new Label
            {
                Text = "Ghi nhận hóa đơn",
                Font = Theme.PageTitle,
                ForeColor = Theme.Ink,
                AutoSize = true,
                Location = new Point(30, 25)
            });

            AddLabel("Kỳ đối chiếu", 90);

            cboDc = new ComboBox
            {
                Location = new Point(210, 85),
                Width = 560,
                DropDownWidth = 760,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.None,
                AutoCompleteSource = AutoCompleteSource.None,
                MaxDropDownItems = 10,
                IntegralHeight = true
            };

            cboDc.TextUpdate += (s, e) => FilterPeriods();
            cboDc.SelectionChangeCommitted += (s, e) =>
            {
                if (!loadingPeriods)
                    LoadPeriod();
            };

            Controls.Add(cboDc);

            AddLabel("Nhà cung cấp", 140);
            lblNcc = ValueLabel(210, 135);

            AddLabel("Số hóa đơn", 185);
            txtSo = Box(210, 180);

            AddLabel("Ký hiệu", 230);
            txtKyHieu = Box(210, 225);

            AddLabel("Ngày hóa đơn", 275);

            dtNgay = new DateTimePicker
            {
                Location = new Point(210, 270),
                Width = 200,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",

                // Không cho chọn ngày tương lai.
                MaxDate = DateTime.Today,
                Value = DateTime.Today
            };

            Controls.Add(dtNgay);

            AddLabel("Thuế suất", 320);

            cboVat = new ComboBox
            {
                Location = new Point(210, 315),
                Width = 130,
                DropDownStyle =
                    ComboBoxStyle.DropDownList
            };

            cboVat.Items.AddRange(new object[]
            {
                "0%",
                "5%",
                "8%",
                "10%"
            });

            cboVat.SelectedItem = "8%";

            cboVat.SelectedIndexChanged +=
                (s, e) => Calc();

            Controls.Add(cboVat);

            AddLabel("Tiền trước thuế", 365);
            lblBefore = ValueLabel(210, 360);

            AddLabel("Tiền thuế", 400);
            lblTax = ValueLabel(210, 395);

            AddLabel("Tổng thanh toán", 435);
            lblTotal = ValueLabel(210, 430);

            lblTotal.Font = new Font(
                "Segoe UI", 12F, FontStyle.Bold);

            AddLabel("Hạn thanh toán", 475);
            lblDue = ValueLabel(210, 470);

            btnSave = new Button
            {
                Text = "LƯU HÓA ĐƠN",
                Location = new Point(590, 530),
                Size = new Size(180, 40)
            };

            Theme.StylePrimary(btnSave);

            btnSave.Enabled = false;

            btnSave.Click += (s, e) => Save();

            Controls.Add(btnSave);

            var close = new Button
            {
                Text = "Đóng",
                Location = new Point(485, 530),
                Size = new Size(95, 40)
            };

            Theme.StyleSecondary(close);

            close.Click += (s, e) => Close();

            Controls.Add(close);

            Shown += (s, e) => LoadPeriods();
        }

        void AddLabel(string t, int y)
        {
            Controls.Add(new Label
            {
                Text = t,
                Location = new Point(30, y),
                Width = 165,
                Height = 28,
                ForeColor = Theme.Ink
            });
        }

        TextBox Box(int x, int y)
        {
            var b = new TextBox
            {
                Location = new Point(x, y),
                Width = 560
            };

            Controls.Add(b);

            return b;
        }

        Label ValueLabel(int x, int y)
        {
            var l = new Label
            {
                Location = new Point(x, y),
                Width = 560,
                Height = 32,
                ForeColor = Theme.Ink,
                Font = new Font(
                    "Segoe UI", 10F, FontStyle.Bold)
            };

            Controls.Add(l);

            return l;
        }

        void ResetPeriod()
        {
            periodLoaded = false;
            before = 0;
            paymentDays = 30;
            closeDate = DateTime.Today;

            lblNcc.Text = "";
            lblBefore.Text = "";
            lblTax.Text = "";
            lblTotal.Text = "";
            lblDue.Text = "";

            btnSave.Enabled = false;
        }

        void LoadPeriods()
        {
            ResetPeriod();

            try
            {
                loadingPeriods = true;

                var dt = Db.Query(@"
SELECT
    d.MaDoiChieu,
    RTRIM(d.MaDoiChieu) + N' - ' +
    RTRIM(n.TenNCC) + N' - ' +
    CONVERT(nvarchar(10), d.TuNgay, 103) +
    N' - ' +
    CONVERT(nvarchar(10), d.DenNgay, 103) AS Display
FROM DOICHIEUCONGNO d
JOIN NHACUNGCAP n
    ON n.MaNCC = d.MaNCC
WHERE d.NgayHoanTatChot IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM HOADONNHACUNGCAP h
    WHERE h.MaDoiChieu = d.MaDoiChieu
)
ORDER BY d.MaDoiChieu DESC");

                cboDc.DisplayMember = "Display";
                cboDc.ValueMember = "MaDoiChieu";
                periodView = dt.DefaultView;
                cboDc.DataSource = periodView;
                cboDc.SelectedIndex = -1;
                cboDc.Text = "";

                loadingPeriods = false;

                if (dt.Rows.Count == 0)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Không có kỳ đối chiếu đã chốt nào " +
                        "đang chờ ghi nhận hóa đơn.",
                        "Không có dữ liệu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Không thể tải danh sách kỳ đối chiếu. " +
                    "Vui lòng kiểm tra kết nối hệ thống.",
                    "Không tải được dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                loadingPeriods = false;
            }
        }

        // Lọc theo mã, tên nhà cung cấp hoặc một phần nội dung.
        // Chỉ tải số liệu khi người dùng thực sự chọn một kỳ trong danh sách.
        private void FilterPeriods()
        {
            if (loadingPeriods || periodView == null)
                return;

            string typed = cboDc.Text;
            int caret = cboDc.SelectionStart;
            loadingPeriods = true;
            try
            {
                ResetPeriod();
                string q = GridPresentation.EscapeSearchText(typed.Trim());
                periodView.RowFilter = q.Length == 0 ? "" :
                    "[Display] LIKE '%" + q + "%'";
                cboDc.SelectedIndex = -1;
                cboDc.Text = typed;
                if (periodView.Count > 0 && cboDc.Focused && !cboDc.DroppedDown)
                    cboDc.DroppedDown = true;
                cboDc.SelectionStart = Math.Min(caret, cboDc.Text.Length);
                cboDc.SelectionLength = 0;
            }
            finally
            {
                loadingPeriods = false;
            }
        }

        void LoadPeriod()
        {
            ResetPeriod();

            if (!(cboDc.SelectedValue is string))
                return;

            try
            {
                var dt = Db.Query(@"
SELECT
    n.TenNCC,
    SUM(ISNULL(c.ThanhTienNCC, 0)) AS TienTruocThue,
    d.NgayHoanTatChot,

    ISNULL((
        SELECT TOP 1 x.SoNgayThanhToan
        FROM HOPDONGMUA x
        WHERE x.MaNCC = d.MaNCC
          AND x.NgayHieuLuc <= d.NgayHoanTatChot
          AND (
              x.NgayHetHan IS NULL
              OR x.NgayHetHan >= d.NgayHoanTatChot
          )
        ORDER BY x.NgayHieuLuc DESC, x.NgayKy DESC
    ), n.SoNgayThanhToanMacDinh) AS SoNgayThanhToan

FROM DOICHIEUCONGNO d

JOIN NHACUNGCAP n
    ON n.MaNCC = d.MaNCC

JOIN CHITIETDOICHIEUCONGNO c
    ON c.MaDoiChieu = d.MaDoiChieu

WHERE d.MaDoiChieu = @m
  AND d.NgayHoanTatChot IS NOT NULL

GROUP BY
    n.TenNCC,
    n.SoNgayThanhToanMacDinh,
    d.MaNCC,
    d.NgayHoanTatChot",
                    new SqlParameter(
                        "@m",
                        Convert.ToString(cboDc.SelectedValue)));

                if (dt.Rows.Count == 0)
                    return;

                DataRow r = dt.Rows[0];

                closeDate =
                    Convert.ToDateTime(
                        r["NgayHoanTatChot"]).Date;

                if (closeDate > DateTime.Today)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Ngày chốt công nợ không được lớn hơn " +
                        "ngày hiện tại.\n\n" +
                        "Vui lòng kiểm tra lại kỳ đối chiếu.",
                        "Ngày chốt không hợp lệ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                lblNcc.Text =
                    Convert.ToString(r["TenNCC"]);

                before =
                    Convert.ToDecimal(r["TienTruocThue"]);

                paymentDays =
                    Convert.ToInt32(r["SoNgayThanhToan"]);

                dtNgay.MaxDate = DateTime.Today;
                dtNgay.Value = closeDate;

                periodLoaded = true;

                Calc();

                btnSave.Enabled = true;
            }
            catch (Exception ex)
            {
                ResetPeriod();

                System.Diagnostics.Debug.WriteLine(ex);

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Không thể tải thông tin kỳ đối chiếu đã chọn.",
                    "Không tải được dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        void Calc()
        {
            if (!periodLoaded)
                return;

            int rate = 0;

            if (cboVat.SelectedItem != null)
            {
                int.TryParse(
                    Convert.ToString(cboVat.SelectedItem)
                        .Replace("%", ""),
                    out rate);
            }

            decimal tax = Math.Round(
                before * rate / 100m,
                0,
                MidpointRounding.AwayFromZero);

            lblBefore.Text =
                before.ToString("N0", culture) + " VNĐ";

            lblTax.Text =
                tax.ToString("N0", culture) + " VNĐ";

            lblTotal.Text =
                (before + tax).ToString("N0", culture) +
                " VNĐ";

            // Giữ nguyên quy tắc tính hạn thanh toán
            // từ ngày hoàn tất chốt công nợ.
            lblDue.Text =
                closeDate.AddDays(paymentDays)
                    .ToString("dd/MM/yyyy") +
                "  (" + paymentDays + " ngày)";
        }

        void Save()
        {
            try
            {
                if (!Security.HasRole("VT006", "VT008"))
                {
                    throw new Exception(
                        "Chỉ Kế toán hoặc Quản trị hệ thống " +
                        "được ghi nhận hóa đơn.");
                }

                if (!periodLoaded ||
                    !(cboDc.SelectedValue is string))
                {
                    throw new Exception(
                        "Vui lòng chọn kỳ đối chiếu hợp lệ.");
                }

                if (string.IsNullOrWhiteSpace(txtSo.Text))
                {
                    throw new Exception(
                        "Vui lòng nhập số hóa đơn.");
                }

                if (string.IsNullOrWhiteSpace(txtKyHieu.Text))
                {
                    throw new Exception(
                        "Vui lòng nhập ký hiệu hóa đơn.");
                }

                // Kiểm tra lại ngày trước khi lưu.
                if (dtNgay.Value.Date > DateTime.Today)
                {
                    throw new Exception(
                        "Ngày hóa đơn không được lớn hơn " +
                        "ngày hiện tại.\n\n" +
                        "Vui lòng kiểm tra và chọn lại ngày hóa đơn.");
                }

                string maDc =
                    Convert.ToString(cboDc.SelectedValue);

                string soHoaDon = txtSo.Text.Trim();
                string kyHieu = txtKyHieu.Text.Trim();

                DateTime ngayHoaDon = dtNgay.Value.Date;

                int rate = 0;

                int.TryParse(
                    Convert.ToString(cboVat.SelectedItem)
                        .Replace("%", ""),
                    out rate);

                decimal tax = Math.Round(
                    before * rate / 100m,
                    0,
                    MidpointRounding.AwayFromZero);

                decimal total = before + tax;

                DateTime due =
                    closeDate.AddDays(paymentDays).Date;

                DialogResult confirm = QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Xác nhận ghi nhận hóa đơn nhà cung cấp?\n\n" +
                    "Kỳ đối chiếu: " + maDc + "\n" +
                    "Nhà cung cấp: " + lblNcc.Text + "\n" +
                    "Số hóa đơn: " + soHoaDon + "\n" +
                    "Ký hiệu: " + kyHieu + "\n" +
                    "Ngày hóa đơn: " +
                    ngayHoaDon.ToString("dd/MM/yyyy") + "\n" +
                    "Tổng thanh toán: " +
                    total.ToString("N0", culture) + " VNĐ",
                    "Xác nhận ghi nhận hóa đơn",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (confirm != DialogResult.Yes)
                    return;

                string ma;

                using (var c = Db.Open())
                using (var tx = c.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    // Kiểm tra lại kỳ đối chiếu
                    // để tránh ghi nhận hóa đơn trùng kỳ.
                    using (var check = new SqlCommand(@"
SELECT COUNT(*)
FROM DOICHIEUCONGNO d
WHERE d.MaDoiChieu = @dc
AND d.NgayHoanTatChot IS NOT NULL
AND NOT EXISTS
(
    SELECT 1
    FROM HOADONNHACUNGCAP h
    WHERE h.MaDoiChieu = d.MaDoiChieu
)", c, tx))
                    {
                        check.Parameters.AddWithValue(
                            "@dc", maDc);

                        if (Convert.ToInt32(
                            check.ExecuteScalar()) == 0)
                        {
                            throw new Exception(
                                "Kỳ đối chiếu chưa được chốt " +
                                "hoặc đã có hóa đơn.");
                        }
                    }

                    ma = CodeGenerator.Next(
                        c,
                        tx,
                        "HOADONNHACUNGCAP",
                        "MaHoaDon",
                        "HDON",
                        3);

                    using (var cmd = new SqlCommand(@"
INSERT INTO HOADONNHACUNGCAP
(
    MaHoaDon,
    SoHoaDon,
    KyHieu,
    NgayHoaDon,
    TienTruocThue,
    TienThue,
    TongThanhToan,
    SoNgayThanhToan,
    HanThanhToan,
    MaDoiChieu
)
VALUES
(
    @m, @s, @k, @n,
    @b, @t, @tt,
    @days, @due, @dc
)", c, tx))
                    {
                        cmd.Parameters.AddWithValue(
                            "@m", ma);

                        cmd.Parameters.AddWithValue(
                            "@s", soHoaDon);

                        cmd.Parameters.AddWithValue(
                            "@k", kyHieu);

                        cmd.Parameters.Add(
                            "@n", SqlDbType.Date).Value =
                            ngayHoaDon;

                        cmd.Parameters.AddWithValue(
                            "@b", before);

                        cmd.Parameters.AddWithValue(
                            "@t", tax);

                        cmd.Parameters.AddWithValue(
                            "@tt", total);

                        cmd.Parameters.AddWithValue(
                            "@days", paymentDays);

                        cmd.Parameters.Add(
                            "@due", SqlDbType.Date).Value =
                            due;

                        cmd.Parameters.AddWithValue(
                            "@dc", maDc);

                        cmd.ExecuteNonQuery();
                    }

                    tx.Commit();
                }

                string logWarning = "";

                try
                {
                    Db.Log(
                        "Ghi nhận hóa đơn",
                        ma,
                        "Hóa đơn " + soHoaDon +
                        " cho kỳ " + maDc);
                }
                catch (Exception logEx)
                {
                    System.Diagnostics.Debug.WriteLine(logEx);

                    logWarning =
                        "\n\nLưu ý: Chưa ghi được nhật ký thao tác.";
                }

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    "Đã ghi nhận hóa đơn thành công.\n\n" +
                    "Mã hóa đơn: " + ma + "\n" +
                    "Số hóa đơn: " + soHoaDon + "\n" +
                    "Kỳ đối chiếu: " + maDc + "\n" +
                    "Tổng thanh toán: " +
                    total.ToString("N0", culture) + " VNĐ\n" +
                    "Hạn thanh toán: " +
                    due.ToString("dd/MM/yyyy") + "\n\n" +
                    "Bước tiếp theo: Theo dõi công nợ " +
                    "và ghi nhận thanh toán." +
                    logWarning,
                    "Ghi nhận hóa đơn thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;

                Close();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                string message =
                    "Không thể lưu hóa đơn do dữ liệu " +
                    "không hợp lệ hoặc có lỗi kết nối.\n\n" +
                    "Vui lòng kiểm tra lại thông tin.";

                if (ex.Number == 2601 ||
                    ex.Number == 2627)
                {
                    message =
                        "Thông tin hóa đơn bị trùng với " +
                        "dữ liệu đã tồn tại.\n\n" +
                        "Vui lòng kiểm tra lại.";
                }

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    message,
                    "Không thể lưu hóa đơn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể lưu hóa đơn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
