namespace QuanLyMuaHangHollyWoodFurniture.Forms
{
    partial class FrmDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Panel pnlHero;
        private System.Windows.Forms.Label lblEyebrow;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.TableLayoutPanel tlpKpi;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Label lblCard1;
        private System.Windows.Forms.Label lblCard2;
        private System.Windows.Forms.Label lblCard3;
        private System.Windows.Forms.Label lblCard4;
        private System.Windows.Forms.Label lblKpi1;
        private System.Windows.Forms.Label lblKpi2;
        private System.Windows.Forms.Label lblKpi3;
        private System.Windows.Forms.Label lblKpi4;
        private System.Windows.Forms.Label lblHint1;
        private System.Windows.Forms.Label lblHint2;
        private System.Windows.Forms.Label lblHint3;
        private System.Windows.Forms.Label lblHint4;
        private System.Windows.Forms.Panel pnlTasks;
        private System.Windows.Forms.Label lblTasks;
        private System.Windows.Forms.Label lblTasksHint;
        private System.Windows.Forms.DataGridView gridTasks;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlRoot = new System.Windows.Forms.Panel();
            this.pnlTasks = new System.Windows.Forms.Panel();
            this.gridTasks = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblTasksHint = new System.Windows.Forms.Label();
            this.lblTasks = new System.Windows.Forms.Label();
            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblHint1 = new System.Windows.Forms.Label();
            this.lblKpi1 = new System.Windows.Forms.Label();
            this.lblCard1 = new System.Windows.Forms.Label();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblHint2 = new System.Windows.Forms.Label();
            this.lblKpi2 = new System.Windows.Forms.Label();
            this.lblCard2 = new System.Windows.Forms.Label();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblHint3 = new System.Windows.Forms.Label();
            this.lblKpi3 = new System.Windows.Forms.Label();
            this.lblCard3 = new System.Windows.Forms.Label();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblHint4 = new System.Windows.Forms.Label();
            this.lblKpi4 = new System.Windows.Forms.Label();
            this.lblCard4 = new System.Windows.Forms.Label();
            this.pnlHero = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblEyebrow = new System.Windows.Forms.Label();
            this.pnlRoot.SuspendLayout();
            this.pnlTasks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTasks)).BeginInit();
            this.tlpKpi.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            this.pnlHero.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRoot
            // 
            this.pnlRoot.AutoScroll = true;
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.pnlRoot.Controls.Add(this.pnlTasks);
            this.pnlRoot.Controls.Add(this.tlpKpi);
            this.pnlRoot.Controls.Add(this.pnlHero);
            this.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoot.Location = new System.Drawing.Point(0, 0);
            this.pnlRoot.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(36, 36, 36, 36);
            this.pnlRoot.Size = new System.Drawing.Size(1575, 1035);
            this.pnlRoot.TabIndex = 0;
            // 
            // pnlTasks
            // 
            this.pnlTasks.BackColor = System.Drawing.Color.White;
            this.pnlTasks.Controls.Add(this.gridTasks);
            this.pnlTasks.Controls.Add(this.lblStatus);
            this.pnlTasks.Controls.Add(this.lblTasksHint);
            this.pnlTasks.Controls.Add(this.lblTasks);
            this.pnlTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTasks.Location = new System.Drawing.Point(36, 414);
            this.pnlTasks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlTasks.Name = "pnlTasks";
            this.pnlTasks.Padding = new System.Windows.Forms.Padding(27, 70, 27, 27);
            this.pnlTasks.Size = new System.Drawing.Size(1503, 585);
            this.pnlTasks.TabIndex = 2;
            // 
            // gridTasks
            // 
            this.gridTasks.AllowUserToAddRows = false;
            this.gridTasks.AllowUserToDeleteRows = false;
            this.gridTasks.ColumnHeadersHeight = 34;
            this.gridTasks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridTasks.Location = new System.Drawing.Point(27, 70);
            this.gridTasks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gridTasks.Name = "gridTasks";
            this.gridTasks.ReadOnly = true;
            this.gridTasks.RowHeadersWidth = 51;
            this.gridTasks.Size = new System.Drawing.Size(1449, 488);
            this.gridTasks.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(81)))), ((int)(((byte)(73)))));
            this.lblStatus.Location = new System.Drawing.Point(975, 20);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(495, 33);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTasksHint
            // 
            this.lblTasksHint.AutoSize = true;
            this.lblTasksHint.Font = new System.Drawing.Font("Segoe UI", 8.4F);
            this.lblTasksHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(135)))), ((int)(((byte)(128)))));
            this.lblTasksHint.Location = new System.Drawing.Point(28, 22);
            this.lblTasksHint.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTasksHint.Name = "lblTasksHint";
            this.lblTasksHint.Size = new System.Drawing.Size(0, 23);
            this.lblTasksHint.TabIndex = 1;
            // 
            // lblTasks
            // 
            this.lblTasks.AutoSize = true;
            this.lblTasks.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblTasks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(55)))), ((int)(((byte)(47)))));
            this.lblTasks.Location = new System.Drawing.Point(26, 15);
            this.lblTasks.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTasks.Name = "lblTasks";
            this.lblTasks.Size = new System.Drawing.Size(241, 30);
            this.lblTasks.TabIndex = 0;
            this.lblTasks.Text = "Công việc cần theo dõi";
            // 
            // tlpKpi
            // 
            this.tlpKpi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.tlpKpi.ColumnCount = 4;
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.Controls.Add(this.pnlCard1, 0, 0);
            this.tlpKpi.Controls.Add(this.pnlCard2, 1, 0);
            this.tlpKpi.Controls.Add(this.pnlCard3, 2, 0);
            this.tlpKpi.Controls.Add(this.pnlCard4, 3, 0);
            this.tlpKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKpi.Location = new System.Drawing.Point(36, 204);
            this.tlpKpi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tlpKpi.Name = "tlpKpi";
            this.tlpKpi.Padding = new System.Windows.Forms.Padding(0, 15, 0, 15);
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpi.Size = new System.Drawing.Size(1503, 210);
            this.tlpKpi.TabIndex = 1;
            // 
            // pnlCard1
            // 
            this.pnlCard1.BackColor = System.Drawing.Color.White;
            this.pnlCard1.Controls.Add(this.lblHint1);
            this.pnlCard1.Controls.Add(this.lblKpi1);
            this.pnlCard1.Controls.Add(this.lblCard1);
            this.pnlCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard1.Location = new System.Drawing.Point(0, 15);
            this.pnlCard1.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(363, 180);
            this.pnlCard1.TabIndex = 0;
            // 
            // lblHint1
            // 
            this.lblHint1.AutoSize = true;
            this.lblHint1.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this.lblHint1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(135)))), ((int)(((byte)(128)))));
            this.lblHint1.Location = new System.Drawing.Point(27, 147);
            this.lblHint1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHint1.Name = "lblHint1";
            this.lblHint1.Size = new System.Drawing.Size(159, 23);
            this.lblHint1.TabIndex = 2;
            this.lblHint1.Text = "Chưa hoàn tất mua";
            // 
            // lblKpi1
            // 
            this.lblKpi1.AutoSize = true;
            this.lblKpi1.Font = new System.Drawing.Font("Segoe UI Semibold", 21F);
            this.lblKpi1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.lblKpi1.Location = new System.Drawing.Point(24, 66);
            this.lblKpi1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKpi1.Name = "lblKpi1";
            this.lblKpi1.Size = new System.Drawing.Size(67, 57);
            this.lblKpi1.TabIndex = 1;
            this.lblKpi1.Text = "—";
            // 
            // lblCard1
            // 
            this.lblCard1.AutoSize = true;
            this.lblCard1.Font = new System.Drawing.Font("Segoe UI", 8.8F);
            this.lblCard1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(135)))), ((int)(((byte)(128)))));
            this.lblCard1.Location = new System.Drawing.Point(27, 26);
            this.lblCard1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard1.Name = "lblCard1";
            this.lblCard1.Size = new System.Drawing.Size(165, 25);
            this.lblCard1.TabIndex = 0;
            this.lblCard1.Text = "Nhu cầu đang xử lý";
            // 
            // pnlCard2
            // 
            this.pnlCard2.BackColor = System.Drawing.Color.White;
            this.pnlCard2.Controls.Add(this.lblHint2);
            this.pnlCard2.Controls.Add(this.lblKpi2);
            this.pnlCard2.Controls.Add(this.lblCard2);
            this.pnlCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard2.Location = new System.Drawing.Point(375, 15);
            this.pnlCard2.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(363, 180);
            this.pnlCard2.TabIndex = 1;
            // 
            // lblHint2
            // 
            this.lblHint2.AutoSize = true;
            this.lblHint2.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this.lblHint2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(135)))), ((int)(((byte)(128)))));
            this.lblHint2.Location = new System.Drawing.Point(27, 147);
            this.lblHint2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHint2.Name = "lblHint2";
            this.lblHint2.Size = new System.Drawing.Size(196, 23);
            this.lblHint2.TabIndex = 2;
            this.lblHint2.Text = "Đang trình / đang duyệt";
            // 
            // lblKpi2
            // 
            this.lblKpi2.AutoSize = true;
            this.lblKpi2.Font = new System.Drawing.Font("Segoe UI Semibold", 21F);
            this.lblKpi2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.lblKpi2.Location = new System.Drawing.Point(24, 66);
            this.lblKpi2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKpi2.Name = "lblKpi2";
            this.lblKpi2.Size = new System.Drawing.Size(67, 57);
            this.lblKpi2.TabIndex = 1;
            this.lblKpi2.Text = "—";
            // 
            // lblCard2
            // 
            this.lblCard2.AutoSize = true;
            this.lblCard2.Font = new System.Drawing.Font("Segoe UI", 8.8F);
            this.lblCard2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(135)))), ((int)(((byte)(128)))));
            this.lblCard2.Location = new System.Drawing.Point(27, 26);
            this.lblCard2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard2.Name = "lblCard2";
            this.lblCard2.Size = new System.Drawing.Size(165, 25);
            this.lblCard2.TabIndex = 0;
            this.lblCard2.Text = "Đơn chờ phê duyệt";
            // 
            // pnlCard3
            // 
            this.pnlCard3.BackColor = System.Drawing.Color.White;
            this.pnlCard3.Controls.Add(this.lblHint3);
            this.pnlCard3.Controls.Add(this.lblKpi3);
            this.pnlCard3.Controls.Add(this.lblCard3);
            this.pnlCard3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard3.Location = new System.Drawing.Point(750, 15);
            this.pnlCard3.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(363, 180);
            this.pnlCard3.TabIndex = 2;
            // 
            // lblHint3
            // 
            this.lblHint3.AutoSize = true;
            this.lblHint3.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this.lblHint3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(135)))), ((int)(((byte)(128)))));
            this.lblHint3.Location = new System.Drawing.Point(27, 147);
            this.lblHint3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHint3.Name = "lblHint3";
            this.lblHint3.Size = new System.Drawing.Size(239, 23);
            this.lblHint3.TabIndex = 2;
            this.lblHint3.Text = "Ghi nhận trong tháng hiện tại";
            // 
            // lblKpi3
            // 
            this.lblKpi3.AutoSize = true;
            this.lblKpi3.Font = new System.Drawing.Font("Segoe UI Semibold", 21F);
            this.lblKpi3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.lblKpi3.Location = new System.Drawing.Point(24, 66);
            this.lblKpi3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKpi3.Name = "lblKpi3";
            this.lblKpi3.Size = new System.Drawing.Size(67, 57);
            this.lblKpi3.TabIndex = 1;
            this.lblKpi3.Text = "—";
            // 
            // lblCard3
            // 
            this.lblCard3.AutoSize = true;
            this.lblCard3.Font = new System.Drawing.Font("Segoe UI", 8.8F);
            this.lblCard3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(135)))), ((int)(((byte)(128)))));
            this.lblCard3.Location = new System.Drawing.Point(27, 26);
            this.lblCard3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard3.Name = "lblCard3";
            this.lblCard3.Size = new System.Drawing.Size(166, 25);
            this.lblCard3.TabIndex = 0;
            this.lblCard3.Text = "Đợt giao tháng này";
            // 
            // pnlCard4
            // 
            this.pnlCard4.BackColor = System.Drawing.Color.White;
            this.pnlCard4.Controls.Add(this.lblHint4);
            this.pnlCard4.Controls.Add(this.lblKpi4);
            this.pnlCard4.Controls.Add(this.lblCard4);
            this.pnlCard4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard4.Location = new System.Drawing.Point(1125, 15);
            this.pnlCard4.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(378, 180);
            this.pnlCard4.TabIndex = 3;
            // 
            // lblHint4
            // 
            this.lblHint4.AutoSize = true;
            this.lblHint4.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this.lblHint4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(135)))), ((int)(((byte)(128)))));
            this.lblHint4.Location = new System.Drawing.Point(27, 147);
            this.lblHint4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHint4.Name = "lblHint4";
            this.lblHint4.Size = new System.Drawing.Size(264, 23);
            this.lblHint4.TabIndex = 2;
            this.lblHint4.Text = "Sau khi trừ các lần đã thanh toán";
            // 
            // lblKpi4
            // 
            this.lblKpi4.AutoEllipsis = true;
            this.lblKpi4.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblKpi4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.lblKpi4.Location = new System.Drawing.Point(24, 75);
            this.lblKpi4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKpi4.Name = "lblKpi4";
            this.lblKpi4.Size = new System.Drawing.Size(339, 54);
            this.lblKpi4.TabIndex = 1;
            this.lblKpi4.Text = "—";
            // 
            // lblCard4
            // 
            this.lblCard4.AutoSize = true;
            this.lblCard4.Font = new System.Drawing.Font("Segoe UI", 8.8F);
            this.lblCard4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(135)))), ((int)(((byte)(128)))));
            this.lblCard4.Location = new System.Drawing.Point(27, 26);
            this.lblCard4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCard4.Name = "lblCard4";
            this.lblCard4.Size = new System.Drawing.Size(180, 25);
            this.lblCard4.TabIndex = 0;
            this.lblCard4.Text = "Công nợ còn phải trả";
            // 
            // pnlHero
            // 
            this.pnlHero.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.pnlHero.Controls.Add(this.lblSubtitle);
            this.pnlHero.Controls.Add(this.lblTitle);
            this.pnlHero.Controls.Add(this.lblEyebrow);
            this.pnlHero.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHero.Location = new System.Drawing.Point(36, 36);
            this.pnlHero.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHero.Name = "pnlHero";
            this.pnlHero.Padding = new System.Windows.Forms.Padding(39, 27, 39, 18);
            this.pnlHero.Size = new System.Drawing.Size(1503, 168);
            this.pnlHero.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(216)))), ((int)(((byte)(202)))));
            this.lblSubtitle.Location = new System.Drawing.Point(27, 126);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(1434, 36);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Theo dõi nhu cầu, đơn đặt mua, giao nhận, chất lượng và công nợ.";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 51);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(410, 54);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Tổng quan mua hàng";
            // 
            // lblEyebrow
            // 
            this.lblEyebrow.AutoSize = true;
            this.lblEyebrow.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.lblEyebrow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(212)))), ((int)(((byte)(190)))));
            this.lblEyebrow.Location = new System.Drawing.Point(27, 15);
            this.lblEyebrow.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEyebrow.Name = "lblEyebrow";
            this.lblEyebrow.Size = new System.Drawing.Size(238, 23);
            this.lblEyebrow.TabIndex = 0;
            this.lblEyebrow.Text = "PROCUREMENT WORKSPACE";
            // 
            // FrmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(243)))));
            this.ClientSize = new System.Drawing.Size(1575, 1035);
            this.Controls.Add(this.pnlRoot);
            this.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FrmDashboard";
            this.Text = "Tổng quan";
            this.Shown += new System.EventHandler(this.FrmDashboard_Shown);
            this.pnlRoot.ResumeLayout(false);
            this.pnlTasks.ResumeLayout(false);
            this.pnlTasks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTasks)).EndInit();
            this.tlpKpi.ResumeLayout(false);
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            this.pnlHero.ResumeLayout(false);
            this.pnlHero.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
