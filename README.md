# QuanLyHomeStay

Ứng dụng Desktop **Quản lý Khách sạn Mini / Homestay (QuanLyHomeStay)** được xây dựng trên nền tảng **Windows Forms (.NET 10)** kết hợp **SQL Server** theo mô hình kiến trúc **3 tầng (Presentation – Business Logic – Data Access)**.

## Thông tin sinh viên

- **Tên ứng dụng:** QuanLyHomeStay
- **Họ tên sinh viên:** Nguyễn Thanh Huy
- **MSSV:** 6551071036
- **Môn học / Đồ án:** Phát triển ứng dụng Desktop với C# & SQL Server

---

## Giới thiệu ngắn gọn

**QuanLyHomeStay** là phần mềm hỗ trợ chủ homestay và nhân viên lễ tân quản lý toàn diện các hoạt động kinh doanh lưu trú hằng ngày: từ theo dõi tình trạng phòng trực quan, đặt phòng trước, làm thủ tục nhận/trả phòng (theo ngày hoặc theo giờ), ghi nhận dịch vụ phát sinh, lập và in hóa đơn thanh toán cho đến thống kê doanh thu bằng biểu đồ trực quan.

## Mục tiêu của dự án

- Số hóa quy trình vận hành tại homestay / khách sạn mini, giảm thiểu sai sót khi tính tiền phòng và dịch vụ.
- Cung cấp giao diện WinForms hiện đại, trực quan, thao tác nhanh với bảng điều khiển (Dashboard) và sidebar điều hướng rõ ràng.
- Lưu trữ dữ liệu tập trung, toàn vẹn trên SQL Server với hệ thống ràng buộc khóa chính, khóa ngoại và mật khẩu được băm an toàn (PBKDF2-SHA256).
- Tổ chức mã nguồn chuẩn 3 tầng (GUI – BLL – DAL – DTO) giúp dễ bảo trì, kiểm thử và mở rộng tính năng về sau.

## Công nghệ sử dụng

- **Ngôn ngữ:** C# (.NET 10)
- **Giao diện người dùng:** Windows Forms (`net10.0-windows`)
- **Cơ sở dữ liệu:** Microsoft SQL Server / SQL Server LocalDB (`Microsoft.Data.SqlClient`)
- **Kiến trúc phần mềm:** 3-Layer Architecture (Presentation / GUI – BLL – DAL – DTO)
- **Bảo mật mật khẩu:** PBKDF2 với SHA-256 (`Rfc2898DeriveBytes.Pbkdf2`) và salt ngẫu nhiên cho từng tài khoản
- **IDE khuyến nghị:** Visual Studio 2026

## Danh sách các chức năng

1. **Đăng nhập & Phân quyền**
   - Đăng nhập, đăng xuất, đổi mật khẩu.
   - Phân quyền theo vai trò (`Admin` và `NhanVien`).
   - Quản lý nhân viên và tài khoản người dùng (thêm, sửa, khóa/mở khóa, đặt lại mật khẩu).
2. **Dashboard tổng quan**
   - Thống kê nhanh: Tổng số phòng, phòng đang sử dụng, phòng còn trống, doanh thu hôm nay.
   - Sơ đồ trạng thái phòng trực quan theo màu sắc và danh sách đặt phòng sắp tới.
3. **Quản lý loại phòng**
   - Thêm, sửa, xóa loại phòng; thiết lập giá theo ngày, giá theo giờ, sức chứa tối đa và mô tả tiện nghi.
4. **Quản lý phòng**
   - Thêm, sửa, xóa phòng; cập nhật 5 trạng thái (`Trống`, `Đang sử dụng`, `Đã đặt trước`, `Đang dọn dẹp`, `Bảo trì`).
   - Tìm kiếm và lọc phòng theo trạng thái, loại phòng.
5. **Quản lý khách hàng**
   - Lưu thông tin khách hàng (Họ tên, SĐT, Email, Địa chỉ, CCCD/CMND).
   - Tìm kiếm nhanh và xem lịch sử đặt phòng, sử dụng dịch vụ của từng khách hàng.
6. **Quản lý đặt phòng**
   - Tạo phiếu đặt phòng trước hoặc đặt trực tiếp, tự động kiểm tra trùng lịch / tình trạng phòng.
   - Hỗ trợ hủy đặt phòng và theo dõi trạng thái phiếu đặt.
7. **Nhận phòng & Trả phòng (Check-in / Check-out)**
   - Xác nhận nhận phòng và ghi nhận thời gian nhận thực tế.
   - Ghi nhận thời gian trả phòng thực tế, tự động tính tiền phòng theo bảng giá ngày/giờ và chuyển trạng thái phòng sang `Đang dọn dẹp` (hoặc `Trống`).
8. **Quản lý dịch vụ**
   - Quản lý danh mục dịch vụ (đồ uống, đồ ăn, giặt ủi, thuê xe...) và đơn giá.
   - Ghi nhận dịch vụ khách đã sử dụng theo từng phòng/phiếu đặt và tự động cộng tổng tiền dịch vụ.
9. **Hóa đơn & Thanh toán**
   - Tạo hóa đơn khi trả phòng gồm: tiền phòng, tiền dịch vụ, phụ phí, giảm giá, trừ tiền cọc.
   - Hỗ trợ ghi nhận thanh toán bằng tiền mặt, chuyển khoản, thẻ, ví điện tử; xem lịch sử thanh toán và in/xem trước hóa đơn.
10. **Thống kê & Báo cáo**
    - Thống kê doanh thu theo ngày, tháng, năm.
    - Thống kê số lượt khách, tỷ lệ trạng thái phòng, top phòng sử dụng nhiều nhất, top dịch vụ sử dụng nhiều nhất.
    - Biểu đồ cột doanh thu trực quan vẽ trực tiếp bằng GDI+ trên WinForms.

## Kiến trúc hệ thống

Solution `QuanLyHomeStay.slnx` được tổ chức thành 4 project theo mô hình 3 tầng:

```text
6551071036_NguyenThanhHuy_QuanLyHomeStay/
├── Database/
│   └── QuanLyHomeStay.sql             # Script tạo CSDL, 12 bảng, ràng buộc và dữ liệu mẫu
├── docs/
│   └── PhanTichVaThietKe.md           # Tài liệu phân tích yêu cầu & thiết kế hệ thống
├── QuanLyHomeStay/
│   ├── QuanLyHomeStay.slnx            # Solution file
│   ├── QuanLyHomeStay.DTO/            # Data Transfer Objects (Entities & ViewModels)
│   ├── QuanLyHomeStay.DAL/            # Data Access Layer (SqlConnection, Parameterized Queries)
│   ├── QuanLyHomeStay.BLL/            # Business Logic Layer (Validation, nghiệp vụ, bảo mật)
│   └── QuanLyHomeStay/                # Presentation Layer (WinForms GUI, UserControls, Reports)
└── README.md
```

**Luồng phụ thuộc giữa các tầng:**
`GUI (QuanLyHomeStay)` → `BLL (QuanLyHomeStay.BLL)` → `DAL (QuanLyHomeStay.DAL)` → `SQL Server`
Tất cả các tầng đều sử dụng chung các đối tượng dữ liệu từ `QuanLyHomeStay.DTO`.

## Hướng dẫn cài đặt và chạy dự án

1. **Khởi tạo cơ sở dữ liệu:**
   - Mở SQL Server Management Studio (SSMS) hoặc dùng `sqlcmd` chạy file [`Database/QuanLyHomeStay.sql`](Database/QuanLyHomeStay.sql).
   - Mặc định chuỗi kết nối trong `QuanLyHomeStay/appsettings.json` trỏ đến `(localdb)\MSSQLLocalDB` với database `QuanLyHomeStay`. Bạn có thể sửa `ConnectionStrings:DefaultConnection` phù hợp với SQL Server của máy bạn (ví dụ `.\SQLEXPRESS` hoặc `localhost`).
2. **Build và chạy ứng dụng:**
   - Mở `QuanLyHomeStay/QuanLyHomeStay.slnx` bằng **Visual Studio 2026** (hoặc chạy lệnh `dotnet build` / `dotnet run --project QuanLyHomeStay/QuanLyHomeStay/QuanLyHomeStay.csproj`).
3. **Tài khoản đăng nhập mẫu:**
   - **Quản trị viên:** `admin` / `Admin@123`
   - **Nhân viên lễ tân:** `nhanvien` / `Nv@12345`

## Hướng phát triển trong tương lai

- Tích hợp xuất hóa đơn PDF và gửi hóa đơn qua Email cho khách hàng.
- Kết nối thanh toán QR động (VietQR) khi khách chọn chuyển khoản.
- Đồng bộ lịch đặt phòng từ các kênh OTA (Booking.com, Agoda, Airbnb).
- Bổ sung quản lý kho vật tư tiêu hao và phân ca làm việc cho nhân viên.
- Nâng cấp lên kiến trúc Client-Server hoặc Web API để hỗ trợ quản lý nhiều chi nhánh đồng thời.
