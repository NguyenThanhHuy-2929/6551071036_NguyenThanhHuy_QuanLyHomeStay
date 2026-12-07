namespace QuanLyHomeStay.DTO;

public class KhachHangDto
{
    public int MaKH { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string SoDienThoai { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? DiaChi { get; set; }
    public string? CCCD { get; set; }
    public string? GhiChu { get; set; }
    public DateTime NgayTao { get; set; }
    public int SoLanDat { get; set; }
}

public class LichSuKhachHangDto
{
    public int MaDatPhong { get; set; }
    public string MaPhieu { get; set; } = string.Empty;
    public string DanhSachPhong { get; set; } = string.Empty;
    public DateTime NgayDat { get; set; }
    public DateTime NgayNhanDuKien { get; set; }
    public DateTime NgayTraDuKien { get; set; }
    public string TrangThai { get; set; } = string.Empty;
    public decimal TongTienDichVu { get; set; }
    public decimal? TongThanhToan { get; set; }
}
