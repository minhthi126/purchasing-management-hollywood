namespace QuanLyMuaHangHollyWoodFurniture.Forms.Admin
{
    partial class FrmKhoaMoTaiKhoan
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Button btnToggle;
        protected override void Dispose(bool disposing){if(disposing && components != null) components.Dispose(); base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.btnToggle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 22F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(23,76,60);
            this.lblTitle.Location = new System.Drawing.Point(35,30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Khóa / mở khóa tài khoản";
            this.grid.AllowUserToAddRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.Location = new System.Drawing.Point(35,100);
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(890,440);
            this.btnToggle.BackColor = System.Drawing.Color.FromArgb(23,76,60);
            this.btnToggle.FlatAppearance.BorderSize = 0;
            this.btnToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggle.ForeColor = System.Drawing.Color.White;
            this.btnToggle.Location = new System.Drawing.Point(35,565);
            this.btnToggle.Name = "btnToggle";
            this.btnToggle.Size = new System.Drawing.Size(190,42);
            this.btnToggle.Text = "ĐỔI TRẠNG THÁI";
            this.btnToggle.UseVisualStyleBackColor = false;
            this.btnToggle.Click += new System.EventHandler(this.btnToggle_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(245,247,243);
            this.ClientSize = new System.Drawing.Size(960,650);
            this.Controls.Add(this.btnToggle);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI",10F);
            this.Name = "FrmKhoaMoTaiKhoan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Khóa / mở tài khoản";
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
