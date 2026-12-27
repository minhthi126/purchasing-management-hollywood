
using System;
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
    public class FrmThemVatTuBom : Form
    {
        readonly string maBieu;

        ComboBox cbo;
        TextBox txtQty;
        TextBox txtSearch;
        Label lblCount;

        DataTable danhSachVatTu;

        public FrmThemVatTuBom(string bom)
        {
            maBieu = bom;

            Theme.Apply(this);

            Text = "Thêm vật tư vào BOM";
            ClientSize = new Size(680, 330);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            // TIÊU ĐỀ
            Controls.Add(new Label
            {
                Text = "Thêm vật tư vào BOM",
                Font = Theme.PageTitle,
                ForeColor = Theme.Ink,
                AutoSize = true,
                Location = new Point(28, 22)
            });

            // Ô TÌM KIẾM VẬT TƯ
            Controls.Add(new Label
            {
                Text = "Tìm kiếm",
                Location = new Point(28, 95),
                Width = 125,
                ForeColor = Theme.Ink
            });

            txtSearch = new TextBox
            {
                Location = new Point(165, 90),
                Width = 465,
                TabIndex = 0
            };

            Controls.Add(txtSearch);

            // HƯỚNG DẪN TÌM KIẾM
            Controls.Add(new Label
            {
                Text = "Nhập mã, tên hoặc quy cách vật tư",
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(165, 120)
            });

            // DANH SÁCH VẬT TƯ
            Controls.Add(new Label
            {
                Text = "Vật tư",
                Location = new Point(28, 157),
                Width = 125,
                ForeColor = Theme.Ink
            });

            cbo = new ComboBox
            {
                Location = new Point(165, 152),
                Width = 465,
                DropDownWidth = 560,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Sorted = false,
                IntegralHeight = false,
                MaxDropDownItems = 10,
                DisplayMember = "Display",
                ValueMember = "MaNVL",
                TabIndex = 1
            };

            cbo.DropDown += (s, e) =>
            {
                int soDong = Math.Min(
                    10, Math.Max(1, cbo.Items.Count));

                cbo.DropDownHeight =
                    cbo.ItemHeight * soDong + 2;
            };

            Controls.Add(cbo);

            // HIỂN THỊ SỐ VẬT TƯ TÌM ĐƯỢC
            lblCount = new Label
            {
                Text = "Tìm thấy 0 vật tư",
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(165, 184)
            };

            Controls.Add(lblCount);

            // ĐỊNH MỨC NGUYÊN VẬT LIỆU
            Controls.Add(new Label
            {
                Text = "Định mức/SP",
                Location = new Point(28, 224),
                Width = 125,
                ForeColor = Theme.Ink
            });

            txtQty = new TextBox
            {
                Location = new Point(165, 219),
                Width = 180,
                Text = "1",
                TabIndex = 2
            };

            Controls.Add(txtQty);

            // NÚT THÊM VẬT TƯ
            var ok = new Button
            {
                Text = "Thêm vật tư",
                Location = new Point(470, 275),
                Size = new Size(160, 36),
                TabIndex = 3
            };

            Theme.StylePrimary(ok);

            ok.Click += (s, e) => Save();

            Controls.Add(ok);

            // NÚT ĐÓNG
            var close = new Button
            {
                Text = "Đóng",
                Location = new Point(355, 275),
                Size = new Size(105, 36),
                DialogResult = DialogResult.Cancel,
                TabIndex = 4
            };

            Theme.StyleSecondary(close);

            Controls.Add(close);

            CancelButton = close;

            // TỰ ĐỘNG TÌM KIẾM KHI NHẬP CHỮ
            txtSearch.TextChanged += (s, e) =>
            {
                FilterData();
            };

            // TẢI DỮ LIỆU KHI MỞ FORM
            Shown += (s, e) =>
            {
                LoadData();
                txtSearch.Focus();
            };
        }

        // TẢI DANH SÁCH NGUYÊN VẬT LIỆU
        private void LoadData()
        {
            try
            {
                danhSachVatTu = Db.Query(@"
                    SELECT
                        v.MaNVL,
                        v.TenNVL,
                        v.QuyCach,
                        v.MaNVL
                        + N' · '
                        + v.TenNVL
                        + N' · '
                        + ISNULL(v.QuyCach, N'') AS Display

                    FROM NGUYENVATLIEU v

                    WHERE v.TrangThai = N'Đang sử dụng'

                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM CHITIETDINHMUC c
                        WHERE c.MaDinhMuc = @b
                          AND c.MaNVL = v.MaNVL
                    )

                    ORDER BY v.MaNVL ASC",

                    new SqlParameter("@b", maBieu));

                FilterData();

                if (danhSachVatTu.Rows.Count == 0)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Không còn vật tư mới để thêm vào BOM.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không tải được danh sách vật tư",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CHUYỂN TIẾNG VIỆT CÓ DẤU THÀNH KHÔNG DẤU
        private string RemoveVietnameseSigns(string text)
        {
            if (string.IsNullOrEmpty(text))
                return "";

            string normalized =
                text.Normalize(NormalizationForm.FormD);

            StringBuilder result = new StringBuilder();

            foreach (char c in normalized)
            {
                UnicodeCategory category =
                    CharUnicodeInfo.GetUnicodeCategory(c);

                if (category != UnicodeCategory.NonSpacingMark)
                {
                    result.Append(c);
                }
            }

            return result.ToString()
                .Normalize(NormalizationForm.FormC)
                .Replace('đ', 'd')
                .Replace('Đ', 'D')
                .ToLowerInvariant();
        }

        // LỌC VẬT TƯ THEO TỪ KHÓA
        private void FilterData()
        {
            if (danhSachVatTu == null)
                return;

            string keyword = RemoveVietnameseSigns(
                txtSearch.Text.Trim());

            DataTable filtered =
                danhSachVatTu.Clone();

            foreach (DataRow row in danhSachVatTu.Rows)
            {
                string ma = RemoveVietnameseSigns(
                    Convert.ToString(row["MaNVL"]));

                string ten = RemoveVietnameseSigns(
                    Convert.ToString(row["TenNVL"]));

                string quyCach = RemoveVietnameseSigns(
                    Convert.ToString(row["QuyCach"]));

                string noiDung =
                    ma + " " + ten + " " + quyCach;

                if (string.IsNullOrEmpty(keyword)
                    || noiDung.Contains(keyword))
                {
                    filtered.ImportRow(row);
                }
            }

            cbo.BeginUpdate();

            try
            {
                cbo.DataSource = null;
                cbo.DisplayMember = "Display";
                cbo.ValueMember = "MaNVL";
                cbo.DataSource = filtered;

                // Không tự chọn vật tư ngoài ý muốn
                cbo.SelectedIndex = -1;
            }
            finally
            {
                cbo.EndUpdate();
            }

            if (filtered.Rows.Count == 0)
            {
                lblCount.Text =
                    "Không tìm thấy vật tư phù hợp.";

                lblCount.ForeColor = Theme.Red;
            }
            else
            {
                lblCount.Text =
                    "Tìm thấy "
                    + filtered.Rows.Count
                    + " vật tư";

                lblCount.ForeColor = Theme.Muted;
            }
        }

        // LƯU VẬT TƯ VÀO BOM
        private void Save()
        {
            try
            {
                if (cbo.SelectedIndex < 0
                    || cbo.SelectedValue == null)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Vui lòng chọn vật tư.",
                        "Thiếu thông tin",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    cbo.Focus();
                    return;
                }

                decimal q;

                if (!decimal.TryParse(
                        txtQty.Text,
                        NumberStyles.Number,
                        CultureInfo.CurrentCulture,
                        out q)
                    || q <= 0)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Định mức phải là số lớn hơn 0.",
                        "Định mức không hợp lệ",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtQty.Focus();
                    txtQty.SelectAll();
                    return;
                }

                string maNVL =
                    Convert.ToString(cbo.SelectedValue);

                Db.Execute(@"
                    INSERT INTO CHITIETDINHMUC
                    (
                        MaDinhMuc,
                        MaNVL,
                        SoLuongSuDung
                    )
                    VALUES
                    (
                        @b,
                        @v,
                        @q
                    )",

                    new SqlParameter("@b", maBieu),
                    new SqlParameter("@v", maNVL),
                    new SqlParameter("@q", q));

                Db.Log(
                    "Thêm vật tư BOM",
                    maBieu,
                    maNVL + " · định mức " + q);

                DialogResult = DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể thêm vật tư",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}
