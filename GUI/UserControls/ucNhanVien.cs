using System;
using System.Drawing;
using System.Windows.Forms;
using BLL;
using DTO;
using GUI.Forms;

namespace GUI.UserControls
{
    public class ucNhanVien : UserControl
    {
        private DataGridView dgvNhanVien;

        public ucNhanVien()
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
                Text = "QUẢN TRỊ NHÂN SỰ & PHÂN QUYỀN (HRM STUDIO)",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(25, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // 2. Toolbar
            Panel pnlToolbar = new Panel
            {
                Location = new Point(25, 60),
                Size = new Size(1000, 48),
                BackColor = Color.White
            };

            Button btnAdd = new Button
            {
                Text = "➕ Tiếp Nhận Nhân Sự",
                Location = new Point(12, 8),
                Size = new Size(180, 32),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;
            pnlToolbar.Controls.Add(btnAdd);

            Button btnEdit = new Button
            {
                Text = "✏️ Sửa Thông Tin",
                Location = new Point(205, 8),
                Size = new Size(140, 32),
                BackColor = Color.FromArgb(243, 156, 18),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.Click += BtnEdit_Click;
            pnlToolbar.Controls.Add(btnEdit);

            Button btnDelete = new Button
            {
                Text = "🗑️ Xóa Nhân Sự",
                Location = new Point(355, 8),
                Size = new Size(140, 32),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;
            pnlToolbar.Controls.Add(btnDelete);

            this.Controls.Add(pnlToolbar);

            // 3. Grid
            dgvNhanVien = new DataGridView
            {
                Location = new Point(25, 120),
                Size = new Size(1000, 460),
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

            dgvNhanVien.EnableHeadersVisualStyles = false;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvNhanVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvNhanVien.ColumnHeadersHeight = 42;
            dgvNhanVien.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvNhanVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgvNhanVien.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 243, 250);
            dgvNhanVien.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dgvNhanVien.DoubleClick += (s, e) => BtnEdit_Click(s, e);

            this.Controls.Add(dgvNhanVien);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadData()
        {
            dgvNhanVien.DataSource = null;
            dgvNhanVien.DataSource = MockDataService.DanhSachNhanVien;

            if (dgvNhanVien.Columns["MaNV"] != null) dgvNhanVien.Columns["MaNV"].HeaderText = "Mã Nhân Viên";
            if (dgvNhanVien.Columns["HoTen"] != null) dgvNhanVien.Columns["HoTen"].HeaderText = "Họ và Tên";
            if (dgvNhanVien.Columns["ChucVu"] != null) dgvNhanVien.Columns["ChucVu"].HeaderText = "Vị Trí / Chuyên Môn";
            if (dgvNhanVien.Columns["SoDienThoai"] != null) dgvNhanVien.Columns["SoDienThoai"].HeaderText = "Số Điện Thoại";
            if (dgvNhanVien.Columns["Email"] != null) dgvNhanVien.Columns["Email"].HeaderText = "Email Doanh Nghiệp";
            if (dgvNhanVien.Columns["TenDangNhap"] != null) dgvNhanVien.Columns["TenDangNhap"].HeaderText = "Tài Khoản Đăng Nhập";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (FormNhanVienDialog dialog = new FormNhanVienDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    MockDataService.DanhSachNhanVien.Add(dialog.NhanVien);
                    LoadData();
                    MessageBox.Show($"Đã tiếp nhận nhân sự {dialog.NhanVien.HoTen} ({dialog.NhanVien.MaNV}) vào hệ thống!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedNV = dgvNhanVien.SelectedRows[0].DataBoundItem as NhanVienDTO;
            if (selectedNV != null)
            {
                using (FormNhanVienDialog dialog = new FormNhanVienDialog(selectedNV))
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        LoadData();
                        MessageBox.Show($"Đã cập nhật hồ sơ nhân viên {selectedNV.HoTen} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedNV = dgvNhanVien.SelectedRows[0].DataBoundItem as NhanVienDTO;
            if (selectedNV != null)
            {
                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa nhân viên '{selectedNV.HoTen}' ({selectedNV.MaNV}) không?",
                    "Xác nhận xóa nhân sự",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    MockDataService.DanhSachNhanVien.Remove(selectedNV);
                    LoadData();
                    MessageBox.Show("Đã xóa nhân viên khỏi hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
