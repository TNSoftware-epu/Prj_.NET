using System;
using System.Drawing;
using System.Windows.Forms;
using GUI.UserControls;

namespace GUI
{
    public partial class Form1 : Form
    {
        private ucDashboard _ucDashboard;
        private ucHopDong _ucHopDong;
        private ucLichChup _ucLichChup;
        private ucTaiSan _ucTaiSan;
        private ucNhanVien _ucNhanVien;
        private ucThuChi _ucThuChi;

        private Button _currentActiveBtn;

        public Form1()
        {
            InitializeComponent();

            // Khởi tạo các UserControl
            _ucDashboard = new ucDashboard();
            _ucHopDong = new ucHopDong();
            _ucLichChup = new ucLichChup();
            _ucTaiSan = new ucTaiSan();
            _ucNhanVien = new ucNhanVien();
            _ucThuChi = new ucThuChi();

            // Mặc định load Dashboard đầu tiên
            ActivateMenuButton(btnDashboard);
            LoadScreen(_ucDashboard, "TỔNG QUAN HOẠT ĐỘNG STUDIO HÔM NAY");
        }

        private void LoadScreen(UserControl uc, string title)
        {
            panelContainer.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelContainer.Controls.Add(uc);
            uc.BringToFront();
            lblPageTitle.Text = title;
        }

        private void ActivateMenuButton(Button btn)
        {
            if (_currentActiveBtn != null)
            {
                _currentActiveBtn.BackColor = Color.FromArgb(30, 30, 45);
                _currentActiveBtn.ForeColor = Color.FromArgb(162, 163, 183);
            }

            _currentActiveBtn = btn;
            _currentActiveBtn.BackColor = Color.FromArgb(44, 62, 80);
            _currentActiveBtn.ForeColor = Color.White;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ActivateMenuButton(btnDashboard);
            _ucDashboard.RefreshData();
            LoadScreen(_ucDashboard, "TỔNG QUAN HOẠT ĐỘNG STUDIO HÔM NAY");
        }

        private void btnHopDong_Click(object sender, EventArgs e)
        {
            ActivateMenuButton(btnHopDong);
            LoadScreen(_ucHopDong, "QUẢN LÝ HỢP ĐỒNG DỊCH VỤ & TIẾN ĐỘ CHỤP");
        }

        private void btnLichChup_Click(object sender, EventArgs e)
        {
            ActivateMenuButton(btnLichChup);
            LoadScreen(_ucLichChup, "ĐIỀU PHỐI PHÒNG CONCEPT & LỊCH CHỤP STUDIO");
        }

        private void btnTaiSan_Click(object sender, EventArgs e)
        {
            ActivateMenuButton(btnTaiSan);
            LoadScreen(_ucTaiSan, "QUẢN LÝ TÀI SẢN (THIẾT BỊ MÁY ẢNH & KHO TRANG PHỤC)");
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            ActivateMenuButton(btnNhanVien);
            LoadScreen(_ucNhanVien, "QUẢN TRỊ NHÂN SỰ & PHÂN QUYỀN (HRM STUDIO)");
        }

        private void btnThuChi_Click(object sender, EventArgs e)
        {
            ActivateMenuButton(btnThuChi);
            LoadScreen(_ucThuChi, "QUẢN LÝ TÀI CHÍNH, THU CHI & CÔNG NỢ STUDIO");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất và thoát khỏi phần mềm Studio Photo?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
