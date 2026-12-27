namespace QuanLyMuaHangHollyWoodFurniture.Forms
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSide;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.FlowLayoutPanel panelMenu;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblPage;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel pnlTopLine;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSide = new System.Windows.Forms.Panel();
            this.panelMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.pnlTopLine = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblPage = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.pnlSide.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // pnlSide
            this.pnlSide.BackColor = System.Drawing.Color.White;
            this.pnlSide.Controls.Add(this.panelMenu);
            this.pnlSide.Controls.Add(this.lblBrand);
            this.pnlSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSide.Location = new System.Drawing.Point(0, 0);
            this.pnlSide.Name = "pnlSide";
            this.pnlSide.Size = new System.Drawing.Size(300, 720);
            this.pnlSide.TabIndex = 0;
            // panelMenu
            this.panelMenu.AutoScroll = true;
            this.panelMenu.BackColor = System.Drawing.Color.White;
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.panelMenu.Location = new System.Drawing.Point(0, 86);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Padding = new System.Windows.Forms.Padding(13, 0, 13, 12);
            this.panelMenu.Size = new System.Drawing.Size(300, 634);
            this.panelMenu.TabIndex = 1;
            this.panelMenu.WrapContents = false;
            // lblBrand
            this.lblBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBrand.Font = new System.Drawing.Font("Georgia", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(23, 76, 60);
            this.lblBrand.Location = new System.Drawing.Point(0, 0);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Padding = new System.Windows.Forms.Padding(22, 16, 0, 0);
            this.lblBrand.Size = new System.Drawing.Size(300, 86);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "H / W\r\nHOLLY WOOD FURNITURE";
            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.Controls.Add(this.pnlTopLine);
            this.pnlTop.Controls.Add(this.btnLogout);
            this.pnlTop.Controls.Add(this.lblUser);
            this.pnlTop.Controls.Add(this.lblPage);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(300, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(900, 72);
            this.pnlTop.TabIndex = 1;
            // pnlTopLine
            this.pnlTopLine.BackColor = System.Drawing.Color.FromArgb(230, 235, 230);
            this.pnlTopLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTopLine.Location = new System.Drawing.Point(0, 71);
            this.pnlTopLine.Name = "pnlTopLine";
            this.pnlTopLine.Size = new System.Drawing.Size(900, 1);
            this.pnlTopLine.TabIndex = 3;
            // btnLogout
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(230, 235, 230);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 8.7F);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(82, 104, 90);
            this.btnLogout.Location = new System.Drawing.Point(786, 18);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(88, 34);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // lblUser
            this.lblUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 8.7F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(82, 104, 90);
            this.lblUser.Location = new System.Drawing.Point(546, 10);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(225, 48);
            this.lblUser.TabIndex = 1;
            this.lblUser.Text = "Người dùng";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // lblPage
            this.lblPage.AutoSize = true;
            this.lblPage.Font = new System.Drawing.Font("Segoe UI", 8.7F);
            this.lblPage.ForeColor = System.Drawing.Color.FromArgb(137, 149, 141);
            this.lblPage.Location = new System.Drawing.Point(28, 27);
            this.lblPage.Name = "lblPage";
            this.lblPage.Size = new System.Drawing.Size(130, 20);
            this.lblPage.TabIndex = 0;
            this.lblPage.Text = "Hệ thống mua hàng";
            this.lblPage.UseMnemonic = false;
            // panelContent
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(245, 247, 243);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(300, 72);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(900, 648);
            this.panelContent.TabIndex = 2;
            // FrmMain
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlSide);
            this.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.MinimumSize = new System.Drawing.Size(1180, 700);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HOLLY WOOD FURNITURE • Procurement Management";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.pnlSide.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
