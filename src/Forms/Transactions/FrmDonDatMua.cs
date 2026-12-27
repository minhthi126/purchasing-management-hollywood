using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using QuanLyMuaHangHollyWoodFurniture.UI;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public partial class FrmDonDatMua : QuanLyMuaHangHollyWoodFurniture.Forms.WorkflowFormBase
    {
        public FrmDonDatMua()
        {
            InitializeComponent();
            Configure("Đơn đặt mua", @"SELECT d.*,h.SoHopDong,n.TenNCC,nv.HoTen AS NguoiLap
                                      FROM DONDATMUA d
                                      JOIN HOPDONGMUA h ON h.MaHopDong=d.MaHopDong
                                      JOIN NHACUNGCAP n ON n.MaNCC=h.MaNCC
                                      JOIN NHANVIEN nv ON nv.MaNV=d.MaNV
                                      ORDER BY d.MaDonDatMua ASC", "TRÌNH DUYỆT");
            SetHint("Đơn được lập từ nhu cầu mua, duyệt cấp 1 bởi Trưởng phòng thu mua và cấp 2 bởi Giám đốc trước khi gửi nhà cung cấp.");
            KhoiTaoNutChinhSua();
            grid.DataBindingComplete += delegate { DdmFormatList(); };
            grid.SizeChanged += delegate { DdmFitColumns(grid); };
            DdmLayoutToolbar();
            grid.SelectionChanged += delegate { DdmUpdateActionButton(); };
            grid.DataBindingComplete += delegate { DdmUpdateActionButton(); };
            txtSearch.TextChanged += delegate { DdmUpdateActionButton(); };
            DdmUpdateActionButton();
        }

        protected override void LoadData()
        {
            base.LoadData();
            DdmFormatList();
            DdmUpdateActionButton();
            if (grid.Rows.Count > 0)
                grid.FirstDisplayedScrollingRowIndex = 0;
        }

        // Chỉ đổi nhãn nút theo trạng thái. OnAction vẫn kiểm tra quyền và
        // trạng thái như trước; nút chờ duyệt mở thông báo hướng dẫn.
        private void DdmUpdateActionButton()
        {
            if (btnAction == null || grid == null || IsDisposed) return;
            DataRow row = CurrentRow();
            string status = row == null ? "" : Convert.ToString(row["TrangThai"]).Trim();
            string text;
            switch (status)
            {
                case "Nháp": text = "TRÌNH DUYỆT"; break;
                case "Bị từ chối": text = "TRÌNH DUYỆT LẠI"; break;
                case "Chờ duyệt cấp 1": text = "CHỜ DUYỆT CẤP 1"; break;
                case "Chờ duyệt cấp 2": text = "CHỜ DUYỆT CẤP 2"; break;
                case "Đã phê duyệt": text = "GỬI NHÀ CUNG CẤP"; break;
                case "Đã gửi NCC": text = "ĐÃ GỬI NCC"; break;
                default: text = "XỬ LÝ ĐƠN"; break;
            }
            if (btnAction.Text != text) btnAction.Text = text;
            btnAction.Enabled = row != null;
        }

        private void DdmLayoutToolbar()
        {
            var actions = btnOpen.Parent as FlowLayoutPanel;
            var tools = actions == null ? null : actions.Parent as TableLayoutPanel;
            if (tools == null || tools.ColumnStyles.Count != 2) return;
            var host = tools.Parent;
            Action arrange = delegate
            {
                if (tools.IsDisposed || tools.ClientSize.Width <= 0) return;
                int buttons = actions.Padding.Horizontal + 8;
                foreach (Control c in actions.Controls)
                    buttons += Math.Max(c.MinimumSize.Width, c.GetPreferredSize(Size.Empty).Width) + c.Margin.Horizontal;
                int width = tools.ClientSize.Width - tools.Padding.Horizontal;
                bool narrow = width < buttons + 250;
                // Keep search wide; allow the toolbar to wrap on narrow screens.
                actions.WrapContents = narrow;
                tools.ColumnStyles[0].SizeType = SizeType.Absolute;
                tools.ColumnStyles[0].Width = narrow ? Math.Min(250, Math.Max(160, width / 3)) : Math.Max(250, width - buttons);
                tools.ColumnStyles[1].SizeType = SizeType.Percent;
                tools.ColumnStyles[1].Width = 100F;
                if (host != null) host.Height = narrow ? 122 : 82;
            };
            tools.SizeChanged += delegate { arrange(); };
            Shown += delegate { arrange(); };
            arrange();
        }

        private void DdmFormatList()
        {
            if (grid.Columns.Count == 0) return;
            grid.SuspendLayout();
            try
            {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                foreach (string key in new[] { "MaHopDong", "MaNV" })
                    if (grid.Columns.Contains(key)) grid.Columns[key].Visible = false;
                string[] keys = { "MaDonDatMua", "TenNCC", "SoHopDong", "NgayLap", "NgayGiaoYeuCau", "NguoiLap", "LanTrinh", "NgayGuiNCC", "TrangThai", "GhiChu" };
                string[] headings = { "Mã đơn\nđặt mua", "Nhà cung cấp", "Số hợp đồng", "Ngày lập", "Hạn giao", "Người lập", "Lần\ntrình", "Ngày gửi\nNCC", "Trạng thái", "Ghi chú" };
                int[] widths = { 78, 145, 150, 88, 88, 100, 52, 88, 110, 140 };
                for (int i = 0; i < keys.Length; i++)
                {
                    if (!grid.Columns.Contains(keys[i])) continue;
                    var c = grid.Columns[keys[i]];
                    c.DisplayIndex = i;
                    c.HeaderText = headings[i];
                    bool left = i == 1 || i == 2 || i == 5 || i == 9;
                    DdmColumn(grid, c, widths[i], left ? DataGridViewContentAlignment.MiddleLeft : DataGridViewContentAlignment.MiddleCenter, left && i != 2 || i == 8);
                }
                DdmFitColumns(grid);
            }
            finally { grid.ResumeLayout(true); }
        }

        // Local presentation helpers shared only by the purchase-order screens.
        internal static void DdmColumn(DataGridView g, DataGridViewColumn c, int minimum,
            DataGridViewContentAlignment alignment, bool wrap)
        {
            c.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Font font = c.DefaultCellStyle.Font ?? g.DefaultCellStyle.Font ?? g.Font;
            int unit = TextRenderer.MeasureText("0000000000", font).Width;
            int scaled = Math.Max(32, (int)Math.Ceiling(minimum * Math.Max(1.0, unit / 70.0)));
            if (c.ValueType == typeof(DateTime))
                scaled = Math.Max(scaled, TextRenderer.MeasureText("00/00/0000", font).Width + 18);
            c.MinimumWidth = scaled;
            c.Width = scaled;
            c.FillWeight = minimum;
            c.DefaultCellStyle.Alignment = alignment;
            c.HeaderCell.Style.Alignment = alignment;
            c.DefaultCellStyle.WrapMode = wrap ? DataGridViewTriState.True : DataGridViewTriState.False;
            c.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
            c.DefaultCellStyle.Padding = new Padding(5, 3, 5, 3);
            if (c.ValueType == typeof(DateTime) && c.DataPropertyName != "ThoiDiemXuLy")
                c.DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        internal static void DdmFitColumns(DataGridView g)
        {
            if (g == null || g.IsDisposed || g.Columns.Count == 0 || g.ClientSize.Width <= 0) return;
            int total = 0;
            foreach (DataGridViewColumn c in g.Columns) if (c.Visible) total += c.MinimumWidth;
            if (total <= 0) return;
            int available = Math.Max(total, g.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 3);
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            foreach (DataGridViewColumn c in g.Columns)
                if (c.Visible) c.Width = Math.Max(c.MinimumWidth, (int)((long)c.MinimumWidth * available / total));
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            g.ScrollBars = ScrollBars.Both;
            g.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        }

        protected override void OnNew()
        {
            if (!Security.HasRole("VT001", "VT002", "VT008"))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chỉ bộ phận Thu mua hoặc Quản trị hệ thống được lập đơn đặt mua.");
                return;
            }
            using (var f = new FrmLapDonDatMuaTuNhuCau())
                if (f.ShowDialog(this) == DialogResult.OK) LoadData();
        }

        protected override void OnOpen()
        {
            DataRow r = CurrentRow();
            if (r == null) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chọn đơn đặt mua cần xem."); return; }
            using (var f = new FrmHoSoDonMua(Convert.ToString(r["MaDonDatMua"]))) f.ShowDialog(this);
        }

        protected override void OnAction()
        {
            DataRow r = CurrentRow();
            if (r == null) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chọn đơn đặt mua cần xử lý."); return; }

            string ma = Convert.ToString(r["MaDonDatMua"]);
            string status = Convert.ToString(r["TrangThai"]).Trim();

            try
            {
                if (status.Equals("Đã gửi NCC", StringComparison.OrdinalIgnoreCase))
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đơn đã được gửi nhà cung cấp. Bước tiếp theo là theo dõi giao hàng.");
                    return;
                }

                if (status.Equals("Chờ duyệt cấp 1", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("Chờ duyệt cấp 2", StringComparison.OrdinalIgnoreCase))

                {
                    var approvalRow = CurrentRow();

                    if (approvalRow == null)
                        return;

                    string maDon = Convert.ToString(
                        approvalRow["MaDonDatMua"]);

                    string trangThaiDuyet = Convert.ToString(
                        approvalRow["TrangThai"]);

                    string nguoiDuyet = trangThaiDuyet == "Chờ duyệt cấp 1"
                        ? "Trưởng phòng thu mua"
                        : "Giám đốc";

                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                        "Đơn đặt mua " + maDon +
                        " đang " + trangThaiDuyet.ToLower() +
                        " bởi " + nguoiDuyet + ".\n\n" +
                        "Chỉ được gửi đơn cho nhà cung cấp sau khi " +
                        "hoàn tất phê duyệt hai cấp.\n\n" +
                        "Vui lòng xử lý tại mục Phê duyệt đơn.",
                        "Không thể gửi đơn đặt mua",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }


                if (status.Equals("Đã phê duyệt", StringComparison.OrdinalIgnoreCase))
                {
                    if (!Security.HasRole("VT001", "VT002", "VT008"))
                    {
                        QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chỉ bộ phận Thu mua hoặc Quản trị hệ thống được ghi nhận gửi PO cho nhà cung cấp.");
                        return;
                    }
                    if (r.Table.Columns.Contains("NgayGuiNCC") && r["NgayGuiNCC"] != DBNull.Value)
                    {
                        QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đơn đã có ngày gửi nhà cung cấp.");
                        return;
                    }
                    Db.Execute(@"UPDATE DONDATMUA
                                 SET NgayGuiNCC=CAST(GETDATE() AS date),TrangThai=N'Đã gửi NCC'
                                 WHERE MaDonDatMua=@m AND TrangThai=N'Đã phê duyệt'",
                        new SqlParameter("@m", ma));
                    Db.Log("Gửi PO nhà cung cấp", ma, "PO đã duyệt đủ hai cấp và ghi nhận gửi NCC.");
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đã ghi nhận gửi đơn cho nhà cung cấp. Bước tiếp theo: theo dõi giao hàng.");
                    LoadData();
                    return;
                }

                if (!status.Equals("Nháp", StringComparison.OrdinalIgnoreCase) &&
                    !status.Equals("Bị từ chối", StringComparison.OrdinalIgnoreCase))
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Trạng thái hiện tại không cho phép trình duyệt lại đơn đặt mua: " + status + ".");
                    return;
                }

                if (!Security.HasRole("VT001", "VT002", "VT008"))
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Chỉ bộ phận Thu mua hoặc Quản trị hệ thống được trình duyệt đơn đặt mua.");
                    return;
                }

                int detail = Convert.ToInt32(Db.Scalar(
                    "SELECT COUNT(*) FROM CHITIETDONDATMUA WHERE MaDonDatMua=@m",
                    new SqlParameter("@m", ma)));
                if (detail == 0)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đơn chưa có dòng nguyên vật liệu. Không thể trình duyệt.");
                    return;
                }

                int badAllocation = Convert.ToInt32(Db.Scalar(@"SELECT COUNT(*)
                    FROM CHITIETDONDATMUA d
                    OUTER APPLY(SELECT SUM(p.SoLuongPhanBo) Tong
                                FROM VW_NHUCAUDATMUA p
                                WHERE p.MaDonDatMua=d.MaDonDatMua AND p.MaNVL=d.MaNVL)x
                    WHERE d.MaDonDatMua=@m AND ISNULL(x.Tong,0)<>d.SoLuongDatMua",
                    new SqlParameter("@m", ma)));
                if (badAllocation > 0)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Số lượng phân bổ chưa bằng số lượng đặt mua. Hãy hoàn tất phân bổ trước khi trình duyệt.");
                    return;
                }

                int nextSubmission = Convert.ToInt32(r["LanTrinh"]) + 1;
                int affected = Db.Execute(@"UPDATE DONDATMUA
                                           SET LanTrinh=@l,TrangThai=N'Chờ duyệt cấp 1'
                                           WHERE MaDonDatMua=@m AND TrangThai IN(N'Nháp',N'Bị từ chối')",
                    new SqlParameter("@l", nextSubmission), new SqlParameter("@m", ma));
                if (affected == 0)
                    throw new InvalidOperationException("Trạng thái đơn đã thay đổi. Hãy làm mới dữ liệu và thực hiện lại.");

                Db.Log("Trình duyệt PO", ma, "Lần trình " + nextSubmission + "; chuyển Trưởng phòng thu mua duyệt cấp 1.");
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đã trình duyệt đơn đặt mua. Bước tiếp theo: Trưởng phòng thu mua duyệt cấp 1.");
                LoadData();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không thể xử lý đơn đặt mua", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
