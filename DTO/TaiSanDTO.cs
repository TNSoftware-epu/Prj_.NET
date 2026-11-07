namespace DTO
{
    public class TaiSanDTO
    {
        public string MaTaiSan { get; set; } = string.Empty;
        public string TenTaiSan { get; set; } = string.Empty;
        public string LoaiTaiSan { get; set; } = "Thiết bị"; // "Thiết bị" hoặc "Trang phục"
        public int SoLuongTon { get; set; } = 0;
        public string TinhTrang { get; set; } = "Tốt";
    }
}
