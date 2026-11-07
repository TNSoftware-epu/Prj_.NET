using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BLL;
using DTO;

namespace GUI.UserControls
{
    public class ucTaiSan : UserControl
    {
        private DataGridView dgvTaiSan;
        private Button btnTabThietBi;
        private Button btnTabTrangPhuc;
        private string currentTab = "Thiết bị";

        public ucTaiSan()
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
                Text = "QUẢN LÝ TÀI SẢN (THIẾT BỊ MÁY ẢNH & KHO TRANG PHỤC)",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(25, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // 2. Tab Buttons Toolbar
            Panel pnlTabs = new Panel
            {
                Location = new Point(25, 60),
                Size = new Size(950, 45),
                BackColor = Color.Transparent
            };

            btnTabThietBi = new Button
            {
                Text = "📷 Máy Ảnh & Thiết Bị Studio",
                Location = new Point(0, 5),
                Size = new Size(210, 36),
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTabThietBi.FlatAppearance.BorderSize = 0;
            btnTabThietBi.Click += (s, e) => SwitchTab("Thiết bị");
            pnlTabs.Controls.Add(btnTabThietBi);

            btnTabTrangPhuc = new Button
            {
                Text = "👗 Kho Váy Cưới, Vest & Kỷ Yếu",
                Location = new Point(220, 5),
                Size = new Size(230, 36),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(44, 62, 80),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTabTrangPhuc.FlatAppearance.BorderSize = 0;
            btnTabTrangPhuc.Click += (s, e) => SwitchTab("Trang phục");
            pnlTabs.Controls.Add(btnTabTrangPhuc);

            // Action Buttons
            Button btnMuon = new Button
            {
                Text = "📤 Lập Phiếu Xuất Mượn",
                Location = new Point(620, 5),
                Size = new Size(160, 36),
                BackColor = Color.FromArgb(230, 126, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnMuon.FlatAppearance.BorderSize = 0;
            btnMuon.Click += (s, e) => MessageBox.Show("Đã lập phiếu xuất mượn tài sản cho ca chụp tiếp theo!", "Quản lý kho", MessageBoxButtons.OK, MessageBoxIcon.Information);
            pnlTabs.Controls.Add(btnMuon);

            Button btnTra = new Button
            {
                Text = "📥 Ghi Nhận Trả Kho",
                Location = new Point(790, 5),
                Size = new Size(150, 36),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTra.FlatAppearance.BorderSize = 0;
            btnTra.Click += (s, e) => MessageBox.Show("Đã kiểm kê và xác nhận tài sản hoàn trả kho an toàn!", "Quản lý kho", MessageBoxButtons.OK, MessageBoxIcon.Information);
            pnlTabs.Controls.Add(btnTra);

            this.Controls.Add(pnlTabs);

            // 3. Grid
            dgvTaiSan = new DataGridView
            {
                Location = new Point(25, 120),
                Size = new Size(950, 460),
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

            dgvTaiSan.EnableHeadersVisualStyles = false;
            dgvTaiSan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvTaiSan.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTaiSan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvTaiSan.ColumnHeadersHeight = 42;
            dgvTaiSan.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvTaiSan.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgvTaiSan.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 243, 250);
            dgvTaiSan.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80);

            this.Controls.Add(dgvTaiSan);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void SwitchTab(string loai)
        {
            currentTab = loai;
            if (loai == "Thiết bị")
            {
                btnTabThietBi.BackColor = Color.FromArgb(44, 62, 80);
                btnTabThietBi.ForeColor = Color.White;
                btnTabTrangPhuc.BackColor = Color.White;
                btnTabTrangPhuc.ForeColor = Color.FromArgb(44, 62, 80);
            }
            else
            {
                btnTabTrangPhuc.BackColor = Color.FromArgb(44, 62, 80);
                btnTabTrangPhuc.ForeColor = Color.White;
                btnTabThietBi.BackColor = Color.White;
                btnTabThietBi.ForeColor = Color.FromArgb(44, 62, 80);
            }
            LoadData();
        }

        private void LoadData()
        {
            var list = MockDataService.DanhSachTaiSan.Where(t => t.LoaiTaiSan == currentTab).ToList();
            dgvTaiSan.DataSource = null;
            dgvTaiSan.DataSource = list;

            if (dgvTaiSan.Columns["MaTaiSan"] != null) dgvTaiSan.Columns["MaTaiSan"].HeaderText = "Mã Tài Sản";
            if (dgvTaiSan.Columns["TenTaiSan"] != null) dgvTaiSan.Columns["TenTaiSan"].HeaderText = "Tên Trang Thiết Bị / Mẫu Đồ";
            if (dgvTaiSan.Columns["LoaiTaiSan"] != null) dgvTaiSan.Columns["LoaiTaiSan"].HeaderText = "Phân Loại";
            if (dgvTaiSan.Columns["SoLuongTon"] != null) dgvTaiSan.Columns["SoLuongTon"].HeaderText = "Số Lượng Tổng";
            if (dgvTaiSan.Columns["TinhTrang"] != null) dgvTaiSan.Columns["TinhTrang"].HeaderText = "Hiện Trạng Sử Dụng";
        }
    }
}
