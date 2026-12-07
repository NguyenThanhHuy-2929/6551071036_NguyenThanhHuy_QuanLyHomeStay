using QuanLyHomeStay.DAL;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.BLL;

public class HoaDonBLL
{
    private readonly HoaDonDAL _dal = new();

    public List<HoaDonDto> GetAll(string? keyword = null, string? trangThai = null, DateTime? tuNgay = null, DateTime? denNgay = null) =>
        _dal.GetAll(keyword, trangThai, tuNgay, denNgay);

    public HoaDonDto GetById(int maHD) =>
        _dal.GetById(maHD) ?? throw new BusinessException("Không tìm thấy hóa đơn.");

    public List<ThanhToanDto> GetAllThanhToan(DateTime? tuNgay = null, DateTime? denNgay = null, string? phuongThuc = null) =>
        _dal.GetAllThanhToan(tuNgay, denNgay, phuongThuc);

    public void AddThanhToan(int maHD, decimal soTien, string phuongThuc, string? maGiaoDich, string? ghiChu)
    {
        var user = SessionContext.RequireLogin();
        var hd = GetById(maHD);

        if (hd.TrangThai == AppConstants.TrangThaiHoaDon.DaThanhToan)
            throw new BusinessException("Hóa đơn này đã được thanh toán đủ.");

        if (soTien <= 0)
            throw new BusinessException("Số tiền thanh toán phải lớn hơn 0.");

        if (soTien > hd.ConLai)
            throw new BusinessException($"Số tiền thanh toán ({soTien:N0} đ) vượt quá số tiền còn lại ({hd.ConLai:N0} đ).");

        _dal.AddThanhToan(new ThanhToanDto
        {
            MaHD = maHD,
            NgayThanhToan = DateTime.Now,
            SoTien = soTien,
            PhuongThuc = phuongThuc,
            MaGiaoDich = string.IsNullOrWhiteSpace(maGiaoDich) ? null : maGiaoDich.Trim(),
            MaNV = user.MaNV,
            GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim()
        });
    }
}
