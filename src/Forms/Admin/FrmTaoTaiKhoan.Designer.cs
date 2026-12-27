namespace QuanLyMuaHangHollyWoodFurniture.Forms.Admin
{
    partial class FrmTaoTaiKhoan
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblNV;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.ComboBox cboNV;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnSave;
        protected override void Dispose(bool disposing){if(disposing && components != null) components.Dispose();base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.lblTitle=new System.Windows.Forms.Label(); this.lblNV=new System.Windows.Forms.Label(); this.lblUser=new System.Windows.Forms.Label(); this.lblRole=new System.Windows.Forms.Label(); this.lblPassword=new System.Windows.Forms.Label(); this.cboNV=new System.Windows.Forms.ComboBox(); this.cboRole=new System.Windows.Forms.ComboBox(); this.txtUser=new System.Windows.Forms.TextBox(); this.txtPassword=new System.Windows.Forms.TextBox(); this.btnSave=new System.Windows.Forms.Button(); this.SuspendLayout();
            this.lblTitle.AutoSize=true; this.lblTitle.Font=new System.Drawing.Font("Segoe UI Semibold",22F); this.lblTitle.ForeColor=System.Drawing.Color.FromArgb(23,76,60); this.lblTitle.Location=new System.Drawing.Point(70,45); this.lblTitle.Name="lblTitle"; this.lblTitle.Text="Tạo tài khoản người dùng";
            this.lblNV.AutoSize=true; this.lblNV.Location=new System.Drawing.Point(75,135); this.lblNV.Name="lblNV"; this.lblNV.Text="Nhân viên";
            this.lblUser.AutoSize=true; this.lblUser.Location=new System.Drawing.Point(75,205); this.lblUser.Name="lblUser"; this.lblUser.Text="Tên đăng nhập";
            this.lblRole.AutoSize=true; this.lblRole.Location=new System.Drawing.Point(75,275); this.lblRole.Name="lblRole"; this.lblRole.Text="Vai trò";
            this.lblPassword.AutoSize=true; this.lblPassword.Location=new System.Drawing.Point(75,345); this.lblPassword.Name="lblPassword"; this.lblPassword.Text="Mật khẩu khởi tạo";
            this.cboNV.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboNV.Location=new System.Drawing.Point(280,130); this.cboNV.Name="cboNV"; this.cboNV.Size=new System.Drawing.Size(380,31); this.cboNV.SelectedIndexChanged += new System.EventHandler(this.cboNV_SelectedIndexChanged);
            this.txtUser.Location=new System.Drawing.Point(280,200); this.txtUser.Name="txtUser"; this.txtUser.Size=new System.Drawing.Size(380,30);
            this.cboRole.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboRole.Location=new System.Drawing.Point(280,270); this.cboRole.Name="cboRole"; this.cboRole.Size=new System.Drawing.Size(380,31);
            this.txtPassword.Location=new System.Drawing.Point(280,340); this.txtPassword.Name="txtPassword"; this.txtPassword.Size=new System.Drawing.Size(380,30);
            this.btnSave.BackColor=System.Drawing.Color.FromArgb(23,76,60); this.btnSave.FlatAppearance.BorderSize=0; this.btnSave.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnSave.ForeColor=System.Drawing.Color.White; this.btnSave.Location=new System.Drawing.Point(280,420); this.btnSave.Name="btnSave"; this.btnSave.Size=new System.Drawing.Size(190,46); this.btnSave.Text="TẠO TÀI KHOẢN"; this.btnSave.UseVisualStyleBackColor=false; this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.AutoScaleDimensions=new System.Drawing.SizeF(96F,96F); this.AutoScaleMode=System.Windows.Forms.AutoScaleMode.Dpi; this.BackColor=System.Drawing.Color.FromArgb(245,247,243); this.ClientSize=new System.Drawing.Size(780,560); this.Controls.Add(this.btnSave); this.Controls.Add(this.txtPassword); this.Controls.Add(this.cboRole); this.Controls.Add(this.txtUser); this.Controls.Add(this.cboNV); this.Controls.Add(this.lblPassword); this.Controls.Add(this.lblRole); this.Controls.Add(this.lblUser); this.Controls.Add(this.lblNV); this.Controls.Add(this.lblTitle); this.Font=new System.Drawing.Font("Segoe UI",10F); this.Name="FrmTaoTaiKhoan"; this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent; this.Text="Tạo tài khoản"; this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
