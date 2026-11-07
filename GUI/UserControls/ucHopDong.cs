using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BLL;
using DTO;
using GUI.Forms;

namespace GUI.UserControls
{
    public class ucHopDong : UserControl
    {
        private DataGridView dgvHopDong;
        private TextBox txtSearch;
        private ComboBox cboFilter;

        public ucHopDong()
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
                Text = "QUẢN LÝ HỢP ĐỒNG DỊCH VỤ & TIẾN ĐỘ CHỤP",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(25, 20),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);

            // 2. Toolbar Panel
            Panel pnlToolbar = new Panel
            {
                Location = new Point(25, 60),
                Size = new Size(1000, 48),
                BackColor = Color.White
            };

            // Search
            Label lblSearch = new Label
            {
                Text = "Tìm kiếm:",
                Location = new Point(10, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlToolbar.Controls.Add(lblSearch);

            txtSearch = new TextBox
            {
                Location = new Point(75, 11),
                Size = new Size(160, 26),
                Font = new Font("Segoe UI", 9.5f),
                PlaceholderText = "Tên khách, mã HĐ..."
            };
            txtSearch.TextChanged += (s, e) => FilterData();
            pnlToolbar.Controls.Add(txtSearch);

            // Status filter
            Label lblStatus = new Label
            {
                Text = "Trạng thái:",
                Location = new Point(245, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlToolbar.Controls.Add(lblStatus);

            cboFilter = new ComboBox
            {
                Location = new Point(315, 11),
                Size = new Size(130, 26),
                Font = new Font("Segoe UI", 9.5f),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboFilter.Items.AddRange(new object[] { "Tất cả", "Đã đặt cọc", "Đang chụp", "Đang sửa ảnh", "Hoàn thành", "Đã hủy" });
            cboFilter.SelectedIndex = 0;
            cboFilter.SelectedIndexChanged += (s, e) => FilterData();
            pnlToolbar.Controls.Add(cboFilter);

            // Button Thêm mới
            Button btnAdd = new Button
            {
                Text = "➕ Tạo Hợp Đồng",
                Location = new Point(460, 8),
                Size = new Size(140, 32),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;
            pnlToolbar.Controls.Add(btnAdd);

            // Button Sửa
            Button btnEdit = new Button
            {
                Text = "✏️ Sửa HĐ",
                Location = new Point(610, 8),
                Size = new Size(100, 32),
                BackColor = Color.FromArgb(243, 156, 18),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.Click += BtnEdit_Click;
            pnlToolbar.Controls.Add(btnEdit);

            // Button Xóa
            Button btnDelete = new Button
            {
                Text = "🗑️ Xóa HĐ",
                Location = new Point(720, 8),
                Size = new Size(100, 32),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;
            pnlToolbar.Controls.Add(btnDelete);

            // Button Cập nhật link ảnh
            Button btnUpdateLink = new Button
            {
                Text = "🔗 Bàn Giao Ảnh",
                Location = new Point(830, 8),
                Size = new Size(140, 32),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnUpdateLink.FlatAppearance.BorderSize = 0;
            btnUpdateLink.Click += BtnUpdateLink_Click;
            pnlToolbar.Controls.Add(btnUpdateLink);

            this.Controls.Add(pnlToolbar);

            // 3. Grid
            dgvHopDong = new DataGridView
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

            dgvHopDong.EnableHeadersVisualStyles = false;
            dgvHopDong.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvHopDong.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHopDong.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvHopDong.ColumnHeadersHeight = 42;
            dgvHopDong.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvHopDong.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgvHopDong.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 243, 250);
            dgvHopDong.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dgvHopDong.DoubleClick += (s, e) => BtnEdit_Click(s, e);

            this.Controls.Add(dgvHopDong);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadData()
        {
            FilterData();
            FormatGridColumns();
        }

        private void FilterData()
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            string selectedStatus = cboFilter.SelectedItem?.ToString() ?? "Tất cả";

            var filtered = MockDataService.DanhSachHopDong.Where(hd =>
                (string.IsNullOrEmpty(keyword) || 
                 hd.MaHD.ToLower().Contains(keyword) || 
                 hd.TenKhachHang.ToLower().Contains(keyword) ||
                 hd.SoDienThoai.Contains(keyword)) &&
                (selectedStatus == "Tất cả" || hd.TrangThai == selectedStatus)
            ).ToList();

            dgvHopDong.DataSource = null;
            dgvHopDong.DataSource = filtered;
            FormatGridColumns();
        }

        private void FormatGridColumns()
        {
            if (dgvHopDong.Columns["MaHD"] != null) dgvHopDong.Columns["MaHD"].HeaderText = "Mã HĐ";
            if (dgvHopDong.Columns["TenKhachHang"] != null) dgvHopDong.Columns["TenKhachHang"].HeaderText = "Khách Hàng";
            if (dgvHopDong.Columns["SoDienThoai"] != null) dgvHopDong.Columns["SoDienThoai"].HeaderText = "Số ĐT";
            if (dgvHopDong.Columns["TenGoi"] != null) dgvHopDong.Columns["TenGoi"].HeaderText = "Gói Chụp";
            if (dgvHopDong.Columns["TenPhong"] != null) dgvHopDong.Columns["TenPhong"].HeaderText = "Phòng Concept";
            if (dgvHopDong.Columns["TenThoChup"] != null) dgvHopDong.Columns["TenThoChup"].HeaderText = "Thợ Chụp";
            if (dgvHopDong.Columns["NgayChup"] != null) dgvHopDong.Columns["NgayChup"].HeaderText = "Ngày Chụp";
            if (dgvHopDong.Columns["GioChup"] != null) dgvHopDong.Columns["GioChup"].HeaderText = "Khung Giờ";
            if (dgvHopDong.Columns["TongTien"] != null)
            {
                dgvHopDong.Columns["TongTien"].HeaderText = "Tổng Tiền";
                dgvHopDong.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            }
            if (dgvHopDong.Columns["TienCoc"] != null)
            {
                dgvHopDong.Columns["TienCoc"].HeaderText = "Đã Cọc";
                dgvHopDong.Columns["TienCoc"].DefaultCellStyle.Format = "N0";
            }
            if (dgvHopDong.Columns["ConLai"] != null)
            {
                dgvHopDong.Columns["ConLai"].HeaderText = "Còn Lại";
                dgvHopDong.Columns["ConLai"].DefaultCellStyle.Format = "N0";
            }
            if (dgvHopDong.Columns["TrangThai"] != null) dgvHopDong.Columns["TrangThai"].HeaderText = "Trạng Thái";
            if (dgvHopDong.Columns["LinkAnh"] != null) dgvHopDong.Columns["LinkAnh"].HeaderText = "Link Drive Ảnh";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (FormHopDongDialog dialog = new FormHopDongDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    MockDataService.DanhSachHopDong.Insert(0, dialog.HopDong);
                    FilterData();
                    MessageBox.Show($"Đã tạo thành công hợp đồng {dialog.HopDong.MaHD} cho khách hàng {dialog.HopDong.TenKhachHang}!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvHopDong.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hợp đồng trên bảng để chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedHD = dgvHopDong.SelectedRows[0].DataBoundItem as HopDongDTO;
            if (selectedHD != null)
            {
                using (FormHopDongDialog dialog = new FormHopDongDialog(selectedHD))
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        FilterData();
                        MessageBox.Show($"Đã cập nhật thông tin hợp đồng {selectedHD.MaHD} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvHopDong.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hợp đồng trên bảng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedHD = dgvHopDong.SelectedRows[0].DataBoundItem as HopDongDTO;
            if (selectedHD != null)
            {
                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa hợp đồng {selectedHD.MaHD} của khách hàng '{selectedHD.TenKhachHang}' không?",
                    "Xác nhận xóa hợp đồng",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm == DialogResult.Yes)
                {
                    MockDataService.DanhSachHopDong.Remove(selectedHD);
                    FilterData();
                    MessageBox.Show("Đã xóa hợp đồng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnUpdateLink_Click(object sender, EventArgs e)
        {
            if (dgvHopDong.SelectedRows.Count > 0)
            {
                var selectedHD = dgvHopDong.SelectedRows[0].DataBoundItem as HopDongDTO;
                if (selectedHD != null)
                {
                    selectedHD.LinkAnh = $"drive.google.com/studio/{selectedHD.MaHD.ToLower()}_final";
                    selectedHD.TrangThai = "Hoàn thành";
                    selectedHD.ConLai = 0; // Đã tất toán
                    FilterData();
                    MessageBox.Show($"Đã cập nhật link ảnh hoàn thiện cho hợp đồng {selectedHD.MaHD} và chuyển trạng thái sang [Hoàn thành]!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một hợp đồng trên bảng để bàn giao ảnh!", "Nhắc nhở", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
