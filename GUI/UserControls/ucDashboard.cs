using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BLL;

namespace GUI.UserControls
{
    public class ucDashboard : UserControl
    {
        private Label lblSectionDate;
        private Label lblCardHopDongVal;
        private Label lblCardCaChupVal;
        private Label lblCardCaChupNote;
        private Label lblCardDoanhThuVal;
        private Label lblCardDoanhThuNote;

        public ucDashboard()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 246, 250);

            // 1. Title
            Label lblTitle = new Label
            {
                Text = "TỔNG QUAN HOẠT ĐỘNG STUDIO HÔM NAY",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(25, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // 2. Metrics Cards Panel
            FlowLayoutPanel pnlCards = new FlowLayoutPanel
            {
                Location = new Point(25, 60),
                Size = new Size(1000, 110),
                AutoScroll = false
            };

            pnlCards.Controls.Add(CreateCard("📋 Hợp đồng tháng này", "0 Hợp đồng", "Đang cập nhật", Color.FromArgb(52, 152, 219), out lblCardHopDongVal, out _));
            pnlCards.Controls.Add(CreateCard("📸 Ca chụp hôm nay", "0 Ca", "0 ca đang chạy", Color.FromArgb(46, 204, 113), out lblCardCaChupVal, out lblCardCaChupNote));
            pnlCards.Controls.Add(CreateCard("👗 Thiết bị & Đồ đang mượn", "24 Món đồ", "Gồm 4 máy ảnh, 20 bộ đồ", Color.FromArgb(155, 89, 182), out _, out _));
            pnlCards.Controls.Add(CreateCard("💵 Doanh thu tạm tính", "0 đ", "Đã thu cọc: 0 đ", Color.FromArgb(230, 126, 34), out lblCardDoanhThuVal, out lblCardDoanhThuNote));

            this.Controls.Add(pnlCards);

            // 3. Section Title for Today's Schedule
            lblSectionDate = new Label
            {
                Text = $"📅 Danh sách các ca chụp trong ngày ({DateTime.Today:dd/MM/yyyy}) - Thời gian thực",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(25, 185),
                AutoSize = true
            };
            this.Controls.Add(lblSectionDate);

            // 4. DataGridView
            DataGridView dgv = new DataGridView
            {
                Name = "dgvToday",
                Location = new Point(25, 220),
                Size = new Size(950, 360),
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
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 243, 250);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80);

            this.Controls.Add(dgv);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Panel CreateCard(string title, string value, string note, Color barColor, out Label outVal, out Label outNote)
        {
            Panel card = new Panel
            {
                Size = new Size(225, 95),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 15, 0)
            };

            // Color bar on top
            Panel bar = new Panel
            {
                Size = new Size(225, 5),
                Dock = DockStyle.Top,
                BackColor = barColor
            };
            card.Controls.Add(bar);

            Label lblT = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(12, 12),
                AutoSize = true
            };
            card.Controls.Add(lblT);

            Label lblV = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(10, 35),
                AutoSize = true
            };
            card.Controls.Add(lblV);
            outVal = lblV;

            Label lblN = new Label
            {
                Text = note,
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = barColor,
                Location = new Point(12, 68),
                AutoSize = true
            };
            card.Controls.Add(lblN);
            outNote = lblN;

            return card;
        }

        public void RefreshData()
        {
            LoadData();
        }

        private void LoadData()
        {
            string todayStr = DateTime.Today.ToString("dd/MM/yyyy");
            string thisMonth = DateTime.Today.ToString("MM/yyyy");

            // ĐIỀU KIỆN LỌC HIỂN THỊ TRÊN TỔNG QUAN:
            // 1. Phải là ca chụp trong ngày HÔM NAY (NgayChup == todayStr)
            // 2. Trạng thái hợp đồng hợp lệ (loại trừ hợp đồng "Đã hủy")
            var todayList = MockDataService.DanhSachHopDong
                .Where(h => h.NgayChup == todayStr && h.TrangThai != "Đã hủy")
                .ToList();

            if (lblSectionDate != null)
            {
                lblSectionDate.Text = $"📅 Danh sách các ca chụp trong ngày ({todayStr}) - Thời gian thực ({todayList.Count} ca)";
            }

            if (lblCardCaChupVal != null && lblCardCaChupNote != null)
            {
                int running = todayList.Count(h => h.TrangThai == "Đang chụp");
                lblCardCaChupVal.Text = $"{todayList.Count:D2} Ca hôm nay";
                lblCardCaChupNote.Text = running > 0 ? $"{running} ca đang diễn ra" : "Chưa có ca đang chụp";
            }

            if (lblCardDoanhThuVal != null && lblCardDoanhThuNote != null)
            {
                decimal tongTien = todayList.Sum(h => h.TongTien);
                decimal tienCoc = todayList.Sum(h => h.TienCoc);
                lblCardDoanhThuVal.Text = $"{tongTien:N0} đ";
                lblCardDoanhThuNote.Text = $"Đã thu cọc: {tienCoc:N0} đ";
            }

            if (lblCardHopDongVal != null)
            {
                int totalMonth = MockDataService.DanhSachHopDong
                    .Count(h => !string.IsNullOrEmpty(h.NgayChup) && h.NgayChup.EndsWith(thisMonth) && h.TrangThai != "Đã hủy");
                lblCardHopDongVal.Text = $"{totalMonth} Hợp đồng";
            }

            var dgv = this.Controls["dgvToday"] as DataGridView;
            if (dgv != null)
            {
                dgv.DataSource = null;
                dgv.DataSource = todayList;

                // Ẩn cột không cần thiết trên Dashboard
                if (dgv.Columns["LinkAnh"] != null) dgv.Columns["LinkAnh"].Visible = false;
                if (dgv.Columns["SoDienThoai"] != null) dgv.Columns["SoDienThoai"].Visible = false;

                // Đổi tiêu đề cột thân thiện
                if (dgv.Columns["MaHD"] != null) dgv.Columns["MaHD"].HeaderText = "Mã HĐ";
                if (dgv.Columns["TenKhachHang"] != null) dgv.Columns["TenKhachHang"].HeaderText = "Khách Hàng";
                if (dgv.Columns["TenGoi"] != null) dgv.Columns["TenGoi"].HeaderText = "Gói Chụp";
                if (dgv.Columns["TenPhong"] != null) dgv.Columns["TenPhong"].HeaderText = "Phòng/Concept";
                if (dgv.Columns["TenThoChup"] != null) dgv.Columns["TenThoChup"].HeaderText = "Thợ Phụ Trách";
                if (dgv.Columns["NgayChup"] != null) dgv.Columns["NgayChup"].HeaderText = "Ngày Chụp";
                if (dgv.Columns["GioChup"] != null) dgv.Columns["GioChup"].HeaderText = "Khung Giờ";
                if (dgv.Columns["TongTien"] != null)
                {
                    dgv.Columns["TongTien"].HeaderText = "Tổng Tiền (VNĐ)";
                    dgv.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                }
                if (dgv.Columns["TienCoc"] != null)
                {
                    dgv.Columns["TienCoc"].HeaderText = "Đã Cọc";
                    dgv.Columns["TienCoc"].DefaultCellStyle.Format = "N0";
                }
                if (dgv.Columns["ConLai"] != null)
                {
                    dgv.Columns["ConLai"].HeaderText = "Còn Lại";
                    dgv.Columns["ConLai"].DefaultCellStyle.Format = "N0";
                }
                if (dgv.Columns["TrangThai"] != null) dgv.Columns["TrangThai"].HeaderText = "Trạng Thái";
            }
        }
    }
}
