namespace QuanLyHomeStay.DTO;

public class DashboardSummaryDto
{
    public int TongSoPhong { get; set; }
    public int PhongDangSuDung { get; set; }
    public int PhongConTrong { get; set; }
    public int PhongDaDatTruoc { get; set; }
    public int PhongDangDonDep { get; set; }
    public int PhongBaoTri { get; set; }
    public decimal DoanhThuHomNay { get; set; }
    public int LuotKhachHomNay { get; set; }
}

public class RevenueStatDto
{
    public string NhanThoiGian { get; set; } = string.Empty;
    public decimal DoanhThu { get; set; }
    public int SoHoaDon { get; set; }
}

public class RoomStatusStatDto
{
    public string TrangThai { get; set; } = string.Empty;
    public int SoLuong { get; set; }
}

public class TopRoomStatDto
{
    public string SoPhong { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public string TenLoai { get; set; } = string.Empty;
    public int SoLuotThue { get; set; }
    public decimal TongDoanhThu { get; set; }
}

public class TopServiceStatDto
{
    public string TenDV { get; set; } = string.Empty;
    public string LoaiDV { get; set; } = string.Empty;
    public int TongSoLuong { get; set; }
    public decimal TongThanhTien { get; set; }
}
