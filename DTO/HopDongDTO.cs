using System;

namespace DTO
{
    public class HopDongDTO
    {
        public string MaHD { get; set; } = string.Empty;
        public string TenKhachHang { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string TenGoi { get; set; } = string.Empty; // Gói Cưới VIP, Kỷ yếu Đoàn, Nghệ thuật cá nhân...
        public string TenPhong { get; set; } = string.Empty;
        public string TenThoChup { get; set; } = string.Empty;
        public string NgayChup { get; set; } = string.Empty;
        public string GioChup { get; set; } = string.Empty;
        public decimal TongTien { get; set; }
        public decimal TienCoc { get; set; }
        public decimal ConLai { get; set; }
        public string TrangThai { get; set; } = "Đã đặt cọc"; // Đã đặt cọc, Đang chụp, Đang sửa ảnh, Hoàn thành, Đã hủy
        public string LinkAnh { get; set; } = string.Empty;
    }
}
