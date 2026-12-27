namespace QuanLyMuaHangHollyWoodFurniture.Forms
{
    partial class FrmDangNhap
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblIntro;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserTitle;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPassTitle;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.CheckBox chkShow;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblFooter;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblIntro = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblFooter = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.chkShow = new System.Windows.Forms.CheckBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.lblPassTitle = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblUserTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnlLeft.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            // pnlLeft
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(22, 73, 57);
            this.pnlLeft.Controls.Add(this.lblIntro);
            this.pnlLeft.Controls.Add(this.lblBrand);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(430, 640);
            this.pnlLeft.TabIndex = 0;
            // lblIntro
            this.lblIntro.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblIntro.ForeColor = System.Drawing.Color.FromArgb(218, 232, 222);
            this.lblIntro.Location = new System.Drawing.Point(58, 325);
            this.lblIntro.Name = "lblIntro";
            this.lblIntro.Size = new System.Drawing.Size(318, 145);
            this.lblIntro.TabIndex = 1;
            this.lblIntro.Text = "PROCUREMENT MANAGEMENT\r\n\r\nGiải pháp quản trị mua hàng xuyên suốt\r\nTừ nhu cầu đến đơn đặt mua, QC, nhập kho\r\nvà đối chiếu công nợ.";
            // lblBrand
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 24F);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(56, 92);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(325, 200);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "H / W\r\n\r\nHOLLY WOOD\r\nFURNITURE";
            // pnlCard
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.lblFooter);
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Controls.Add(this.chkShow);
            this.pnlCard.Controls.Add(this.txtPass);
            this.pnlCard.Controls.Add(this.lblPassTitle);
            this.pnlCard.Controls.Add(this.txtUser);
            this.pnlCard.Controls.Add(this.lblUserTitle);
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblWelcome);
            this.pnlCard.Location = new System.Drawing.Point(535, 78);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(450, 480);
            this.pnlCard.TabIndex = 1;
            // lblFooter
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(103, 116, 108);
            this.lblFooter.Location = new System.Drawing.Point(45, 424);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(360, 28);
            this.lblFooter.TabIndex = 8;
            this.lblFooter.Text = "Bảo mật theo vai trò  •  Hệ thống quản lý mua hàng";
            // btnLogin
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(22, 73, 57);
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(45, 355);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(360, 50);
            this.btnLogin.TabIndex = 7;
            this.btnLogin.Text = "ĐĂNG NHẬP  →";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // chkShow
            this.chkShow.AutoSize = true;
            this.chkShow.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkShow.Location = new System.Drawing.Point(45, 310);
            this.chkShow.Name = "chkShow";
            this.chkShow.Size = new System.Drawing.Size(117, 24);
            this.chkShow.TabIndex = 6;
            this.chkShow.Text = "Hiện mật khẩu";
            this.chkShow.UseVisualStyleBackColor = true;
            this.chkShow.CheckedChanged += new System.EventHandler(this.chkShow_CheckedChanged);
            // txtPass
            this.txtPass.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPass.Location = new System.Drawing.Point(45, 263);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(360, 30);
            this.txtPass.TabIndex = 5;
            this.txtPass.UseSystemPasswordChar = true;
            // lblPassTitle
            this.lblPassTitle.AutoSize = true;
            this.lblPassTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblPassTitle.Location = new System.Drawing.Point(45, 236);
            this.lblPassTitle.Name = "lblPassTitle";
            this.lblPassTitle.Size = new System.Drawing.Size(82, 20);
            this.lblPassTitle.TabIndex = 4;
            this.lblPassTitle.Text = "MẬT KHẨU";
            // txtUser
            this.txtUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUser.Location = new System.Drawing.Point(45, 188);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(360, 30);
            this.txtUser.TabIndex = 3;
            // lblUserTitle
            this.lblUserTitle.AutoSize = true;
            this.lblUserTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblUserTitle.Location = new System.Drawing.Point(45, 161);
            this.lblUserTitle.Name = "lblUserTitle";
            this.lblUserTitle.Size = new System.Drawing.Size(120, 20);
            this.lblUserTitle.TabIndex = 2;
            this.lblUserTitle.Text = "TÊN ĐĂNG NHẬP";
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 21F);
            this.lblTitle.Location = new System.Drawing.Point(43, 82);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(315, 47);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Đăng nhập hệ thống";
            // lblWelcome
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(63, 133, 94);
            this.lblWelcome.Location = new System.Drawing.Point(45, 45);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(165, 21);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "CHÀO MỪNG TRỞ LẠI";
            // FrmDangNhap
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(246, 248, 245);
            this.ClientSize = new System.Drawing.Size(1050, 640);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlLeft);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1000, 620);
            this.Name = "FrmDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HOLLY WOOD • Đăng nhập hệ thống mua hàng";
            this.Resize += new System.EventHandler(this.FrmDangNhap_Resize);
            this.Shown += new System.EventHandler(this.FrmDangNhap_Shown);
            this.pnlLeft.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
