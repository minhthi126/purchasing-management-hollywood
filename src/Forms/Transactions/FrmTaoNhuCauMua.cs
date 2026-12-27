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
    public sealed class FrmTaoNhuCauMua : Form
    {
        private readonly ComboBox cboOrder = new ComboBox();
        private readonly Label lblInfo = new Label();
        private readonly TextBox txtNote = new TextBox();
        private readonly Button btnSave = new Button();
        private readonly Button btnCancel = new Button();
        private readonly List<OrderChoice> orders = new List<OrderChoice>();
        private bool updatingCombo;
        private bool saving;

        private sealed class OrderChoice
        {
            public string Code;
            public string Customer;
            public string Display;
            public int ProductCount;
            public DateTime DueDate;
            public override string ToString() { return Display; }
        }

        public FrmTaoNhuCauMua()
        {
            Theme.Apply(this);
            Text = "Tạo nhu cầu từ đơn hàng khách";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(860, 460);
            MinimumSize = new Size(730, 420);
            // Không đặt MaximumSize: tránh giới hạn kích thước vùng nội dung
            // khi Windows đang dùng DPI/scaling lớn hơn 100%.
            MaximizeBox = true;
            MinimizeBox = false;
            ShowInTaskbar = false;

            // Bố cục tự co giãn, không dùng tọa độ cố định cho từng control.
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 6,
                Padding = new Padding(32, 24, 32, 24),
                BackColor = Theme.Canvas
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            int line = Math.Max(16, Font.Height);
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, line * 3 + 12));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, line * 3 + 12));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(layout);

            var title = new Label
            {
                Text = "Tạo nhu cầu mua",
                Font = Theme.PageTitle,
                ForeColor = Theme.Ink,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 12),
                UseMnemonic = false
            };
            layout.Controls.Add(title, 0, 0);
            layout.SetColumnSpan(title, 2);

            var subtitle = new Label
            {
                Text = "Chọn đơn hàng khách. Mã nhu cầu, ngày lập, người lập và trạng thái được hệ thống tự ghi nhận.",
                ForeColor = Theme.Muted,
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.TopLeft,
                Margin = new Padding(0, 0, 0, 8),
                UseMnemonic = false
            };
            layout.Controls.Add(subtitle, 0, 1);
            layout.SetColumnSpan(subtitle, 2);

            layout.Controls.Add(FieldLabel("Đơn hàng khách *"), 0, 2);
            cboOrder.Dock = DockStyle.Fill;
            cboOrder.Margin = new Padding(0, 4, 0, 4);
            cboOrder.DropDownStyle = ComboBoxStyle.DropDown;
            cboOrder.AutoCompleteMode = AutoCompleteMode.None;
            cboOrder.AutoCompleteSource = AutoCompleteSource.None;
            cboOrder.IntegralHeight = false;
            cboOrder.MaxDropDownItems = 10;
            cboOrder.Sorted = false;
            cboOrder.TabIndex = 0;
            cboOrder.TextUpdate += delegate { FilterOrders(); };
            cboOrder.SelectedIndexChanged += delegate { if (!updatingCombo) UpdateInfo(); };
            cboOrder.SelectionChangeCommitted += delegate { if (!updatingCombo) UpdateInfo(); };
            cboOrder.DropDown += delegate
            {
                if (updatingCombo) return;
                string value = cboOrder.Text;
                // Bấm mũi tên khi chưa tìm hoặc đã chọn: hiện toàn bộ danh sách.
                if (string.IsNullOrWhiteSpace(value) || FindOrder(value) != null)
                {
                    if (cboOrder.Items.Count != orders.Count)
                        SetItems(orders, value, value.Length, 0, false);
                }
                cboOrder.DropDownWidth = Math.Max(cboOrder.Width, 500);
                cboOrder.DropDownHeight = cboOrder.ItemHeight * Math.Max(1, Math.Min(10, cboOrder.Items.Count)) + 4;
            };
            cboOrder.DropDownClosed += delegate { if (!updatingCombo) UpdateInfo(); };
            layout.Controls.Add(cboOrder, 1, 2);

            lblInfo.Dock = DockStyle.Fill;
            lblInfo.AutoSize = false;
            lblInfo.ForeColor = Theme.Muted;
            lblInfo.UseMnemonic = false;
            lblInfo.TextAlign = ContentAlignment.TopLeft;
            lblInfo.Margin = new Padding(0, 5, 0, 8);
            layout.Controls.Add(lblInfo, 1, 3);

            layout.Controls.Add(FieldLabel("Ghi chú"), 0, 4);
            txtNote.Dock = DockStyle.Fill;
            txtNote.Margin = new Padding(0, 5, 0, 8);
            txtNote.Multiline = true;
            txtNote.ScrollBars = ScrollBars.Vertical;
            txtNote.TabIndex = 1;
            layout.Controls.Add(txtNote, 1, 4);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = new Padding(0, 12, 0, 0)
            };
            btnSave.Text = "Tạo nhu cầu";
            btnSave.Size = new Size(150, 42);
            btnSave.MinimumSize = new Size(150, 42);
            btnSave.Margin = new Padding(8, 0, 0, 0);
            btnSave.TabIndex = 0;
            Theme.StylePrimary(btnSave);
            btnSave.Enabled = false;
            btnSave.Click += delegate { Save(); };
            buttons.Controls.Add(btnSave);

            btnCancel.Text = "Đóng";
            btnCancel.Size = new Size(115, 42);
            btnCancel.MinimumSize = new Size(115, 42);
            btnCancel.Margin = new Padding(0);
            btnCancel.TabIndex = 1;
            Theme.StyleSecondary(btnCancel);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Click += delegate { Close(); };
            buttons.Controls.Add(btnCancel);
            layout.Controls.Add(buttons, 0, 5);
            layout.SetColumnSpan(buttons, 2);

            AcceptButton = btnSave;
            CancelButton = btnCancel;
            Shown += delegate { LoadOrders(); cboOrder.Focus(); };
        }

        private Label FieldLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                ForeColor = Theme.Ink,
                Margin = new Padding(0, 9, 12, 4),
                UseMnemonic = false
            };
        }


        private void LoadOrders()
        {
            try
            {
                DataTable dt = Db.Query(@"
            SELECT d.MaDHK,
                   RTRIM(d.MaDHK)
                   + N' - ' + RTRIM(k.TenKH)
                   + N' - Giao '
                   + CONVERT(nvarchar(10), d.NgayGiaoYeuCau, 103)
                   AS Display,
                   k.TenKH,
                   d.NgayTiepNhan,
                   d.NgayGiaoYeuCau,
                   COUNT(c.MaSP) AS SoSanPham
            FROM DONHANGKHACH d
            JOIN KHACHHANG k ON k.MaKH = d.MaKH
            LEFT JOIN CHITIETDONHANGKHACH c
                ON c.MaDHK = d.MaDHK
            WHERE NOT EXISTS
            (
                SELECT 1
                FROM NHUCAUMUA n
                WHERE n.MaDHK = d.MaDHK
            )
            GROUP BY d.MaDHK,
                     k.TenKH,
                     d.NgayTiepNhan,
                     d.NgayGiaoYeuCau
            HAVING COUNT(c.MaSP) > 0
            ORDER BY d.NgayGiaoYeuCau, d.MaDHK");

                orders.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    orders.Add(new OrderChoice
                    {
                        Code = Convert.ToString(row["MaDHK"]).Trim(),
                        Customer = Convert.ToString(row["TenKH"]).Trim(),
                        Display = Convert.ToString(row["Display"]).Trim(),
                        ProductCount = Convert.ToInt32(row["SoSanPham"]),
                        DueDate = Convert.ToDateTime(row["NgayGiaoYeuCau"])
                    });
                }

                SetItems(orders, "", 0, 0, false);
                UpdateInfo();
            }
            catch (Exception ex)
            {
                btnSave.Enabled = false;

                AppMessage.Show(
                    ErrorHandler.UserMessage(ex),
                    "Không tải được đơn hàng khách",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private static string NormalizeSearch(string text)
        {
            var sb = new StringBuilder();
            foreach (char ch in (text ?? "").Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                    sb.Append(ch);
            return sb.ToString().Normalize(NormalizationForm.FormC)
                .Replace('đ', 'd').Replace('Đ', 'D').ToLowerInvariant().Trim();
        }

        private OrderChoice FindOrder(string value)
        {
            // Chỉ chấp nhận đúng mã đơn hoặc đúng nội dung của một đơn hợp lệ.
            string text = (value ?? "").Trim();
            return orders.Find(x => string.Equals(x.Display, text, StringComparison.OrdinalIgnoreCase)
                || string.Equals(x.Code, text, StringComparison.OrdinalIgnoreCase));
        }

        private void FilterOrders()
        {
            if (updatingCombo || saving) return;
            string value = cboOrder.Text;
            int caret = cboOrder.SelectionStart;
            int length = cboOrder.SelectionLength;
            string key = NormalizeSearch(value);
            List<OrderChoice> matches = orders.FindAll(x => NormalizeSearch(x.Display).Contains(key));
            SetItems(matches, value, caret, length, true);
            UpdateInfo();
        }

        private void SetItems(List<OrderChoice> items, string value, int caret, int selectionLength, bool showList)
        {
            updatingCombo = true;
            cboOrder.BeginUpdate();
            try
            {
                cboOrder.Items.Clear();
                cboOrder.Items.AddRange(items.ToArray());
                cboOrder.SelectedIndex = -1;
                cboOrder.Text = value;
                if (showList && cboOrder.Focused)
                {
                    cboOrder.DropDownWidth = Math.Max(cboOrder.Width, 500);
                    cboOrder.DropDownHeight = cboOrder.ItemHeight * Math.Max(1, Math.Min(10, items.Count)) + 4;
                    cboOrder.DroppedDown = items.Count > 0;
                }
                // Giữ nguyên chữ và vị trí con trỏ sau khi lọc danh sách.
                if (cboOrder.Text != value) cboOrder.Text = value;
                cboOrder.SelectionStart = Math.Min(caret, cboOrder.Text.Length);
                cboOrder.SelectionLength = Math.Min(selectionLength, cboOrder.Text.Length - cboOrder.SelectionStart);
            }
            finally
            {
                cboOrder.EndUpdate();
                updatingCombo = false;
            }
        }


        private void UpdateInfo()
        {
            OrderChoice row = FindOrder(cboOrder.Text);

            btnSave.Enabled = row != null && !saving;

            if (row != null)
            {
                lblInfo.Text =
                    row.Customer
                    + " - " + row.ProductCount + " sản phẩm"
                    + " - Hạn giao: "
                    + row.DueDate.ToString("dd/MM/yyyy");
            }
            else if (orders.Count == 0)
            {
                lblInfo.Text =
                    "Không còn đơn khách đủ điều kiện. " +
                    "Đơn phải có sản phẩm và chưa phát sinh nhu cầu mua.";
            }
            else if (cboOrder.Items.Count == 0)
            {
                lblInfo.Text =
                    "Không tìm thấy đơn hàng khách phù hợp.";
            }
            else
            {
                lblInfo.Text = "";
            }
        }


        private void Save()
        {
            if (saving) return;
            OrderChoice selected = FindOrder(cboOrder.Text);
            if (selected == null)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chọn đơn hàng khách cần tính nhu cầu.");
                return;
            }
            if (string.IsNullOrWhiteSpace(Session.MaNV))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Phiên đăng nhập không xác định được nhân viên lập nhu cầu.");
                return;
            }

            saving = true;
            btnSave.Enabled = false;
            string code = null;
            string maDhk = selected.Code;
            try
            {
                using (SqlConnection c = Db.Open())
                using (SqlTransaction tx = c.BeginTransaction())
                {
                    try
                    {
                        using (var check = new SqlCommand("SELECT COUNT(*) FROM NHUCAUMUA WHERE MaDHK=@d", c, tx))
                        {
                            check.Parameters.AddWithValue("@d", maDhk);
                            if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                                throw new InvalidOperationException("Đơn hàng này đã phát sinh nhu cầu mua.");
                        }
                        code = CodeGenerator.Next(c, tx, "NHUCAUMUA", "MaNhuCau", "NC", 3);
                        using (var cmd = new SqlCommand(@"INSERT INTO NHUCAUMUA(MaNhuCau,NgayLap,TrangThai,GhiChu,MaDHK,MaNV)
                                                        VALUES(@m,CAST(GETDATE() AS date),N'Chờ tính nhu cầu',@g,@d,@nv)", c, tx))
                        {
                            cmd.Parameters.AddWithValue("@m", code);
                            cmd.Parameters.AddWithValue("@g", string.IsNullOrWhiteSpace(txtNote.Text) ? (object)DBNull.Value : txtNote.Text.Trim());
                            cmd.Parameters.AddWithValue("@d", maDhk);
                            cmd.Parameters.AddWithValue("@nv", Session.MaNV);
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                saving = false;
                UpdateInfo();
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không thể tạo nhu cầu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ghi nhật ký sau khi commit; nếu nhật ký lỗi, không báo nhầm rằng dữ liệu chưa lưu.
            string message = "Đã tạo " + code + ". Chọn nhu cầu và bấm Tính / cập nhật nhu cầu để hệ thống tính vật tư theo BOM.";
            MessageBoxIcon icon = MessageBoxIcon.Information;
            try
            {
                Db.Log("Tạo nhu cầu mua", code, "Khởi tạo từ đơn hàng khách " + maDhk + ".");
            }
            catch (Exception ex)
            {
                message += "\r\n\r\nNhu cầu đã lưu nhưng chưa ghi được nhật ký: " + QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex);
                icon = MessageBoxIcon.Warning;
            }
            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(message, "HOLLY WOOD", MessageBoxButtons.OK, icon);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
