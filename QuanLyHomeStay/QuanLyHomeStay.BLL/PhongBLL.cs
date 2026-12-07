using QuanLyHomeStay.DAL;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.BLL;

public class PhongBLL
{
    private readonly PhongDAL _dal = new();

    public List<PhongDto> GetAll(string? keyword = null, string? trangThai = null, int? maLoai = null) =>
        _dal.GetAll(keyword, trangThai, maLoai);

    public List<PhongDto> GetAvailableRooms(DateTime ngayNhan, DateTime ngayTra, int? excludeMaDatPhong = null)
    {
        if (ngayTra <= ngayNhan)
            throw new BusinessException("Thời gian trả phòng phải lớn hơn thời gian nhận phòng.");

        return _dal.GetAvailableRooms(ngayNhan, ngayTra, excludeMaDatPhong);
    }

    public int Save(PhongDto dto)
    {
        ValidationHelper.RequireNotEmpty(dto.SoPhong, "Mã / Số phòng");
        ValidationHelper.RequireNotEmpty(dto.TenPhong, "Tên phòng");
        if (dto.MaLoai <= 0)
            throw new BusinessException("Vui lòng chọn loại phòng.");
        if (dto.GiaPhong < 0)
            throw new BusinessException("Giá phòng không được âm.");
        if (dto.SoKhachToiDa <= 0)
            throw new BusinessException("Số khách tối đa phải lớn hơn 0.");
        if (!AppConstants.TrangThaiPhong.TatCa.Contains(dto.TrangThai))
            throw new BusinessException("Trạng thái phòng không hợp lệ.");

        dto.SoPhong = dto.SoPhong.Trim().ToUpperInvariant();
        dto.TenPhong = dto.TenPhong.Trim();
        dto.GhiChu = string.IsNullOrWhiteSpace(dto.GhiChu) ? null : dto.GhiChu.Trim();

        int? excludeId = dto.MaPhong > 0 ? dto.MaPhong : null;
        if (_dal.SoPhongExists(dto.SoPhong, excludeId))
            throw new BusinessException($"Mã phòng '{dto.SoPhong}' đã tồn tại.");

        if (dto.MaPhong <= 0)
            return _dal.Insert(dto);

        _dal.Update(dto);
        return dto.MaPhong;
    }

    public void UpdateStatus(int maPhong, string trangThai)
    {
        if (!AppConstants.TrangThaiPhong.TatCa.Contains(trangThai))
            throw new BusinessException("Trạng thái phòng không hợp lệ.");

        _dal.UpdateStatus(maPhong, trangThai);
    }

    public void Delete(int maPhong)
    {
        if (_dal.IsInUse(maPhong))
            throw new BusinessException("Không thể xóa phòng đã có lịch sử đặt phòng. Bạn có thể chuyển trạng thái sang 'Bảo trì'.");

        _dal.Delete(maPhong);
    }
}
