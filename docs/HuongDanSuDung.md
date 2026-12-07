# Hướng dẫn Cài đặt, Sử dụng & Kiểm thử – QuanLyHomeStay

## 1. Yêu cầu môi trường
- **Hệ điều hành:** Windows 10 / Windows 11
- **SDK:** .NET 10 SDK (`net10.0-windows`)
- **IDE:** Visual Studio 2026 (khuyến nghị)
- **Cơ sở dữ liệu:** SQL Server 2019+ hoặc SQL Server LocalDB (`(localdb)\MSSQLLocalDB`)

---

## 2. Hướng dẫn cài đặt cơ sở dữ liệu
1. Mở **SQL Server Management Studio (SSMS)** hoặc dùng **Command Prompt / PowerShell**:
   ```powershell
   sqlcmd -S "(localdb)\MSSQLLocalDB" -i "Database\QuanLyHomeStay.sql" -f 65001
   ```
2. Script sẽ tự động tạo cơ sở dữ liệu `QuanLyHomeStay`, 12 bảng dữ liệu cùng các khóa chính, khóa ngoại, ràng buộc toàn vẹn và dữ liệu mẫu.
3. Nếu bạn sử dụng SQL Server Express (`.\SQLEXPRESS`) hoặc máy chủ khác:
   - Mở `QuanLyHomeStay\QuanLyHomeStay\appsettings.json` để sửa `ConnectionStrings:DefaultConnection`, **hoặc**
   - Mở ứng dụng tại màn hình **Đăng nhập**, nhấn **⚙ Cấu hình kết nối SQL Server**, nhập chuỗi kết nối mới, bấm **Kiểm tra kết nối** rồi bấm **Lưu & Áp dụng**.

---

## 3. Tài khoản đăng nhập mặc định
| Vai trò | Tên đăng nhập | Mật khẩu | Quyền hạn |
|---|---|---|---|
| Quản trị viên (`Admin`) | `admin` | `Admin@123` | Toàn quyền hệ thống, gồm quản lý nhân viên & phân quyền tài khoản |
| Nhân viên (`NhanVien`) | `nhanvien` | `Nv@12345` | Nghiệp vụ lễ tân, phòng, khách hàng, đặt/nhận/trả phòng, dịch vụ, hóa đơn, thống kê |

> [!NOTE]
> Toàn bộ mật khẩu được lưu trong SQL Server dưới dạng băm **PBKDF2-SHA256** (100.000 vòng lặp + salt ngẫu nhiên 16 byte), không lưu văn bản thuần.

---

## 4. Hướng dẫn kiểm thử các chức năng chính
1. **Đăng nhập & Phân quyền:**
   - Đăng nhập bằng `nhanvien` / `Nv@12345`: kiểm tra menu bên trái không hiển thị mục *Nhân viên & Tài khoản*.
   - Đăng xuất và đăng nhập lại bằng `admin` / `Admin@123`: kiểm tra đầy đủ 10 mục menu.
   - Thử đổi mật khẩu tại nút **Đổi mật khẩu** ở góc dưới sidebar.
2. **Dashboard & Quản lý phòng:**
   - Quan sát 4 thẻ thống kê đầu trang (Tổng số phòng, Đang sử dụng, Còn trống, Doanh thu hôm nay) và sơ đồ phòng theo màu sắc.
   - Click chuột phải lên một thẻ phòng ở Dashboard hoặc vào **Quản lý phòng** để đổi trạng thái phòng (ví dụ chuyển `P202` từ `Đang dọn dẹp` sang `Trống`).
3. **Đặt phòng & Kiểm tra trùng lịch:**
   - Vào **Đặt phòng** → **+ Tạo đặt phòng**, chọn thời gian nhận/trả dự kiến, bấm **Kiểm tra phòng trống**.
   - Kiểm tra hệ thống tự động ẩn các phòng đang có lịch đặt trùng hoặc đang `Bảo trì`.
4. **Nhận phòng – Dịch vụ – Trả phòng – Hóa đơn:**
   - Vào **Nhận / Trả phòng**, chọn phiếu `Đã đặt` → **Xác nhận nhận phòng** (trạng thái phòng tự đổi sang `Đang sử dụng`).
   - Chọn khách đang lưu trú → **Thêm dịch vụ** để ghi nhận nước uống / đồ ăn / thuê xe.
   - Chọn **Trả phòng & Lập hóa đơn** → kiểm tra tiền phòng tự tính theo ngày/giờ, nhập phụ phí / giảm giá (nếu có), chọn thanh toán ngay bằng Tiền mặt hoặc Chuyển khoản, xem bản in hóa đơn.
5. **Thống kê & Báo cáo:**
   - Vào **Thống kê & Báo cáo**, chọn chế độ *Theo ngày*, *Theo tháng* hoặc *Theo năm* để xem biểu đồ doanh thu trực quan, top phòng và top dịch vụ.
