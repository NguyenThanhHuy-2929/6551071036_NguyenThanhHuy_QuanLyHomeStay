# Phân tích Yêu cầu & Thiết kế Hệ thống – QuanLyHomeStay

## 1. Giai đoạn 1: Phân tích yêu cầu & Thiết kế chức năng

### 1.1. Tác nhân sử dụng hệ thống (Actors)
- **Quản trị viên (Admin):** Toàn quyền sử dụng hệ thống, bao gồm quản lý nhân viên, tài khoản, phân quyền, cấu hình loại phòng/phòng/dịch vụ, theo dõi doanh thu và thực hiện nghiệp vụ lễ tân.
- **Nhân viên lễ tân (NhanVien):** Thực hiện nghiệp vụ hằng ngày: xem dashboard, quản lý khách hàng, đặt phòng, nhận/trả phòng, ghi nhận dịch vụ, lập hóa đơn & thu tiền, đổi mật khẩu cá nhân. (Bị giới hạn quyền quản lý tài khoản nhân viên).

### 1.2. Luồng nghiệp vụ cốt lõi
1. **Đặt phòng (`DatPhong` + `ChiTietDatPhong`):**
   - Kiểm tra khoảng thời gian `[NgayNhanDuKien, NgayTraDuKien]` của phòng được chọn không giao với các phiếu ở trạng thái `Đã đặt` hoặc `Đã nhận phòng`, đồng thời phòng không ở trạng thái `Bảo trì`.
   - Nếu là đặt phòng nhận ngay (walk-in) có thể chuyển tiếp sang bước nhận phòng.
2. **Nhận phòng (Check-in):**
   - Cập nhật `DatPhong.TrangThai = 'Đã nhận phòng'`, `ChiTietDatPhong.NgayNhanThucTe = GETDATE()`, `ChiTietDatPhong.TrangThaiChiTiet = 'Đang ở'`, và `Phong.TrangThai = 'Đang sử dụng'`.
3. **Sử dụng dịch vụ (`SuDungDichVu`):**
   - Khi phòng đang ở (`Đã nhận phòng`), nhân viên chọn dịch vụ và số lượng. Hệ thống lưu đơn giá tại thời điểm sử dụng để tránh ảnh hưởng khi giá dịch vụ thay đổi sau này.
4. **Trả phòng & Thanh toán (Check-out & Invoice):**
   - Ghi nhận `NgayTraThucTe`.
   - Tính tiền phòng:
     - **Theo giờ:** Làm tròn tối thiểu 1 giờ (`Ceiling(Tổng phút / 60.0)`), nhân với `DonGiaApDung` (hoặc `GiaTheoGio`).
     - **Theo ngày:** Làm tròn tối thiểu 1 ngày (`Ceiling(Tổng giờ / 24.0)` hoặc theo số đêm lưu trú), nhân với `DonGiaApDung`.
   - Tính tổng tiền dịch vụ từ bảng `SuDungDichVu`.
   - Tạo `HoaDon` + `ChiTietHoaDon`, áp dụng `PhuPhi`, `GiamGia`, trừ `TienCoc`.
   - Ghi nhận `ThanhToan` (Tiền mặt / Chuyển khoản / Thẻ / Ví điện tử), cập nhật trạng thái `HoaDon`, `DatPhong = 'Đã trả phòng'`, và chuyển trạng thái phòng sang `Đang dọn dẹp` (hoặc `Trống` theo tùy chọn lễ tân).

---

## 2. Giai đoạn 2: Thiết kế Cơ sở dữ liệu SQL Server

### 2.1. Danh sách 12 bảng và mối quan hệ
1. `NhanVien (MaNV PK, HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, CCCD, ChucVu, TrangThai, NgayTao)`
2. `TaiKhoan (MaTK PK, TenDangNhap UQ, MatKhauHash, VaiTro, MaNV FK->NhanVien UQ, TrangThai, LanDangNhapCuoi, NgayTao)`
3. `KhachHang (MaKH PK, HoTen, SoDienThoai, Email, DiaChi, CCCD, GhiChu, NgayTao)`
4. `LoaiPhong (MaLoai PK, TenLoai UQ, GiaTheoNgay, GiaTheoGio, SucChuaToiDa, TienNghi, MoTa)`
5. `Phong (MaPhong PK, SoPhong UQ, TenPhong, MaLoai FK->LoaiPhong, Tang, GiaPhong, SoKhachToiDa, TrangThai, GhiChu)`
6. `DatPhong (MaDatPhong PK, MaPhieu UQ, MaKH FK->KhachHang, MaNV FK->NhanVien, NgayDat, NgayNhanDuKien, NgayTraDuKien, HinhThucThue, SoKhach, TienCoc, TrangThai, GhiChu)`
7. `ChiTietDatPhong (MaCTDP PK, MaDatPhong FK->DatPhong, MaPhong FK->Phong, DonGiaApDung, NgayNhanThucTe, NgayTraThucTe, TrangThaiChiTiet, GhiChu)`
8. `DichVu (MaDV PK, TenDV UQ, LoaiDV, DonViTinh, DonGia, TrangThai, MoTa)`
9. `SuDungDichVu (MaSDDV PK, MaDatPhong FK->DatPhong, MaPhong FK->Phong, MaDV FK->DichVu, SoLuong, DonGia, ThanhTien COMPUTED, ThoiGianSuDung, MaNV FK->NhanVien, GhiChu)`
10. `HoaDon (MaHD PK, SoHoaDon UQ, MaDatPhong FK->DatPhong UQ, MaKH FK->KhachHang, MaNV FK->NhanVien, NgayLap, TongTienPhong, TongTienDichVu, PhuPhi, GiamGia, TienCocTru, TongThanhToan, TrangThai, GhiChu)`
11. `ChiTietHoaDon (MaCTHD PK, MaHD FK->HoaDon, LoaiKhoan, NoiDung, SoLuong, DonGia, ThanhTien)`
12. `ThanhToan (MaTT PK, MaHD FK->HoaDon, NgayThanhToan, SoTien, PhuongThuc, MaGiaoDich, MaNV FK->NhanVien, GhiChu)`

### 2.2. Sơ đồ quan hệ (ERD)
```mermaid
erDiagram
    NhanVien ||--o| TaiKhoan : "co"
    NhanVien ||--o{ DatPhong : "tiep nhan"
    NhanVien ||--o{ HoaDon : "lap"
    NhanVien ||--o{ ThanhToan : "thu tien"
    KhachHang ||--o{ DatPhong : "dat"
    KhachHang ||--o{ HoaDon : "thanh toan"
    LoaiPhong ||--o{ Phong : "phan loai"
    DatPhong ||--|{ ChiTietDatPhong : "gom"
    Phong ||--o{ ChiTietDatPhong : "duoc dat"
    DatPhong ||--o{ SuDungDichVu : "su dung"
    DichVu ||--o{ SuDungDichVu : "duoc chon"
    DatPhong ||--o| HoaDon : "xuat"
    HoaDon ||--|{ ChiTietHoaDon : "chi tiet"
    HoaDon ||--o{ ThanhToan : "lich su"
```

---

## 3. Giai đoạn 3: Kiến trúc Solution 3 tầng

- **QuanLyHomeStay.DTO:** Chứa các entity class tương ứng 12 bảng và các DTO phụ trợ (`DashboardSummaryDto`, `RevenueStatDto`, `TopRoomStatDto`, `TopServiceStatDto`, `RoomStatusStatDto`, `BookingViewDto`, `InvoiceDetailViewDto`).
- **QuanLyHomeStay.DAL:** Chứa `DbHelper` quản lý kết nối `SqlConnection` với `Microsoft.Data.SqlClient`, hỗ trợ parameterized queries, transaction, và các lớp `*DAL` tương ứng từng nghiệp vụ.
- **QuanLyHomeStay.BLL:** Chứa `PasswordHasher` (PBKDF2-SHA256), `SessionContext`, kiểm tra hợp lệ dữ liệu đầu vào, xử lý logic tính tiền, kiểm tra trùng phòng, phân quyền và bọc lỗi thân thiện.
- **QuanLyHomeStay (GUI):** Chứa `FrmLogin`, `FrmMain` (Sidebar + Header + Content Panel), `FrmDoiMatKhau`, các UserControl chức năng (`UcDashboard`, `UcPhong`, `UcLoaiPhong`, `UcKhachHang`, `UcDatPhong`, `UcNhanTraPhong`, `UcDichVu`, `UcHoaDon`, `UcThongKe`, `UcTaiKhoan`) và các Form dialog chi tiết (`FrmPhongEdit`, `FrmLoaiPhongEdit`, `FrmKhachHangEdit`, `FrmDatPhongCreate`, `FrmThanhToan`, `FrmInHoaDon`, `FrmNhanVienTaiKhoanEdit`, v.v.).
