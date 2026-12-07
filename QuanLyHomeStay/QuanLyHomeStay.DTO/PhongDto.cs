namespace QuanLyHomeStay.DTO;

public class LoaiPhongDto
{
    public int MaLoai { get; set; }
    public string TenLoai { get; set; } = string.Empty;
    public decimal GiaTheoNgay { get; set; }
    public decimal GiaTheoGio { get; set; }
    public int SucChuaToiDa { get; set; }
    public string? TienNghi { get; set; }
    public string? MoTa { get; set; }
    public int SoPhongHienCo { get; set; }
}

public class PhongDto
{
    public int MaPhong { get; set; }
    public string SoPhong { get; set; } = string.Empty;
    public string TenPhong { get; set; } = string.Empty;
    public int MaLoai { get; set; }
    public string TenLoai { get; set; } = string.Empty;
    public decimal GiaTheoNgay { get; set; }
    public decimal GiaTheoGio { get; set; }
    public int Tang { get; set; } = 1;
    public decimal GiaPhong { get; set; }
    public int SoKhachToiDa { get; set; }
    public string TrangThai { get; set; } = AppConstants.TrangThaiPhong.Trong;
    public string? GhiChu { get; set; }
}
