using Microsoft.Data.SqlClient;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.DAL;

public class HoaDonDAL
{
    public List<HoaDonDto> GetAll(string? keyword = null, string? trangThai = null, DateTime? tuNgay = null, DateTime? denNgay = null)
    {
        const string sql = """
            SELECT hd.MaHD, hd.SoHoaDon, hd.MaDatPhong, dp.MaPhieu, hd.MaKH, kh.HoTen AS TenKhachHang, kh.SoDienThoai AS SDTKhach,
                   hd.MaNV, nv.HoTen AS TenNhanVien, hd.NgayLap, hd.TongTienPhong, hd.TongTienDichVu,
                   hd.PhuPhi, hd.GiamGia, hd.TienCocTru, hd.TongThanhToan, hd.TrangThai, hd.GhiChu,
                   ISNULL((SELECT SUM(tt.SoTien) FROM dbo.ThanhToan tt WHERE tt.MaHD = hd.MaHD), 0) AS DaThanhToan
            FROM dbo.HoaDon hd
            INNER JOIN dbo.DatPhong dp ON hd.MaDatPhong = dp.MaDatPhong
            INNER JOIN dbo.KhachHang kh ON hd.MaKH = kh.MaKH
            INNER JOIN dbo.NhanVien nv ON hd.MaNV = nv.MaNV
            WHERE (@Keyword IS NULL
                   OR hd.SoHoaDon LIKE N'%' + @Keyword + N'%'
                   OR dp.MaPhieu LIKE N'%' + @Keyword + N'%'
                   OR kh.HoTen LIKE N'%' + @Keyword + N'%'
                   OR kh.SoDienThoai LIKE N'%' + @Keyword + N'%')
              AND (@TrangThai IS NULL OR hd.TrangThai = @TrangThai)
              AND (@TuNgay IS NULL OR CAST(hd.NgayLap AS DATE) >= CAST(@TuNgay AS DATE))
              AND (@DenNgay IS NULL OR CAST(hd.NgayLap AS DATE) <= CAST(@DenNgay AS DATE))
            ORDER BY hd.NgayLap DESC, hd.MaHD DESC
            """;

        var list = new List<HoaDonDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@Keyword", string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim()));
        cmd.Parameters.Add(DbHelper.Param("@TrangThai", string.IsNullOrWhiteSpace(trangThai) ? null : trangThai));
        cmd.Parameters.Add(DbHelper.Param("@TuNgay", tuNgay));
        cmd.Parameters.Add(DbHelper.Param("@DenNgay", denNgay));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapHoaDon(reader));
        return list;
    }

    public HoaDonDto? GetById(int maHD)
    {
        const string sql = """
            SELECT hd.MaHD, hd.SoHoaDon, hd.MaDatPhong, dp.MaPhieu, hd.MaKH, kh.HoTen AS TenKhachHang, kh.SoDienThoai AS SDTKhach,
                   hd.MaNV, nv.HoTen AS TenNhanVien, hd.NgayLap, hd.TongTienPhong, hd.TongTienDichVu,
                   hd.PhuPhi, hd.GiamGia, hd.TienCocTru, hd.TongThanhToan, hd.TrangThai, hd.GhiChu,
                   ISNULL((SELECT SUM(tt.SoTien) FROM dbo.ThanhToan tt WHERE tt.MaHD = hd.MaHD), 0) AS DaThanhToan
            FROM dbo.HoaDon hd
            INNER JOIN dbo.DatPhong dp ON hd.MaDatPhong = dp.MaDatPhong
            INNER JOIN dbo.KhachHang kh ON hd.MaKH = kh.MaKH
            INNER JOIN dbo.NhanVien nv ON hd.MaNV = nv.MaNV
            WHERE hd.MaHD = @MaHD
            """;

        HoaDonDto? dto = null;
        using var conn = DbHelper.CreateConnection();
        using (var cmd = new SqlCommand(sql, conn))
        {
            cmd.Parameters.Add(DbHelper.Param("@MaHD", maHD));
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
                dto = MapHoaDon(reader);
        }

        if (dto is null)
            return null;

        const string sqlCT = """
            SELECT MaCTHD, MaHD, LoaiKhoan, NoiDung, SoLuong, DonGia, ThanhTien
            FROM dbo.ChiTietHoaDon
            WHERE MaHD = @MaHD
            ORDER BY MaCTHD ASC
            """;
        using (var cmd = new SqlCommand(sqlCT, conn))
        {
            cmd.Parameters.Add(DbHelper.Param("@MaHD", maHD));
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dto.ChiTietHoaDons.Add(new ChiTietHoaDonDto
                {
                    MaCTHD = DbHelper.GetInt32(reader, "MaCTHD"),
                    MaHD = DbHelper.GetInt32(reader, "MaHD"),
                    LoaiKhoan = DbHelper.GetString(reader, "LoaiKhoan"),
                    NoiDung = DbHelper.GetString(reader, "NoiDung"),
                    SoLuong = DbHelper.GetDecimal(reader, "SoLuong"),
                    DonGia = DbHelper.GetDecimal(reader, "DonGia"),
                    ThanhTien = DbHelper.GetDecimal(reader, "ThanhTien")
                });
            }
        }

        const string sqlTT = """
            SELECT tt.MaTT, tt.MaHD, hd.SoHoaDon, tt.NgayThanhToan, tt.SoTien, tt.PhuongThuc,
                   tt.MaGiaoDich, tt.MaNV, nv.HoTen AS TenNhanVien, tt.GhiChu
            FROM dbo.ThanhToan tt
            INNER JOIN dbo.HoaDon hd ON tt.MaHD = hd.MaHD
            INNER JOIN dbo.NhanVien nv ON tt.MaNV = nv.MaNV
            WHERE tt.MaHD = @MaHD
            ORDER BY tt.NgayThanhToan DESC
            """;
        using (var cmd = new SqlCommand(sqlTT, conn))
        {
            cmd.Parameters.Add(DbHelper.Param("@MaHD", maHD));
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dto.LichSuThanhToans.Add(new ThanhToanDto
                {
                    MaTT = DbHelper.GetInt32(reader, "MaTT"),
                    MaHD = DbHelper.GetInt32(reader, "MaHD"),
                    SoHoaDon = DbHelper.GetString(reader, "SoHoaDon"),
                    NgayThanhToan = DbHelper.GetDateTime(reader, "NgayThanhToan"),
                    SoTien = DbHelper.GetDecimal(reader, "SoTien"),
                    PhuongThuc = DbHelper.GetString(reader, "PhuongThuc"),
                    MaGiaoDich = DbHelper.GetNullableString(reader, "MaGiaoDich"),
                    MaNV = DbHelper.GetInt32(reader, "MaNV"),
                    TenNhanVien = DbHelper.GetString(reader, "TenNhanVien"),
                    GhiChu = DbHelper.GetNullableString(reader, "GhiChu")
                });
            }
        }

        return dto;
    }

    public List<ThanhToanDto> GetAllThanhToan(DateTime? tuNgay = null, DateTime? denNgay = null, string? phuongThuc = null)
    {
        const string sql = """
            SELECT tt.MaTT, tt.MaHD, hd.SoHoaDon, tt.NgayThanhToan, tt.SoTien, tt.PhuongThuc,
                   tt.MaGiaoDich, tt.MaNV, nv.HoTen AS TenNhanVien, tt.GhiChu
            FROM dbo.ThanhToan tt
            INNER JOIN dbo.HoaDon hd ON tt.MaHD = hd.MaHD
            INNER JOIN dbo.NhanVien nv ON tt.MaNV = nv.MaNV
            WHERE (@TuNgay IS NULL OR CAST(tt.NgayThanhToan AS DATE) >= CAST(@TuNgay AS DATE))
              AND (@DenNgay IS NULL OR CAST(tt.NgayThanhToan AS DATE) <= CAST(@DenNgay AS DATE))
              AND (@PhuongThuc IS NULL OR tt.PhuongThuc = @PhuongThuc)
            ORDER BY tt.NgayThanhToan DESC
            """;

        var list = new List<ThanhToanDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@TuNgay", tuNgay));
        cmd.Parameters.Add(DbHelper.Param("@DenNgay", denNgay));
        cmd.Parameters.Add(DbHelper.Param("@PhuongThuc", string.IsNullOrWhiteSpace(phuongThuc) ? null : phuongThuc));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new ThanhToanDto
            {
                MaTT = DbHelper.GetInt32(reader, "MaTT"),
                MaHD = DbHelper.GetInt32(reader, "MaHD"),
                SoHoaDon = DbHelper.GetString(reader, "SoHoaDon"),
                NgayThanhToan = DbHelper.GetDateTime(reader, "NgayThanhToan"),
                SoTien = DbHelper.GetDecimal(reader, "SoTien"),
                PhuongThuc = DbHelper.GetString(reader, "PhuongThuc"),
                MaGiaoDich = DbHelper.GetNullableString(reader, "MaGiaoDich"),
                MaNV = DbHelper.GetInt32(reader, "MaNV"),
                TenNhanVien = DbHelper.GetString(reader, "TenNhanVien"),
                GhiChu = DbHelper.GetNullableString(reader, "GhiChu")
            });
        }
        return list;
    }

    public void AddThanhToan(ThanhToanDto dto)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var tran = conn.BeginTransaction();
        try
        {
            const string sqlTT = """
                INSERT INTO dbo.ThanhToan (MaHD, NgayThanhToan, SoTien, PhuongThuc, MaGiaoDich, MaNV, GhiChu)
                VALUES (@MaHD, @NgayThanhToan, @SoTien, @PhuongThuc, @MaGiaoDich, @MaNV, @GhiChu)
                """;
            using (var cmd = new SqlCommand(sqlTT, conn, tran))
            {
                cmd.Parameters.Add(DbHelper.Param("@MaHD", dto.MaHD));
                cmd.Parameters.Add(DbHelper.Param("@NgayThanhToan", dto.NgayThanhToan));
                cmd.Parameters.Add(DbHelper.Param("@SoTien", dto.SoTien));
                cmd.Parameters.Add(DbHelper.Param("@PhuongThuc", dto.PhuongThuc));
                cmd.Parameters.Add(DbHelper.Param("@MaGiaoDich", dto.MaGiaoDich));
                cmd.Parameters.Add(DbHelper.Param("@MaNV", dto.MaNV));
                cmd.Parameters.Add(DbHelper.Param("@GhiChu", dto.GhiChu));
                cmd.ExecuteNonQuery();
            }

            const string sqlUpdateHD = """
                UPDATE dbo.HoaDon
                SET TrangThai = CASE
                    WHEN (SELECT ISNULL(SUM(SoTien), 0) FROM dbo.ThanhToan WHERE MaHD = @MaHD) >= TongThanhToan
                        THEN N'Đã thanh toán'
                    WHEN (SELECT ISNULL(SUM(SoTien), 0) FROM dbo.ThanhToan WHERE MaHD = @MaHD) > 0
                        THEN N'Thanh toán một phần'
                    ELSE N'Chưa thanh toán'
                END
                WHERE MaHD = @MaHD
                """;
            using (var cmd = new SqlCommand(sqlUpdateHD, conn, tran))
            {
                cmd.Parameters.Add(DbHelper.Param("@MaHD", dto.MaHD));
                cmd.ExecuteNonQuery();
            }

            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    private static HoaDonDto MapHoaDon(SqlDataReader reader) => new()
    {
        MaHD = DbHelper.GetInt32(reader, "MaHD"),
        SoHoaDon = DbHelper.GetString(reader, "SoHoaDon"),
        MaDatPhong = DbHelper.GetInt32(reader, "MaDatPhong"),
        MaPhieuDat = DbHelper.GetString(reader, "MaPhieu"),
        MaKH = DbHelper.GetInt32(reader, "MaKH"),
        TenKhachHang = DbHelper.GetString(reader, "TenKhachHang"),
        SoDienThoaiKhach = DbHelper.GetString(reader, "SDTKhach"),
        MaNV = DbHelper.GetInt32(reader, "MaNV"),
        TenNhanVien = DbHelper.GetString(reader, "TenNhanVien"),
        NgayLap = DbHelper.GetDateTime(reader, "NgayLap"),
        TongTienPhong = DbHelper.GetDecimal(reader, "TongTienPhong"),
        TongTienDichVu = DbHelper.GetDecimal(reader, "TongTienDichVu"),
        PhuPhi = DbHelper.GetDecimal(reader, "PhuPhi"),
        GiamGia = DbHelper.GetDecimal(reader, "GiamGia"),
        TienCocTru = DbHelper.GetDecimal(reader, "TienCocTru"),
        TongThanhToan = DbHelper.GetDecimal(reader, "TongThanhToan"),
        DaThanhToan = DbHelper.GetDecimal(reader, "DaThanhToan"),
        TrangThai = DbHelper.GetString(reader, "TrangThai"),
        GhiChu = DbHelper.GetNullableString(reader, "GhiChu")
    };
}
