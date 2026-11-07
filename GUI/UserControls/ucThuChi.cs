using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace GUI.UserControls
{
    public class ucThuChi : UserControl
    {
        private DataGridView dgvGiaoDich;

        public ucThuChi()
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
                Text = "QUẢN LÝ TÀI CHÍNH, THU CHI & CÔNG NỢ STUDIO",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(25, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // 2. Financial Summary Cards
            FlowLayoutPanel pnlCards = new FlowLayoutPanel
            {
                Location = new Point(25, 60),
                Size = new Size(950, 100),
                AutoScroll = false
            };

            pnlCards.Controls.Add(CreateFinanceCard("Tổng Doanh Thu Đã Thu", "135.500.000 VNĐ", Color.FromArgb(46, 204, 113)));
            pnlCards.Controls.Add(CreateFinanceCard("Tiền Đặt Cọc Đang Giữ", "65.000.000 VNĐ", Color.FromArgb(52, 152, 219)));
            pnlCards.Controls.Add(CreateFinanceCard("Công Nợ Khách Chưa Thu", "24.500.000 VNĐ", Color.FromArgb(231, 76, 60)));

            this.Controls.Add(pnlCards);

            // 3. Toolbar
            Panel pnlToolbar = new Panel
            {
                Location = new Point(25, 170),
                Size = new Size(950, 45),
                BackColor = Color.White
            };

            Button btnThuCoc = new Button
            {
                Text = "💵 Lập Phiếu Thu Tiền",
                Location = new Point(12, 6),
                Size = new Size(180, 32),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnThuCoc.FlatAppearance.BorderSize = 0;
            btnThuCoc.Click += (s, e) => MessageBox.Show("Đã lập phiếu thu tiền mặt / chuyển khoản thành công!", "Tài chính", MessageBoxButtons.OK, MessageBoxIcon.Information);
            pnlToolbar.Controls.Add(btnThuCoc);

            Button btnXuatHoaDon = new Button
            {
                Text = "📄 Xuất Hóa Đơn Quyết Toán",
                Location = new Point(205, 6),
                Size = new Size(200, 32),
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnXuatHoaDon.FlatAppearance.BorderSize = 0;
            btnXuatHoaDon.Click += (s, e) => MessageBox.Show("Đã xuất hóa đơn VAT dịch vụ chụp ảnh cho khách hàng!", "Kế toán", MessageBoxButtons.OK, MessageBoxIcon.Information);
            pnlToolbar.Controls.Add(btnXuatHoaDon);

            this.Controls.Add(pnlToolbar);

            // 4. Grid
            dgvGiaoDich = new DataGridView
            {
                Location = new Point(25, 230),
                Size = new Size(950, 350),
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

            dgvGiaoDich.EnableHeadersVisualStyles = false;
            dgvGiaoDich.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvGiaoDich.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvGiaoDich.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvGiaoDich.ColumnHeadersHeight = 42;
            dgvGiaoDich.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvGiaoDich.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgvGiaoDich.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 243, 250);
            dgvGiaoDich.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80);

            this.Controls.Add(dgvGiaoDich);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Panel CreateFinanceCard(string title, string value, Color color)
        {
            Panel card = new Panel
            {
                Size = new Size(300, 85),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 15, 0)
            };

            Panel bar = new Panel
            {
                Size = new Size(300, 5),
                Dock = DockStyle.Top,
                BackColor = color
            };
            card.Controls.Add(bar);

            Label lblT = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(15, 15),
                AutoSize = true
            };
            card.Controls.Add(lblT);

            Label lblV = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(15, 40),
                AutoSize = true
            };
            card.Controls.Add(lblV);

            return card;
        }

        private void LoadData()
        {
            dgvGiaoDich.DataSource = null;
            dgvGiaoDich.DataSource = MockDataService.DanhSachGiaoDich;

            if (dgvGiaoDich.Columns["MaGD"] != null) dgvGiaoDich.Columns["MaGD"].HeaderText = "Mã Giao Dịch";
            if (dgvGiaoDich.Columns["MaHD"] != null) dgvGiaoDich.Columns["MaHD"].HeaderText = "Mã Hợp Đồng";
            if (dgvGiaoDich.Columns["LoaiGD"] != null) dgvGiaoDich.Columns["LoaiGD"].HeaderText = "Nội Dung Thu / Chi";
            if (dgvGiaoDich.Columns["SoTien"] != null)
            {
                dgvGiaoDich.Columns["SoTien"].HeaderText = "Số Tiền (VNĐ)";
                dgvGiaoDich.Columns["SoTien"].DefaultCellStyle.Format = "N0";
            }
            if (dgvGiaoDich.Columns["HinhThuc"] != null) dgvGiaoDich.Columns["HinhThuc"].HeaderText = "Hình Thức Thanh Toán";
            if (dgvGiaoDich.Columns["NgayGD"] != null) dgvGiaoDich.Columns["NgayGD"].HeaderText = "Thời Gian Giao Dịch";
            if (dgvGiaoDich.Columns["NguoiThucHien"] != null) dgvGiaoDich.Columns["NguoiThucHien"].HeaderText = "Kế Toán / Lễ Tân Thực Hiện";
        }
    }
}
