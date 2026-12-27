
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
    public partial class FrmLapDonDatMuaTuNhuCau : Form
    {
        private DataTable lines;
        private readonly Label lblPurchaseTotal = new Label();
        private bool loading = true;
        private bool saving;
        private readonly string initialNeed;

        private static readonly CultureInfo Vi =
            CultureInfo.GetCultureInfo("vi-VN");

        private const string Qty = "SoLuongDat";

        private readonly List<ContractChoice> contracts =
            new List<ContractChoice>();

        private readonly List<ContractChoice> allContracts = new List<ContractChoice>();
        private bool updatingContract;
        private bool contractRefreshQueued;
        private string loadedNeed, loadedContract;
        private DateTime loadedDate;
        private bool filterLoaded;

        private sealed class ContractChoice
        {
            public string Code, Number, SupplierCode, SupplierName, Display, SearchKey;
            public DateTime Signed, Effective;
            public DateTime? Expires;

            public override string ToString()
            {
                return Display;
            }
        }

        public FrmLapDonDatMuaTuNhuCau() : this(null)
        {
        }

        public FrmLapDonDatMuaTuNhuCau(string maNhuCau)
        {
            initialNeed = maNhuCau;

            InitializeComponent();

            Theme.StyleGrid(grid);
            SetupLayout();

            grid.AutoGenerateColumns = true;
            grid.ReadOnly = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            grid.EditMode = DataGridViewEditMode.EditOnEnter;

            grid.CellBeginEdit += Grid_CellBeginEdit;
            grid.CellValidating += Grid_CellValidating;

            grid.CellEndEdit += delegate
            {
                UpdateCount();
            };

            grid.DataError += delegate (
                object sender,
                DataGridViewDataErrorEventArgs e)
            {
                e.ThrowException = false;
                e.Cancel = true;

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,
                    "Số lượng đặt mua không hợp lệ.");
            };

            Load += Frm_Load;
        }

        private void SetupLayout()
        {
            SuspendLayout();

            Theme.Apply(this);

            StartPosition = FormStartPosition.CenterParent;

            ClientSize = new Size(1180, 680);
            MinimumSize = new Size(800, 520);

            lblTitle.Font = Theme.PageTitle;
            lblTitle.ForeColor = Theme.Forest;
            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Margin = new Padding(0, 0, 0, 8);

            // Vung tieu de va bo loc co chieu cao xac dinh.
            // Chi hang chua DataGridView duoc gian theo chieu cao cua form.
            int labelHeight = Math.Max(24, Font.Height + 8);
            int inputHeight = Math.Max(36, Math.Max(cboNhuCau.PreferredHeight,
                Math.Max(cboHopDong.PreferredHeight, dtNgayLap.Height)) + 10);
            int hintHeight = Math.Max(44, Font.Height * 2 + 10);
            int filterHeight = labelHeight * 2 + inputHeight * 2 + hintHeight + 20;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(20),
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                BackColor = Theme.Canvas
            };

            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, lblTitle.PreferredHeight + 12));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, filterHeight));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

            var filters = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                ColumnCount = 2,
                RowCount = 5,
                Padding = new Padding(10),
                Margin = new Padding(0),
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                BackColor = Color.White
            };

            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
            filters.RowStyles.Add(new RowStyle(SizeType.Absolute, labelHeight));
            filters.RowStyles.Add(new RowStyle(SizeType.Absolute, inputHeight));
            filters.RowStyles.Add(new RowStyle(SizeType.Absolute, labelHeight));
            filters.RowStyles.Add(new RowStyle(SizeType.Absolute, inputHeight));
            filters.RowStyles.Add(new RowStyle(SizeType.Absolute, hintHeight));

            Control[] labels = { lblNhuCau, lblHopDong, lblNgayLap, lblNgayGiao };
            Control[] inputs = { cboNhuCau, cboHopDong, dtNgayLap, dtNgayGiao };

            for (int i = 0; i < 4; i++)
            {
                labels[i].Anchor = AnchorStyles.Left;
                labels[i].Margin = new Padding(4, 0, 4, 0);
                inputs[i].Margin = new Padding(4, 2, 10, 6);

                int column = i % 2;
                int labelRow = i < 2 ? 0 : 2;

                inputs[i].Dock = DockStyle.None;
                if (i < 2)
                    inputs[i].Anchor = AnchorStyles.Left | AnchorStyles.Right;
                else
                {
                    inputs[i].Anchor = AnchorStyles.Left;
                    inputs[i].Width = 180;
                }

                filters.Controls.Add(labels[i], column, labelRow);
                filters.Controls.Add(inputs[i], column, labelRow + 1);
            }

            cboNhuCau.DropDownWidth = 360;

            // Cho phep tim kiem ngay trong ComboBox hop dong.
            cboHopDong.DropDownStyle = ComboBoxStyle.DropDown;

            cboHopDong.AutoCompleteMode = AutoCompleteMode.None;
            cboHopDong.AutoCompleteSource = AutoCompleteSource.None;

            cboHopDong.Sorted = false;
            cboHopDong.IntegralHeight = false;
            cboHopDong.MaxDropDownItems = 10;

            cboHopDong.TextUpdate += delegate
            {
                FilterContracts();
            };

            cboHopDong.DropDown += ContractDropDown;

            cboHopDong.SelectionChangeCommitted += delegate
            {
                QueueContractRefresh();
            };

            cboHopDong.DropDownClosed += delegate
            {
                QueueContractRefresh();
            };

            cboHopDong.Leave += delegate
            {
                RefreshContractSelection();
            };

            SetContractDropDownSize();

            cboNhuCau.MaxDropDownItems = 10;

            lblCount.AutoSize = false;
            lblCount.Dock = DockStyle.Fill;
            lblCount.TextAlign = ContentAlignment.MiddleLeft;
            lblCount.ForeColor = Theme.Muted;
            lblCount.Margin = new Padding(4, 2, 4, 2);

            filters.Controls.Add(lblCount, 0, 4);
            filters.SetColumnSpan(lblCount, 2);

            grid.Dock = DockStyle.Fill;
            grid.Margin = new Padding(0, 10, 0, 0);
            grid.SizeChanged += delegate { FrmDonDatMua.DdmFitColumns(grid); };

            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                FlowDirection = FlowDirection.RightToLeft,
                Margin = new Padding(0),
                Padding = new Padding(0, 10, 0, 0),
                WrapContents = false
            };

            var cancel = new Button
            {
                Text = "Hủy",
                Size = new Size(100, 40),
                DialogResult = DialogResult.Cancel,
                CausesValidation = false
            };

            Theme.StyleSecondary(cancel);
            Theme.StylePrimary(btnCreate);

            btnCreate.Text = "LƯU ĐƠN NHÁP";
            btnCreate.ForeColor = Color.White;
            btnCreate.Size = new Size(180, 40);

            footer.Controls.Add(cancel);
            footer.Controls.Add(btnCreate);
            root.RowStyles[3].Height = Math.Max(60,
                btnCreate.Height + btnCreate.Margin.Vertical + footer.Padding.Vertical + 4);

            // Tong tien du kien o ben trai, cac nut thao tac o ben phai.
            var footerLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0),
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                BackColor = Theme.Canvas
            };
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,
                btnCreate.Width + btnCreate.Margin.Horizontal +
                cancel.Width + cancel.Margin.Horizontal + footer.Padding.Horizontal + 4));
            footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            lblPurchaseTotal.AutoSize = false;
            lblPurchaseTotal.Dock = DockStyle.Fill;
            lblPurchaseTotal.Margin = new Padding(0, 10, 8, 0);
            lblPurchaseTotal.TextAlign = ContentAlignment.MiddleLeft;
            lblPurchaseTotal.ForeColor = Theme.Forest;
            lblPurchaseTotal.Font = new Font(Font.FontFamily, 15F, FontStyle.Bold);
            SetPurchaseTotal(0m);

            footerLayout.Controls.Add(lblPurchaseTotal, 0, 0);
            footerLayout.Controls.Add(footer, 1, 0);

            CancelButton = cancel;

            root.Controls.Add(lblTitle, 0, 0);
            root.Controls.Add(filters, 0, 1);
            root.Controls.Add(grid, 0, 2);
            root.Controls.Add(footerLayout, 0, 3);

            Controls.Remove(pnlFilter);
            pnlFilter.Dispose();

            Controls.Add(root);

            Shown += delegate
            {
                Rectangle work = Screen.FromControl(this).WorkingArea;

                if (Width > work.Width || Height > work.Height)
                {
                    Size = new Size(Math.Min(Width, work.Width), Math.Min(Height, work.Height));
                    Location = new Point(work.Left + (work.Width - Width) / 2,
                        work.Top + (work.Height - Height) / 2);
                }
            };

            ResumeLayout(true);
        }

        private static string SelectedCode(
            ComboBox combo, string field)
        {
            var row = combo.SelectedItem as DataRowView;

            if (row != null &&
                row.Row.Table.Columns.Contains(field))
            {
                return Convert.ToString(row[field]).Trim();
            }

            return combo.SelectedValue is string
                ? ((string)combo.SelectedValue).Trim()
                : string.Empty;
        }

        private void Frm_Load(object sender, EventArgs e)
        {
            loading = true;

            try
            {
                var nc = Db.Query(@"
                    SELECT n.MaNhuCau,
                           n.MaDHK,
                           n.NgayLap,
                           n.TrangThai,
                           RTRIM(n.MaNhuCau) + ' - ' + RTRIM(n.MaDHK) AS HienThi
                    FROM NHUCAUMUA n
                    WHERE n.TrangThai = N'Đã xác nhận'
                    AND EXISTS
                    (
                        SELECT 1
                        FROM CHITIETNHUCAUMUA c
                        WHERE c.MaNhuCau = n.MaNhuCau
                        AND c.SoLuongCanMua >
                            ISNULL(
                            (
                                SELECT SUM(p.SoLuongPhanBo)
                                FROM VW_NHUCAUDATMUA p
                                WHERE p.MaNhuCau = c.MaNhuCau
                                AND p.MaNVL = c.MaNVL
                            ), 0)
                    )
                    ORDER BY n.NgayLap DESC,
                             n.MaNhuCau DESC");

                cboNhuCau.DisplayMember = "HienThi";
                cboNhuCau.ValueMember = "MaNhuCau";
                cboNhuCau.DataSource = nc;

                if (!string.IsNullOrWhiteSpace(initialNeed))
                {
                    cboNhuCau.SelectedValue = initialNeed;

                    if (!string.Equals(
                        SelectedCode(cboNhuCau, "MaNhuCau"),
                        initialNeed,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,
                            "Nhu cầu " + initialNeed +
                            " chưa xác nhận hoặc không còn vật tư cần phân bổ.");

                        DialogResult = DialogResult.Cancel;

                        Close();
                        return;
                    }

                    cboNhuCau.Enabled = false;
                }
                else cboNhuCau.SelectedIndex = -1;

                var hd = Db.Query(@"
                    SELECT h.MaHopDong,
                           h.SoHopDong,
                           h.MaNCC,
                           n.TenNCC,
                           h.NgayKy,
                           h.NgayHieuLuc,
                           h.NgayHetHan
                    FROM HOPDONGMUA h
                    JOIN NHACUNGCAP n
                        ON n.MaNCC = h.MaNCC
                    ORDER BY h.MaHopDong ASC");

                allContracts.Clear();

                foreach (DataRow row in hd.Rows)
                {
                    var item = new ContractChoice
                    {
                        Code = Convert.ToString(row["MaHopDong"]).Trim(),
                        Number = Convert.ToString(row["SoHopDong"]).Trim(),
                        SupplierCode = Convert.ToString(row["MaNCC"]).Trim(),
                        SupplierName = Convert.ToString(row["TenNCC"]).Trim(),
                        Signed = Convert.ToDateTime(row["NgayKy"]).Date,
                        Effective = Convert.ToDateTime(row["NgayHieuLuc"]).Date,
                        Expires = row.IsNull("NgayHetHan") ? (DateTime?)null : Convert.ToDateTime(row["NgayHetHan"]).Date
                    };

                    item.Display = item.Code + " - " + item.SupplierName;
                    item.SearchKey = NormalizeContractSearch(
                        item.Display + " " + item.Number + " " +
                        item.SupplierCode + " " + item.SupplierName);

                    allContracts.Add(item);
                }

                dtNgayLap.Value = DateTime.Today;
                dtNgayGiao.Value = DateTime.Today.AddDays(10);
                RefreshContractsForDate();
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không tải được dữ liệu");

                DialogResult = DialogResult.Cancel;

                Close();
                return;
            }
            finally
            {
                loading = false;
            }

            LoadLines();
        }

        // Tim kiem tieng Viet co dau/khong dau, thong nhat dau gach.
        private static string NormalizeContractSearch(string value)
        {
            var sb = new StringBuilder();
            foreach (char ch in (value ?? "").Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
                    continue;
                char c = ch;
                if (c == 'đ' || c == 'Đ') c = 'd';
                if (c == '–' || c == '—' || c == '−') c = '-';
                if (char.IsWhiteSpace(c)) c = ' ';
                if (c == ' ' && (sb.Length == 0 || sb[sb.Length - 1] == ' '))
                    continue;
                sb.Append(char.ToLowerInvariant(c));
            }
            return sb.ToString().Normalize(NormalizationForm.FormC).Trim();
        }

        private static bool IsExactContractText(ContractChoice item, string value)
        {
            if (item == null) return false;
            string text = NormalizeContractSearch(value);
            if (text.Length == 0) return false;
            return text == NormalizeContractSearch(item.Code)
                || text == NormalizeContractSearch(item.Number)
                || text == NormalizeContractSearch(item.Display)
                || text == NormalizeContractSearch(item.Number + " - " + item.SupplierName);
        }

        private ContractChoice FindContract(string value)
        {
            var matches = contracts.FindAll(x => IsExactContractText(x, value));
            return matches.Count == 1 ? matches[0] : null;
        }

        private string CurrentContractCode()
        {
            // Uu tien doi tuong da chon, nhung khong dung lua chon cu
            // neu nguoi dung dang go mot noi dung khac.
            var selected = cboHopDong.SelectedItem as ContractChoice;
            if (selected != null && IsExactContractText(selected, cboHopDong.Text))
                return selected.Code;

            var item = FindContract(cboHopDong.Text);
            return item == null ? string.Empty : item.Code;
        }

        private void QueueContractRefresh()
        {
            if (loading || saving || updatingContract || contractRefreshQueued ||
                IsDisposed || Disposing || !IsHandleCreated) return;
            contractRefreshQueued = true;
            BeginInvoke((MethodInvoker)delegate
            {
                contractRefreshQueued = false;
                if (!IsDisposed && !Disposing) RefreshContractSelection();
            });
        }

        // Gioi han danh sach xo toi da 10 dong.
        private void SetContractDropDownSize()
        {
            cboHopDong.DropDownWidth =
                Math.Max(cboHopDong.Width, 580);

            cboHopDong.DropDownHeight =
                cboHopDong.ItemHeight *
                Math.Max(1, Math.Min(10, cboHopDong.Items.Count)) + 4;
        }

        private void SetContractItems(
            List<ContractChoice> items,
            string value,
            int caret,
            int selectionLength,
            bool showList)
        {
            updatingContract = true;

            cboHopDong.BeginUpdate();

            try
            {
                cboHopDong.Items.Clear();

                cboHopDong.Items.AddRange(items.ToArray());

                cboHopDong.SelectedIndex = -1;
                var exact = FindContract(value);
                if (exact != null && items.Contains(exact) &&
                    NormalizeContractSearch(value) == NormalizeContractSearch(exact.Display))
                    cboHopDong.SelectedItem = exact;
                else
                    cboHopDong.Text = value;

                SetContractDropDownSize();

                if (showList && cboHopDong.Focused)
                {
                    cboHopDong.DroppedDown = items.Count > 0;
                }

                if (cboHopDong.Text != value)
                {
                    cboHopDong.Text = value;
                }

                cboHopDong.SelectionStart =
                    Math.Min(caret, cboHopDong.Text.Length);

                cboHopDong.SelectionLength =
                    Math.Min(
                        selectionLength,
                        cboHopDong.Text.Length -
                        cboHopDong.SelectionStart);
            }
            finally
            {
                cboHopDong.EndUpdate();

                updatingContract = false;
            }
        }

        private void FilterContracts()
        {
            if (loading || updatingContract || saving)
                return;

            string value = cboHopDong.Text;

            int caret = cboHopDong.SelectionStart;

            int selectionLength = cboHopDong.SelectionLength;

            // Khong xoa danh sach khi ComboBox vua gan noi dung cua mot muc.
            if (FindContract(value) != null)
            {
                QueueContractRefresh();
                return;
            }

            string key = NormalizeContractSearch(value);
            var matches = contracts.FindAll(x => x.SearchKey.Contains(key));

            SetContractItems(
                matches,
                value,
                caret,
                selectionLength,
                true);

            RefreshContractSelection();
        }

        private void ContractDropDown(
            object sender, EventArgs e)
        {
            if (loading || updatingContract || saving)
                return;

            string value = cboHopDong.Text;

            if (
                (string.IsNullOrWhiteSpace(value) ||
                 FindContract(value) != null) &&
                 cboHopDong.Items.Count != contracts.Count)
            {
                SetContractItems(
                    contracts,
                    value,
                    value.Length,
                    0,
                    false);
            }

            SetContractDropDownSize();
        }

        private void RefreshContractSelection()
        {
            if (loading || saving || updatingContract)
                return;

            LoadLines();

            if (string.IsNullOrEmpty(CurrentContractCode()) &&
                !string.IsNullOrWhiteSpace(cboHopDong.Text))
            {
                lblCount.Text =
                    cboHopDong.Items.Count == 0
                    ? "Không tìm thấy hợp đồng phù hợp."
                    : "Chọn một hợp đồng trong danh sách kết quả.";
            }
        }

        private void RefreshContractsForDate()
        {
            string previous = CurrentContractCode();
            DateTime date = dtNgayLap.Value.Date;
            contracts.Clear();
            contracts.AddRange(allContracts.FindAll(x => x.Signed <= date && x.Effective <= date &&
                (!x.Expires.HasValue || x.Expires.Value >= date)));
            var retained = contracts.Find(x => x.Code == previous);
            string value = retained == null ? "" : retained.Display;
            SetContractItems(contracts, value, value.Length, 0, false);
        }

        private void SelectionChanged(
            object sender, EventArgs e)
        {
            if (loading || saving || updatingContract)
                return;

            if (sender == cboHopDong)
            {
                QueueContractRefresh();
            }
            else
            {
                if (sender == dtNgayLap) RefreshContractsForDate();
                LoadLines();
            }
        }

        private const string LinesSql = @"
            SELECT c.MaNVL,
                   v.TenNVL,
                   v.DonViTinh,

                   CAST(
                       c.SoLuongCanMua - ISNULL(p.SL, 0)
                       AS decimal(18,2)
                   ) AS SoLuongConCanMua,

                   g.DonGia,
                   g.MaGiaMua,

                   CASE
                       WHEN g.MaGiaMua IS NULL
                       THEN N'Chưa có giá hiệu lực'
                       ELSE N'Có giá hiệu lực'
                   END AS DieuKien

            FROM CHITIETNHUCAUMUA c

            JOIN NHUCAUMUA n
                ON n.MaNhuCau = c.MaNhuCau
                AND n.TrangThai = N'Đã xác nhận'

            JOIN NGUYENVATLIEU v
                ON v.MaNVL = c.MaNVL

            JOIN HOPDONGMUA h
                ON h.MaHopDong = @hd
                AND h.NgayKy <= @ngay
                AND h.NgayHieuLuc <= @ngay
                AND (
                    h.NgayHetHan IS NULL
                    OR h.NgayHetHan >= @ngay
                )

            OUTER APPLY
            (
                SELECT SUM(a.SoLuongPhanBo) AS SL
                FROM VW_NHUCAUDATMUA a
                WHERE a.MaNhuCau = c.MaNhuCau
                AND a.MaNVL = c.MaNVL
            ) p

            OUTER APPLY
            (
                SELECT TOP 1
                    x.MaGiaMua,
                    x.DonGia
                FROM BAOGIANHACUNGCAP x
                WHERE x.MaNCC = h.MaNCC
                AND x.MaNVL = c.MaNVL
                AND x.NgayApDung <= @ngay
                AND (
                    x.NgayKetThuc IS NULL
                    OR x.NgayKetThuc >= @ngay
                )
                ORDER BY x.NgayApDung DESC,
                         x.MaGiaMua DESC
            ) g

            WHERE c.MaNhuCau = @nc
            AND c.SoLuongCanMua > ISNULL(p.SL, 0)

            ORDER BY c.MaNVL";

        private static SqlParameter[] Parameters(
            string nc,
            string hd,
            DateTime date)
        {
            return new[]
            {
                new SqlParameter(
                    "@nc", SqlDbType.VarChar, 20)
                {
                    Value = nc
                },

                new SqlParameter(
                    "@hd", SqlDbType.VarChar, 20)
                {
                    Value = hd
                },

                new SqlParameter(
                    "@ngay", SqlDbType.Date)
                {
                    Value = date.Date
                }
            };
        }

        private void LoadLines()
        {
            string nc = SelectedCode(
                cboNhuCau, "MaNhuCau");

            string hd = CurrentContractCode();

            DateTime date = dtNgayLap.Value.Date;

            // Khong xoa so luong dang nhap neu bo loc khong doi.
            if (filterLoaded &&
                loadedNeed == nc &&
                loadedContract == hd &&
                loadedDate == date)
            {
                return;
            }

            filterLoaded = false;

            grid.CancelEdit();

            grid.DataSource = null;

            lines = null;
            SetPurchaseTotal(0m);

            btnCreate.Enabled = false;

            if (string.IsNullOrEmpty(nc) ||
                string.IsNullOrEmpty(hd))
            {
                lblCount.Text =
                    contracts.Count == 0 ? "Không có hợp đồng còn hiệu lực tại ngày lập." : "Chọn nhu cầu và hợp đồng / nhà cung cấp để xem vật tư.";

                return;
            }

            try
            {
                lines = Db.Query(
                    LinesSql,
                    Parameters(nc, hd, dtNgayLap.Value));

                lines.Columns.Add(Qty, typeof(decimal));

                foreach (DataRow row in lines.Rows)
                {
                    row[Qty] = 0m;
                }

                grid.DataSource = lines;

                CurrencyFormat.Apply(grid);

                foreach (DataGridViewColumn col in grid.Columns)
                {
                    col.ReadOnly = true;
                    col.DefaultCellStyle.BackColor = Color.FromArgb(235, 238, 235);
                }

                grid.Columns["MaGiaMua"].Visible = false;

                grid.Columns["MaNVL"].HeaderText =
                    "Mã vật tư";

                grid.Columns["TenNVL"].HeaderText =
                    "Nguyên vật liệu";

                grid.Columns["DonViTinh"].HeaderText =
                    "ĐVT";

                grid.Columns["SoLuongConCanMua"].HeaderText =
                    "Chưa phân bổ";

                grid.Columns["DieuKien"].HeaderText =
                    "Điều kiện báo giá";

                grid.Columns[Qty].HeaderText =
                    "SL đặt mua (nhập)";

                grid.Columns[Qty].ReadOnly = false;

                grid.Columns[Qty].DefaultCellStyle.BackColor =
                    Theme.Mint;

                grid.Columns[Qty].DisplayIndex =
                    grid.Columns["SoLuongConCanMua"].DisplayIndex + 1;

                foreach (string key in new[]
                {
                    "SoLuongConCanMua",
                    Qty,
                    "DonGia"
                })
                {
                    grid.Columns[key].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

                    grid.Columns[key].HeaderCell.Style.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

                    grid.Columns[key].DefaultCellStyle.FormatProvider =
                        Vi;
                }

                grid.Columns["SoLuongConCanMua"]
                    .DefaultCellStyle.Format = "#,##0.##";

                grid.Columns[Qty]
                    .DefaultCellStyle.Format = "0";

                grid.Columns["DonGia"]
                    .DefaultCellStyle.Format = "N0";

                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (row.Cells["DonGia"].Value == DBNull.Value)
                    {
                        row.Cells[Qty].ReadOnly = true;
                        row.Cells[Qty].Style.BackColor = Color.FromArgb(235, 238, 235);
                    }
                }

                FormatPurchaseLines();
                UpdateCount();

                loadedNeed = nc;
                loadedContract = hd;
                loadedDate = date;
                filterLoaded = true;
            }
            catch (Exception ex)
            {
                grid.DataSource = null;

                lines = null;
                SetPurchaseTotal(0m);

                lblCount.Text = "Không tải được vật tư.";

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không tải được dữ liệu");
            }
        }

        private void FormatPurchaseLines()
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            string[] keys = { "MaNVL", "TenNVL", "DonViTinh", "SoLuongConCanMua", Qty, "DonGia", "DieuKien" };
            string[] captions = { "Mã vật tư", "Nguyên vật liệu", "ĐVT", "Chưa phân bổ", "SL đặt mua (nhập)", "Đơn giá (VNĐ)", "Điều kiện báo giá" };
            int[] widths = { 90, 195, 65, 110, 110, 125, 160 };
            for (int i = 0; i < keys.Length; i++)
            {
                var col = grid.Columns[keys[i]];
                col.HeaderText = captions[i]; col.DisplayIndex = i;
                var align = i == 1 || i == 6 ? DataGridViewContentAlignment.MiddleLeft :
                    i == 5 ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleCenter;
                FrmDonDatMua.DdmColumn(grid, col, widths[i], align, i == 1 || i == 6);
            }
            // Căn cùng mép phải của tiêu đề và số tiền. Không dành chỗ
            // cho biểu tượng sắp xếp ở cột đơn giá trên màn hình nhập liệu.
            var price = grid.Columns["DonGia"];
            price.SortMode = DataGridViewColumnSortMode.NotSortable;
            price.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            price.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            price.HeaderCell.Style.Padding = price.DefaultCellStyle.Padding;
            price.DefaultCellStyle.FormatProvider = Vi;
            price.DefaultCellStyle.Format = "N0";
            price.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Ink;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Ink;
            FrmDonDatMua.DdmFitColumns(grid);
        }

        private void SetPurchaseTotal(decimal total)
        {
            lblPurchaseTotal.Text = "Tổng tiền: " + total.ToString("N0", Vi) + " VNĐ";
        }

        private void UpdateCount()
        {
            if (lines == null)
            {
                SetPurchaseTotal(0m);
                return;
            }

            int available = 0;
            int selected = 0;
            decimal total = 0m;

            foreach (DataRow row in lines.Rows)
            {
                bool hasPrice = row["DonGia"] != DBNull.Value;
                if (hasPrice)
                    available++;

                if (row[Qty] != DBNull.Value &&
                    Convert.ToDecimal(row[Qty]) > 0)
                {
                    selected++;
                    if (hasPrice)
                        total += Convert.ToDecimal(row[Qty]) * Convert.ToDecimal(row["DonGia"]);
                }
            }

            SetPurchaseTotal(total);

            lblCount.Text = lines.Rows.Count == 0

                ? "Không còn vật tư hoặc hợp đồng không có hiệu lực tại ngày lập."

                : "Có giá: " + available +
                  "/" + lines.Rows.Count +
                  "  •  Đã chọn: " + selected +
                  "  •  Nhập SL đặt mua ở cột xanh; 0 = không đặt." +
                  " Đổi bộ lọc sẽ đặt lại SL về 0.";

            btnCreate.Enabled = !saving && available > 0;
        }

        private void Grid_CellBeginEdit(
            object sender,
            DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                grid.Columns[e.ColumnIndex].DataPropertyName != Qty ||
                grid.Rows[e.RowIndex]
                    .Cells["DonGia"].Value == DBNull.Value)
            {
                e.Cancel = true;
            }
        }

        private void Grid_CellValidating(
            object sender,
            DataGridViewCellValidatingEventArgs e)
        {
            if (loading ||
                e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                grid.Columns[e.ColumnIndex].DataPropertyName != Qty)
            {
                return;
            }

            var cell = grid.Rows[e.RowIndex].Cells[Qty];

            decimal amount;

            string text =
                Convert.ToString(e.FormattedValue).Trim();

            decimal max = Convert.ToDecimal(
                grid.Rows[e.RowIndex]
                    .Cells["SoLuongConCanMua"].Value);

            if (!decimal.TryParse(
                    text,
                    NumberStyles.None,
                    CultureInfo.InvariantCulture,
                    out amount)
                || amount < 0
                || amount > max)
            {
                cell.ErrorText =
                    "Nhập số nguyên từ 0 đến " +
                    max.ToString("0.##", Vi) + ".";

                e.Cancel = true;

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,
                    cell.ErrorText,
                    "Số lượng không hợp lệ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            cell.ErrorText = "";
        }

        private void btnCreate_Click(
            object sender, EventArgs e)
        {
            if (saving || loading)
                return;

            if (!Security.HasRole("VT001", "VT002", "VT008"))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,
                    "Bạn không có quyền lập đơn đặt mua.");

                return;
            }

            if (!grid.EndEdit())
                return;

            if (lines == null || lines.Rows.Count == 0)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,
                    "Không còn vật tư phù hợp.");

                return;
            }

            string nc = SelectedCode(
                cboNhuCau, "MaNhuCau");

            string hd = CurrentContractCode();

            DateTime date = dtNgayLap.Value.Date;

            DateTime delivery = dtNgayGiao.Value.Date;

            if (string.IsNullOrEmpty(nc) ||
                string.IsNullOrEmpty(hd))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,
                    "Chọn nhu cầu và hợp đồng.");

                return;
            }

            if (!filterLoaded ||
                loadedNeed != nc ||
                loadedContract != hd ||
                loadedDate != date)
            {
                LoadLines();

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,
                    "Bộ lọc đã thay đổi. Hãy kiểm tra và nhập lại số lượng đặt mua.");

                return;
            }

            if (delivery < date)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,
                    "Ngày giao yêu cầu phải từ ngày lập trở đi.");

                return;
            }

            var selected = new List<DataRow>();

            foreach (DataRow row in lines.Rows)
            {
                decimal amount =
                    Convert.ToDecimal(row[Qty]);

                if (amount == 0)
                    continue;

                if (amount < 0 ||
                    amount != decimal.Truncate(amount) ||
                    amount > Convert.ToDecimal(row["SoLuongConCanMua"]) ||
                    row["DonGia"] == DBNull.Value)
                {
                    QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,
                        "Số lượng hoặc báo giá không hợp lệ: " +
                        row["MaNVL"]);

                    return;
                }

                selected.Add(row);
            }

            if (selected.Count == 0)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(this,
                    "Nhập số lượng đặt mua lớn hơn 0 cho ít nhất một vật tư.");

                return;
            }

            if (QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                this,
                "Lưu đơn nháp từ " + nc +
                " với " + selected.Count +
                " dòng vật tư đã nhập số lượng?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2)
                != DialogResult.Yes)
            {
                return;
            }

            saving = true;

            btnCreate.Enabled = false;

            string ma;

            try
            {
                using (var c = Db.Open())
                using (var tx = c.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    try
                    {
                        var fresh = new DataTable();

                        using (var cmd = new SqlCommand(
                            LinesSql, c, tx))

                        using (var da = new SqlDataAdapter(cmd))
                        {
                            cmd.Parameters.AddRange(
                                Parameters(nc, hd, date));

                            da.Fill(fresh); Db.TrimFixedCodes(fresh);
                        }

                        foreach (DataRow row in selected)
                        {
                            DataRow current = null;

                            foreach (DataRow candidate in fresh.Rows)
                            {
                                if (Convert.ToString(candidate["MaNVL"])
                                    == Convert.ToString(row["MaNVL"]))
                                {
                                    current = candidate;
                                    break;
                                }
                            }

                            if (current == null ||
                                current["DonGia"] == DBNull.Value ||

                                Convert.ToDecimal(row[Qty]) >
                                Convert.ToDecimal(
                                    current["SoLuongConCanMua"]) ||

                                Convert.ToDecimal(row["DonGia"]) !=
                                Convert.ToDecimal(current["DonGia"]) ||

                                Convert.ToString(row["MaGiaMua"]) !=
                                Convert.ToString(current["MaGiaMua"]))
                            {
                                throw new InvalidOperationException(
                                    "Nhu cầu, hợp đồng hoặc giá đã thay đổi đối với " +
                                    row["MaNVL"] +
                                    ". Hãy chọn lại bộ lọc và nhập lại số lượng.");
                            }
                        }

                        ma = CodeGenerator.Next(
                            c,
                            tx,
                            "DONDATMUA",
                            "MaDonDatMua",
                            "DDM",
                            3);

                        using (var cmd = new SqlCommand(@"

                            INSERT INTO DONDATMUA
                            (
                                MaDonDatMua,
                                NgayLap,
                                NgayGiaoYeuCau,
                                LanTrinh,
                                NgayGuiNCC,
                                TrangThai,
                                GhiChu,
                                MaHopDong,
                                MaNV
                            )
                            VALUES
                            (
                                @m,
                                @nl,
                                @ng,
                                0,
                                NULL,
                                N'Nháp',
                                N'Lập từ nhu cầu mua trên hệ thống.',
                                @hd,
                                @nv
                            )", c, tx))
                        {
                            cmd.Parameters.AddWithValue("@m", ma);

                            cmd.Parameters.Add(
                                "@nl", SqlDbType.Date).Value = date;

                            cmd.Parameters.Add(
                                "@ng", SqlDbType.Date).Value = delivery;

                            cmd.Parameters.AddWithValue("@hd", hd);

                            cmd.Parameters.AddWithValue(
                                "@nv", Session.MaNV);

                            cmd.ExecuteNonQuery();
                        }

                        foreach (DataRow row in selected)
                        {
                            using (var cmd = new SqlCommand(@"

                                INSERT INTO CHITIETDONDATMUA
                                (MaDonDatMua, MaNVL, SoLuongDatMua, DonGiaDatMua, MaNhuCau)
                                VALUES (@d, @v, @sl, @gia, @nc);", c, tx))
                            {
                                cmd.Parameters.AddWithValue("@d", ma);

                                cmd.Parameters.AddWithValue("@nc", nc);

                                cmd.Parameters.AddWithValue(
                                    "@v",
                                    Convert.ToString(row["MaNVL"]));

                                cmd.Parameters.AddWithValue(
                                    "@sl",
                                    Convert.ToDecimal(row[Qty]));

                                cmd.Parameters.AddWithValue(
                                    "@gia",
                                    Convert.ToDecimal(row["DonGia"]));

                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        try
                        {
                            if (tx.Connection != null)
                                tx.Rollback();
                        }
                        catch (InvalidOperationException)
                        {
                        }
                        catch (SqlException)
                        {
                        }

                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                saving = false;

                filterLoaded = false;

                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                    this,
                    QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex),
                    "Không thể tạo đơn đặt mua",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                UpdateCount();

                return;
            }

            Db.Log(
                "Lập đơn đặt mua",
                ma,
                "Từ nhu cầu " + nc +
                "; " + selected.Count + " dòng vật tư.");

            QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(
                this,
                "Đã tạo đơn " + ma +
                " với " + selected.Count + " dòng vật tư.\n" +
                "Đơn đang ở trạng thái Nháp; hãy kiểm tra mẫu QC và trình duyệt theo quy trình.",
                "HOLLY WOOD");

            DialogResult = DialogResult.OK;

            Close();
        }
    }
}
