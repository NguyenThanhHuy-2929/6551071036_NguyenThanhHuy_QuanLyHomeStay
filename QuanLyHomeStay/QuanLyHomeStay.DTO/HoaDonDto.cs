namespace QuanLyHomeStay.DTO;

public class HoaDonDto
{
    public int MaHD { get; set; }
    public string SoHoaDon { get; set; } = string.Empty;
    public int MaDatPhong { get; set; }
    public string MaPhieuDat { get; set; } = string.Empty;
    public int MaKH { get; set; }
    public string TenKhachHang { get; set; } = string.Empty;
    public string SoDienThoaiKhach { get; set; } = string.Empty;
    public int MaNV { get; set; }
    public string TenNhanVien { get; set; } = string.Empty;
    public DateTime NgayLap { get; set; }
    public decimal TongTienPhong { get; set; }
    public decimal TongTienDichVu { get; set; }
    public decimal PhuPhi { get; set; }
    public decimal GiamGia { get; set; }
    public decimal TienCocTru { get; set; }
    public decimal TongThanhToan { get; set; }
    public decimal DaThanhToan { get; set; }
    public decimal ConLai => Math.Max(0, TongThanhToan - DaThanhToan);
    public string TrangThai { get; set; } = AppConstants.TrangThaiHoaDon.ChuaThanhToan;
    public string? GhiChu { get; set; }

    public List<ChiTietHoaDonDto> ChiTietHoaDons { get; set; } = [];
    public List<ThanhToanDto> LichSuThanhToans { get; set; } = [];
}

public class ChiTietHoaDonDto
{
    public int MaCTHD { get; set; }
    public int MaHD { get; set; }
    public string LoaiKhoan { get; set; } = string.Empty;
    public string NoiDung { get; set; } = string.Empty;
    public decimal SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien { get; set; }
}

public class ThanhToanDto
{
    public int MaTT { get; set; }
    public int MaHD { get; set; }
    public string SoHoaDon { get; set; } = string.Empty;
    public DateTime NgayThanhToan { get; set; }
    public decimal SoTien { get; set; }
    public string PhuongThuc { get; set; } = AppConstants.PhuongThucThanhToan.TienMat;
    public string? MaGiaoDich { get; set; }
    public int MaNV { get; set; }
    public string TenNhanVien { get; set; } = string.Empty;
    public string? GhiChu { get; set; }
}
