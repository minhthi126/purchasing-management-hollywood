
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    partial class FrmLapKiemTraChatLuong
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblDot;
        private ComboBox cboDot;
        private Label lblNgay;
        private DateTimePicker dtNgay;
        private Label lblHint;
        private DataGridView grid;
        private Button btnSave;
        private Button btnCancel;

        private TableLayoutPanel root;
        private TableLayoutPanel filters;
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
            this.lblDot = new Label();
            this.cboDot = new ComboBox();
            this.lblNgay = new Label();
            this.dtNgay = new DateTimePicker();
            this.lblHint = new Label();

            this.grid = new DataGridView();

            this.btnSave = new Button();
            this.btnCancel = new Button();

            this.root = new TableLayoutPanel();
            this.filters = new TableLayoutPanel();
            this.footer = new FlowLayoutPanel();

            ((System.ComponentModel.ISupportInitialize)
                (this.grid)).BeginInit();

            this.SuspendLayout();
            this.root.SuspendLayout();
            this.filters.SuspendLayout();
            this.footer.SuspendLayout();

            // ========================================
            // ROOT - BỐ CỤC CHÍNH
            // ========================================

            this.root.Name = "root";
            this.root.Dock = DockStyle.Fill;

            this.root.ColumnCount = 1;
            this.root.RowCount = 5;

            this.root.Padding = new Padding(24);
            this.root.Margin = new Padding(0);

            this.root.BackColor =
                Color.FromArgb(245, 247, 243);

            this.root.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F));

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

            // ========================================
            // TIÊU ĐỀ
            // ========================================

            this.lblTitle.Name = "lblTitle";
            this.lblTitle.AutoSize = true;

            this.lblTitle.Font =
                new Font("Segoe UI Semibold", 22F);

            this.lblTitle.ForeColor =
                Color.FromArgb(23, 76, 60);

            this.lblTitle.Text =
                "Kiểm tra chất lượng đầu vào";

            this.lblTitle.Margin =
                new Padding(4, 0, 4, 18);

            this.lblTitle.Dock = DockStyle.Fill;

            // ========================================
            // KHU VỰC THÔNG TIN ĐỢT GIAO
            // ========================================

            this.filters.Name = "filters";
            this.filters.Dock = DockStyle.Fill;
            this.filters.AutoSize = true;

            this.filters.ColumnCount = 2;
            this.filters.RowCount = 2;

            this.filters.Padding = new Padding(16);
            this.filters.Margin = new Padding(0, 0, 0, 14);

            this.filters.BackColor = Color.White;

            this.filters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 72F));

            this.filters.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 28F));

            this.filters.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            this.filters.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            // ========================================
            // LABEL ĐỢT GIAO
            // ========================================

            this.lblDot.Name = "lblDot";
            this.lblDot.AutoSize = true;

            this.lblDot.Text = "Đợt giao hàng";

            this.lblDot.Margin =
                new Padding(0, 0, 12, 8);

            // ========================================
            // COMBOBOX ĐỢT GIAO
            // ========================================

            this.cboDot.Name = "cboDot";

            this.cboDot.DropDownStyle =
                ComboBoxStyle.DropDownList;

            this.cboDot.Dock = DockStyle.Fill;

            this.cboDot.Margin =
                new Padding(0, 0, 16, 0);

            this.cboDot.DropDownWidth = 720;

            this.cboDot.MaxDropDownItems = 10;

            this.cboDot.TabIndex = 0;

            this.cboDot.SelectedIndexChanged +=
                new System.EventHandler(
                    this.cboDot_SelectedIndexChanged);

            // ========================================
            // LABEL NGÀY KIỂM TRA
            // ========================================

            this.lblNgay.Name = "lblNgay";
            this.lblNgay.AutoSize = true;

            this.lblNgay.Text = "Ngày kiểm tra";

            this.lblNgay.Margin =
                new Padding(0, 0, 0, 8);

            // ========================================
            // DATE TIME PICKER
            // ========================================

            this.dtNgay.Name = "dtNgay";

            this.dtNgay.CustomFormat = "dd/MM/yyyy";

            this.dtNgay.Format =
                DateTimePickerFormat.Custom;

            this.dtNgay.Dock = DockStyle.Fill;

            this.dtNgay.Margin = new Padding(0);
            this.dtNgay.TabIndex = 1;

            // Thêm control vào khu vực thông tin.

            this.filters.Controls.Add(
                this.lblDot, 0, 0);

            this.filters.Controls.Add(
                this.cboDot, 0, 1);

            this.filters.Controls.Add(
                this.lblNgay, 1, 0);

            this.filters.Controls.Add(
                this.dtNgay, 1, 1);

            // ========================================
            // DATAGRIDVIEW
            // ========================================

            this.grid.Name = "grid";
            this.grid.Dock = DockStyle.Fill;

            this.grid.Margin = new Padding(0);

            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;

            this.grid.AutoGenerateColumns = true;

            this.grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            this.grid.BackgroundColor = Color.White;

            this.grid.BorderStyle = BorderStyle.None;

            this.grid.RowHeadersVisible = false;

            this.grid.EnableHeadersVisualStyles = false;

            this.grid.SelectionMode =
                DataGridViewSelectionMode.CellSelect;

            this.grid.EditMode =
                DataGridViewEditMode.EditOnEnter;

            this.grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            this.grid.TabIndex = 2;

            // ========================================
            // HƯỚNG DẪN NHẬP LIỆU
            // ========================================

            this.lblHint.Name = "lblHint";
            this.lblHint.AutoSize = true;

            this.lblHint.ForeColor =
                Color.FromArgb(70, 101, 91);

            this.lblHint.Text =
                "Nhập số lượng không đạt và lý do ở cột xanh; " +
                "số lượng đạt được tính tự động.";

            this.lblHint.Dock = DockStyle.Fill;

            this.lblHint.Margin =
                new Padding(4, 12, 4, 8);

            // ========================================
            // FOOTER - KHU VỰC NÚT THAO TÁC
            // ========================================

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

            // ========================================
            // NÚT LƯU QC
            // ========================================

            this.btnSave.Name = "btnSave";

            this.btnSave.Text = "LƯU KẾT QUẢ KIỂM TRA";

            this.btnSave.BackColor =
                Color.FromArgb(23, 76, 60);

            this.btnSave.ForeColor = Color.White;

            this.btnSave.Font =
                new Font("Segoe UI Semibold", 10F);

            this.btnSave.FlatStyle = FlatStyle.Flat;

            this.btnSave.FlatAppearance.BorderSize = 0;

            this.btnSave.Size = new Size(220, 42);

            this.btnSave.Margin =
                new Padding(8, 0, 0, 0);

            this.btnSave.UseVisualStyleBackColor = false;

            this.btnSave.Cursor = Cursors.Hand;

            this.btnSave.TabIndex = 0;

            this.btnSave.Click +=
                new System.EventHandler(
                    this.btnSave_Click);

            // ========================================
            // NÚT HỦY
            // ========================================

            this.btnCancel.Name = "btnCancel";

            this.btnCancel.Text = "Hủy";

            this.btnCancel.Size = new Size(100, 42);

            this.btnCancel.BackColor = Color.White;

            this.btnCancel.ForeColor =
                Color.FromArgb(23, 76, 60);

            this.btnCancel.FlatStyle = FlatStyle.Flat;

            this.btnCancel.FlatAppearance.BorderSize = 1;

            this.btnCancel.FlatAppearance.BorderColor =
                Color.FromArgb(200, 215, 205);

            this.btnCancel.UseVisualStyleBackColor = false;

            this.btnCancel.DialogResult =
                DialogResult.Cancel;

            this.btnCancel.CausesValidation = false;

            this.btnCancel.Cursor = Cursors.Hand;

            this.btnCancel.Margin =
                new Padding(8, 0, 0, 0);

            this.btnCancel.TabIndex = 1;

            this.footer.Controls.Add(this.btnSave);
            this.footer.Controls.Add(this.btnCancel);

            // ========================================
            // GHÉP CÁC KHU VỰC VÀO FORM
            // ========================================

            this.root.Controls.Add(
                this.lblTitle, 0, 0);

            this.root.Controls.Add(
                this.filters, 0, 1);

            this.root.Controls.Add(
                this.grid, 0, 2);

            this.root.Controls.Add(
                this.lblHint, 0, 3);

            this.root.Controls.Add(
                this.footer, 0, 4);

            // ========================================
            // THUỘC TÍNH FORM
            // ========================================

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

            this.Name = "FrmLapKiemTraChatLuong";

            this.Text = "Kiểm tra chất lượng đầu vào";

            this.StartPosition =
                FormStartPosition.CenterParent;

            this.CancelButton = this.btnCancel;

            this.Controls.Add(this.root);

            ((System.ComponentModel.ISupportInitialize)
                (this.grid)).EndInit();

            this.footer.ResumeLayout(false);
            this.footer.PerformLayout();

            this.filters.ResumeLayout(false);
            this.filters.PerformLayout();

            this.root.ResumeLayout(false);
            this.root.PerformLayout();

            this.ResumeLayout(false);
        }
    }
}
