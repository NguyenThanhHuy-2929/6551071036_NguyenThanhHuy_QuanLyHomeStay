using QuanLyHomeStay.DAL;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.BLL;

public class KhachHangBLL
{
    private readonly KhachHangDAL _dal = new();

    public List<KhachHangDto> GetAll(string? keyword = null) => _dal.GetAll(keyword);

    public int Save(KhachHangDto dto)
    {
        ValidationHelper.RequireNotEmpty(dto.HoTen, "Họ tên khách hàng");
        ValidationHelper.ValidatePhone(dto.SoDienThoai, required: true);
        ValidationHelper.ValidateEmail(dto.Email);

        dto.HoTen = dto.HoTen.Trim();
        dto.SoDienThoai = dto.SoDienThoai.Trim();
        dto.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
        dto.DiaChi = string.IsNullOrWhiteSpace(dto.DiaChi) ? null : dto.DiaChi.Trim();
        dto.CCCD = string.IsNullOrWhiteSpace(dto.CCCD) ? null : dto.CCCD.Trim();
        dto.GhiChu = string.IsNullOrWhiteSpace(dto.GhiChu) ? null : dto.GhiChu.Trim();

        if (dto.MaKH <= 0)
            return _dal.Insert(dto);

        _dal.Update(dto);
        return dto.MaKH;
    }

    public void Delete(int maKH)
    {
        if (_dal.HasBookings(maKH))
            throw new BusinessException("Không thể xóa khách hàng đã có lịch sử đặt phòng.");

        _dal.Delete(maKH);
    }

    public List<LichSuKhachHangDto> GetLichSuDatPhong(int maKH) => _dal.GetLichSuDatPhong(maKH);
}
