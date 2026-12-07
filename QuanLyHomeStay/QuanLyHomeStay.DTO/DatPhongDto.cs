namespace QuanLyHomeStay.DTO;

public class DatPhongDto
{
    public int MaDatPhong { get; set; }
    public string MaPhieu { get; set; } = string.Empty;
    public int MaKH { get; set; }
    public string TenKhachHang { get; set; } = string.Empty;
    public string SoDienThoaiKhach { get; set; } = string.Empty;
    public int MaNV { get; set; }
    public string TenNhanVien { get; set; } = string.Empty;
    public DateTime NgayDat { get; set; }
    public DateTime NgayNhanDuKien { get; set; }
    public DateTime NgayTraDuKien { get; set; }
    public string HinhThucThue { get; set; } = AppConstants.HinhThucThue.TheoNgay;
    public int SoKhach { get; set; } = 1;
    public decimal TienCoc { get; set; }
    public string TrangThai { get; set; } = AppConstants.TrangThaiDatPhong.DaDat;
    public string? GhiChu { get; set; }

    public string DanhSachPhong { get; set; } = string.Empty;
    public DateTime? NgayNhanThucTe { get; set; }
    public DateTime? NgayTraThucTe { get; set; }
    public decimal TongTienDichVu { get; set; }
    public List<ChiTietDatPhongDto> ChiTietPhongs { get; set; } = [];
}

public class ChiTietDatPhongDto
{
    public int MaCTDP { get; set; }
    public int MaDatPhong { get; set; }
    public int MaPhong { get; set; }
    public string SoPhong { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public string TenLoai { get; set; } = string.Empty;
    public decimal DonGiaApDung { get; set; }
    public decimal GiaTheoNgay { get; set; }
    public decimal GiaTheoGio { get; set; }
    public DateTime? NgayNhanThucTe { get; set; }
    public DateTime? NgayTraThucTe { get; set; }
    public string TrangThaiChiTiet { get; set; } = "Chờ nhận phòng";
    public string? GhiChu { get; set; }
}
