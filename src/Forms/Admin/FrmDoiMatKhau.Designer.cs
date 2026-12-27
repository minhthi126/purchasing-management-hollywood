namespace QuanLyMuaHangHollyWoodFurniture.Forms.Admin
{
    partial class FrmDoiMatKhau
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblOld;
        private System.Windows.Forms.Label lblNew;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtOld;
        private System.Windows.Forms.TextBox txtNew;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Button btnSave;
        protected override void Dispose(bool disposing){if(disposing && components != null) components.Dispose();base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblOld = new System.Windows.Forms.Label();
            this.lblNew = new System.Windows.Forms.Label();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtOld = new System.Windows.Forms.TextBox();
            this.txtNew = new System.Windows.Forms.TextBox();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold",22F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(23,76,60);
            this.lblTitle.Location = new System.Drawing.Point(120,45);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Đổi mật khẩu";
            this.lblOld.AutoSize = true; this.lblOld.Location = new System.Drawing.Point(120,140); this.lblOld.Name="lblOld"; this.lblOld.Text="Mật khẩu hiện tại";
            this.lblNew.AutoSize = true; this.lblNew.Location = new System.Drawing.Point(120,210); this.lblNew.Name="lblNew"; this.lblNew.Text="Mật khẩu mới";
            this.lblConfirm.AutoSize = true; this.lblConfirm.Location = new System.Drawing.Point(120,280); this.lblConfirm.Name="lblConfirm"; this.lblConfirm.Text="Xác nhận mật khẩu";
            this.txtOld.Location = new System.Drawing.Point(330,135); this.txtOld.Name="txtOld"; this.txtOld.Size=new System.Drawing.Size(300,30); this.txtOld.UseSystemPasswordChar=true;
            this.txtNew.Location = new System.Drawing.Point(330,205); this.txtNew.Name="txtNew"; this.txtNew.Size=new System.Drawing.Size(300,30); this.txtNew.UseSystemPasswordChar=true;
            this.txtConfirm.Location = new System.Drawing.Point(330,275); this.txtConfirm.Name="txtConfirm"; this.txtConfirm.Size=new System.Drawing.Size(300,30); this.txtConfirm.UseSystemPasswordChar=true;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(23,76,60); this.btnSave.FlatAppearance.BorderSize=0; this.btnSave.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnSave.ForeColor=System.Drawing.Color.White; this.btnSave.Location=new System.Drawing.Point(330,350); this.btnSave.Name="btnSave"; this.btnSave.Size=new System.Drawing.Size(190,45); this.btnSave.Text="ĐỔI MẬT KHẨU"; this.btnSave.UseVisualStyleBackColor=false; this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.AutoScaleDimensions=new System.Drawing.SizeF(96F,96F); this.AutoScaleMode=System.Windows.Forms.AutoScaleMode.Dpi; this.BackColor=System.Drawing.Color.FromArgb(245,247,243); this.ClientSize=new System.Drawing.Size(760,500); this.Controls.Add(this.btnSave); this.Controls.Add(this.txtConfirm); this.Controls.Add(this.txtNew); this.Controls.Add(this.txtOld); this.Controls.Add(this.lblConfirm); this.Controls.Add(this.lblNew); this.Controls.Add(this.lblOld); this.Controls.Add(this.lblTitle); this.Font=new System.Drawing.Font("Segoe UI",10F); this.Name="FrmDoiMatKhau"; this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent; this.Text="Đổi mật khẩu"; this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
