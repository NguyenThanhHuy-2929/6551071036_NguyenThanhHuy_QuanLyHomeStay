using QuanLyHomeStay.DAL;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.BLL;

public class DatPhongBLL
{
    private readonly DatPhongDAL _dal = new();
    private readonly DichVuDAL _dichVuDal = new();
    private readonly HoaDonDAL _hoaDonDal = new();

    public List<DatPhongDto> GetAll(string? keyword = null, string? trangThai = null, DateTime? tuNgay = null, DateTime? denNgay = null) =>
        _dal.GetAll(keyword, trangThai, tuNgay, denNgay);

    public DatPhongDto GetById(int maDatPhong) =>
        _dal.GetById(maDatPhong) ?? throw new BusinessException("Không tìm thấy phiếu đặt phòng.");

    public int CreateBooking(DatPhongDto dto, bool nhanPhongNgay)
    {
        var user = SessionContext.RequireLogin();
        dto.MaNV = user.MaNV;

        if (dto.MaKH <= 0)
            throw new BusinessException("Vui lòng chọn khách hàng.");
        if (dto.NgayTraDuKien <= dto.NgayNhanDuKien)
            throw new BusinessException("Ngày trả phòng dự kiến phải sau ngày nhận phòng dự kiến.");
        if (dto.SoKhach <= 0)
            throw new BusinessException("Số lượng khách phải lớn hơn 0.");
        if (dto.TienCoc < 0)
            throw new BusinessException("Tiền cọc không được âm.");
        if (dto.ChiTietPhongs.Count == 0)
            throw new BusinessException("Vui lòng chọn ít nhất một phòng.");

        foreach (var ct in dto.ChiTietPhongs)
        {
            if (!_dal.IsRoomAvailable(ct.MaPhong, dto.NgayNhanDuKien, dto.NgayTraDuKien))
                throw new BusinessException($"Phòng {ct.SoPhong} đã có lịch đặt trùng thời gian hoặc đang bảo trì.");
        }

        if (string.IsNullOrWhiteSpace(dto.MaPhieu))
            dto.MaPhieu = $"DP{DateTime.Now:yyyyMMddHHmmss}";

        dto.GhiChu = string.IsNullOrWhiteSpace(dto.GhiChu) ? null : dto.GhiChu.Trim();
        return _dal.CreateBooking(dto, nhanPhongNgay);
    }

    public void CheckIn(int maDatPhong)
    {
        SessionContext.RequireLogin();
        var dp = GetById(maDatPhong);
        if (dp.TrangThai != AppConstants.TrangThaiDatPhong.DaDat)
            throw new BusinessException("Chỉ có thể nhận phòng cho phiếu ở trạng thái 'Đã đặt'.");

        _dal.CheckIn(maDatPhong, DateTime.Now);
    }

    public void CancelBooking(int maDatPhong, string? lyDo)
    {
        SessionContext.RequireLogin();
        var dp = GetById(maDatPhong);
        if (dp.TrangThai != AppConstants.TrangThaiDatPhong.DaDat)
            throw new BusinessException("Chỉ có thể hủy phiếu ở trạng thái 'Đã đặt'.");

        _dal.CancelBooking(maDatPhong, lyDo);
    }

    public (decimal TongTienPhong, List<ChiTietHoaDonDto> ChiTietPhongs, string MoTaThoiGian) TinhTienPhong(
        DatPhongDto booking,
        DateTime thoiGianTra)
    {
        var start = booking.NgayNhanThucTe ?? booking.NgayNhanDuKien;
        if (thoiGianTra <= start)
            thoiGianTra = start.AddHours(1);

        var span = thoiGianTra - start;
        bool theoGio = booking.HinhThucThue == AppConstants.HinhThucThue.TheoGio;

        decimal soDonVi;
        string donViNhan;
        if (theoGio)
        {
            soDonVi = Math.Max(1m, (decimal)Math.Ceiling((span.TotalMinutes - 5.0) / 60.0));
            donViNhan = $"{soDonVi:N0} giờ";
        }
        else
        {
            soDonVi = Math.Max(1m, (decimal)Math.Ceiling((span.TotalMinutes - 30.0) / 1440.0));
            donViNhan = $"{soDonVi:N0} ngày";
        }

        decimal tongTienPhong = 0;
        var lines = new List<ChiTietHoaDonDto>();
        foreach (var ct in booking.ChiTietPhongs)
        {
            decimal donGia = ct.DonGiaApDung;
            if (donGia <= 0)
                donGia = theoGio ? ct.GiaTheoGio : ct.GiaTheoNgay;

            decimal thanhTien = soDonVi * donGia;
            tongTienPhong += thanhTien;
            lines.Add(new ChiTietHoaDonDto
            {
                LoaiKhoan = "Tiền phòng",
                NoiDung = $"{ct.SoPhong} - {ct.TenPhong} ({donViNhan})",
                SoLuong = soDonVi,
                DonGia = donGia,
                ThanhTien = thanhTien
            });
        }

        return (tongTienPhong, lines, donViNhan);
    }

    public int CheckOutAndCreateInvoice(
        int maDatPhong,
        DateTime thoiGianTra,
        string trangThaiPhongSauTra,
        decimal phuPhi,
        decimal giamGia,
        string? ghiChuHoaDon,
        decimal soTienThanhToanNgay,
        string? phuongThucThanhToan,
        string? maGiaoDich)
    {
        var user = SessionContext.RequireLogin();
        var booking = GetById(maDatPhong);

        if (booking.TrangThai != AppConstants.TrangThaiDatPhong.DaNhanPhong &&
            booking.TrangThai != AppConstants.TrangThaiDatPhong.DaDat)
        {
            throw new BusinessException("Phiếu đặt phòng này không ở trạng thái có thể trả phòng.");
        }

        if (phuPhi < 0 || giamGia < 0)
            throw new BusinessException("Phụ phí và giảm giá không được âm.");

        if (soTienThanhToanNgay < 0)
            throw new BusinessException("Số tiền thanh toán không được âm.");

        var (tongTienPhong, chiTietPhongLines, _) = TinhTienPhong(booking, thoiGianTra);
        var suDungDichVus = _dichVuDal.GetSuDungByDatPhong(maDatPhong);
        decimal tongTienDichVu = suDungDichVus.Sum(x => x.ThanhTien);

        decimal tongTruocCoc = Math.Max(0, tongTienPhong + tongTienDichVu + phuPhi - giamGia);
        decimal tienCocTru = Math.Min(booking.TienCoc, tongTruocCoc);
        decimal tongThanhToan = Math.Max(0, tongTruocCoc - tienCocTru);

        var chiTietHoaDons = new List<ChiTietHoaDonDto>();
        chiTietHoaDons.AddRange(chiTietPhongLines);

        foreach (var dv in suDungDichVus)
        {
            chiTietHoaDons.Add(new ChiTietHoaDonDto
            {
                LoaiKhoan = "Dịch vụ",
                NoiDung = $"{dv.TenDV} ({dv.DonViTinh})",
                SoLuong = dv.SoLuong,
                DonGia = dv.DonGia,
                ThanhTien = dv.ThanhTien
            });
        }

        if (phuPhi > 0)
        {
            chiTietHoaDons.Add(new ChiTietHoaDonDto
            {
                LoaiKhoan = "Phụ phí",
                NoiDung = "Phụ phí phát sinh",
                SoLuong = 1,
                DonGia = phuPhi,
                ThanhTien = phuPhi
            });
        }

        if (giamGia > 0)
        {
            chiTietHoaDons.Add(new ChiTietHoaDonDto
            {
                LoaiKhoan = "Giảm giá",
                NoiDung = "Giảm giá / Khuyến mãi",
                SoLuong = 1,
                DonGia = -giamGia,
                ThanhTien = -giamGia
            });
        }

        var hoaDon = new HoaDonDto
        {
            SoHoaDon = $"HD{DateTime.Now:yyyyMMddHHmmss}",
            MaDatPhong = booking.MaDatPhong,
            MaKH = booking.MaKH,
            MaNV = user.MaNV,
            NgayLap = DateTime.Now,
            TongTienPhong = tongTienPhong,
            TongTienDichVu = tongTienDichVu,
            PhuPhi = phuPhi,
            GiamGia = giamGia,
            TienCocTru = tienCocTru,
            TongThanhToan = tongThanhToan,
            TrangThai = tongThanhToan == 0
                ? AppConstants.TrangThaiHoaDon.DaThanhToan
                : AppConstants.TrangThaiHoaDon.ChuaThanhToan,
            GhiChu = string.IsNullOrWhiteSpace(ghiChuHoaDon) ? null : ghiChuHoaDon.Trim(),
            ChiTietHoaDons = chiTietHoaDons
        };

        int maHD = _dal.CheckOutAndCreateInvoice(booking, thoiGianTra, trangThaiPhongSauTra, hoaDon);

        if (soTienThanhToanNgay > 0 && tongThanhToan > 0)
        {
            decimal soTienGhiNhan = Math.Min(soTienThanhToanNgay, tongThanhToan);
            _hoaDonDal.AddThanhToan(new ThanhToanDto
            {
                MaHD = maHD,
                NgayThanhToan = DateTime.Now,
                SoTien = soTienGhiNhan,
                PhuongThuc = string.IsNullOrWhiteSpace(phuongThucThanhToan)
                    ? AppConstants.PhuongThucThanhToan.TienMat
                    : phuongThucThanhToan,
                MaGiaoDich = string.IsNullOrWhiteSpace(maGiaoDich) ? null : maGiaoDich.Trim(),
                MaNV = user.MaNV,
                GhiChu = "Thanh toán khi trả phòng"
            });
        }

        return maHD;
    }
}
