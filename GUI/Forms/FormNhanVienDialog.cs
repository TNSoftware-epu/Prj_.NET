using System;
using System.Drawing;
using System.Windows.Forms;
using DTO;

namespace GUI.Forms
{
    public class FormNhanVienDialog : Form
    {
        public NhanVienDTO NhanVien { get; private set; }
        private bool _isEditMode;

        private TextBox txtMaNV;
        private TextBox txtHoTen;
        private ComboBox cboChucVu;
        private TextBox txtSDT;
        private TextBox txtEmail;
        private TextBox txtTenDangNhap;

        public FormNhanVienDialog(NhanVienDTO nhanVien = null)
        {
            _isEditMode = (nhanVien != null);
            NhanVien = nhanVien ?? new NhanVienDTO();
            InitializeComponent();
            PopulateData();
        }

        private void InitializeComponent()
        {
            this.Text = _isEditMode ? "CHỈNH SỬA THÔNG TIN NHÂN SỰ" : "TIẾP NHẬN HỒ SƠ NHÂN SỰ MỚI";
            this.Size = new Size(540, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);

            int labelX = 30;
            int inputX = 180;
            int currentY = 25;

            // Header Banner
            Label lblHeader = new Label
            {
                Text = _isEditMode ? "CẬP NHẬT HỒ SƠ NHÂN VIÊN" : "THÊM NHÂN SỰ VÀO HỆ THỐNG",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(30, currentY),
                AutoSize = true
            };
            this.Controls.Add(lblHeader);
            currentY += 40;

            // Mã NV
            AddRow("Mã Nhân Viên (*):", labelX, inputX, ref currentY, out txtMaNV);
            if (_isEditMode) txtMaNV.ReadOnly = true;

            // Họ và tên
            AddRow("Họ và Tên (*):", labelX, inputX, ref currentY, out txtHoTen);

            // Chức vụ
            Label lblCV = new Label { Text = "Vị Trí / Chức Vụ:", Location = new Point(labelX, currentY + 3), AutoSize = true };
            cboChucVu = new ComboBox
            {
                Location = new Point(inputX, currentY),
                Size = new Size(300, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboChucVu.Items.AddRange(new object[] {
                "Thợ chụp chính",
                "Thợ chụp / Kỷ yếu",
                "Chuyên viên Makeup",
                "Lễ tân & Tư vấn",
                "Thủ kho Tài sản",
                "Kế toán tổng hợp",
                "Quản lý Studio"
            });
            cboChucVu.SelectedIndex = 0;
            this.Controls.Add(lblCV);
            this.Controls.Add(cboChucVu);
            currentY += 45;

            // Số điện thoại
            AddRow("Số Điện Thoại (*):", labelX, inputX, ref currentY, out txtSDT);

            // Email
            AddRow("Email Doanh Nghiệp:", labelX, inputX, ref currentY, out txtEmail);

            // Tên đăng nhập
            AddRow("Tài Khoản Đăng Nhập:", labelX, inputX, ref currentY, out txtTenDangNhap);

            // Buttons
            Button btnSave = new Button
            {
                Text = "💾 Lưu Nhân Sự",
                Location = new Point(inputX, currentY + 10),
                Size = new Size(140, 36),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            Button btnCancel = new Button
            {
                Text = "Đóng",
                Location = new Point(inputX + 155, currentY + 10),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);
        }

        private void AddRow(string labelText, int lx, int ix, ref int y, out TextBox txt)
        {
            Label lbl = new Label { Text = labelText, Location = new Point(lx, y + 3), AutoSize = true };
            txt = new TextBox { Location = new Point(ix, y), Size = new Size(300, 26) };
            this.Controls.Add(lbl);
            this.Controls.Add(txt);
            y += 45;
        }

        private void PopulateData()
        {
            if (_isEditMode)
            {
                txtMaNV.Text = NhanVien.MaNV;
                txtHoTen.Text = NhanVien.HoTen;
                if (cboChucVu.Items.Contains(NhanVien.ChucVu)) cboChucVu.SelectedItem = NhanVien.ChucVu;
                txtSDT.Text = NhanVien.SoDienThoai;
                txtEmail.Text = NhanVien.Email;
                txtTenDangNhap.Text = NhanVien.TenDangNhap;
            }
            else
            {
                txtMaNV.Text = $"NV-0{DateTime.Now.Millisecond % 90 + 10}";
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên nhân viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            NhanVien.MaNV = txtMaNV.Text.Trim();
            NhanVien.HoTen = txtHoTen.Text.Trim();
            NhanVien.ChucVu = cboChucVu.SelectedItem?.ToString() ?? "";
            NhanVien.SoDienThoai = txtSDT.Text.Trim();
            NhanVien.Email = txtEmail.Text.Trim();
            NhanVien.TenDangNhap = string.IsNullOrWhiteSpace(txtTenDangNhap.Text) ? txtMaNV.Text.ToLower() : txtTenDangNhap.Text.Trim();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
