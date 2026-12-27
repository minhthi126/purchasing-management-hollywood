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
    public partial class FrmNhuCauMua : QuanLyMuaHangHollyWoodFurniture.Forms.WorkflowFormBase
    {
        public FrmNhuCauMua()
        {
            InitializeComponent();
            Configure("Nhu cầu mua hàng",
                @"SELECT n.MaNhuCau,n.NgayLap,n.MaDHK,d.NgayGiaoYeuCau,
                         nv.HoTen AS NguoiLap,n.TrangThai,n.GhiChu
                  FROM NHUCAUMUA n
                  JOIN DONHANGKHACH d ON d.MaDHK=n.MaDHK
                  JOIN NHANVIEN nv ON nv.MaNV=n.MaNV
                  ORDER BY n.MaNhuCau ASC", "TÍNH / CẬP NHẬT NHU CẦU");
            SetHint("Lập nhu cầu từ đơn khách, tính vật tư theo BOM và kiểm tra trước khi lập đơn đặt mua.");
            UiKit.SetCue(txtSearch, "Tìm mã nhu cầu, mã đơn khách, trạng thái...");
        }

        private bool CoQuyenTinh()
        {
            return Security.HasRole("VT001", "VT002", "VT007", "VT008");
        }

        protected override void OnNew()
        {
            if (!CoQuyenTinh())
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chỉ bộ phận Kế hoạch/Thu mua hoặc Quản trị hệ thống được khởi tạo nhu cầu mua.");
                return;
            }
            using (var f = new FrmTaoNhuCauMua())
                if (f.ShowDialog(this) == DialogResult.OK) LoadData();
        }

        protected override void OnOpen()
        {
            DataRow r = CurrentRow();
            if (r == null) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chọn nhu cầu cần xem."); return; }
            try { ShowDetail(Convert.ToString(r["MaNhuCau"])); }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không thể mở nhu cầu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void OnAction()
        {
            DataRow r = CurrentRow();
            if (r == null) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chọn nhu cầu cần tính."); return; }
            if (!CoQuyenTinh()) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Bạn không có quyền tính nhu cầu mua."); return; }
            string maNhuCau = Convert.ToString(r["MaNhuCau"]);
            try
            {
                if (Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM VW_NHUCAUDATMUA WHERE MaNhuCau=@m", new SqlParameter("@m", maNhuCau))) > 0)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Nhu cầu đã được phân bổ vào đơn đặt mua. Chỉ được xem, không tính lại.");
                    ShowDetail(maNhuCau);
                    return;
                }
                if (Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM CHITIETNHUCAUMUA WHERE MaNhuCau=@m", new SqlParameter("@m", maNhuCau))) > 0 &&
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this, "Tính lại " + maNhuCau + " theo BOM đang áp dụng hiện tại? Kết quả tính cũ sẽ được thay thế nếu đủ điều kiện.", "Xác nhận tính lại", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    return;
                using (SqlConnection connection = Db.Open())
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        const string sql = @"
IF NOT EXISTS (SELECT 1 FROM NHUCAUMUA WHERE MaNhuCau=@m)
    THROW 51060, N'Không tìm thấy nhu cầu mua.', 1;
IF EXISTS (SELECT 1 FROM NHUCAUMUA WHERE MaNhuCau=@m AND TrangThai NOT IN (N'Chờ tính nhu cầu',N'Đã xác nhận'))
    THROW 51061, N'Trạng thái hiện tại không cho phép tính lại nhu cầu.', 1;
IF EXISTS (SELECT 1 FROM VW_NHUCAUDATMUA WHERE MaNhuCau=@m)
    THROW 51062, N'Nhu cầu đã được phân bổ vào đơn đặt mua, không thể tính lại.', 1;
IF EXISTS (SELECT 1 FROM CHITIETNHUCAUMUA WHERE MaNhuCau=@m AND SoLuongDuSuDung>0)
    THROW 51063, N'Nhu cầu đã ghi nhận lượng dư sử dụng. Không tự tính lại để tránh mất dữ liệu.', 1;
IF NOT EXISTS (SELECT 1 FROM NHUCAUMUA n JOIN CHITIETDONHANGKHACH c ON c.MaDHK=n.MaDHK WHERE n.MaNhuCau=@m)
    THROW 51064, N'Đơn hàng khách chưa có sản phẩm.', 1;
IF EXISTS (
    SELECT 1 FROM NHUCAUMUA n JOIN CHITIETDONHANGKHACH c ON c.MaDHK=n.MaDHK
    WHERE n.MaNhuCau=@m AND NOT EXISTS (
        SELECT 1 FROM DINHMUCNGUYENVATLIEU b WHERE b.MaSP=c.MaSP AND b.TrangThai=N'Đang áp dụng'
        AND EXISTS (SELECT 1 FROM CHITIETDINHMUC d WHERE d.MaDinhMuc=b.MaDinhMuc)))
    THROW 51065, N'Có sản phẩm chưa có BOM đang áp dụng hoặc BOM chưa có vật tư.', 1;
IF EXISTS (
    SELECT c.MaSP FROM NHUCAUMUA n JOIN CHITIETDONHANGKHACH c ON c.MaDHK=n.MaDHK
    JOIN DINHMUCNGUYENVATLIEU b ON b.MaSP=c.MaSP AND b.TrangThai=N'Đang áp dụng'
    WHERE n.MaNhuCau=@m GROUP BY c.MaSP HAVING COUNT(*)>1)
    THROW 51066, N'Có sản phẩm có nhiều BOM đang áp dụng. Cần kiểm tra lại.', 1;

DELETE FROM NHUCAUDINHMUC WHERE MaNhuCau = @m;
DELETE FROM CHITIETNHUCAUMUA WHERE MaNhuCau = @m;

;WITH B AS
(
    SELECT c.MaSP,
           b.MaDinhMuc,
           ROW_NUMBER() OVER
           (
               PARTITION BY c.MaSP
               ORDER BY CASE WHEN b.TrangThai = N'Đang áp dụng' THEN 0 ELSE 1 END, b.PhienBan DESC, b.NgayLap DESC
           ) AS rn
    FROM NHUCAUMUA n
    JOIN CHITIETDONHANGKHACH c ON c.MaDHK = n.MaDHK
    JOIN DINHMUCNGUYENVATLIEU b ON b.MaSP = c.MaSP AND b.TrangThai = N'Đang áp dụng'
    WHERE n.MaNhuCau = @m
)
INSERT INTO NHUCAUDINHMUC(MaNhuCau, MaDinhMuc)
SELECT @m, MaDinhMuc
FROM B
WHERE rn = 1;

INSERT INTO CHITIETNHUCAUMUA
(
    MaNhuCau,
    MaNVL,
    SoLuongTheoNhuCau,
    SoLuongDuSuDung,
    SoLuongCanMua
)
SELECT @m,
       x.MaNVL,
       ROUND(SUM(x.SoLuongDat * x.SoLuongSuDung),2),
       0,
       CEILING(ROUND(SUM(x.SoLuongDat * x.SoLuongSuDung),2))
FROM
(
    SELECT c.SoLuongDat,
           b.MaNVL,
           b.SoLuongSuDung
    FROM NHUCAUMUA n
    JOIN CHITIETDONHANGKHACH c ON c.MaDHK = n.MaDHK
    JOIN NHUCAUDINHMUC l ON l.MaNhuCau = n.MaNhuCau
    JOIN DINHMUCNGUYENVATLIEU h ON h.MaDinhMuc = l.MaDinhMuc AND h.MaSP = c.MaSP
    JOIN CHITIETDINHMUC b ON b.MaDinhMuc = h.MaDinhMuc
    WHERE n.MaNhuCau = @m
) x JOIN NGUYENVATLIEU v ON v.MaNVL=x.MaNVL
GROUP BY x.MaNVL,v.DonViTinh;

IF NOT EXISTS (SELECT 1 FROM CHITIETNHUCAUMUA WHERE MaNhuCau=@m)
    THROW 51067, N'Không có kết quả tính vật tư.', 1;

UPDATE NHUCAUMUA
SET TrangThai = N'Đã xác nhận'
WHERE MaNhuCau = @m;";
                        using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@m", maNhuCau);
                            command.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                    catch
                    {
                        try { if (transaction.Connection != null) transaction.Rollback(); } catch (InvalidOperationException) { } catch (SqlException) { }
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không thể tính nhu cầu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Đã commit: lỗi nhật ký / hiển thị không có nghĩa là tính toán thất bại.
            try { Db.Log("Tính nhu cầu nguyên vật liệu", maNhuCau, "Tính theo BOM đang áp dụng và lưu liên kết phiên bản."); }
            catch (Exception ex) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đã tính nhu cầu, nhưng không ghi được nhật ký: " + QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex)); }
            LoadData();
            try { ShowDetail(maNhuCau); }
            catch (Exception ex) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đã tính nhu cầu, nhưng không mở được bảng kết quả: " + QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex)); }
        }

        private void ShowDetail(string ma)
        {
            DataTable header = Db.Query(@"SELECT n.MaNhuCau,n.MaDHK,n.NgayLap,n.TrangThai,n.GhiChu,
                        d.NgayGiaoYeuCau,k.TenKH,nv.HoTen AS NguoiLap
                  FROM NHUCAUMUA n JOIN DONHANGKHACH d ON d.MaDHK=n.MaDHK
                  JOIN KHACHHANG k ON k.MaKH=d.MaKH JOIN NHANVIEN nv ON nv.MaNV=n.MaNV
                  WHERE n.MaNhuCau=@m", new SqlParameter("@m", ma));
            if (header.Rows.Count == 0) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Không tìm thấy nhu cầu."); return; }
            DataRow h = header.Rows[0];
            DataTable materials = Db.Query(@"SELECT c.MaNVL,v.TenNVL,v.DonViTinh,
                        c.SoLuongTheoNhuCau,c.SoLuongDuSuDung,c.SoLuongCanMua,
                        CAST(ISNULL(p.SL,0) AS decimal(18,2)) AS SoLuongPhanBo,
                        CAST(CASE WHEN c.SoLuongCanMua>ISNULL(p.SL,0) THEN c.SoLuongCanMua-ISNULL(p.SL,0) ELSE 0 END AS decimal(18,2)) AS SoLuongConCanMua
                  FROM CHITIETNHUCAUMUA c JOIN NGUYENVATLIEU v ON v.MaNVL=c.MaNVL
                  OUTER APPLY (SELECT SUM(a.SoLuongPhanBo) SL FROM VW_NHUCAUDATMUA a
                               WHERE a.MaNhuCau=c.MaNhuCau AND a.MaNVL=c.MaNVL) p
                  WHERE c.MaNhuCau=@m ORDER BY c.MaNVL", new SqlParameter("@m", ma));
            DataTable sources = Db.Query(@"SELECT c.MaSP,s.TenSP,c.SoLuongDat,b.MaDinhMuc,b.PhienBan,
                        x.MaNVL,v.TenNVL,v.DonViTinh,x.SoLuongSuDung,
                        CAST(c.SoLuongDat*x.SoLuongSuDung AS decimal(28,4)) AS NhuCauLyThuyet
                  FROM NHUCAUMUA n JOIN CHITIETDONHANGKHACH c ON c.MaDHK=n.MaDHK
                  JOIN SANPHAM s ON s.MaSP=c.MaSP
                  JOIN NHUCAUDINHMUC l ON l.MaNhuCau=n.MaNhuCau
                  JOIN DINHMUCNGUYENVATLIEU b ON b.MaDinhMuc=l.MaDinhMuc AND b.MaSP=c.MaSP
                  JOIN CHITIETDINHMUC x ON x.MaDinhMuc=b.MaDinhMuc
                  JOIN NGUYENVATLIEU v ON v.MaNVL=x.MaNVL
                  WHERE n.MaNhuCau=@m ORDER BY c.MaSP,x.MaNVL", new SqlParameter("@m", ma));
            string info = "Đơn khách: " + h["MaDHK"] + "  •  " + h["TenKH"] +
                "  •  Hạn giao: " + Convert.ToDateTime(h["NgayGiaoYeuCau"]).ToString("dd/MM/yyyy") +
                Environment.NewLine + "Ngày lập: " + Convert.ToDateTime(h["NgayLap"]).ToString("dd/MM/yyyy") +
                "  •  Người lập: " + h["NguoiLap"] + "  •  Trạng thái: " + h["TrangThai"];
            bool remaining = false;
            foreach (DataRow r in materials.Rows)
                if (Convert.ToDecimal(r["SoLuongConCanMua"]) > 0) remaining = true;

            using (var f = new Form())
            {
                Theme.Apply(f);
                f.Text = "Chi tiết nhu cầu mua - " + ma;
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(1120, 660);
                f.MinimumSize = new Size(620, 420);
                f.ShowInTaskbar = false;
                var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 1, RowCount = 5 };
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                f.Controls.Add(layout);
                var title = new Label { Text = "Chi tiết nhu cầu mua · " + ma, AutoSize = true, Font = Theme.PageTitle, ForeColor = Theme.Ink, Margin = new Padding(0, 0, 0, 10), UseMnemonic = false };
                layout.Controls.Add(title, 0, 0);
                var subtitle = new Label { Text = info, AutoSize = true, ForeColor = Theme.Muted, Margin = new Padding(0, 0, 0, 8), UseMnemonic = false };
                layout.Controls.Add(subtitle, 0, 1);
                string hint = materials.Rows.Count == 0 ? "Chưa có vật tư được tính. Đóng cửa sổ và bấm TÍNH / CẬP NHẬT NHU CẦU." :
                    "Số loại vật tư: " + materials.Rows.Count + "  •  Đã phân bổ gồm cả đơn nháp; chưa phân bổ là lượng còn cần lập đơn. Không cộng các đơn vị tính khác nhau.";
                if (!string.IsNullOrWhiteSpace(Convert.ToString(h["GhiChu"]))) hint += Environment.NewLine + "Ghi chú: " + h["GhiChu"];
                var caption = new Label { Text = hint, AutoSize = true, ForeColor = Theme.Ink, Margin = new Padding(0, 0, 0, 12), UseMnemonic = false };
                layout.Controls.Add(caption, 0, 2);
                var tabs = new TabControl
                {
                    Dock = DockStyle.Fill,
                    Font = f.Font,
                    Margin = new Padding(0)
                };

                var p1 = new TabPage("Nhu cầu nguyên vật liệu")
                {
                    BackColor = Color.White,
                    Padding = new Padding(0),
                    UseVisualStyleBackColor = false
                };

                var p2 = new TabPage("Căn cứ tính theo BOM")
                {
                    BackColor = Color.White,
                    Padding = new Padding(0),
                    UseVisualStyleBackColor = false
                };

                tabs.TabPages.Add(p1);
                tabs.TabPages.Add(p2);

                StyleDetailTabs(tabs);

                layout.Controls.Add(tabs, 0, 3);
                DataGridView g1 = MakeGrid(materials);
                DataGridView g2 = MakeGrid(sources);
                p1.Controls.Add(g1); p2.Controls.Add(g2);
                g1.Columns["MaNVL"].HeaderText = "Mã vật tư";
                g1.Columns["DonViTinh"].HeaderText = "ĐVT";
                g1.Columns["SoLuongTheoNhuCau"].HeaderText = "Nhu cầu lý thuyết";
                g1.Columns["SoLuongDuSuDung"].HeaderText = "Lượng dư sử dụng";
                g1.Columns["SoLuongCanMua"].HeaderText = "Cần mua";
                g1.Columns["SoLuongPhanBo"].HeaderText = "Đã phân bổ";
                g1.Columns["SoLuongConCanMua"].HeaderText = "Chưa phân bổ";
                g2.Columns["SoLuongDat"].HeaderText = "SL sản phẩm";
                g2.Columns["SoLuongSuDung"].HeaderText = "Định mức/SP";
                g2.Columns["NhuCauLyThuyet"].HeaderText = "Nhu cầu lý thuyết";
                g2.Columns["NhuCauLyThuyet"].DefaultCellStyle.Format = "#,##0.####";
                g2.Columns["NhuCauLyThuyet"].DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
                var buttons = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    FlowDirection = FlowDirection.RightToLeft,
                    WrapContents = true,
                    Padding = new Padding(0, 12, 0, 0)
                };
                layout.Controls.Add(buttons, 0, 4);
                var close = DetailButton("Đóng", false, 100);
                close.DialogResult = DialogResult.Cancel; f.CancelButton = close;
                var print = DetailButton("In", false, 90);
                print.Click += delegate {
                    QuanLyMuaHangHollyWoodFurniture.Forms.FrmBaoCaoPreview.ShowGrid(f,
                    (tabs.SelectedIndex == 0 ? "Chi tiết nhu cầu mua " : "Căn cứ tính BOM ") + ma,
                    tabs.SelectedIndex == 0 ? g1 : g2, info);
                };
                var purchase = DetailButton("Mở đơn đặt mua", true, 160);
                purchase.Enabled = remaining && Convert.ToString(h["TrangThai"]) == "Đã xác nhận" && Security.HasRole("VT001", "VT002", "VT008");
                purchase.Click += delegate
                {
                    // Mở trực tiếp form lập đơn với đúng mã nhu cầu đang xem.
                    using (var po = new FrmLapDonDatMuaTuNhuCau(ma))
                    {
                        if (po.ShowDialog(f) != DialogResult.OK) return;
                    }
                    // Đóng bảng cũ để không hiển thị số phân bổ đã lỗi thời.
                    f.DialogResult = DialogResult.OK;
                    f.Close();
                };
                var surplus = DetailButton("Cập nhật lượng dư", false, 175);
                bool hasAllocation = false;
                foreach (DataRow item in materials.Rows)
                    if (Convert.ToDecimal(item["SoLuongPhanBo"]) > 0) hasAllocation = true;

                // Bảng vẫn chỉ đọc; mọi thay đổi đi qua hộp thoại có kiểm tra.
                g1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                g1.MultiSelect = false;
                Action updateButtons = delegate
                {
                    surplus.Enabled = CoQuyenTinh() && !hasAllocation &&
                        Convert.ToString(h["TrangThai"]) == "Đã xác nhận" &&
                        tabs.SelectedIndex == 0 && g1.CurrentRow != null &&
                        g1.CurrentRow.DataBoundItem is DataRowView;
                    bool hasRemaining = false;
                    foreach (DataRow item in materials.Rows)
                        if (Convert.ToDecimal(item["SoLuongConCanMua"]) > 0) hasRemaining = true;
                    purchase.Enabled = hasRemaining && Convert.ToString(h["TrangThai"]) == "Đã xác nhận" &&
                        Security.HasRole("VT001", "VT002", "VT008");
                };
                g1.SelectionChanged += delegate { updateButtons(); };
                tabs.SelectedIndexChanged += delegate { updateButtons(); };
                surplus.Click += delegate
                {
                    if (!surplus.Enabled || g1.CurrentRow == null) return;
                    var selected = g1.CurrentRow.DataBoundItem as DataRowView;
                    if (selected == null) return;
                    try
                    {
                        if (EditSurplus(f, ma, selected.Row)) updateButtons();
                    }
                    catch (Exception ex)
                    {
                        QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(f, QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không thể cập nhật lượng dư",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };
                buttons.Controls.Add(close); buttons.Controls.Add(print);
                buttons.Controls.Add(purchase); buttons.Controls.Add(surplus);
                updateButtons();
                Action wrap = delegate
                {
                    int w = Math.Max(200, layout.ClientSize.Width - layout.Padding.Horizontal - 16);
                    subtitle.MaximumSize = new Size(w, 0); caption.MaximumSize = new Size(w, 0);
                };
                layout.SizeChanged += delegate { wrap(); };
                f.Shown += delegate
                {
                    Rectangle work = Screen.FromControl(f).WorkingArea;
                    if (f.Width > work.Width || f.Height > work.Height) f.WindowState = FormWindowState.Maximized;
                    wrap();
                };
                wrap();
                if (f.ShowDialog(this) == DialogResult.OK) LoadData();
            }
        }

        // Cùng danh sách đơn vị đếm nguyên với Trigger FIX6 đã nâng cấp.
        private static bool IsCountUnit(string unit)
        {
            string[] units = { "Bộ", "Can", "Chai", "Chiếc", "Cuộn", "Cái", "Cặp", "Gói",
                               "Hộp", "PCS", "Thanh", "Túi", "Tấm", "Tờ" };
            foreach (string u in units)
                if (string.Equals(u, (unit ?? "").Trim(), StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private bool EditSurplus(Form owner, string ma, DataRow row)
        {
            if (!CoQuyenTinh()) throw new InvalidOperationException("Bạn không có quyền cập nhật lượng dư.");
            string material = Convert.ToString(row["MaNVL"]);
            string unit = Convert.ToString(row["DonViTinh"]);
            decimal need = Convert.ToDecimal(row["SoLuongTheoNhuCau"]);
            decimal oldSurplus = Convert.ToDecimal(row["SoLuongDuSuDung"]);
            bool integerUnit = IsCountUnit(unit);
            var vi = CultureInfo.GetCultureInfo("vi-VN");
            decimal value = oldSurplus;
            using (var dialog = new Form())
            {
                Theme.Apply(dialog);
                dialog.Text = "Cập nhật lượng dư sử dụng - " + material;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.ShowInTaskbar = false;
                dialog.ClientSize = new Size(720, 520);
                var panel = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    Padding = new Padding(20),
                    ColumnCount = 1,
                    RowCount = 10,
                    AutoScroll = true
                };
                panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                for (int i = 0; i < 8; i++) panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                // Hàng trống co giãn, hàng nút luôn có đủ chiều cao.
                panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                dialog.Controls.Add(panel);
                panel.Controls.Add(new Label
                {
                    Text = "Cập nhật lượng dư sử dụng",
                    Font = Theme.Title,
                    ForeColor = Theme.Ink,
                    AutoSize = true,
                    Margin = new Padding(0, 0, 0, 12)
                }, 0, 0);
                panel.Controls.Add(new Label
                {
                    Text = "Vật tư: " + material + " - " + row["TenNVL"],
                    AutoSize = true,
                    MaximumSize = new Size(650, 0),
                    UseMnemonic = false
                }, 0, 1);
                panel.Controls.Add(new Label
                {
                    Text = "Nhu cầu lý thuyết: " + need.ToString("#,##0.##", vi) + " " + unit,
                    AutoSize = true,
                    Margin = new Padding(0, 5, 0, 10),
                    UseMnemonic = false
                }, 0, 2);
                panel.Controls.Add(new Label
                {
                    Text = "Lượng dư sử dụng (" + unit + ")",
                    AutoSize = true,
                    UseMnemonic = false
                }, 0, 3);
                var input = new TextBox
                {
                    Dock = DockStyle.Top,
                    Text = oldSurplus.ToString("0.##", vi),
                    Margin = new Padding(0, 4, 0, 8),
                    MaxLength = 24
                };
                panel.Controls.Add(input, 0, 4);
                var preview = new Label
                {
                    AutoSize = true,
                    Font = Theme.SubTitle,
                    ForeColor = Theme.Ink,
                    MaximumSize = new Size(650, 0),
                    Margin = new Padding(0, 4, 0, 8)
                };
                panel.Controls.Add(preview, 0, 5);
                var validation = new Label
                {
                    AutoSize = true,
                    ForeColor = Theme.Red,
                    MaximumSize = new Size(650, 0),
                    Margin = new Padding(0, 0, 0, 5)
                };
                panel.Controls.Add(validation, 0, 6);
                var confirmed = new CheckBox
                {
                    AutoSize = true,
                    MaximumSize = new Size(650, 0),
                    Text = "Đã xác nhận lượng vật tư dư thực tế có thể sử dụng cho nhu cầu này.",
                    Margin = new Padding(0, 5, 0, 8)
                };
                panel.Controls.Add(confirmed, 0, 7);
                var actions = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    MinimumSize = new Size(0, 52),
                    Padding = new Padding(0, 8, 0, 4),
                    FlowDirection = FlowDirection.RightToLeft,
                    WrapContents = false
                };
                var cancel = DetailButton("Hủy", false, 90);
                cancel.DialogResult = DialogResult.Cancel;
                var save = DetailButton("Lưu", true, 100);
                actions.Controls.Add(cancel); actions.Controls.Add(save);
                panel.Controls.Add(actions, 0, 9);
                dialog.CancelButton = cancel; dialog.AcceptButton = save;

                Action validate = delegate
                {
                    string text = input.Text.Trim().Replace(',', '.');
                    decimal parsed;
                    string error = "";
                    if (!decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                            CultureInfo.InvariantCulture, out parsed))
                        error = "Nhập số hợp lệ, không dùng dấu phân cách hàng nghìn.";
                    else if (parsed < 0 || parsed > need)
                        error = "Lượng dư phải từ 0 đến " + need.ToString("#,##0.##", vi) + " " + unit + ".";
                    else if (integerUnit && parsed != decimal.Floor(parsed))
                        error = "Đơn vị đếm phải nhập số nguyên.";
                    else if (parsed != decimal.Round(parsed, 2))
                        error = "Chỉ nhập tối đa hai chữ số thập phân.";
                    validation.Text = error;
                    preview.Text = error.Length == 0 ? "Cần mua sau cập nhật: " +
                        decimal.Ceiling(need - parsed).ToString("#,##0", vi) + " " + unit : "Cần mua sau cập nhật: —";
                    value = parsed;
                    save.Enabled = error.Length == 0 && confirmed.Checked;
                };
                input.TextChanged += delegate { confirmed.Checked = false; validate(); };
                confirmed.CheckedChanged += delegate { validate(); };
                save.Click += delegate
                {
                    validate();
                    if (!save.Enabled) return;
                    dialog.DialogResult = DialogResult.OK;
                };
                dialog.Shown += delegate { input.Focus(); input.SelectAll(); };
                validate();
                if (dialog.ShowDialog(owner) != DialogResult.OK) return false;
            }
            if (value == oldSurplus) return false;
            SaveSurplus(ma, material, unit, need, oldSurplus, value);

            // Đã commit. Cập nhật dòng đang hiển thị; bản in sử dụng chính bảng này.
            decimal newPurchase = decimal.Ceiling(need - value);
            try
            {
                row["SoLuongDuSuDung"] = value;
                row["SoLuongCanMua"] = newPurchase;
                DataColumn remainingColumn = row.Table.Columns["SoLuongConCanMua"];
                bool wasReadOnly = remainingColumn.ReadOnly;
                try
                {
                    remainingColumn.ReadOnly = false;
                    row["SoLuongConCanMua"] = newPurchase;
                }
                finally { remainingColumn.ReadOnly = wasReadOnly; }
                row.AcceptChanges();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(owner, "Đã lưu lượng dư trong SQL nhưng chưa làm mới được bảng. Hãy đóng và mở lại chi tiết. " + QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex));
                owner.DialogResult = DialogResult.OK;
                owner.Close();
                return false;
            }
            try
            {
                Db.Log("Cập nhật lượng dư sử dụng", ma + " / " + material,
                    oldSurplus.ToString("0.##", vi) + " -> " + value.ToString("0.##", vi) + " " + unit +
                    "; Cần mua: " + newPurchase.ToString("0", vi));
            }
            catch (Exception ex) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(owner, "Đã lưu nhưng không ghi được nhật ký: " + QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex)); }
            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(owner, "Cập nhật lượng dư thành công.", "Nhu cầu mua",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        private void SaveSurplus(string ma, string material, string unit, decimal need, decimal oldSurplus, decimal value)
        {
            if (!CoQuyenTinh()) throw new InvalidOperationException("Bạn không có quyền cập nhật lượng dư.");
            if (value < 0 || value > need || value != decimal.Round(value, 2) ||
                (IsCountUnit(unit) && value != decimal.Floor(value)))
                throw new InvalidOperationException("Lượng dư không hợp lệ.");
            using (SqlConnection connection = Db.Open())
            using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
            {
                try
                {
                    const string sql = @"
SET NOCOUNT ON;
IF NOT EXISTS (SELECT 1 FROM dbo.NHUCAUMUA WITH (UPDLOCK,HOLDLOCK)
               WHERE MaNhuCau=@m AND TrangThai=N'Đã xác nhận')
    THROW 51080, N'Chỉ cập nhật lượng dư của nhu cầu đã xác nhận.', 1;
IF EXISTS (SELECT 1 FROM dbo.VW_NHUCAUDATMUA WITH (UPDLOCK,HOLDLOCK) WHERE MaNhuCau=@m)
    THROW 51081, N'Nhu cầu đã phân bổ vào đơn đặt mua, không thể sửa lượng dư.', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.CHITIETNHUCAUMUA c WITH (UPDLOCK,HOLDLOCK)
               JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=c.MaNVL
               WHERE c.MaNhuCau=@m AND c.MaNVL=@v AND c.SoLuongTheoNhuCau=@need
                 AND c.SoLuongDuSuDung=@old AND v.DonViTinh=@unit)
    THROW 51082, N'Dữ liệu đã thay đổi. Hãy đóng và mở lại chi tiết nhu cầu.', 1;
IF @du < 0 OR @du > @need
    THROW 51083, N'Lượng dư nằm ngoài phạm vi cho phép.', 1;
UPDATE dbo.CHITIETNHUCAUMUA
SET SoLuongDuSuDung=@du,
    SoLuongCanMua=CEILING(SoLuongTheoNhuCau-@du)
WHERE MaNhuCau=@m AND MaNVL=@v;
IF @@ROWCOUNT <> 1
    THROW 51084, N'Không cập nhật được đúng dòng vật tư.', 1;";
                    using (var command = new SqlCommand(sql, connection, transaction))
                    {
                        command.Parameters.Add("@m", SqlDbType.VarChar, 20).Value = ma;
                        command.Parameters.Add("@v", SqlDbType.VarChar, 20).Value = material;
                        command.Parameters.Add("@unit", SqlDbType.NVarChar, 100).Value = unit;
                        AddQuantity(command, "@need", need);
                        AddQuantity(command, "@old", oldSurplus);
                        AddQuantity(command, "@du", value);
                        command.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch
                {
                    try { if (transaction.Connection != null) transaction.Rollback(); }
                    catch (InvalidOperationException) { }
                    catch (SqlException) { }
                    throw;
                }
            }
        }

        private static void AddQuantity(SqlCommand command, string name, decimal value)
        {
            SqlParameter p = command.Parameters.Add(name, SqlDbType.Decimal);
            p.Precision = 18; p.Scale = 2; p.Value = value;
        }

        private static void StyleDetailTabs(TabControl tabs)
        {
            Color primary = Color.FromArgb(22, 74, 57);
            Color inactive = Color.FromArgb(231, 239, 234);
            Color border = Color.FromArgb(215, 225, 219);

            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.Appearance = TabAppearance.Normal;
            tabs.Padding = new Point(16, 6);

            int tabWidth = 220;

            foreach (TabPage page in tabs.TabPages)
            {
                int textWidth = TextRenderer.MeasureText(
                    page.Text, tabs.Font).Width;

                tabWidth = Math.Max(tabWidth, textWidth + 40);

                page.BackColor = Color.White;
                page.UseVisualStyleBackColor = false;
            }

            tabs.ItemSize = new Size(
                tabWidth,
                Math.Max(38, tabs.Font.Height + 20));

            tabs.DrawItem += delegate (object sender, DrawItemEventArgs e)
            {
                if (e.Index < 0 || e.Index >= tabs.TabPages.Count)
                    return;

                bool selected = e.Index == tabs.SelectedIndex;

                Rectangle rect = e.Bounds;
                rect.Width -= 2;
                rect.Height -= 1;

                if (rect.Width <= 0 || rect.Height <= 0)
                    return;

                Color backColor = selected ? primary : inactive;
                Color textColor = selected ? Color.White : primary;

                using (var brush = new SolidBrush(backColor))
                using (var pen = new Pen(selected ? primary : border))
                {
                    e.Graphics.FillRectangle(brush, rect);

                    e.Graphics.DrawRectangle(
                        pen,
                        rect.X,
                        rect.Y,
                        rect.Width - 1,
                        rect.Height - 1);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    tabs.TabPages[e.Index].Text,
                    tabs.Font,
                    rect,
                    textColor,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPrefix);
            };

            tabs.SelectedIndexChanged += delegate
            {
                tabs.Invalidate();
            };
        }

        private static DataGridView MakeGrid(DataTable dt)
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = true
            };
            Theme.StyleGrid(g);
            g.BindingContext = new BindingContext();
            g.DataSource = dt;
            GridPresentation.Apply(g);

            // Can giua tieu de va du lieu cua cac cot so luong / phien ban.
            foreach (DataGridViewColumn col in g.Columns)
            {
                string key = col.DataPropertyName;
                switch (key)
                {
                    case "SoLuongTheoNhuCau":
                    case "SoLuongDuSuDung":
                    case "SoLuongCanMua":
                    case "SoLuongPhanBo":
                    case "SoLuongConCanMua":
                    case "SoLuongDat":
                    case "SoLuongSuDung":
                    case "NhuCauLyThuyet":
                    case "PhienBan":
                        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        if (key != "PhienBan")
                        {
                            col.DefaultCellStyle.Format = key == "SoLuongCanMua" ? "#,##0" : "#,##0.##";
                            col.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
                        }
                        break;
                }
            }

            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            g.ScrollBars = ScrollBars.Both;
            return g;
        }

        private static Button DetailButton(string text, bool primary, int width)
        {
            var b = new Button
            {
                Text = text,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowOnly,
                MinimumSize = new Size(width, 38),
                Padding = new Padding(8, 0, 8, 0),
                Margin = new Padding(8, 0, 0, 0)
            };
            if (primary) Theme.StylePrimary(b); else Theme.StyleSecondary(b);
            return b;
        }
    }
}
