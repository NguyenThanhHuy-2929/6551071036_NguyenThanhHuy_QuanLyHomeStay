using QuanLyHomeStay.DAL;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.BLL;

public class DichVuBLL
{
    private readonly DichVuDAL _dal = new();

    public List<DichVuDto> GetAll(string? keyword = null, string? loaiDV = null, bool onlyActive = false) =>
        _dal.GetAll(keyword, loaiDV, onlyActive);

    public int Save(DichVuDto dto)
    {
        ValidationHelper.RequireNotEmpty(dto.TenDV, "Tên dịch vụ");
        ValidationHelper.RequireNotEmpty(dto.LoaiDV, "Loại dịch vụ");
        ValidationHelper.RequireNotEmpty(dto.DonViTinh, "Đơn vị tính");
        if (dto.DonGia < 0)
            throw new BusinessException("Đơn giá dịch vụ không được âm.");

        dto.TenDV = dto.TenDV.Trim();
        dto.LoaiDV = dto.LoaiDV.Trim();
        dto.DonViTinh = dto.DonViTinh.Trim();
        dto.MoTa = string.IsNullOrWhiteSpace(dto.MoTa) ? null : dto.MoTa.Trim();

        int? excludeId = dto.MaDV > 0 ? dto.MaDV : null;
        if (_dal.TenDVExists(dto.TenDV, excludeId))
            throw new BusinessException($"Dịch vụ '{dto.TenDV}' đã tồn tại.");

        if (dto.MaDV <= 0)
            return _dal.Insert(dto);

        _dal.Update(dto);
        return dto.MaDV;
    }

    public void Delete(int maDV)
    {
        if (_dal.IsInUse(maDV))
            throw new BusinessException("Dịch vụ đã có lịch sử sử dụng, không thể xóa. Hãy tắt trạng thái kinh doanh thay thế.");

        _dal.Delete(maDV);
    }

    public List<SuDungDichVuDto> GetSuDungByDatPhong(int maDatPhong) => _dal.GetSuDungByDatPhong(maDatPhong);

    public List<SuDungDichVuDto> GetAllSuDung(string? keyword = null) => _dal.GetAllSuDung(keyword);

    public int AddSuDungDichVu(int maDatPhong, int? maPhong, int maDV, int soLuong, decimal donGia, string? ghiChu)
    {
        var user = SessionContext.RequireLogin();
        if (maDatPhong <= 0)
            throw new BusinessException("Vui lòng chọn phiếu đặt phòng đang lưu trú.");
        if (soLuong <= 0)
            throw new BusinessException("Số lượng dịch vụ phải lớn hơn 0.");
        if (donGia < 0)
            throw new BusinessException("Đơn giá không hợp lệ.");

        return _dal.AddSuDungDichVu(new SuDungDichVuDto
        {
            MaDatPhong = maDatPhong,
            MaPhong = maPhong,
            MaDV = maDV,
            SoLuong = soLuong,
            DonGia = donGia,
            ThoiGianSuDung = DateTime.Now,
            MaNV = user.MaNV,
            GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim()
        });
    }

    public void DeleteSuDungDichVu(int maSDDV) => _dal.DeleteSuDungDichVu(maSDDV);
}
