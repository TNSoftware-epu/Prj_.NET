using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace GUI.UserControls
{
    public class ucLichChup : UserControl
    {
        public ucLichChup()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 246, 250);

            // 1. Title
            Label lblTitle = new Label
            {
                Text = "ĐIỀU PHỐI PHÒNG CONCEPT & LỊCH CHỤP STUDIO",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(25, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // 2. Room Status Section
            Label lblRoomHeader = new Label
            {
                Text = "🏢 Trạng thái các phòng Concept hiện tại:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(25, 60),
                AutoSize = true
            };
            this.Controls.Add(lblRoomHeader);

            FlowLayoutPanel pnlRooms = new FlowLayoutPanel
            {
                Location = new Point(25, 90),
                Size = new Size(950, 150),
                AutoScroll = false
            };

            foreach (var phong in MockDataService.DanhSachPhong)
            {
                pnlRooms.Controls.Add(CreateRoomCard(phong.TenPhong, phong.LoaiConcept, phong.TrangThai, phong.CaHienTai));
            }
            this.Controls.Add(pnlRooms);

            // 3. Today's assignments table
            Label lblAssign = new Label
            {
                Text = "👥 Chi tiết phân công Ekip chụp & Makeup:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(25, 255),
                AutoSize = true
            };
            this.Controls.Add(lblAssign);

            DataGridView dgv = new DataGridView
            {
                Location = new Point(25, 290),
                Size = new Size(950, 290),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 40 }
            };

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 42;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 243, 250);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80);

            dgv.DataSource = MockDataService.DanhSachHopDong;

            if (dgv.Columns["LinkAnh"] != null) dgv.Columns["LinkAnh"].Visible = false;
            if (dgv.Columns["SoDienThoai"] != null) dgv.Columns["SoDienThoai"].Visible = false;
            if (dgv.Columns["TongTien"] != null) dgv.Columns["TongTien"].Visible = false;
            if (dgv.Columns["TienCoc"] != null) dgv.Columns["TienCoc"].Visible = false;
            if (dgv.Columns["ConLai"] != null) dgv.Columns["ConLai"].Visible = false;

            if (dgv.Columns["MaHD"] != null) dgv.Columns["MaHD"].HeaderText = "Mã HĐ";
            if (dgv.Columns["TenKhachHang"] != null) dgv.Columns["TenKhachHang"].HeaderText = "Khách Hàng";
            if (dgv.Columns["TenGoi"] != null) dgv.Columns["TenGoi"].HeaderText = "Gói Chụp";
            if (dgv.Columns["TenPhong"] != null) dgv.Columns["TenPhong"].HeaderText = "Phòng Phân Bổ";
            if (dgv.Columns["TenThoChup"] != null) dgv.Columns["TenThoChup"].HeaderText = "Thợ Chụp Phụ Trách";
            if (dgv.Columns["NgayChup"] != null) dgv.Columns["NgayChup"].HeaderText = "Ngày";
            if (dgv.Columns["GioChup"] != null) dgv.Columns["GioChup"].HeaderText = "Khung Giờ";
            if (dgv.Columns["TrangThai"] != null) dgv.Columns["TrangThai"].HeaderText = "Trạng Thái Ca";

            this.Controls.Add(dgv);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Panel CreateRoomCard(string tenPhong, string concept, string trangThai, string caHienTai)
        {
            Color statusColor = Color.FromArgb(46, 204, 113); // Trống (Xanh)
            if (trangThai == "Đang chụp") statusColor = Color.FromArgb(231, 76, 60); // Đỏ
            else if (trangThai == "Bảo trì") statusColor = Color.FromArgb(149, 165, 166); // Xám

            Panel card = new Panel
            {
                Size = new Size(220, 135),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 15, 0)
            };

            Panel bar = new Panel
            {
                Size = new Size(220, 5),
                Dock = DockStyle.Top,
                BackColor = statusColor
            };
            card.Controls.Add(bar);

            Label lblName = new Label
            {
                Text = tenPhong,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(10, 12),
                Size = new Size(200, 20)
            };
            card.Controls.Add(lblName);

            Label lblConcept = new Label
            {
                Text = concept,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(10, 36),
                Size = new Size(200, 35)
            };
            card.Controls.Add(lblConcept);

            Label lblStatus = new Label
            {
                Text = $"● {trangThai}",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = statusColor,
                Location = new Point(10, 75),
                AutoSize = true
            };
            card.Controls.Add(lblStatus);

            Label lblCa = new Label
            {
                Text = caHienTai,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(10, 100),
                Size = new Size(200, 25)
            };
            card.Controls.Add(lblCa);

            return card;
        }
    }
}
