
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    partial class FrmChiTietHoaDonNCC
    {
        private System.ComponentModel.IContainer components = null;

        private TableLayoutPanel root;
        private TableLayoutPanel pnlHead;
        private TableLayoutPanel pnlInfo;
        private FlowLayoutPanel pnlBottom;

        private TabControl tabs;

        private Label lblTitle;
        private Label lblSub;

        private Label lblSupplier;
        private Label lblRecon;
        private Label lblInvoiceDate;
        private Label lblDue;

        private Label lblBeforeTax;
        private Label lblTax;
        private Label lblTotal;
        private Label lblPaid;
        private Label lblRemaining;

        private Label lblLines;
        private Label lblPayments;

        private DataGridView gridLines;
        private DataGridView gridPayments;

        private Button btnClose;
        private Button btnPrint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            Color background = Color.FromArgb(243, 246, 242);
            Color ink = Color.FromArgb(23, 76, 60);
            Color muted = Color.FromArgb(100, 120, 110);

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;

            Font = new Font("Segoe UI", 10F);

            BackColor = background;
            ClientSize = new Size(1170, 730);
            MinimumSize = new Size(900, 580);

            StartPosition = FormStartPosition.CenterParent;

            Name = "FrmChiTietHoaDonNCC";
            Text = "Chi tiết hóa đơn nhà cung cấp";

            root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(18),
                BackColor = background
            };

            root.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 85F));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 190F));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55F));

            // ===== TIÊU ĐỀ =====

            pnlHead = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                BackColor = background
            };

            pnlHead.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            pnlHead.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 45F));

            pnlHead.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            lblTitle = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Hóa đơn nhà cung cấp",
                Font = new Font("Segoe UI Semibold", 22F),
                ForeColor = ink,
                TextAlign = ContentAlignment.MiddleLeft
            };

            lblSub = new Label
            {
                Dock = DockStyle.Fill,
                Text = "Hồ sơ nghiệp vụ · Chỉ đọc",
                Font = new Font("Segoe UI", 10F),
                ForeColor = muted,
                TextAlign = ContentAlignment.TopLeft
            };

            pnlHead.Controls.Add(lblTitle, 0, 0);
            pnlHead.Controls.Add(lblSub, 0, 1);

            // ===== THÔNG TIN HÓA ĐƠN =====

            pnlInfo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.White,
                Padding = new Padding(12),
                Margin = new Padding(0, 0, 0, 10)
            };

            pnlInfo.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            pnlInfo.RowStyles.Add(
                new RowStyle(SizeType.Percent, 52F));

            pnlInfo.RowStyles.Add(
                new RowStyle(SizeType.Percent, 48F));

            var topInfo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0)
            };

            topInfo.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 30F));

            topInfo.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 30F));

            topInfo.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 18F));

            topInfo.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 22F));

            topInfo.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            lblSupplier = CreateInfoLabel(
                "Nhà cung cấp", ink);

            lblRecon = CreateInfoLabel(
                "Kỳ đối chiếu", ink);

            lblInvoiceDate = CreateInfoLabel(
                "Ngày hóa đơn", ink);

            lblDue = CreateInfoLabel(
                "Hạn thanh toán", ink);

            topInfo.Controls.Add(lblSupplier, 0, 0);
            topInfo.Controls.Add(lblRecon, 1, 0);
            topInfo.Controls.Add(lblInvoiceDate, 2, 0);
            topInfo.Controls.Add(lblDue, 3, 0);

            // ===== TỔNG HỢP GIÁ TRỊ =====

            var moneyInfo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                Margin = new Padding(0, 3, 0, 0),
                BackColor = Color.FromArgb(231, 240, 234)
            };

            for (int i = 0; i < 5; i++)
            {
                moneyInfo.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 20F));
            }

            moneyInfo.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            lblBeforeTax = CreateMoneyLabel(
                "Tiền trước thuế", ink);

            lblTax = CreateMoneyLabel(
                "Tiền thuế", ink);

            lblTotal = CreateMoneyLabel(
                "Tổng thanh toán", ink);

            lblPaid = CreateMoneyLabel(
                "Đã thanh toán", ink);

            lblRemaining = CreateMoneyLabel(
                "Còn phải trả", ink);

            moneyInfo.Controls.Add(lblBeforeTax, 0, 0);
            moneyInfo.Controls.Add(lblTax, 1, 0);
            moneyInfo.Controls.Add(lblTotal, 2, 0);
            moneyInfo.Controls.Add(lblPaid, 3, 0);
            moneyInfo.Controls.Add(lblRemaining, 4, 0);

            pnlInfo.Controls.Add(topInfo, 0, 0);
            pnlInfo.Controls.Add(moneyInfo, 0, 1);

            // ===== CÁC TAB HỒ SƠ =====

            tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F),
                Padding = new Point(16, 6),
                Margin = new Padding(0)
            };

            gridLines = new DataGridView();
            gridPayments = new DataGridView();

            lblLines = new Label
            {
                Text = "Chi tiết vật tư",
                Dock = DockStyle.Fill,
                ForeColor = muted,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0)
            };

            lblPayments = new Label
            {
                Text = "Lịch sử thanh toán",
                Dock = DockStyle.Fill,
                ForeColor = muted,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(5, 0, 0, 0)
            };

            AddGridTab(
                "Chi tiết hóa đơn",
                lblLines,
                gridLines);

            AddGridTab(
                "Lịch sử thanh toán",
                lblPayments,
                gridPayments);

            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;

            tabs.DrawItem += delegate (
                object sender,
                DrawItemEventArgs e)
            {
                bool selected =
                    tabs.SelectedIndex == e.Index;

                Color back = selected
                    ? ink
                    : Color.FromArgb(231, 240, 234);

                Color fore = selected
                    ? Color.White
                    : ink;

                using (var brush = new SolidBrush(back))
                {
                    e.Graphics.FillRectangle(brush, e.Bounds);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    tabs.TabPages[e.Index].Text,
                    tabs.Font,
                    e.Bounds,
                    fore,
                    TextFormatFlags.HorizontalCenter |
                    TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis);
            };

            // ===== THANH NÚT PHÍA DƯỚI =====

            pnlBottom = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 8, 0, 0),
                Margin = new Padding(0),
                BackColor = background
            };

            btnClose = CreateActionButton("Đóng");
            btnPrint = CreateActionButton("In");

            btnClose.Click += btnClose_Click;
            btnPrint.Click += btnPrint_Click;

            pnlBottom.Controls.Add(btnClose);
            pnlBottom.Controls.Add(btnPrint);

            // ===== HOÀN TẤT BỐ CỤC =====

            root.Controls.Add(pnlHead, 0, 0);
            root.Controls.Add(pnlInfo, 0, 1);
            root.Controls.Add(tabs, 0, 2);
            root.Controls.Add(pnlBottom, 0, 3);

            Controls.Add(root);

            Shown += FrmChiTietHoaDonNCC_Shown;

            ResumeLayout(true);
        }

        private Label CreateInfoLabel(
            string text,
            Color color)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Text = text,
                ForeColor = color,
                Font = new Font("Segoe UI", 10F),
                Padding = new Padding(8),
                Margin = new Padding(0),
                TextAlign = ContentAlignment.TopLeft
            };
        }

        private Label CreateMoneyLabel(
            string text,
            Color color)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Text = text,
                ForeColor = color,
                Font = new Font("Segoe UI Semibold", 10F),
                Padding = new Padding(8),
                Margin = new Padding(0),
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private Button CreateActionButton(string text)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(105, 36),
                Margin = new Padding(8, 0, 0, 0),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(23, 76, 60),
                Font = new Font("Segoe UI Semibold", 10F),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            button.FlatAppearance.BorderColor =
                Color.FromArgb(210, 224, 215);

            return button;
        }

        private void AddGridTab(
            string title,
            Label label,
            DataGridView grid)
        {
            var page = new TabPage(title)
            {
                BackColor = Color.White,
                Padding = new Padding(6)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                BackColor = Color.White
            };

            layout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 32F));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            grid.Dock = DockStyle.Fill;
            grid.Margin = new Padding(0);

            layout.Controls.Add(label, 0, 0);
            layout.Controls.Add(grid, 0, 1);

            page.Controls.Add(layout);
            tabs.TabPages.Add(page);
        }
    }
}
