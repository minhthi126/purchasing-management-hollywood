namespace QuanLyMuaHangHollyWoodFurniture.Forms.Admin
{
    partial class FrmDatLaiMatKhau
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.ComboBox cbo;
        private System.Windows.Forms.Button btnReset;
        protected override void Dispose(bool disposing){if(disposing && components != null) components.Dispose();base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.lblTitle=new System.Windows.Forms.Label(); this.lblUser=new System.Windows.Forms.Label(); this.cbo=new System.Windows.Forms.ComboBox(); this.btnReset=new System.Windows.Forms.Button(); this.SuspendLayout();
            this.lblTitle.AutoSize=true; this.lblTitle.Font=new System.Drawing.Font("Segoe UI Semibold",22F); this.lblTitle.ForeColor=System.Drawing.Color.FromArgb(23,76,60); this.lblTitle.Location=new System.Drawing.Point(70,55); this.lblTitle.Name="lblTitle"; this.lblTitle.Text="Đặt lại mật khẩu";
            this.lblUser.AutoSize=true; this.lblUser.Location=new System.Drawing.Point(75,155); this.lblUser.Name="lblUser"; this.lblUser.Text="Chọn người dùng";
            this.cbo.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList; this.cbo.Location=new System.Drawing.Point(245,150); this.cbo.Name="cbo"; this.cbo.Size=new System.Drawing.Size(360,31);
            this.btnReset.BackColor=System.Drawing.Color.FromArgb(23,76,60); this.btnReset.FlatAppearance.BorderSize=0; this.btnReset.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnReset.ForeColor=System.Drawing.Color.White; this.btnReset.Location=new System.Drawing.Point(245,230); this.btnReset.Name="btnReset"; this.btnReset.Size=new System.Drawing.Size(200,45); this.btnReset.Text="ĐẶT LẠI MẬT KHẨU"; this.btnReset.UseVisualStyleBackColor=false; this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            this.AutoScaleDimensions=new System.Drawing.SizeF(96F,96F); this.AutoScaleMode=System.Windows.Forms.AutoScaleMode.Dpi; this.BackColor=System.Drawing.Color.FromArgb(245,247,243); this.ClientSize=new System.Drawing.Size(720,420); this.Controls.Add(this.btnReset); this.Controls.Add(this.cbo); this.Controls.Add(this.lblUser); this.Controls.Add(this.lblTitle); this.Font=new System.Drawing.Font("Segoe UI",10F); this.Name="FrmDatLaiMatKhau"; this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent; this.Text="Đặt lại mật khẩu"; this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
