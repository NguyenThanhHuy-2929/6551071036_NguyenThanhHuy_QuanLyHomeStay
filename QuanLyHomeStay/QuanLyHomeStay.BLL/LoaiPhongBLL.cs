using QuanLyHomeStay.DAL;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.BLL;

public class LoaiPhongBLL
{
    private readonly LoaiPhongDAL _dal = new();

    public List<LoaiPhongDto> GetAll(string? keyword = null) => _dal.GetAll(keyword);

    public int Save(LoaiPhongDto dto)
    {
        ValidationHelper.RequireNotEmpty(dto.TenLoai, "Tên loại phòng");
        if (dto.GiaTheoNgay < 0 || dto.GiaTheoGio < 0)
            throw new BusinessException("Giá phòng không được âm.");
        if (dto.SucChuaToiDa <= 0)
            throw new BusinessException("Sức chứa tối đa phải lớn hơn 0.");

        dto.TenLoai = dto.TenLoai.Trim();
        dto.TienNghi = string.IsNullOrWhiteSpace(dto.TienNghi) ? null : dto.TienNghi.Trim();
        dto.MoTa = string.IsNullOrWhiteSpace(dto.MoTa) ? null : dto.MoTa.Trim();

        int? excludeId = dto.MaLoai > 0 ? dto.MaLoai : null;
        if (_dal.TenLoaiExists(dto.TenLoai, excludeId))
            throw new BusinessException($"Loại phòng '{dto.TenLoai}' đã tồn tại.");

        if (dto.MaLoai <= 0)
            return _dal.Insert(dto);

        _dal.Update(dto);
        return dto.MaLoai;
    }

    public void Delete(int maLoai)
    {
        if (_dal.IsInUse(maLoai))
            throw new BusinessException("Không thể xóa loại phòng này vì đang có phòng thuộc loại này.");

        _dal.Delete(maLoai);
    }
}
