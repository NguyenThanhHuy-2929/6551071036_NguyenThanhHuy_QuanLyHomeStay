namespace QuanLyHomeStay.DTO;

public class DichVuDto
{
    public int MaDV { get; set; }
    public string TenDV { get; set; } = string.Empty;
    public string LoaiDV { get; set; } = "Đồ uống";
    public string DonViTinh { get; set; } = "Lần";
    public decimal DonGia { get; set; }
    public bool TrangThai { get; set; } = true;
    public string? MoTa { get; set; }
}

public class SuDungDichVuDto
{
    public int MaSDDV { get; set; }
    public int MaDatPhong { get; set; }
    public string MaPhieu { get; set; } = string.Empty;
    public int? MaPhong { get; set; }
    public string SoPhong { get; set; } = string.Empty;
    public int MaDV { get; set; }
    public string TenDV { get; set; } = string.Empty;
    public string DonViTinh { get; set; } = string.Empty;
    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien { get; set; }
    public DateTime ThoiGianSuDung { get; set; }
    public int? MaNV { get; set; }
    public string TenNhanVien { get; set; } = string.Empty;
    public string? GhiChu { get; set; }
}
