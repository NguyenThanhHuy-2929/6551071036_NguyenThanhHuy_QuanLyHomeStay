namespace QuanLyHomeStay.DTO;

public class NhanVienDto
{
    public int MaNV { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string GioiTinh { get; set; } = "Nam";
    public DateTime? NgaySinh { get; set; }
    public string SoDienThoai { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? DiaChi { get; set; }
    public string? CCCD { get; set; }
    public string ChucVu { get; set; } = "Lễ tân";
    public bool TrangThai { get; set; } = true;
    public DateTime NgayTao { get; set; }
}

public class TaiKhoanDto
{
    public int MaTK { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhauHash { get; set; } = string.Empty;
    public string VaiTro { get; set; } = AppConstants.VaiTro.NhanVien;
    public int MaNV { get; set; }
    public bool TrangThai { get; set; } = true;
    public DateTime? LanDangNhapCuoi { get; set; }
    public DateTime NgayTao { get; set; }

    // Thông tin join từ NhanVien để hiển thị
    public string HoTenNhanVien { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string ChucVu { get; set; } = string.Empty;
    public bool TrangThaiNhanVien { get; set; } = true;
}

public class UserSessionDto
{
    public int MaTK { get; set; }
    public int MaNV { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string VaiTro { get; set; } = string.Empty;
    public string ChucVu { get; set; } = string.Empty;
    public bool IsAdmin => string.Equals(VaiTro, AppConstants.VaiTro.Admin, StringComparison.OrdinalIgnoreCase);
}
