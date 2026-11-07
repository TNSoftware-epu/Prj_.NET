-- ==========================================================
-- SCRIPT TẠO CƠ SỞ DỮ LIỆU: QUẢN LÝ STUDIO CHỤP ẢNH (AURA STUDIO)
-- Học phần: Phân tích và Thiết kế Hướng đối tượng
-- ==========================================================

CREATE DATABASE QuanLyStudio;
GO

USE QuanLyStudio;
GO

-- 1. Bảng Tài khoản người dùng
CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50) PRIMARY KEY,
    MatKhau VARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(50) NOT NULL, -- Admin, Quản lý, Tư vấn, Thợ chụp, Thủ kho, Kế toán
    TrangThai NVARCHAR(30) DEFAULT N'Hoạt động'
);
GO

-- 2. Bảng Nhân viên (HRM)
CREATE TABLE NhanVien (
    MaNV VARCHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15),
    Email VARCHAR(100),
    ChucVu NVARCHAR(50), -- Thợ chụp, Makeup, Tư vấn, Quản lý, Kế toán, Thủ kho
    TenDangNhap VARCHAR(50) UNIQUE,
    FOREIGN KEY (TenDangNhap) REFERENCES TaiKhoan(TenDangNhap)
);
GO

-- 3. Bảng Khách hàng
CREATE TABLE KhachHang (
    MaKH VARCHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15) NOT NULL,
    DiaChi NVARCHAR(200)
);
GO

-- 4. Bảng Gói chụp dịch vụ
CREATE TABLE GoiChup (
    MaGoi VARCHAR(20) PRIMARY KEY,
    TenGoi NVARCHAR(100) NOT NULL, -- Cưới, Kỷ yếu, Nghệ thuật, Lookbook
    GiaTien DECIMAL(18, 2) NOT NULL,
    ThoiLuongChup INT, -- tính bằng giờ
    MoTa NVARCHAR(500)
);
GO

-- 5. Bảng Phòng chụp concept (Studio Indoor)
CREATE TABLE PhongChup (
    MaPhong VARCHAR(20) PRIMARY KEY,
    TenPhong NVARCHAR(100) NOT NULL, -- Concept Hàn Quốc, Cổ điển, Phông trơn...
    TrangThai NVARCHAR(30) DEFAULT N'Trống' -- Trống, Đang chụp, Bảo dưỡng
);
GO

-- 6. Bảng Hợp đồng dịch vụ
CREATE TABLE HopDong (
    MaHD VARCHAR(20) PRIMARY KEY,
    MaKH VARCHAR(20) NOT NULL,
    MaGoi VARCHAR(20) NOT NULL,
    MaPhong VARCHAR(20),
    NgayTao DATETIME DEFAULT GETDATE(),
    NgayChup DATETIME NOT NULL,
    TongTien DECIMAL(18, 2) NOT NULL,
    TienCoc DECIMAL(18, 2) DEFAULT 0,
    ConLai DECIMAL(18, 2) NOT NULL,
    TrangThai NVARCHAR(50) DEFAULT N'Đã đặt cọc', -- Đã đặt cọc, Đang chụp, Đang sửa ảnh, Hoàn thành, Đã hủy
    LinkAnh NVARCHAR(500),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    FOREIGN KEY (MaGoi) REFERENCES GoiChup(MaGoi),
    FOREIGN KEY (MaPhong) REFERENCES PhongChup(MaPhong)
);
GO

-- 7. Bảng Lịch phân công ca làm (Thợ chụp, Makeup)
CREATE TABLE LichPhanCong (
    MaLich INT IDENTITY(1,1) PRIMARY KEY,
    MaHD VARCHAR(20) NOT NULL,
    MaNV VARCHAR(20) NOT NULL,
    VaiTroCa NVARCHAR(50), -- Thợ chính, Phụ chụp, Makeup
    GhiChu NVARCHAR(200),
    FOREIGN KEY (MaHD) REFERENCES HopDong(MaHD),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO

-- 8. Bảng Tài sản (Thiết bị & Trang phục)
CREATE TABLE TaiSan (
    MaTaiSan VARCHAR(20) PRIMARY KEY,
    TenTaiSan NVARCHAR(100) NOT NULL,
    LoaiTaiSan NVARCHAR(50) NOT NULL, -- 'Thiết bị' (Body, Lens, Đèn) hoặc 'Trang phục' (Váy cưới, Vest, Áo dài, Cử nhân)
    SoLuongTon INT NOT NULL DEFAULT 1,
    TinhTrang NVARCHAR(50) DEFAULT N'Tốt' -- Tốt, Cần sửa, Hỏng
);
GO

-- 9. Bảng Phiếu mượn trả tài sản theo ca chụp
CREATE TABLE PhieuMuonTra (
    MaPhieu VARCHAR(20) PRIMARY KEY,
    MaHD VARCHAR(20),
    MaNV VARCHAR(20) NOT NULL, -- Người mượn
    NgayMuon DATETIME DEFAULT GETDATE(),
    NgayTra DATETIME,
    TrangThai NVARCHAR(30) DEFAULT N'Đang mượn', -- Đang mượn, Đã trả, Hư hỏng
    FOREIGN KEY (MaHD) REFERENCES HopDong(MaHD),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO

CREATE TABLE ChiTietMuonTra (
    MaPhieu VARCHAR(20) NOT NULL,
    MaTaiSan VARCHAR(20) NOT NULL,
    SoLuong INT DEFAULT 1,
    PRIMARY KEY (MaPhieu, MaTaiSan),
    FOREIGN KEY (MaPhieu) REFERENCES PhieuMuonTra(MaPhieu),
    FOREIGN KEY (MaTaiSan) REFERENCES TaiSan(MaTaiSan)
);
GO

-- 10. Bảng Hóa đơn & Thanh toán
CREATE TABLE HoaDon (
    MaHDTT VARCHAR(20) PRIMARY KEY,
    MaHD VARCHAR(20) NOT NULL,
    NgayThanhToan DATETIME DEFAULT GETDATE(),
    SoTien DECIMAL(18, 2) NOT NULL,
    LoaiThanhToan NVARCHAR(50) NOT NULL, -- Thu cọc, Thanh toán đợt cuối, Phụ thu
    HinhThuc NVARCHAR(50) DEFAULT N'Chuyển khoản', -- Tiền mặt, Chuyển khoản
    NguoiThu VARCHAR(20),
    FOREIGN KEY (MaHD) REFERENCES HopDong(MaHD),
    FOREIGN KEY (NguoiThu) REFERENCES NhanVien(MaNV)
);
GO
