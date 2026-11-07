using System;
using System.Collections.Generic;
using DTO;

namespace BLL
{
    public static class MockDataService
    {
        public static List<HopDongDTO> DanhSachHopDong = new List<HopDongDTO>
        {
            new HopDongDTO
            {
                MaHD = "HD-2026-001",
                TenKhachHang = "Nguyễn Thuỳ Linh",
                SoDienThoai = "0987123456",
                TenGoi = "Gói Cưới Luxury Indoor",
                TenPhong = "Phòng 1 - Concept Hàn Quốc",
                TenThoChup = "Hoàng Long (Thợ chính)",
                NgayChup = DateTime.Today.ToString("dd/MM/yyyy"),
                GioChup = "09:00 - 12:00",
                TongTien = 12500000,
                TienCoc = 5000000,
                ConLai = 7500000,
                TrangThai = "Đang chụp",
                LinkAnh = "drive.google.com/studio/hd001"
            },
            new HopDongDTO
            {
                MaHD = "HD-2026-002",
                TenKhachHang = "Tập thể 12A1 THPT Cầu Giấy",
                SoDienThoai = "0912888999",
                TenGoi = "Kỷ yếu Thanh Xuân All-in-One",
                TenPhong = "Chụp Ngoại cảnh + Studio",
                TenThoChup = "Tuấn Anh & Đức Thắng",
                NgayChup = DateTime.Today.ToString("dd/MM/yyyy"),
                GioChup = "13:30 - 17:30",
                TongTien = 18000000,
                TienCoc = 8000000,
                ConLai = 10000000,
                TrangThai = "Đã đặt cọc",
                LinkAnh = ""
            },
            new HopDongDTO
            {
                MaHD = "HD-2026-003",
                TenKhachHang = "Trần Minh Quân",
                SoDienThoai = "0934567890",
                TenGoi = "Ảnh Profile Doanh Nhân",
                TenPhong = "Phòng 3 - Phông trơn đa sắc",
                TenThoChup = "Quang Huy",
                NgayChup = DateTime.Today.AddDays(-1).ToString("dd/MM/yyyy"),
                GioChup = "15:00 - 16:30",
                TongTien = 2500000,
                TienCoc = 2500000,
                ConLai = 0,
                TrangThai = "Đang sửa ảnh",
                LinkAnh = "drive.google.com/studio/hd003"
            },
            new HopDongDTO
            {
                MaHD = "HD-2026-004",
                TenKhachHang = "Lê Thị Mai Anh",
                SoDienThoai = "0977112233",
                TenGoi = "Ảnh Nghệ Thuật Nàng Thơ",
                TenPhong = "Phòng 2 - Cổ điển Vintage",
                TenThoChup = "Hoàng Long",
                NgayChup = DateTime.Today.AddDays(-2).ToString("dd/MM/yyyy"),
                GioChup = "10:00 - 12:00",
                TongTien = 3800000,
                TienCoc = 3800000,
                ConLai = 0,
                TrangThai = "Hoàn thành",
                LinkAnh = "drive.google.com/studio/hd004_final"
            },
            new HopDongDTO
            {
                MaHD = "HD-2026-005",
                TenKhachHang = "Phạm Đình Trọng",
                SoDienThoai = "0904222333",
                TenGoi = "Gói Ảnh Gia Đình 3 Thế Hệ",
                TenPhong = "Phòng 1 - Concept Hàn Quốc",
                TenThoChup = "Tuấn Anh",
                NgayChup = DateTime.Today.AddDays(1).ToString("dd/MM/yyyy"),
                GioChup = "08:30 - 11:00",
                TongTien = 6500000,
                TienCoc = 2000000,
                ConLai = 4500000,
                TrangThai = "Đã đặt cọc",
                LinkAnh = ""
            }
        };

        public static List<TaiSanDTO> DanhSachTaiSan = new List<TaiSanDTO>
        {
            // Thiết bị
            new TaiSanDTO { MaTaiSan = "TB-01", TenTaiSan = "Sony Alpha A7 IV (Body)", LoaiTaiSan = "Thiết bị", SoLuongTon = 3, TinhTrang = "Đang mượn (2 máy)" },
            new TaiSanDTO { MaTaiSan = "TB-02", TenTaiSan = "Canon EOS R6 Mark II", LoaiTaiSan = "Thiết bị", SoLuongTon = 2, TinhTrang = "Sẵn sàng" },
            new TaiSanDTO { MaTaiSan = "TB-03", TenTaiSan = "Lens Sony FE 24-70mm F2.8 GM II", LoaiTaiSan = "Thiết bị", SoLuongTon = 3, TinhTrang = "Đang mượn (2 lens)" },
            new TaiSanDTO { MaTaiSan = "TB-04", TenTaiSan = "Lens Sony FE 85mm F1.4 GM", LoaiTaiSan = "Thiết bị", SoLuongTon = 2, TinhTrang = "Sẵn sàng" },
            new TaiSanDTO { MaTaiSan = "TB-05", TenTaiSan = "Đèn Studio Godox AD600 Pro", LoaiTaiSan = "Thiết bị", SoLuongTon = 6, TinhTrang = "Sẵn sàng" },
            new TaiSanDTO { MaTaiSan = "TB-06", TenTaiSan = "Gimbal chống rung DJI RS3 Pro", LoaiTaiSan = "Thiết bị", SoLuongTon = 2, TinhTrang = "Đang mượn (1 cái)" },

            // Trang phục & Đạo cụ
            new TaiSanDTO { MaTaiSan = "TP-01", TenTaiSan = "Váy cưới Công Chúa Đính Đá (Size M)", LoaiTaiSan = "Trang phục", SoLuongTon = 15, TinhTrang = "Sẵn sàng" },
            new TaiSanDTO { MaTaiSan = "TP-02", TenTaiSan = "Váy đuôi cá Satin Hàn Quốc (Size S/M)", LoaiTaiSan = "Trang phục", SoLuongTon = 10, TinhTrang = "Đang thuê (4 bộ)" },
            new TaiSanDTO { MaTaiSan = "TP-03", TenTaiSan = "Vest chú rể cao cấp Hàn Quốc (Đen/Be)", LoaiTaiSan = "Trang phục", SoLuongTon = 25, TinhTrang = "Sẵn sàng" },
            new TaiSanDTO { MaTaiSan = "TP-04", TenTaiSan = "Áo dài truyền thống gấm thêu tay", LoaiTaiSan = "Trang phục", SoLuongTon = 40, TinhTrang = "Sẵn sàng" },
            new TaiSanDTO { MaTaiSan = "TP-05", TenTaiSan = "Set Cử Nhân Đại Học (Áo + Mũ + Bằng)", LoaiTaiSan = "Trang phục", SoLuongTon = 120, TinhTrang = "Đang mượn (45 bộ)" },
            new TaiSanDTO { MaTaiSan = "TP-06", TenTaiSan = "Trang phục Concept Cổ Phong / Vintage", LoaiTaiSan = "Trang phục", SoLuongTon = 30, TinhTrang = "Sẵn sàng" }
        };

        public static List<PhongChupDTO> DanhSachPhong = new List<PhongChupDTO>
        {
            new PhongChupDTO { MaPhong = "P01", TenPhong = "Phòng 1 - Concept Hàn Quốc", LoaiConcept = "Ánh sáng tự nhiên, tone ấm", TrangThai = "Đang chụp", CaHienTai = "09:00 - 12:00 (HĐ-001)" },
            new PhongChupDTO { MaPhong = "P02", TenPhong = "Phòng 2 - Cổ Điển Vintage", LoaiConcept = "Phong cách châu Âu quý tộc", TrangThai = "Trống", CaHienTai = "Sẵn sàng đón khách" },
            new PhongChupDTO { MaPhong = "P03", TenPhong = "Phòng 3 - Phông Trơn Đa Sắc", LoaiConcept = "Profile, Lookbook, Nghệ thuật", TrangThai = "Đang chụp", CaHienTai = "10:30 - 12:30" },
            new PhongChupDTO { MaPhong = "P04", TenPhong = "Phòng 4 - Concept Dạ Tiệc / Cưới", LoaiConcept = "Hoa pha lê, đèn chùm sang trọng", TrangThai = "Bảo trì", CaHienTai = "Đang thay decor mới" }
        };

        public static List<NhanVienDTO> DanhSachNhanVien = new List<NhanVienDTO>
        {
            new NhanVienDTO { MaNV = "NV-01", HoTen = "Trần Hoàng Long", ChucVu = "Thợ chụp chính", SoDienThoai = "0988112233", Email = "long.tran@studiophoto.vn", TenDangNhap = "longthochinh" },
            new NhanVienDTO { MaNV = "NV-02", HoTen = "Nguyễn Tuấn Anh", ChucVu = "Thợ chụp / Kỷ yếu", SoDienThoai = "0977223344", Email = "tuananh@studiophoto.vn", TenDangNhap = "tuananhphoto" },
            new NhanVienDTO { MaNV = "NV-03", HoTen = "Đặng Phương Thảo", ChucVu = "Chuyên viên Makeup", SoDienThoai = "0966334455", Email = "thaomakeup@studiophoto.vn", TenDangNhap = "thaomakeup" },
            new NhanVienDTO { MaNV = "NV-04", HoTen = "Vũ Thị Hương Ly", ChucVu = "Lễ tân & Tư vấn", SoDienThoai = "0944556677", Email = "lytuvan@studiophoto.vn", TenDangNhap = "lytuvan" },
            new NhanVienDTO { MaNV = "NV-05", HoTen = "Bùi Văn Thành", ChucVu = "Thủ kho Tài sản", SoDienThoai = "0933667788", Email = "thanhthukho@studiophoto.vn", TenDangNhap = "thanhthukho" },
            new NhanVienDTO { MaNV = "NV-06", HoTen = "Nguyễn Kim Ngân", ChucVu = "Kế toán tổng hợp", SoDienThoai = "0911778899", Email = "nganketoan@studiophoto.vn", TenDangNhap = "nganketoan" }
        };

        public static List<GiaoDichDTO> DanhSachGiaoDich = new List<GiaoDichDTO>
        {
            new GiaoDichDTO { MaGD = "GD-101", MaHD = "HD-2026-001", LoaiGD = "Thu tiền đặt cọc", SoTien = 5000000, HinhThuc = "Chuyển khoản (Vietcombank)", NgayGD = "06/11/2026 08:45", NguoiThucHien = "Vũ Thị Hương Ly" },
            new GiaoDichDTO { MaGD = "GD-102", MaHD = "HD-2026-002", LoaiGD = "Thu cọc Kỷ yếu đợt 1", SoTien = 8000000, HinhThuc = "Chuyển khoản (Techcombank)", NgayGD = "05/11/2026 14:20", NguoiThucHien = "Vũ Thị Hương Ly" },
            new GiaoDichDTO { MaGD = "GD-103", MaHD = "HD-2026-003", LoaiGD = "Thanh toán toàn phần", SoTien = 2500000, HinhThuc = "Tiền mặt", NgayGD = "05/11/2026 16:30", NguoiThucHien = "Nguyễn Kim Ngân" },
            new GiaoDichDTO { MaGD = "GD-104", MaHD = "HD-2026-004", LoaiGD = "Quyết toán hợp đồng", SoTien = 3800000, HinhThuc = "Chuyển khoản", NgayGD = "04/11/2026 17:00", NguoiThucHien = "Nguyễn Kim Ngân" }
        };
    }
}
