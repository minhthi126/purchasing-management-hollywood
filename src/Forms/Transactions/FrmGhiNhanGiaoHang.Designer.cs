namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    partial class FrmGhiNhanGiaoHang
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.TableLayoutPanel filterLayout;
        private System.Windows.Forms.FlowLayoutPanel footerLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPO;
        private System.Windows.Forms.ComboBox cboPO;
        private System.Windows.Forms.Label lblNgay;
        private System.Windows.Forms.DateTimePicker dtNgay;
        private System.Windows.Forms.Label lblPhieu;
        private System.Windows.Forms.TextBox txtPhieu;
        private System.Windows.Forms.Label lblPhieuGuide;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Label lblGuide;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.filterLayout = new System.Windows.Forms.TableLayoutPanel();
            this.footerLayout = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPO = new System.Windows.Forms.Label();
            this.cboPO = new System.Windows.Forms.ComboBox();
            this.lblNgay = new System.Windows.Forms.Label();
            this.dtNgay = new System.Windows.Forms.DateTimePicker();
            this.lblPhieu = new System.Windows.Forms.Label();
            this.txtPhieu = new System.Windows.Forms.TextBox();
            this.lblPhieuGuide = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.lblGuide = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.rootLayout.SuspendLayout();
            this.filterLayout.SuspendLayout();
            this.footerLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // rootLayout: only the grid expands; the footer is always reserved.
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowCount = 5;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Padding = new System.Windows.Forms.Padding(24);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.TabIndex = 0;
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(23, 76, 60);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Ghi nhận đợt giao hàng";
            // filterLayout
            this.filterLayout.AutoSize = true;
            this.filterLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.filterLayout.BackColor = System.Drawing.Color.White;
            this.filterLayout.ColumnCount = 3;
            this.filterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.filterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.filterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.filterLayout.RowCount = 3;
            this.filterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.filterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.filterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.filterLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterLayout.Padding = new System.Windows.Forms.Padding(12);
            this.filterLayout.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.filterLayout.Name = "filterLayout";
            this.filterLayout.TabIndex = 1;
            // lblPO
            this.lblPO.AutoSize = true;
            this.lblPO.Margin = new System.Windows.Forms.Padding(4, 4, 4, 6);
            this.lblPO.Name = "lblPO";
            this.lblPO.Text = "Đơn đặt mua";
            // cboPO
            this.cboPO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPO.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboPO.Margin = new System.Windows.Forms.Padding(4, 0, 12, 4);
            this.cboPO.DropDownWidth = 640;
            this.cboPO.Name = "cboPO";
            this.cboPO.TabIndex = 0;
            this.cboPO.SelectedIndexChanged += new System.EventHandler(this.cboPO_SelectedIndexChanged);
            // lblNgay
            this.lblNgay.AutoSize = true;
            this.lblNgay.Margin = new System.Windows.Forms.Padding(4, 4, 4, 6);
            this.lblNgay.Name = "lblNgay";
            this.lblNgay.Text = "Ngày giao";
            // dtNgay
            this.dtNgay.CustomFormat = "dd/MM/yyyy";
            this.dtNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtNgay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtNgay.Margin = new System.Windows.Forms.Padding(4, 0, 12, 4);
            this.dtNgay.Name = "dtNgay";
            this.dtNgay.TabIndex = 1;
            // lblPhieu
            this.lblPhieu.AutoSize = true;
            this.lblPhieu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 6);
            this.lblPhieu.Name = "lblPhieu";
            this.lblPhieu.Text = "Số phiếu giao hàng";
            // txtPhieu
            this.txtPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPhieu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 4);
            this.txtPhieu.MaxLength = 50;
            this.txtPhieu.Name = "txtPhieu";
            this.txtPhieu.TabIndex = 2;
            // lblPhieuGuide
            this.lblPhieuGuide.AutoSize = true;
            this.lblPhieuGuide.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblPhieuGuide.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhieuGuide.ForeColor = System.Drawing.Color.FromArgb(70, 101, 91);
            this.lblPhieuGuide.Margin = new System.Windows.Forms.Padding(4, 4, 4, 0);
            this.lblPhieuGuide.Name = "lblPhieuGuide";
            this.lblPhieuGuide.Text = "Nếu để trống ô Số phiếu giao hàng, hệ thống sẽ tự động sinh mã.";
            this.filterLayout.Controls.Add(this.lblPO, 0, 0);
            this.filterLayout.Controls.Add(this.cboPO, 0, 1);
            this.filterLayout.Controls.Add(this.lblNgay, 1, 0);
            this.filterLayout.Controls.Add(this.dtNgay, 1, 1);
            this.filterLayout.Controls.Add(this.lblPhieu, 2, 0);
            this.filterLayout.Controls.Add(this.txtPhieu, 2, 1);
            this.filterLayout.Controls.Add(this.lblPhieuGuide, 0, 2);
            this.filterLayout.SetColumnSpan(this.lblPhieuGuide, 3);
            // grid
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Margin = new System.Windows.Forms.Padding(0);
            this.grid.Name = "grid";
            this.grid.TabIndex = 2;
            // lblGuide
            this.lblGuide.AutoSize = true;
            this.lblGuide.ForeColor = System.Drawing.Color.FromArgb(70, 101, 91);
            this.lblGuide.Margin = new System.Windows.Forms.Padding(0, 10, 0, 4);
            this.lblGuide.Name = "lblGuide";
            this.lblGuide.Text = "Nhập số lượng ở cột xanh Giao lần này; nhập 0 nếu không giao vật tư đó.";
            // footerLayout
            this.footerLayout.AutoSize = true;
            this.footerLayout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.footerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerLayout.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.footerLayout.WrapContents = false;
            this.footerLayout.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.footerLayout.Name = "footerLayout";
            this.footerLayout.TabIndex = 3;
            // btnSave
            this.btnSave.AutoSize = true;
            this.btnSave.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(23, 76, 60);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnSave.MinimumSize = new System.Drawing.Size(220, 42);
            this.btnSave.Padding = new System.Windows.Forms.Padding(12, 4, 12, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "GHI NHẬN GIAO HÀNG";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // btnCancel
            this.btnCancel.AutoSize = true;
            this.btnCancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.CausesValidation = false;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(205, 218, 211);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(23, 76, 60);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(0);
            this.btnCancel.MinimumSize = new System.Drawing.Size(100, 42);
            this.btnCancel.Padding = new System.Windows.Forms.Padding(12, 4, 12, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.footerLayout.Controls.Add(this.btnSave);
            this.footerLayout.Controls.Add(this.btnCancel);
            // FrmGhiNhanGiaoHang
            this.rootLayout.Controls.Add(this.lblTitle, 0, 0);
            this.rootLayout.Controls.Add(this.filterLayout, 0, 1);
            this.rootLayout.Controls.Add(this.grid, 0, 2);
            this.rootLayout.Controls.Add(this.lblGuide, 0, 3);
            this.rootLayout.Controls.Add(this.footerLayout, 0, 4);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 243);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(1120, 620);
            this.Controls.Add(this.rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(760, 480);
            this.Name = "FrmGhiNhanGiaoHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ghi nhận đợt giao hàng";
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.footerLayout.ResumeLayout(false);
            this.footerLayout.PerformLayout();
            this.filterLayout.ResumeLayout(false);
            this.filterLayout.PerformLayout();
            this.rootLayout.ResumeLayout(false);
            this.rootLayout.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
