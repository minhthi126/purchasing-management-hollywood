namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    partial class FrmLapDonDatMuaTuNhuCau
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblNhuCau;
        private System.Windows.Forms.ComboBox cboNhuCau;
        private System.Windows.Forms.Label lblHopDong;
        private System.Windows.Forms.ComboBox cboHopDong;
        private System.Windows.Forms.Label lblNgayLap;
        private System.Windows.Forms.DateTimePicker dtNgayLap;
        private System.Windows.Forms.Label lblNgayGiao;
        private System.Windows.Forms.DateTimePicker dtNgayGiao;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Button btnCreate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.dtNgayGiao = new System.Windows.Forms.DateTimePicker();
            this.lblNgayGiao = new System.Windows.Forms.Label();
            this.dtNgayLap = new System.Windows.Forms.DateTimePicker();
            this.lblNgayLap = new System.Windows.Forms.Label();
            this.cboHopDong = new System.Windows.Forms.ComboBox();
            this.lblHopDong = new System.Windows.Forms.Label();
            this.cboNhuCau = new System.Windows.Forms.ComboBox();
            this.lblNhuCau = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.btnCreate = new System.Windows.Forms.Button();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(23, 76, 60);
            this.lblTitle.Location = new System.Drawing.Point(32, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Lập đơn đặt mua từ nhu cầu";
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Controls.Add(this.lblCount);
            this.pnlFilter.Controls.Add(this.dtNgayGiao);
            this.pnlFilter.Controls.Add(this.lblNgayGiao);
            this.pnlFilter.Controls.Add(this.dtNgayLap);
            this.pnlFilter.Controls.Add(this.lblNgayLap);
            this.pnlFilter.Controls.Add(this.cboHopDong);
            this.pnlFilter.Controls.Add(this.lblHopDong);
            this.pnlFilter.Controls.Add(this.cboNhuCau);
            this.pnlFilter.Controls.Add(this.lblNhuCau);
            this.pnlFilter.Location = new System.Drawing.Point(32, 95);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1115, 140);
            this.pnlFilter.TabIndex = 1;
            this.lblNhuCau.AutoSize = true;
            this.lblNhuCau.Location = new System.Drawing.Point(24, 22);
            this.lblNhuCau.Name = "lblNhuCau";
            this.lblNhuCau.Text = "Nhu cầu mua";
            this.cboNhuCau.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhuCau.Location = new System.Drawing.Point(24, 55);
            this.cboNhuCau.Name = "cboNhuCau";
            this.cboNhuCau.Size = new System.Drawing.Size(240, 31);
            this.cboNhuCau.SelectedIndexChanged += new System.EventHandler(this.SelectionChanged);
            this.lblHopDong.AutoSize = true;
            this.lblHopDong.Location = new System.Drawing.Point(300, 22);
            this.lblHopDong.Name = "lblHopDong";
            this.lblHopDong.Text = "Hợp đồng / nhà cung cấp";
            this.cboHopDong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHopDong.Location = new System.Drawing.Point(300, 55);
            this.cboHopDong.Name = "cboHopDong";
            this.cboHopDong.Size = new System.Drawing.Size(315, 31);
            this.cboHopDong.SelectedIndexChanged += new System.EventHandler(this.SelectionChanged);
            this.lblNgayLap.AutoSize = true;
            this.lblNgayLap.Location = new System.Drawing.Point(650, 22);
            this.lblNgayLap.Name = "lblNgayLap";
            this.lblNgayLap.Text = "Ngày lập";
            this.dtNgayLap.CustomFormat = "dd/MM/yyyy";
            this.dtNgayLap.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtNgayLap.Location = new System.Drawing.Point(650, 55);
            this.dtNgayLap.Name = "dtNgayLap";
            this.dtNgayLap.Size = new System.Drawing.Size(160, 31);
            this.dtNgayLap.ValueChanged += new System.EventHandler(this.SelectionChanged);
            this.lblNgayGiao.AutoSize = true;
            this.lblNgayGiao.Location = new System.Drawing.Point(835, 22);
            this.lblNgayGiao.Name = "lblNgayGiao";
            this.lblNgayGiao.Text = "Ngày giao yêu cầu";
            this.dtNgayGiao.CustomFormat = "dd/MM/yyyy";
            this.dtNgayGiao.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtNgayGiao.Location = new System.Drawing.Point(835, 55);
            this.dtNgayGiao.Name = "dtNgayGiao";
            this.dtNgayGiao.Size = new System.Drawing.Size(210, 31);
            this.lblCount.AutoSize = true;
            this.lblCount.ForeColor = System.Drawing.Color.DimGray;
            this.lblCount.Location = new System.Drawing.Point(24, 105);
            this.lblCount.Name = "lblCount";
            this.lblCount.Text = "Vật tư có thể đặt: 0";
            this.grid.AllowUserToAddRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.Location = new System.Drawing.Point(32, 260);
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1115, 390);
            this.grid.TabIndex = 2;
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(23, 76, 60);
            this.btnCreate.FlatAppearance.BorderSize = 0;
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.Location = new System.Drawing.Point(895, 675);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(252, 48);
            this.btnCreate.TabIndex = 3;
            this.btnCreate.Text = "TẠO ĐƠN ĐẶT MUA";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 243);
            this.ClientSize = new System.Drawing.Size(1180, 760);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmLapDonDatMuaTuNhuCau";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Lập đơn đặt mua";
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
