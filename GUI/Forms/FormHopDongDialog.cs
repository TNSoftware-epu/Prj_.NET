using System;
using System.Drawing;
using System.Windows.Forms;
using DTO;

namespace GUI.Forms
{
    public class FormHopDongDialog : Form
    {
        public HopDongDTO HopDong { get; private set; }
        private bool _isEditMode;

        private TextBox txtMaHD;
        private TextBox txtTenKH;
        private TextBox txtSDT;
        private ComboBox cboGoiChup;
        private ComboBox cboPhong;
        private ComboBox cboThoChup;
        private DateTimePicker dtpNgayChup;
        private ComboBox cboKhungGio;
        private NumericUpDown numTongTien;
        private NumericUpDown numTienCoc;
        private ComboBox cboTrangThai;

        public FormHopDongDialog(HopDongDTO hopDong = null)
        {
            _isEditMode = (hopDong != null);
            HopDong = hopDong ?? new HopDongDTO();
            InitializeComponent();
            PopulateData();
        }

        private void InitializeComponent()
        {
            this.Text = _isEditMode ? "CHỈNH SỬA THÔNG TIN HỢP ĐỒNG" : "LẬP HỢP ĐỒNG DỊCH VỤ CHỤP ẢNH MỚI";
            this.Size = new Size(580, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);

            int labelX = 30;
            int inputX = 180;
            int currentY = 25;
            int spacing = 45;

            // Header Banner
            Label lblHeader = new Label
            {
                Text = _isEditMode ? "CẬP NHẬT THÔNG TIN HỢP ĐỒNG" : "THÔNG TIN HỢP ĐỒNG ĐẶT LỊCH MỚI",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(30, currentY),
                AutoSize = true
            };
            this.Controls.Add(lblHeader);
            currentY += 40;

            // Mã HĐ
            AddRow("Mã Hợp Đồng (*):", labelX, inputX, ref currentY, out txtMaHD);
            if (_isEditMode) txtMaHD.ReadOnly = true;

            // Tên khách hàng
            AddRow("Tên Khách Hàng (*):", labelX, inputX, ref currentY, out txtTenKH);

            // Số điện thoại
            AddRow("Số Điện Thoại (*):", labelX, inputX, ref currentY, out txtSDT);

            // Gói chụp
            AddComboRow("Gói Dịch Vụ:", labelX, inputX, ref currentY, out cboGoiChup, new object[] {
                "Gói Cưới Luxury Indoor",
                "Kỷ yếu Thanh Xuân All-in-One",
                "Ảnh Profile Doanh Nhân",
                "Ảnh Nghệ Thuật Nàng Thơ",
                "Gói Ảnh Gia Đình 3 Thế Hệ"
            });

            // Phòng concept
            AddComboRow("Phòng Concept:", labelX, inputX, ref currentY, out cboPhong, new object[] {
                "Phòng 1 - Concept Hàn Quốc",
                "Phòng 2 - Cổ điển Vintage",
                "Phòng 3 - Phông trơn đa sắc",
                "Phòng 4 - Concept Dạ Tiệc / Cưới",
                "Chụp Ngoại cảnh + Studio"
            });

            // Thợ chụp
            AddComboRow("Thợ Chụp:", labelX, inputX, ref currentY, out cboThoChup, new object[] {
                "Hoàng Long (Thợ chính)",
                "Tuấn Anh & Đức Thắng",
                "Quang Huy",
                "Hoàng Long",
                "Tuấn Anh"
            });

            // Ngày chụp
            Label lblNgay = new Label { Text = "Ngày Chụp:", Location = new Point(labelX, currentY + 3), AutoSize = true };
            dtpNgayChup = new DateTimePicker { Location = new Point(inputX, currentY), Size = new Size(330, 26), Format = DateTimePickerFormat.Short };
            this.Controls.Add(lblNgay);
            this.Controls.Add(dtpNgayChup);
            currentY += spacing;

            // Khung giờ
            AddComboRow("Khung Giờ Chụp:", labelX, inputX, ref currentY, out cboKhungGio, new object[] {
                "08:30 - 11:00",
                "09:00 - 12:00",
                "10:00 - 12:00",
                "13:30 - 17:30",
                "15:00 - 16:30"
            });

            // Tổng tiền
            Label lblTong = new Label { Text = "Tổng Tiền (VNĐ):", Location = new Point(labelX, currentY + 3), AutoSize = true };
            numTongTien = new NumericUpDown { Location = new Point(inputX, currentY), Size = new Size(330, 26), Maximum = 1000000000, Increment = 500000 };
            this.Controls.Add(lblTong);
            this.Controls.Add(numTongTien);
            currentY += spacing;

            // Tiền cọc
            Label lblCoc = new Label { Text = "Tiền Cọc (VNĐ):", Location = new Point(labelX, currentY + 3), AutoSize = true };
            numTienCoc = new NumericUpDown { Location = new Point(inputX, currentY), Size = new Size(330, 26), Maximum = 1000000000, Increment = 500000 };
            this.Controls.Add(lblCoc);
            this.Controls.Add(numTienCoc);
            currentY += spacing;

            // Trạng thái
            AddComboRow("Trạng Thái:", labelX, inputX, ref currentY, out cboTrangThai, new object[] {
                "Đã đặt cọc",
                "Đang chụp",
                "Đang sửa ảnh",
                "Hoàn thành",
                "Đã hủy"
            });

            // Nút Lưu và Hủy
            Button btnSave = new Button
            {
                Text = "💾 Lưu Hợp Đồng",
                Location = new Point(inputX, currentY + 10),
                Size = new Size(150, 36),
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
                Location = new Point(inputX + 170, currentY + 10),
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
            txt = new TextBox { Location = new Point(ix, y), Size = new Size(330, 26) };
            this.Controls.Add(lbl);
            this.Controls.Add(txt);
            y += 45;
        }

        private void AddComboRow(string labelText, int lx, int ix, ref int y, out ComboBox cbo, object[] items)
        {
            Label lbl = new Label { Text = labelText, Location = new Point(lx, y + 3), AutoSize = true };
            cbo = new ComboBox { Location = new Point(ix, y), Size = new Size(330, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cbo.Items.AddRange(items);
            cbo.SelectedIndex = 0;
            this.Controls.Add(lbl);
            this.Controls.Add(cbo);
            y += 45;
        }

        private void PopulateData()
        {
            if (_isEditMode)
            {
                txtMaHD.Text = HopDong.MaHD;
                txtTenKH.Text = HopDong.TenKhachHang;
                txtSDT.Text = HopDong.SoDienThoai;
                if (cboGoiChup.Items.Contains(HopDong.TenGoi)) cboGoiChup.SelectedItem = HopDong.TenGoi;
                if (cboPhong.Items.Contains(HopDong.TenPhong)) cboPhong.SelectedItem = HopDong.TenPhong;
                if (cboThoChup.Items.Contains(HopDong.TenThoChup)) cboThoChup.SelectedItem = HopDong.TenThoChup;
                if (cboKhungGio.Items.Contains(HopDong.GioChup)) cboKhungGio.SelectedItem = HopDong.GioChup;
                if (cboTrangThai.Items.Contains(HopDong.TrangThai)) cboTrangThai.SelectedItem = HopDong.TrangThai;
                numTongTien.Value = HopDong.TongTien;
                numTienCoc.Value = HopDong.TienCoc;
            }
            else
            {
                txtMaHD.Text = $"HD-2026-00{DateTime.Now.Millisecond % 900 + 100}";
                numTongTien.Value = 5000000;
                numTienCoc.Value = 2000000;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKH.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKH.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại liên hệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }

            HopDong.MaHD = txtMaHD.Text.Trim();
            HopDong.TenKhachHang = txtTenKH.Text.Trim();
            HopDong.SoDienThoai = txtSDT.Text.Trim();
            HopDong.TenGoi = cboGoiChup.SelectedItem?.ToString() ?? "";
            HopDong.TenPhong = cboPhong.SelectedItem?.ToString() ?? "";
            HopDong.TenThoChup = cboThoChup.SelectedItem?.ToString() ?? "";
            HopDong.NgayChup = dtpNgayChup.Value.ToString("dd/MM/yyyy");
            HopDong.GioChup = cboKhungGio.SelectedItem?.ToString() ?? "";
            HopDong.TongTien = numTongTien.Value;
            HopDong.TienCoc = numTienCoc.Value;
            HopDong.ConLai = Math.Max(0, numTongTien.Value - numTienCoc.Value);
            HopDong.TrangThai = cboTrangThai.SelectedItem?.ToString() ?? "Đã đặt cọc";

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
