namespace GUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Label lblLogoTitle;
        private System.Windows.Forms.Label lblLogoSubtitle;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnHopDong;
        private System.Windows.Forms.Button btnLichChup;
        private System.Windows.Forms.Button btnTaiSan;
        private System.Windows.Forms.Button btnNhanVien;
        private System.Windows.Forms.Button btnThuChi;
        private System.Windows.Forms.Button btnExit;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Panel panelContainer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnThuChi = new System.Windows.Forms.Button();
            this.btnNhanVien = new System.Windows.Forms.Button();
            this.btnTaiSan = new System.Windows.Forms.Button();
            this.btnLichChup = new System.Windows.Forms.Button();
            this.btnHopDong = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.lblLogoSubtitle = new System.Windows.Forms.Label();
            this.lblLogoTitle = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.panelContainer = new System.Windows.Forms.Panel();
            this.panelSidebar.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(30, 30, 45);
            this.panelSidebar.Controls.Add(this.btnExit);
            this.panelSidebar.Controls.Add(this.btnThuChi);
            this.panelSidebar.Controls.Add(this.btnNhanVien);
            this.panelSidebar.Controls.Add(this.btnTaiSan);
            this.panelSidebar.Controls.Add(this.btnLichChup);
            this.panelSidebar.Controls.Add(this.btnHopDong);
            this.panelSidebar.Controls.Add(this.btnDashboard);
            this.panelSidebar.Controls.Add(this.panelLogo);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(240, 720);
            this.panelSidebar.TabIndex = 0;
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(24, 24, 36);
            this.panelLogo.Controls.Add(this.lblLogoSubtitle);
            this.panelLogo.Controls.Add(this.lblLogoTitle);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(240, 80);
            this.panelLogo.TabIndex = 0;
            // 
            // lblLogoTitle
            // 
            this.lblLogoTitle.AutoSize = true;
            this.lblLogoTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblLogoTitle.ForeColor = System.Drawing.Color.White;
            this.lblLogoTitle.Location = new System.Drawing.Point(18, 18);
            this.lblLogoTitle.Name = "lblLogoTitle";
            this.lblLogoTitle.Size = new System.Drawing.Size(155, 25);
            this.lblLogoTitle.TabIndex = 0;
            this.lblLogoTitle.Text = "📷 STUDIO PHOTO";
            // 
            // lblLogoSubtitle
            // 
            this.lblLogoSubtitle.AutoSize = true;
            this.lblLogoSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular);
            this.lblLogoSubtitle.ForeColor = System.Drawing.Color.FromArgb(162, 163, 183);
            this.lblLogoSubtitle.Location = new System.Drawing.Point(22, 46);
            this.lblLogoSubtitle.Name = "lblLogoSubtitle";
            this.lblLogoSubtitle.Size = new System.Drawing.Size(170, 13);
            this.lblLogoSubtitle.TabIndex = 1;
            this.lblLogoSubtitle.Text = "Hệ thống Quản lý Studio Đa Năng";
            // 
            // btnDashboard
            // 
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(162, 163, 183);
            this.btnDashboard.Location = new System.Drawing.Point(0, 80);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(240, 52);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "📊   Tổng Quan";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnHopDong
            // 
            this.btnHopDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHopDong.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHopDong.FlatAppearance.BorderSize = 0;
            this.btnHopDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHopDong.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHopDong.ForeColor = System.Drawing.Color.FromArgb(162, 163, 183);
            this.btnHopDong.Location = new System.Drawing.Point(0, 132);
            this.btnHopDong.Name = "btnHopDong";
            this.btnHopDong.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnHopDong.Size = new System.Drawing.Size(240, 52);
            this.btnHopDong.TabIndex = 2;
            this.btnHopDong.Text = "📝   Hợp Đồng & Đặt Lịch";
            this.btnHopDong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHopDong.UseVisualStyleBackColor = true;
            this.btnHopDong.Click += new System.EventHandler(this.btnHopDong_Click);
            // 
            // btnLichChup
            // 
            this.btnLichChup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLichChup.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLichChup.FlatAppearance.BorderSize = 0;
            this.btnLichChup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLichChup.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLichChup.ForeColor = System.Drawing.Color.FromArgb(162, 163, 183);
            this.btnLichChup.Location = new System.Drawing.Point(0, 184);
            this.btnLichChup.Name = "btnLichChup";
            this.btnLichChup.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnLichChup.Size = new System.Drawing.Size(240, 52);
            this.btnLichChup.TabIndex = 3;
            this.btnLichChup.Text = "🏢   Lịch Chụp & Phòng";
            this.btnLichChup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLichChup.UseVisualStyleBackColor = true;
            this.btnLichChup.Click += new System.EventHandler(this.btnLichChup_Click);
            // 
            // btnTaiSan
            // 
            this.btnTaiSan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTaiSan.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTaiSan.FlatAppearance.BorderSize = 0;
            this.btnTaiSan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaiSan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTaiSan.ForeColor = System.Drawing.Color.FromArgb(162, 163, 183);
            this.btnTaiSan.Location = new System.Drawing.Point(0, 236);
            this.btnTaiSan.Name = "btnTaiSan";
            this.btnTaiSan.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnTaiSan.Size = new System.Drawing.Size(240, 52);
            this.btnTaiSan.TabIndex = 4;
            this.btnTaiSan.Text = "👗   Thiết Bị & Trang Phục";
            this.btnTaiSan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTaiSan.UseVisualStyleBackColor = true;
            this.btnTaiSan.Click += new System.EventHandler(this.btnTaiSan_Click);
            // 
            // btnNhanVien
            // 
            this.btnNhanVien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhanVien.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNhanVien.FlatAppearance.BorderSize = 0;
            this.btnNhanVien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhanVien.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNhanVien.ForeColor = System.Drawing.Color.FromArgb(162, 163, 183);
            this.btnNhanVien.Location = new System.Drawing.Point(0, 288);
            this.btnNhanVien.Name = "btnNhanVien";
            this.btnNhanVien.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNhanVien.Size = new System.Drawing.Size(240, 52);
            this.btnNhanVien.TabIndex = 5;
            this.btnNhanVien.Text = "👥   Quản Trị Nhân Sự";
            this.btnNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNhanVien.UseVisualStyleBackColor = true;
            this.btnNhanVien.Click += new System.EventHandler(this.btnNhanVien_Click);
            // 
            // btnThuChi
            // 
            this.btnThuChi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThuChi.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnThuChi.FlatAppearance.BorderSize = 0;
            this.btnThuChi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThuChi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThuChi.ForeColor = System.Drawing.Color.FromArgb(162, 163, 183);
            this.btnThuChi.Location = new System.Drawing.Point(0, 340);
            this.btnThuChi.Name = "btnThuChi";
            this.btnThuChi.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnThuChi.Size = new System.Drawing.Size(240, 52);
            this.btnThuChi.TabIndex = 6;
            this.btnThuChi.Text = "💰   Thu Chi & Công Nợ";
            this.btnThuChi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThuChi.UseVisualStyleBackColor = true;
            this.btnThuChi.Click += new System.EventHandler(this.btnThuChi_Click);
            // 
            // btnExit
            // 
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnExit.Location = new System.Drawing.Point(0, 668);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnExit.Size = new System.Drawing.Size(240, 52);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "🚪   Đăng Xuất";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.lblUserRole);
            this.panelTop.Controls.Add(this.lblPageTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(240, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1024, 65);
            this.panelTop.TabIndex = 1;
            // 
            // lblUserRole
            // 
            this.lblUserRole.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblUserRole.Location = new System.Drawing.Point(740, 24);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(260, 17);
            this.lblUserRole.TabIndex = 1;
            this.lblUserRole.Text = "👤 Đang đăng nhập: Quản Lý Studio (Admin)";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblPageTitle.Location = new System.Drawing.Point(20, 21);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(325, 21);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "TỔNG QUAN HOẠT ĐỘNG STUDIO HÔM NAY";
            // 
            // panelContainer
            // 
            this.panelContainer.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.panelContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContainer.Location = new System.Drawing.Point(240, 65);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Size = new System.Drawing.Size(1024, 655);
            this.panelContainer.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 720);
            this.Controls.Add(this.panelContainer);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new System.Drawing.Size(1100, 680);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "STUDIO PHOTO - HỆ THỐNG QUẢN LÝ STUDIO CHỤP ẢNH ĐA NĂNG";
            this.panelSidebar.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelLogo.PerformLayout();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
