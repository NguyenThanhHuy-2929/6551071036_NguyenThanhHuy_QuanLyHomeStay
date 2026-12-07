-- ============================================================================
-- CƠ SỞ DỮ LIỆU: QuanLyHomeStay
-- Hệ quản trị: Microsoft SQL Server (Tương thích SQL Server 2019+ / LocalDB)
-- Sinh viên thực hiện: Nguyễn Thanh Huy - MSSV: 6551071036
-- ============================================================================

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF DB_ID(N'QuanLyHomeStay') IS NULL
BEGIN
    CREATE DATABASE QuanLyHomeStay;
END
GO

USE QuanLyHomeStay;
GO

-- Xóa các bảng theo thứ tự phụ thuộc nếu chạy lại script
IF OBJECT_ID(N'dbo.ThanhToan', N'U') IS NOT NULL DROP TABLE dbo.ThanhToan;
IF OBJECT_ID(N'dbo.ChiTietHoaDon', N'U') IS NOT NULL DROP TABLE dbo.ChiTietHoaDon;
IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NOT NULL DROP TABLE dbo.HoaDon;
IF OBJECT_ID(N'dbo.SuDungDichVu', N'U') IS NOT NULL DROP TABLE dbo.SuDungDichVu;
IF OBJECT_ID(N'dbo.DichVu', N'U') IS NOT NULL DROP TABLE dbo.DichVu;
IF OBJECT_ID(N'dbo.ChiTietDatPhong', N'U') IS NOT NULL DROP TABLE dbo.ChiTietDatPhong;
IF OBJECT_ID(N'dbo.DatPhong', N'U') IS NOT NULL DROP TABLE dbo.DatPhong;
IF OBJECT_ID(N'dbo.Phong', N'U') IS NOT NULL DROP TABLE dbo.Phong;
IF OBJECT_ID(N'dbo.LoaiPhong', N'U') IS NOT NULL DROP TABLE dbo.LoaiPhong;
IF OBJECT_ID(N'dbo.KhachHang', N'U') IS NOT NULL DROP TABLE dbo.KhachHang;
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NOT NULL DROP TABLE dbo.TaiKhoan;
IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NOT NULL DROP TABLE dbo.NhanVien;
GO

-- ============================================================================
-- 1. BẢNG NHÂN VIÊN
-- ============================================================================
CREATE TABLE dbo.NhanVien (
    MaNV INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(10) NOT NULL CONSTRAINT DF_NhanVien_GioiTinh DEFAULT N'Nam',
    NgaySinh DATE NULL,
    SoDienThoai VARCHAR(15) NOT NULL,
    Email VARCHAR(100) NULL,
    DiaChi NVARCHAR(255) NULL,
    CCCD VARCHAR(20) NULL,
    ChucVu NVARCHAR(50) NOT NULL,
    TrangThai BIT NOT NULL CONSTRAINT DF_NhanVien_TrangThai DEFAULT 1,
    NgayTao DATETIME2 NOT NULL CONSTRAINT DF_NhanVien_NgayTao DEFAULT GETDATE()
);
GO

-- ============================================================================
-- 2. BẢNG TÀI KHOẢN (Mật khẩu lưu dạng PBKDF2-SHA256 hash, không lưu plain text)
-- ============================================================================
CREATE TABLE dbo.TaiKhoan (
    MaTK INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50) NOT NULL CONSTRAINT UQ_TaiKhoan_TenDangNhap UNIQUE,
    MatKhauHash VARCHAR(256) NOT NULL,
    VaiTro NVARCHAR(30) NOT NULL CONSTRAINT CK_TaiKhoan_VaiTro CHECK (VaiTro IN (N'Admin', N'NhanVien')),
    MaNV INT NOT NULL CONSTRAINT UQ_TaiKhoan_MaNV UNIQUE,
    TrangThai BIT NOT NULL CONSTRAINT DF_TaiKhoan_TrangThai DEFAULT 1,
    LanDangNhapCuoi DATETIME2 NULL,
    NgayTao DATETIME2 NOT NULL CONSTRAINT DF_TaiKhoan_NgayTao DEFAULT GETDATE(),
    CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV)
);
GO

-- ============================================================================
-- 3. BẢNG KHÁCH HÀNG
-- ============================================================================
CREATE TABLE dbo.KhachHang (
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15) NOT NULL,
    Email VARCHAR(100) NULL,
    DiaChi NVARCHAR(255) NULL,
    CCCD VARCHAR(20) NULL,
    GhiChu NVARCHAR(255) NULL,
    NgayTao DATETIME2 NOT NULL CONSTRAINT DF_KhachHang_NgayTao DEFAULT GETDATE()
);
GO

CREATE INDEX IX_KhachHang_HoTen ON dbo.KhachHang(HoTen);
CREATE INDEX IX_KhachHang_SDT ON dbo.KhachHang(SoDienThoai);
GO

-- ============================================================================
-- 4. BẢNG LOẠI PHÒNG
-- ============================================================================
CREATE TABLE dbo.LoaiPhong (
    MaLoai INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL CONSTRAINT UQ_LoaiPhong_TenLoai UNIQUE,
    GiaTheoNgay DECIMAL(18,0) NOT NULL CONSTRAINT CK_LoaiPhong_GiaNgay CHECK (GiaTheoNgay >= 0),
    GiaTheoGio DECIMAL(18,0) NOT NULL CONSTRAINT CK_LoaiPhong_GiaGio CHECK (GiaTheoGio >= 0),
    SucChuaToiDa INT NOT NULL CONSTRAINT CK_LoaiPhong_SucChua CHECK (SucChuaToiDa > 0),
    TienNghi NVARCHAR(500) NULL,
    MoTa NVARCHAR(500) NULL
);
GO

-- ============================================================================
-- 5. BẢNG PHÒNG
-- ============================================================================
CREATE TABLE dbo.Phong (
    MaPhong INT IDENTITY(1,1) PRIMARY KEY,
    SoPhong VARCHAR(20) NOT NULL CONSTRAINT UQ_Phong_SoPhong UNIQUE,
    TenPhong NVARCHAR(100) NOT NULL,
    MaLoai INT NOT NULL,
    Tang INT NOT NULL CONSTRAINT DF_Phong_Tang DEFAULT 1,
    GiaPhong DECIMAL(18,0) NOT NULL CONSTRAINT CK_Phong_GiaPhong CHECK (GiaPhong >= 0),
    SoKhachToiDa INT NOT NULL CONSTRAINT CK_Phong_SoKhach CHECK (SoKhachToiDa > 0),
    TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_Phong_TrangThai DEFAULT N'Trống'
        CONSTRAINT CK_Phong_TrangThai CHECK (TrangThai IN (N'Trống', N'Đang sử dụng', N'Đã đặt trước', N'Đang dọn dẹp', N'Bảo trì')),
    GhiChu NVARCHAR(255) NULL,
    CONSTRAINT FK_Phong_LoaiPhong FOREIGN KEY (MaLoai) REFERENCES dbo.LoaiPhong(MaLoai)
);
GO

-- ============================================================================
-- 6. BẢNG ĐẶT PHÒNG
-- ============================================================================
CREATE TABLE dbo.DatPhong (
    MaDatPhong INT IDENTITY(1,1) PRIMARY KEY,
    MaPhieu VARCHAR(25) NOT NULL CONSTRAINT UQ_DatPhong_MaPhieu UNIQUE,
    MaKH INT NOT NULL,
    MaNV INT NOT NULL,
    NgayDat DATETIME2 NOT NULL CONSTRAINT DF_DatPhong_NgayDat DEFAULT GETDATE(),
    NgayNhanDuKien DATETIME2 NOT NULL,
    NgayTraDuKien DATETIME2 NOT NULL,
    HinhThucThue NVARCHAR(20) NOT NULL CONSTRAINT DF_DatPhong_HinhThuc DEFAULT N'Theo ngày'
        CONSTRAINT CK_DatPhong_HinhThuc CHECK (HinhThucThue IN (N'Theo ngày', N'Theo giờ')),
    SoKhach INT NOT NULL CONSTRAINT DF_DatPhong_SoKhach DEFAULT 1 CONSTRAINT CK_DatPhong_SoKhach CHECK (SoKhach > 0),
    TienCoc DECIMAL(18,0) NOT NULL CONSTRAINT DF_DatPhong_TienCoc DEFAULT 0 CONSTRAINT CK_DatPhong_TienCoc CHECK (TienCoc >= 0),
    TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_DatPhong_TrangThai DEFAULT N'Đã đặt'
        CONSTRAINT CK_DatPhong_TrangThai CHECK (TrangThai IN (N'Đã đặt', N'Đã nhận phòng', N'Đã trả phòng', N'Đã hủy')),
    GhiChu NVARCHAR(500) NULL,
    CONSTRAINT CK_DatPhong_ThoiGian CHECK (NgayTraDuKien > NgayNhanDuKien),
    CONSTRAINT FK_DatPhong_KhachHang FOREIGN KEY (MaKH) REFERENCES dbo.KhachHang(MaKH),
    CONSTRAINT FK_DatPhong_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV)
);
GO

CREATE INDEX IX_DatPhong_TrangThai ON dbo.DatPhong(TrangThai);
CREATE INDEX IX_DatPhong_NgayNhan ON dbo.DatPhong(NgayNhanDuKien, NgayTraDuKien);
GO

-- ============================================================================
-- 7. BẢNG CHI TIẾT ĐẶT PHÒNG
-- ============================================================================
CREATE TABLE dbo.ChiTietDatPhong (
    MaCTDP INT IDENTITY(1,1) PRIMARY KEY,
    MaDatPhong INT NOT NULL,
    MaPhong INT NOT NULL,
    DonGiaApDung DECIMAL(18,0) NOT NULL CONSTRAINT CK_CTDP_DonGia CHECK (DonGiaApDung >= 0),
    NgayNhanThucTe DATETIME2 NULL,
    NgayTraThucTe DATETIME2 NULL,
    TrangThaiChiTiet NVARCHAR(30) NOT NULL CONSTRAINT DF_CTDP_TrangThai DEFAULT N'Chờ nhận phòng'
        CONSTRAINT CK_CTDP_TrangThai CHECK (TrangThaiChiTiet IN (N'Chờ nhận phòng', N'Đang ở', N'Đã trả phòng', N'Đã hủy')),
    GhiChu NVARCHAR(255) NULL,
    CONSTRAINT UQ_CTDP_DatPhong_Phong UNIQUE (MaDatPhong, MaPhong),
    CONSTRAINT FK_CTDP_DatPhong FOREIGN KEY (MaDatPhong) REFERENCES dbo.DatPhong(MaDatPhong) ON DELETE CASCADE,
    CONSTRAINT FK_CTDP_Phong FOREIGN KEY (MaPhong) REFERENCES dbo.Phong(MaPhong)
);
GO

-- ============================================================================
-- 8. BẢNG DỊCH VỤ
-- ============================================================================
CREATE TABLE dbo.DichVu (
    MaDV INT IDENTITY(1,1) PRIMARY KEY,
    TenDV NVARCHAR(100) NOT NULL CONSTRAINT UQ_DichVu_TenDV UNIQUE,
    LoaiDV NVARCHAR(50) NOT NULL CONSTRAINT DF_DichVu_LoaiDV DEFAULT N'Đồ uống',
    DonViTinh NVARCHAR(30) NOT NULL CONSTRAINT DF_DichVu_DVT DEFAULT N'Lần',
    DonGia DECIMAL(18,0) NOT NULL CONSTRAINT CK_DichVu_DonGia CHECK (DonGia >= 0),
    TrangThai BIT NOT NULL CONSTRAINT DF_DichVu_TrangThai DEFAULT 1,
    MoTa NVARCHAR(255) NULL
);
GO

-- ============================================================================
-- 9. BẢNG SỬ DỤNG DỊCH VỤ
-- ============================================================================
CREATE TABLE dbo.SuDungDichVu (
    MaSDDV INT IDENTITY(1,1) PRIMARY KEY,
    MaDatPhong INT NOT NULL,
    MaPhong INT NULL,
    MaDV INT NOT NULL,
    SoLuong INT NOT NULL CONSTRAINT CK_SDDV_SoLuong CHECK (SoLuong > 0),
    DonGia DECIMAL(18,0) NOT NULL CONSTRAINT CK_SDDV_DonGia CHECK (DonGia >= 0),
    ThanhTien AS (CAST(SoLuong AS DECIMAL(18,0)) * DonGia) PERSISTED,
    ThoiGianSuDung DATETIME2 NOT NULL CONSTRAINT DF_SDDV_ThoiGian DEFAULT GETDATE(),
    MaNV INT NULL,
    GhiChu NVARCHAR(255) NULL,
    CONSTRAINT FK_SDDV_DatPhong FOREIGN KEY (MaDatPhong) REFERENCES dbo.DatPhong(MaDatPhong) ON DELETE CASCADE,
    CONSTRAINT FK_SDDV_Phong FOREIGN KEY (MaPhong) REFERENCES dbo.Phong(MaPhong),
    CONSTRAINT FK_SDDV_DichVu FOREIGN KEY (MaDV) REFERENCES dbo.DichVu(MaDV),
    CONSTRAINT FK_SDDV_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV)
);
GO

-- ============================================================================
-- 10. BẢNG HÓA ĐƠN
-- ============================================================================
CREATE TABLE dbo.HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    SoHoaDon VARCHAR(25) NOT NULL CONSTRAINT UQ_HoaDon_SoHD UNIQUE,
    MaDatPhong INT NOT NULL CONSTRAINT UQ_HoaDon_MaDatPhong UNIQUE,
    MaKH INT NOT NULL,
    MaNV INT NOT NULL,
    NgayLap DATETIME2 NOT NULL CONSTRAINT DF_HoaDon_NgayLap DEFAULT GETDATE(),
    TongTienPhong DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_TienPhong DEFAULT 0,
    TongTienDichVu DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_TienDV DEFAULT 0,
    PhuPhi DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_PhuPhi DEFAULT 0,
    GiamGia DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_GiamGia DEFAULT 0,
    TienCocTru DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_TienCocTru DEFAULT 0,
    TongThanhToan DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_TongTT DEFAULT 0,
    TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_HoaDon_TrangThai DEFAULT N'Chưa thanh toán'
        CONSTRAINT CK_HoaDon_TrangThai CHECK (TrangThai IN (N'Chưa thanh toán', N'Đã thanh toán', N'Thanh toán một phần', N'Đã hủy')),
    GhiChu NVARCHAR(500) NULL,
    CONSTRAINT FK_HoaDon_DatPhong FOREIGN KEY (MaDatPhong) REFERENCES dbo.DatPhong(MaDatPhong),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKH) REFERENCES dbo.KhachHang(MaKH),
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV)
);
GO

-- ============================================================================
-- 11. BẢNG CHI TIẾT HÓA ĐƠN
-- ============================================================================
CREATE TABLE dbo.ChiTietHoaDon (
    MaCTHD INT IDENTITY(1,1) PRIMARY KEY,
    MaHD INT NOT NULL,
    LoaiKhoan NVARCHAR(30) NOT NULL,
    NoiDung NVARCHAR(200) NOT NULL,
    SoLuong DECIMAL(10,2) NOT NULL CONSTRAINT DF_CTHD_SoLuong DEFAULT 1,
    DonGia DECIMAL(18,0) NOT NULL CONSTRAINT DF_CTHD_DonGia DEFAULT 0,
    ThanhTien DECIMAL(18,0) NOT NULL CONSTRAINT DF_CTHD_ThanhTien DEFAULT 0,
    CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHD) REFERENCES dbo.HoaDon(MaHD) ON DELETE CASCADE
);
GO

-- ============================================================================
-- 12. BẢNG THANH TOÁN
-- ============================================================================
CREATE TABLE dbo.ThanhToan (
    MaTT INT IDENTITY(1,1) PRIMARY KEY,
    MaHD INT NOT NULL,
    NgayThanhToan DATETIME2 NOT NULL CONSTRAINT DF_ThanhToan_Ngay DEFAULT GETDATE(),
    SoTien DECIMAL(18,0) NOT NULL CONSTRAINT CK_ThanhToan_SoTien CHECK (SoTien > 0),
    PhuongThuc NVARCHAR(30) NOT NULL
        CONSTRAINT CK_ThanhToan_PhuongThuc CHECK (PhuongThuc IN (N'Tiền mặt', N'Chuyển khoản', N'Thẻ', N'Ví điện tử')),
    MaGiaoDich VARCHAR(100) NULL,
    MaNV INT NOT NULL,
    GhiChu NVARCHAR(255) NULL,
    CONSTRAINT FK_ThanhToan_HoaDon FOREIGN KEY (MaHD) REFERENCES dbo.HoaDon(MaHD),
    CONSTRAINT FK_ThanhToan_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV)
);
GO

-- ============================================================================
-- DỮ LIỆU MẪU KIỂM THỬ
-- ============================================================================

-- 1. Nhân viên
INSERT INTO dbo.NhanVien (HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, CCCD, ChucVu, TrangThai)
VALUES
(N'Nguyễn Thanh Huy', N'Nam', '2004-05-15', '0901234567', 'huy.admin@homestay.vn', N'TP. Hồ Chí Minh', '079204001234', N'Quản trị viên', 1),
(N'Trần Minh Anh', N'Nữ', '2001-08-20', '0912345678', 'minhanh.letan@homestay.vn', N'TP. Đà Lạt', '068301005678', N'Lễ tân', 1),
(N'Lê Hoàng Phúc', N'Nam', '1999-11-02', '0923456789', 'phuc.le@homestay.vn', N'TP. Đà Lạt', '068099004321', N'Nhân viên phục vụ', 1);
GO

-- 2. Tài khoản (admin / Admin@123, nhanvien / Nv@12345)
INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhauHash, VaiTro, MaNV, TrangThai)
VALUES
('admin', 'PBKDF2$100000$Qy05knjx+Pp/iJ5Pal6U1Q==$5k0WpFrFq+rfEchou/SOHtizXPkzjafhKdyuTepq/24=', N'Admin', 1, 1),
('nhanvien', 'PBKDF2$100000$B/fleCR/pAjIYUsTA8kyMA==$XzDwF1z6+9uU7E/s/4OgaR2PYxWWDYog8+nwtsxV3L8=', N'NhanVien', 2, 1);
GO

-- 3. Loại phòng
INSERT INTO dbo.LoaiPhong (TenLoai, GiaTheoNgay, GiaTheoGio, SucChuaToiDa, TienNghi, MoTa)
VALUES
(N'Standard Đơn', 450000, 120000, 2, N'Wi-Fi, Điều hòa, TV, Nước nóng, Ấm siêu tốc', N'Phòng tiêu chuẩn ấm cúng cho 1-2 khách'),
(N'Deluxe Đôi View Vườn', 680000, 180000, 3, N'Wi-Fi, Điều hòa, Smart TV, Ban công, Tủ lạnh mini, Bàn làm việc', N'Phòng rộng rãi hướng vườn thông thoáng'),
(N'Family Suite', 1100000, 280000, 5, N'2 Giường lớn, Sofa, Bếp mini, Smart TV, Bồn tắm, Ban công rộng', N'Phòng gia đình tiện nghi cho nhóm 4-5 người'),
(N'Bungalow Gỗ', 1350000, 350000, 4, N'Nhà gỗ tách biệt, Sân hiên BBQ, Bồn tắm gỗ, Smart TV, Loa Bluetooth', N'Không gian riêng tư đậm chất homestay nghỉ dưỡng');
GO

-- 4. Phòng
INSERT INTO dbo.Phong (SoPhong, TenPhong, MaLoai, Tang, GiaPhong, SoKhachToiDa, TrangThai, GhiChu)
VALUES
('P101', N'Phòng Hoa Cúc', 1, 1, 450000, 2, N'Đang sử dụng', N'Gần sảnh chính'),
('P102', N'Phòng Hoa Hồng', 1, 1, 450000, 2, N'Trống', N'Yên tĩnh'),
('P103', N'Phòng Oải Hương', 2, 1, 680000, 3, N'Đã đặt trước', N'Hướng vườn trước'),
('P201', N'Phòng Thông Xanh', 2, 2, 680000, 3, N'Đang sử dụng', N'View đồi thông'),
('P202', N'Phòng Bình Minh', 2, 2, 700000, 3, N'Đang dọn dẹp', N'Khách vừa trả phòng'),
('P203', N'Phòng Gia Đình 01', 3, 2, 1100000, 5, N'Trống', N'2 giường đôi lớn'),
('P301', N'Phòng Gia Đình 02', 3, 3, 1150000, 5, N'Bảo trì', N'Đang kiểm tra điều hòa'),
('BG01', N'Bungalow Mây Trắng', 4, 1, 1350000, 4, N'Trống', N'Khu vườn sau');
GO

-- 5. Khách hàng
INSERT INTO dbo.KhachHang (HoTen, SoDienThoai, Email, DiaChi, CCCD, GhiChu)
VALUES
(N'Phạm Gia Bảo', '0909111222', 'giabao.pham@gmail.com', N'Quận 3, TP.HCM', '079095001122', N'Khách thân thiết'),
(N'Võ Ngọc Hân', '0938222333', 'ngochan.vo@gmail.com', N'Biên Hòa, Đồng Nai', '075198002233', N'Thích phòng tầng cao'),
(N'Đặng Quốc Tuấn', '0977333444', 'quoctuan.dang@gmail.com', N'Nha Trang, Khánh Hòa', '056092003344', NULL),
(N'Nguyễn Thùy Linh', '0988444555', 'thuylinh.nguyen@gmail.com', N'Cầu Giấy, Hà Nội', '001197004455', N'Đi công tác'),
(N'Huỳnh Văn Kiệt', '0915555666', 'kiet.huynh@gmail.com', N'Cần Thơ', '092096005566', NULL);
GO

-- 6. Dịch vụ
INSERT INTO dbo.DichVu (TenDV, LoaiDV, DonViTinh, DonGia, TrangThai, MoTa)
VALUES
(N'Nước suối Aquafina 500ml', N'Đồ uống', N'Chai', 15000, 1, N'Nước suối ướp lạnh'),
(N'Cà phê sữa đá', N'Đồ uống', N'Ly', 35000, 1, N'Cà phê rang xay nguyên chất'),
(N'Trà đào cam sả', N'Đồ uống', N'Ly', 40000, 1, N'Thức uống giải khát'),
(N'Bữa sáng đặc biệt', N'Đồ ăn', N'Phần', 65000, 1, N'Phở bò / Bánh mì ốp la + trái cây'),
(N'Combo BBQ tối (2 người)', N'Đồ ăn', N'Set', 320000, 1, N'Thịt nướng, hải sản, rau củ và bếp than'),
(N'Giặt ủi quần áo', N'Giặt ủi', N'Kg', 40000, 1, N'Giặt sấy thơm sạch trong ngày'),
(N'Thuê xe máy tay ga', N'Thuê xe', N'Ngày', 150000, 1, N'Bao gồm 2 mũ bảo hiểm');
GO

-- 7. Đặt phòng & Chi tiết đặt phòng mẫu
DECLARE @Today DATETIME2 = CAST(CAST(GETDATE() AS DATE) AS DATETIME2);

-- Phiếu 1: Đang ở tại P101
INSERT INTO dbo.DatPhong (MaPhieu, MaKH, MaNV, NgayDat, NgayNhanDuKien, NgayTraDuKien, HinhThucThue, SoKhach, TienCoc, TrangThai, GhiChu)
VALUES ('DP20260001', 1, 2, DATEADD(DAY, -1, @Today), DATEADD(HOUR, 14, DATEADD(DAY, -1, @Today)), DATEADD(HOUR, 12, DATEADD(DAY, 1, @Today)), N'Theo ngày', 2, 200000, N'Đã nhận phòng', N'Khách đã nhận phòng hôm qua');
DECLARE @DP1 INT = SCOPE_IDENTITY();
INSERT INTO dbo.ChiTietDatPhong (MaDatPhong, MaPhong, DonGiaApDung, NgayNhanThucTe, TrangThaiChiTiet)
VALUES (@DP1, 1, 450000, DATEADD(HOUR, 14, DATEADD(DAY, -1, @Today)), N'Đang ở');

-- Phiếu 2: Đang ở tại P201
INSERT INTO dbo.DatPhong (MaPhieu, MaKH, MaNV, NgayDat, NgayNhanDuKien, NgayTraDuKien, HinhThucThue, SoKhach, TienCoc, TrangThai, GhiChu)
VALUES ('DP20260002', 2, 2, @Today, DATEADD(HOUR, 10, @Today), DATEADD(HOUR, 12, DATEADD(DAY, 2, @Today)), N'Theo ngày', 2, 300000, N'Đã nhận phòng', N'Yêu cầu thêm gối');
DECLARE @DP2 INT = SCOPE_IDENTITY();
INSERT INTO dbo.ChiTietDatPhong (MaDatPhong, MaPhong, DonGiaApDung, NgayNhanThucTe, TrangThaiChiTiet)
VALUES (@DP2, 4, 680000, DATEADD(HOUR, 10, @Today), N'Đang ở');

-- Phiếu 3: Đã đặt trước cho P103
INSERT INTO dbo.DatPhong (MaPhieu, MaKH, MaNV, NgayDat, NgayNhanDuKien, NgayTraDuKien, HinhThucThue, SoKhach, TienCoc, TrangThai, GhiChu)
VALUES ('DP20260003', 3, 1, @Today, DATEADD(HOUR, 14, DATEADD(DAY, 1, @Today)), DATEADD(HOUR, 12, DATEADD(DAY, 3, @Today)), N'Theo ngày', 3, 500000, N'Đã đặt', N'Khách hẹn 14h nhận phòng');
DECLARE @DP3 INT = SCOPE_IDENTITY();
INSERT INTO dbo.ChiTietDatPhong (MaDatPhong, MaPhong, DonGiaApDung, TrangThaiChiTiet)
VALUES (@DP3, 3, 680000, N'Chờ nhận phòng');

-- Phiếu 4: Đã hoàn tất & thanh toán hôm nay (để Dashboard có doanh thu hôm nay)
INSERT INTO dbo.DatPhong (MaPhieu, MaKH, MaNV, NgayDat, NgayNhanDuKien, NgayTraDuKien, HinhThucThue, SoKhach, TienCoc, TrangThai, GhiChu)
VALUES ('DP20260004', 4, 2, DATEADD(DAY, -2, @Today), DATEADD(HOUR, 14, DATEADD(DAY, -1, @Today)), DATEADD(HOUR, 9, @Today), N'Theo ngày', 2, 0, N'Đã trả phòng', N'Đã hoàn tất');
DECLARE @DP4 INT = SCOPE_IDENTITY();
INSERT INTO dbo.ChiTietDatPhong (MaDatPhong, MaPhong, DonGiaApDung, NgayNhanThucTe, NgayTraThucTe, TrangThaiChiTiet)
VALUES (@DP4, 5, 700000, DATEADD(HOUR, 14, DATEADD(DAY, -1, @Today)), DATEADD(HOUR, 9, @Today), N'Đã trả phòng');

-- Phiếu 5: Đã hoàn tất 3 ngày trước (cho biểu đồ thống kê nhiều ngày)
INSERT INTO dbo.DatPhong (MaPhieu, MaKH, MaNV, NgayDat, NgayNhanDuKien, NgayTraDuKien, HinhThucThue, SoKhach, TienCoc, TrangThai, GhiChu)
VALUES ('DP20260005', 5, 1, DATEADD(DAY, -5, @Today), DATEADD(HOUR, 14, DATEADD(DAY, -4, @Today)), DATEADD(HOUR, 12, DATEADD(DAY, -2, @Today)), N'Theo ngày', 4, 500000, N'Đã trả phòng', N'Nhóm khách gia đình');
DECLARE @DP5 INT = SCOPE_IDENTITY();
INSERT INTO dbo.ChiTietDatPhong (MaDatPhong, MaPhong, DonGiaApDung, NgayNhanThucTe, NgayTraThucTe, TrangThaiChiTiet)
VALUES (@DP5, 8, 1350000, DATEADD(HOUR, 14, DATEADD(DAY, -4, @Today)), DATEADD(HOUR, 12, DATEADD(DAY, -2, @Today)), N'Đã trả phòng');

-- 8. Sử dụng dịch vụ mẫu
INSERT INTO dbo.SuDungDichVu (MaDatPhong, MaPhong, MaDV, SoLuong, DonGia, ThoiGianSuDung, MaNV, GhiChu)
VALUES
(@DP1, 1, 1, 2, 15000, DATEADD(HOUR, 15, DATEADD(DAY, -1, @Today)), 2, NULL),
(@DP1, 1, 7, 1, 150000, DATEADD(HOUR, 8, @Today), 2, N'Thuê 1 ngày đi tham quan'),
(@DP2, 4, 2, 2, 35000, DATEADD(HOUR, 11, @Today), 2, NULL),
(@DP4, 5, 4, 2, 65000, DATEADD(HOUR, 7, @Today), 2, N'Ăn sáng trước khi trả phòng'),
(@DP5, 8, 5, 1, 320000, DATEADD(HOUR, 19, DATEADD(DAY, -3, @Today)), 1, N'BBQ sân vườn');

-- 9. Hóa đơn, chi tiết hóa đơn & thanh toán mẫu
-- Hóa đơn hôm nay (DP4): 700,000 + 130,000 = 830,000
INSERT INTO dbo.HoaDon (SoHoaDon, MaDatPhong, MaKH, MaNV, NgayLap, TongTienPhong, TongTienDichVu, PhuPhi, GiamGia, TienCocTru, TongThanhToan, TrangThai, GhiChu)
VALUES ('HD20260001', @DP4, 4, 2, DATEADD(HOUR, 9, @Today), 700000, 130000, 0, 0, 0, 830000, N'Đã thanh toán', N'Thanh toán đủ khi trả phòng');
DECLARE @HD1 INT = SCOPE_IDENTITY();

INSERT INTO dbo.ChiTietHoaDon (MaHD, LoaiKhoan, NoiDung, SoLuong, DonGia, ThanhTien)
VALUES
(@HD1, N'Tiền phòng', N'P202 - Phòng Bình Minh (1 ngày)', 1, 700000, 700000),
(@HD1, N'Dịch vụ', N'Bữa sáng đặc biệt', 2, 65000, 130000);

INSERT INTO dbo.ThanhToan (MaHD, NgayThanhToan, SoTien, PhuongThuc, MaGiaoDich, MaNV, GhiChu)
VALUES (@HD1, DATEADD(HOUR, 9, @Today), 830000, N'Chuyển khoản', 'VCB20260001', 2, N'Khách chuyển khoản QR');

-- Hóa đơn 2 ngày trước (DP5): 2,700,000 + 320,000 - 100,000 giảm giá - 500,000 cọc = 2,420,000 (Tổng doanh thu trước trừ cọc: 2,920,000)
INSERT INTO dbo.HoaDon (SoHoaDon, MaDatPhong, MaKH, MaNV, NgayLap, TongTienPhong, TongTienDichVu, PhuPhi, GiamGia, TienCocTru, TongThanhToan, TrangThai, GhiChu)
VALUES ('HD20260002', @DP5, 5, 1, DATEADD(HOUR, 12, DATEADD(DAY, -2, @Today)), 2700000, 320000, 0, 100000, 500000, 2420000, N'Đã thanh toán', N'Đã trừ tiền cọc 500k');
DECLARE @HD2 INT = SCOPE_IDENTITY();

INSERT INTO dbo.ChiTietHoaDon (MaHD, LoaiKhoan, NoiDung, SoLuong, DonGia, ThanhTien)
VALUES
(@HD2, N'Tiền phòng', N'BG01 - Bungalow Mây Trắng (2 ngày)', 2, 1350000, 2700000),
(@HD2, N'Dịch vụ', N'Combo BBQ tối (2 người)', 1, 320000, 320000),
(@HD2, N'Giảm giá', N'Ưu đãi khách đặt sớm', 1, -100000, -100000);

INSERT INTO dbo.ThanhToan (MaHD, NgayThanhToan, SoTien, PhuongThuc, MaGiaoDich, MaNV, GhiChu)
VALUES (@HD2, DATEADD(HOUR, 12, DATEADD(DAY, -2, @Today)), 2420000, N'Tiền mặt', NULL, 1, N'Thu tiền mặt tại quầy');
GO

PRINT N'Khởi tạo cơ sở dữ liệu QuanLyHomeStay thành công!';
GO
