
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    partial class FrmXuLySauQC
    {
        private System.ComponentModel.IContainer
            components = null;

        private Label lblTitle;
        private Label lblQC;
        private Label lblInfo;
        private Label lblHint;

        private ComboBox cboQC;

        private DataGridView grid;
        private DataGridView gridTra;

        private Button btnNhap;
        private Button btnTra;
        private Button btnClose;

        private TableLayoutPanel root;
        private TableLayoutPanel filters;

        private TabControl tabs;
        private TabPage tabNhap;
        private TabPage tabTra;

        private FlowLayoutPanel footer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblQC = new Label();
            this.lblInfo = new Label();
            this.lblHint = new Label();

            this.cboQC = new ComboBox();

            this.grid = new DataGridView();
            this.gridTra = new DataGridView();

            this.btnNhap = new Button();
            this.btnTra = new Button();
            this.btnClose = new Button();

            this.root = new TableLayoutPanel();
            this.filters = new TableLayoutPanel();

            this.tabs = new TabControl();

            this.tabNhap = new TabPage();
            this.tabTra = new TabPage();

            this.footer = new FlowLayoutPanel();

            ((System.ComponentModel.ISupportInitialize)
                (this.grid)).BeginInit();

            ((System.ComponentModel.ISupportInitialize)
                (this.gridTra)).BeginInit();

            this.SuspendLayout();

            this.root.SuspendLayout();
            this.filters.SuspendLayout();
            this.tabs.SuspendLayout();
            this.tabNhap.SuspendLayout();
            this.tabTra.SuspendLayout();
            this.footer.SuspendLayout();

            // ======================================
            // BỐ CỤC CHÍNH
            // ======================================

            this.root.Name = "root";

            this.root.Dock = DockStyle.Fill;

            this.root.ColumnCount = 1;
            this.root.RowCount = 5;

            this.root.Padding = new Padding(24);
            this.root.Margin = new Padding(0);

            this.root.BackColor =
                Color.FromArgb(245, 247, 243);

            this.root.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent, 100F));

            this.root.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            this.root.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            this.root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            this.root.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            this.root.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            // ======================================
            // TIÊU ĐỀ FORM
            // ======================================

            this.lblTitle.Name = "lblTitle";

            this.lblTitle.Text =
                "Nhập kho và trả hàng";

            this.lblTitle.Font =
                new Font(
                    "Segoe UI Semibold", 22F);

            this.lblTitle.ForeColor =
                Color.FromArgb(23, 76, 60);

            this.lblTitle.AutoSize = true;

            this.lblTitle.Dock = DockStyle.Fill;

            this.lblTitle.Margin =
                new Padding(4, 0, 4, 18);

            // ======================================
            // KHU VỰC THÔNG TIN QC
            // ======================================

            this.filters.Name = "filters";

            this.filters.Dock = DockStyle.Fill;

            this.filters.AutoSize = true;

            this.filters.ColumnCount = 1;
            this.filters.RowCount = 3;

            this.filters.BackColor = Color.White;

            this.filters.Padding =
                new Padding(16);

            this.filters.Margin =
                new Padding(0, 0, 0, 14);

            this.filters.ColumnStyles.Add(
                new ColumnStyle(
                    SizeType.Percent, 100F));

            this.filters.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            this.filters.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            this.filters.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            // ======================================
            // LABEL KẾT QUẢ QC
            // ======================================

            this.lblQC.Name = "lblQC";

            this.lblQC.Text =
                "Kết quả kiểm tra chất lượng";

            this.lblQC.AutoSize = true;

            this.lblQC.Margin =
                new Padding(0, 0, 0, 8);

            // ======================================
            // COMBOBOX KẾT QUẢ QC
            // ======================================

            this.cboQC.Name = "cboQC";

            this.cboQC.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cboQC.Dock = DockStyle.Fill;

            this.cboQC.DropDownWidth = 850;

            this.cboQC.MaxDropDownItems = 12;

            this.cboQC.Margin =
                new Padding(0);

            this.cboQC.TabIndex = 0;

            this.cboQC.SelectedIndexChanged +=
                new System.EventHandler(
                    this.cboQC_SelectedIndexChanged);

            // ======================================
            // THÔNG TIN BỔ SUNG
            // ======================================

            this.lblInfo.Name = "lblInfo";

            this.lblInfo.Text =
                "Thông tin kết quả kiểm tra chất lượng";

            this.lblInfo.AutoSize = true;

            this.lblInfo.Dock = DockStyle.Fill;

            this.lblInfo.ForeColor =
                Color.FromArgb(70, 101, 91);

            this.lblInfo.Margin =
                new Padding(0, 12, 0, 0);

            this.filters.Controls.Add(
                this.lblQC, 0, 0);

            this.filters.Controls.Add(
                this.cboQC, 0, 1);

            this.filters.Controls.Add(
                this.lblInfo, 0, 2);

            // ======================================
            // TABCONTROL
            // ======================================

            this.tabs.Name = "tabs";

            this.tabs.Dock = DockStyle.Fill;

            this.tabs.Margin = new Padding(0);

            this.tabs.Font =
                new Font("Segoe UI", 10F);

            this.tabs.Padding =
                new Point(14, 6);

            this.tabs.DrawMode =
                TabDrawMode.OwnerDrawFixed;

            this.tabs.SizeMode =
                TabSizeMode.Normal;

            this.tabs.TabIndex = 1;

            // ======================================
            // TAB NHẬP KHO HÀNG ĐẠT
            // ======================================

            this.tabNhap.Name = "tabNhap";

            this.tabNhap.Text =
                "Nhập kho hàng đạt";

            this.tabNhap.BackColor = Color.White;

            this.tabNhap.Padding =
                new Padding(4);

            // ======================================
            // DATAGRIDVIEW NHẬP KHO
            // ======================================

            this.grid.Name = "grid";

            this.grid.Dock = DockStyle.Fill;

            this.grid.Margin = new Padding(0);

            this.grid.BackgroundColor =
                Color.White;

            this.grid.BorderStyle =
                BorderStyle.None;

            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;

            this.grid.RowHeadersVisible = false;

            this.grid.AutoGenerateColumns = false;

            this.grid.ReadOnly = false;

            this.grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.grid.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            this.grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            this.grid.SelectionMode =
                DataGridViewSelectionMode.CellSelect;

            this.grid.EditMode =
                DataGridViewEditMode.EditOnEnter;

            this.grid.EnableHeadersVisualStyles = false;

            this.grid.TabIndex = 0;

            this.tabNhap.Controls.Add(this.grid);

            // ======================================
            // TAB TRẢ HÀNG KHÔNG ĐẠT
            // ======================================

            this.tabTra.Name = "tabTra";

            this.tabTra.Text =
                "Trả hàng không đạt";

            this.tabTra.BackColor =
                Color.White;

            this.tabTra.Padding =
                new Padding(4);

            // ======================================
            // DATAGRIDVIEW TRẢ HÀNG
            // ======================================

            this.gridTra.Name = "gridTra";

            this.gridTra.Dock = DockStyle.Fill;

            this.gridTra.Margin = new Padding(0);

            this.gridTra.BackgroundColor =
                Color.White;

            this.gridTra.BorderStyle =
                BorderStyle.None;

            this.gridTra.AllowUserToAddRows = false;

            this.gridTra.AllowUserToDeleteRows = false;

            this.gridTra.AllowUserToResizeRows = false;

            this.gridTra.RowHeadersVisible = false;

            this.gridTra.AutoGenerateColumns = false;

            this.gridTra.ReadOnly = false;

            this.gridTra.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.gridTra.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            this.gridTra.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            this.gridTra.SelectionMode =
                DataGridViewSelectionMode.CellSelect;

            this.gridTra.EditMode =
                DataGridViewEditMode.EditOnEnter;

            this.gridTra.EnableHeadersVisualStyles =
                false;

            this.gridTra.TabIndex = 0;

            this.tabTra.Controls.Add(this.gridTra);

            // Thêm hai tab vào TabControl.

            this.tabs.TabPages.Add(this.tabNhap);
            this.tabs.TabPages.Add(this.tabTra);

            // ======================================
            // HƯỚNG DẪN NHẬP LIỆU
            // ======================================

            this.lblHint.Name = "lblHint";

            this.lblHint.AutoSize = true;

            this.lblHint.Dock = DockStyle.Fill;

            this.lblHint.ForeColor =
                Color.FromArgb(70, 101, 91);

            this.lblHint.Text =
                "Nhập số lượng thực tế tại cột xanh.";

            this.lblHint.Margin =
                new Padding(4, 12, 4, 8);

            // ======================================
            // KHU VỰC NÚT THAO TÁC
            // ======================================

            this.footer.Name = "footer";

            this.footer.Dock = DockStyle.Fill;

            this.footer.AutoSize = true;

            this.footer.AutoSizeMode =
                AutoSizeMode.GrowAndShrink;

            this.footer.FlowDirection =
                FlowDirection.RightToLeft;

            this.footer.WrapContents = false;

            this.footer.Margin =
                new Padding(0, 8, 0, 0);

            this.footer.Padding = new Padding(0);

            // ======================================
            // NÚT LẬP PHIẾU NHẬP KHO
            // ======================================

            this.btnNhap.Name = "btnNhap";

            this.btnNhap.Text =
                "LẬP PHIẾU NHẬP KHO";

            this.btnNhap.BackColor =
                Color.FromArgb(23, 76, 60);

            this.btnNhap.ForeColor =
                Color.White;

            this.btnNhap.Font =
                new Font(
                    "Segoe UI Semibold", 10F);

            this.btnNhap.FlatStyle =
                FlatStyle.Flat;

            this.btnNhap.FlatAppearance.BorderSize = 0;

            this.btnNhap.Size =
                new Size(235, 42);

            this.btnNhap.Margin =
                new Padding(8, 0, 0, 0);

            this.btnNhap.UseVisualStyleBackColor =
                false;

            this.btnNhap.Cursor =
                Cursors.Hand;

            this.btnNhap.TabIndex = 0;

            this.btnNhap.Click +=
                new System.EventHandler(
                    this.btnNhap_Click);

            // ======================================
            // NÚT LẬP PHIẾU TRẢ HÀNG
            // ======================================

            this.btnTra.Name = "btnTra";

            this.btnTra.Text =
                "LẬP PHIẾU TRẢ HÀNG";

            this.btnTra.BackColor =
                Color.FromArgb(23, 76, 60);

            this.btnTra.ForeColor =
                Color.White;

            this.btnTra.Font =
                new Font(
                    "Segoe UI Semibold", 10F);

            this.btnTra.FlatStyle =
                FlatStyle.Flat;

            this.btnTra.FlatAppearance.BorderSize = 0;

            this.btnTra.Size =
                new Size(235, 42);

            this.btnTra.Margin =
                new Padding(8, 0, 0, 0);

            this.btnTra.UseVisualStyleBackColor =
                false;

            this.btnTra.Cursor =
                Cursors.Hand;

            this.btnTra.TabIndex = 1;

            this.btnTra.Visible = false;

            this.btnTra.Click +=
                new System.EventHandler(
                    this.btnTra_Click);

            // ======================================
            // NÚT ĐÓNG
            // ======================================

            this.btnClose.Name = "btnClose";

            this.btnClose.Text = "Đóng";

            this.btnClose.Size =
                new Size(105, 42);

            this.btnClose.BackColor =
                Color.White;

            this.btnClose.ForeColor =
                Color.FromArgb(23, 76, 60);

            this.btnClose.FlatStyle =
                FlatStyle.Flat;

            this.btnClose.FlatAppearance.BorderSize = 1;

            this.btnClose.FlatAppearance.BorderColor =
                Color.FromArgb(200, 215, 205);

            this.btnClose.UseVisualStyleBackColor =
                false;

            this.btnClose.DialogResult =
                DialogResult.Cancel;

            this.btnClose.CausesValidation =
                false;

            this.btnClose.Cursor =
                Cursors.Hand;

            this.btnClose.Margin =
                new Padding(8, 0, 0, 0);

            this.btnClose.TabIndex = 2;

            this.footer.Controls.Add(this.btnNhap);
            this.footer.Controls.Add(this.btnTra);
            this.footer.Controls.Add(this.btnClose);

            // ======================================
            // GHÉP BỐ CỤC
            // ======================================

            this.root.Controls.Add(
                this.lblTitle, 0, 0);

            this.root.Controls.Add(
                this.filters, 0, 1);

            this.root.Controls.Add(
                this.tabs, 0, 2);

            this.root.Controls.Add(
                this.lblHint, 0, 3);

            this.root.Controls.Add(
                this.footer, 0, 4);

            // ======================================
            // THUỘC TÍNH FORM
            // ======================================

            this.AutoScaleDimensions =
                new SizeF(96F, 96F);

            this.AutoScaleMode =
                AutoScaleMode.Dpi;

            this.BackColor =
                Color.FromArgb(245, 247, 243);

            this.ClientSize =
                new Size(1120, 650);

            this.MinimumSize =
                new Size(760, 480);

            this.Font =
                new Font("Segoe UI", 10F);

            this.Name = "FrmXuLySauQC";

            this.Text = "Nhập kho và trả hàng";

            this.StartPosition =
                FormStartPosition.CenterParent;

            this.CancelButton = this.btnClose;

            this.Controls.Add(this.root);

            ((System.ComponentModel.ISupportInitialize)
                (this.grid)).EndInit();

            ((System.ComponentModel.ISupportInitialize)
                (this.gridTra)).EndInit();

            this.tabNhap.ResumeLayout(false);
            this.tabTra.ResumeLayout(false);

            this.tabs.ResumeLayout(false);

            this.filters.ResumeLayout(false);
            this.filters.PerformLayout();

            this.footer.ResumeLayout(false);
            this.footer.PerformLayout();

            this.root.ResumeLayout(false);
            this.root.PerformLayout();

            this.ResumeLayout(false);
        }
    }
}
