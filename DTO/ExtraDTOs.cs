namespace DTO
{
    public class PhongChupDTO
    {
        public string MaPhong { get; set; } = string.Empty;
        public string TenPhong { get; set; } = string.Empty;
        public string LoaiConcept { get; set; } = string.Empty;
        public string TrangThai { get; set; } = "Trống"; // Trống, Đang chụp, Bảo trì
        public string CaHienTai { get; set; } = string.Empty;
    }

    public class GiaoDichDTO
    {
        public string MaGD { get; set; } = string.Empty;
        public string MaHD { get; set; } = string.Empty;
        public string LoaiGD { get; set; } = "Thu tiền cọc"; // Thu tiền cọc, Quyết toán hợp đồng, Chi mua phụ kiện...
        public decimal SoTien { get; set; }
        public string HinhThuc { get; set; } = "Chuyển khoản"; // Chuyển khoản, Tiền mặt
        public string NgayGD { get; set; } = string.Empty;
        public string NguoiThucHien { get; set; } = string.Empty;
    }
}
