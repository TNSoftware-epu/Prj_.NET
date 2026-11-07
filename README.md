# HỆ THỐNG QUẢN LÝ STUDIO CHỤP ẢNH ĐA NĂNG (AURA STUDIO)
> **Đồ án môn học:** Phân tích và Thiết kế Hướng đối tượng (OOAD) - Khoa CNTT / Điện toán & CNSNL - Đại học Điện Lực (EPU)  
> **Nền tảng công nghệ:** Windows Forms (.NET C#), SQL Server 2022  
> **Kiến trúc ứng dụng:** Mô hình 3 lớp (3-Tier Architecture: GUI - BLL - DAL - DTO)

---

## 1. Ý NGHĨA CÁC THƯ MỤC VÀ TỆP TIN TRONG WORKSPACE

Hệ thống được cấu trúc chuẩn hóa theo mô hình phân tầng hướng đối tượng để dễ bảo trì, phân công nhóm và bảo vệ trước hội đồng chấm thi:

```text
PhotoStudioManagement/
│
├── PhotoStudioManagement.sln    <-- File Solution tổng (Nhấp đúp chuột để mở toàn bộ dự án trên Visual Studio)
│
├── GUI/                         <-- Tầng Giao diện Người dùng (Presentation Layer - WinForms)
│   ├── Forms/                   <-- Chứa các cửa sổ giao diện chính (FormLogin.cs, FormMain.cs...)
│   ├── UserControls/            <-- Chứa các màn hình chức năng nhúng vào FormMain (ucDashboard, ucHopDong...)
│   ├── Program.cs               <-- Điểm khởi chạy đầu tiên của phần mềm (Main entry point)
│   └── GUI.csproj               <-- Tệp cấu hình dự án giao diện
│
├── BLL/                         <-- Tầng Xử lý Nghiệp vụ (Business Logic Layer)
│   ├── HopDongBLL.cs            <-- Kiểm tra tính hợp lệ: chống trùng lịch phòng, kiểm tra cọc tối thiểu
│   ├── TaiSanBLL.cs             <-- Kiểm tra số lượng tồn kho trang phục, trạng thái sẵn sàng của máy ảnh
│   ├── NhanVienBLL.cs           <-- Kiểm tra phân quyền, mã nhân viên
│   └── BLL.csproj
│
├── DAL/                         <-- Tầng Truy cập Cơ sở Dữ liệu (Data Access Layer)
│   ├── DatabaseConnection.cs    <-- Quản lý chuỗi kết nối SqlConnection tới SQL Server
│   ├── HopDongDAL.cs            <-- Viết các câu lệnh SQL (SELECT, INSERT, UPDATE, DELETE) bảng HopDong
│   ├── TaiSanDAL.cs             <-- Thao tác dữ liệu bảng TaiSan, PhieuMuonTra
│   ├── NhanVienDAL.cs           <-- Thao tác dữ liệu bảng NhanVien, TaiKhoan
│   └── DAL.csproj
│
├── DTO/                         <-- Tầng Đối tượng Truyền tải Dữ liệu (Data Transfer Objects)
│   ├── HopDongDTO.cs            <-- Khai báo thuộc tính thực thể Hợp đồng (MaHD, TongTien, ConLai...)
│   ├── TaiSanDTO.cs             <-- Khai báo thuộc tính Thiết bị / Trang phục (MaTaiSan, SoLuongTon...)
│   ├── NhanVienDTO.cs           <-- Khai báo thuộc tính Nhân sự (MaNV, HoTen, ChucVu...)
│   └── DTO.csproj
│
├── Database/                    <-- Chứa tài nguyên Cơ sở dữ liệu
│   └── CreateDatabase.sql       <-- Script T-SQL tạo đầy đủ các bảng dữ liệu cho hệ thống Studio
│
├── Docs/                        <-- Chứa tài liệu báo cáo, sơ đồ UML, tài liệu đặc tả use case
│
└── README.md                    <-- Tài liệu hướng dẫn sử dụng và phát triển dự án này
```

---

## 2. NGUYÊN LÝ HOẠT ĐỘNG CỦA MÔ HÌNH 3 LỚP (3-TIER)

Khi một nhân viên thao tác trên màn hình (ví dụ: bấm nút "Lưu hợp đồng"):
1. **GUI (Giao diện):** Lấy dữ liệu từ các ô `TextBox`, `ComboBox`, đóng gói thành một đối tượng `HopDongDTO`, sau đó gọi sang `HopDongBLL.TaoHopDong(dto)`.
2. **BLL (Nghiệp vụ):** Kiểm tra xem ngày chụp có bị trùng phòng hay không, tiền cọc có đủ $\ge 30\%$ không. Nếu hợp lệ, BLL gọi xuống `HopDongDAL.Insert(dto)`.
3. **DAL (Cơ sở dữ liệu):** Nhận `dto`, mở kết nối `SqlConnection` tới SQL Server, chạy câu lệnh `INSERT INTO HopDong...` và trả kết quả thành công ngược lại cho GUI hiển thị thông báo.

---

## 3. HƯỚNG DẪN TỪNG BƯỚC SỬ DỤNG VISUAL STUDIO (CHO NGƯỜI MỚI BẮT ĐẦU)

### Bước 1: Khởi chạy dự án bằng Visual Studio
1. Mở thư mục dự án theo đường dẫn:  
   `C:\Users\LENOVO\.gemini\antigravity\scratch\PhotoStudioManagement`
2. Nhấp đúp chuột vào file: **`PhotoStudioManagement.sln`**.
3. Visual Studio sẽ khởi động và hiển thị toàn bộ 4 dự án con (`GUI`, `BLL`, `DAL`, `DTO`) tại khung **Solution Explorer** (thường nằm ở cạnh phải màn hình).

### Bước 2: Tạo Cơ sở dữ liệu trên SQL Server
1. Mở công cụ **SQL Server Management Studio (SSMS)**.
2. Mở file `Database\CreateDatabase.sql` có sẵn trong thư mục dự án.
3. Nhấn **Execute (F5)** để tạo CSDL `QuanLyStudio` cùng 10 bảng dữ liệu chuẩn.
4. Mở file `DAL\DatabaseConnection.cs` trong Visual Studio và kiểm tra lại tên Server (mặc định là `.\SQLEXPRESS` hoặc `.` hoặc `localhost`).

### Bước 3: Thiết kế Giao diện bằng Kéo - Thả (Visual Designer)
1. Trong cửa sổ **Solution Explorer**, nhấp đúp vào file `Form1.cs` (hoặc tạo mới một Form).
2. Mở cửa sổ **Toolbox** (nếu không thấy, vào menu `View` $\rightarrow$ `Toolbox` hoặc nhấn tổ hợp phím `Ctrl + Alt + X`).
3. Kéo thả các điều khiển cần thiết:
   - `Panel`: Dùng để phân chia bố cục (Menu bên trái, Tiêu đề trên cùng, Nội dung ở giữa).
   - `Button`: Tạo các nút chức năng (Dashboard, Lịch chụp, Hợp đồng, Quản lý tài sản...).
   - `DataGridView`: Hiển thị danh sách dữ liệu dạng bảng.
   - `TextBox`, `ComboBox`, `DateTimePicker`: Nhập thông tin.
4. Nhấn phím **F4** để mở cửa sổ **Properties** (thuộc tính) khi chọn vào bất kỳ điều khiển nào để đổi tên (`(Name)`), chỉnh màu sắc (`BackColor`), phông chữ (`Font`).

### Bước 4: Chạy và Kiểm thử ứng dụng
- Nhấn phím **F5** (hoặc nút **Start** màu xanh trên thanh công cụ) để biên dịch và chạy chương trình.
- Để dừng chương trình, nhấn **Shift + F5** hoặc nút **Stop** màu đỏ.

---

## 4. QUY TẮC ĐẶT TÊN CHUẨN TRONG C# WINFORMS (CONVENTIONS)

- **Form:** `FormLogin`, `FormMain`, `FormThemHopDong`
- **UserControl:** `ucDashboard`, `ucLichChup`, `ucHopDong`, `ucTaiSan`
- **Button:** `btnLuu`, `btnHuy`, `btnXoa`, `btnThemMoi`
- **TextBox:** `txtHoTen`, `txtSoDienThoai`, `txtTongTien`
- **ComboBox:** `cboPhongChup`, `cboGoiChup`, `cboThoChup`
- **DataGridView:** `dgvDanhSachHopDong`, `dgvTaiSan`
