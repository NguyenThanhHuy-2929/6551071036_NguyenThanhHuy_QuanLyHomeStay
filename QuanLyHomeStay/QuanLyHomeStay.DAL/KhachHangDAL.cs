using Microsoft.Data.SqlClient;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.DAL;

public class KhachHangDAL
{
    public List<KhachHangDto> GetAll(string? keyword = null)
    {
        const string sql = """
            SELECT kh.MaKH, kh.HoTen, kh.SoDienThoai, kh.Email, kh.DiaChi, kh.CCCD, kh.GhiChu, kh.NgayTao,
                   COUNT(dp.MaDatPhong) AS SoLanDat
            FROM dbo.KhachHang kh
            LEFT JOIN dbo.DatPhong dp ON kh.MaKH = dp.MaKH
            WHERE (@Keyword IS NULL
                   OR kh.HoTen LIKE N'%' + @Keyword + N'%'
                   OR kh.SoDienThoai LIKE N'%' + @Keyword + N'%'
                   OR kh.CCCD LIKE N'%' + @Keyword + N'%'
                   OR kh.Email LIKE N'%' + @Keyword + N'%')
            GROUP BY kh.MaKH, kh.HoTen, kh.SoDienThoai, kh.Email, kh.DiaChi, kh.CCCD, kh.GhiChu, kh.NgayTao
            ORDER BY kh.MaKH DESC
            """;

        var list = new List<KhachHangDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@Keyword", string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim()));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new KhachHangDto
            {
                MaKH = DbHelper.GetInt32(reader, "MaKH"),
                HoTen = DbHelper.GetString(reader, "HoTen"),
                SoDienThoai = DbHelper.GetString(reader, "SoDienThoai"),
                Email = DbHelper.GetNullableString(reader, "Email"),
                DiaChi = DbHelper.GetNullableString(reader, "DiaChi"),
                CCCD = DbHelper.GetNullableString(reader, "CCCD"),
                GhiChu = DbHelper.GetNullableString(reader, "GhiChu"),
                NgayTao = DbHelper.GetDateTime(reader, "NgayTao"),
                SoLanDat = DbHelper.GetInt32(reader, "SoLanDat")
            });
        }
        return list;
    }

    public int Insert(KhachHangDto dto)
    {
        const string sql = """
            INSERT INTO dbo.KhachHang (HoTen, SoDienThoai, Email, DiaChi, CCCD, GhiChu)
            VALUES (@HoTen, @SoDienThoai, @Email, @DiaChi, @CCCD, @GhiChu);
            SELECT SCOPE_IDENTITY();
            """;
        var id = DbHelper.ExecuteScalar(
            sql,
            DbHelper.Param("@HoTen", dto.HoTen),
            DbHelper.Param("@SoDienThoai", dto.SoDienThoai),
            DbHelper.Param("@Email", dto.Email),
            DbHelper.Param("@DiaChi", dto.DiaChi),
            DbHelper.Param("@CCCD", dto.CCCD),
            DbHelper.Param("@GhiChu", dto.GhiChu));
        return Convert.ToInt32(id);
    }

    public void Update(KhachHangDto dto)
    {
        const string sql = """
            UPDATE dbo.KhachHang
            SET HoTen = @HoTen,
                SoDienThoai = @SoDienThoai,
                Email = @Email,
                DiaChi = @DiaChi,
                CCCD = @CCCD,
                GhiChu = @GhiChu
            WHERE MaKH = @MaKH
            """;
        DbHelper.ExecuteNonQuery(
            sql,
            DbHelper.Param("@MaKH", dto.MaKH),
            DbHelper.Param("@HoTen", dto.HoTen),
            DbHelper.Param("@SoDienThoai", dto.SoDienThoai),
            DbHelper.Param("@Email", dto.Email),
            DbHelper.Param("@DiaChi", dto.DiaChi),
            DbHelper.Param("@CCCD", dto.CCCD),
            DbHelper.Param("@GhiChu", dto.GhiChu));
    }

    public bool HasBookings(int maKH)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.DatPhong WHERE MaKH = @MaKH";
        return Convert.ToInt32(DbHelper.ExecuteScalar(sql, DbHelper.Param("@MaKH", maKH))) > 0;
    }

    public void Delete(int maKH)
    {
        const string sql = "DELETE FROM dbo.KhachHang WHERE MaKH = @MaKH";
        DbHelper.ExecuteNonQuery(sql, DbHelper.Param("@MaKH", maKH));
    }

    public List<LichSuKhachHangDto> GetLichSuDatPhong(int maKH)
    {
        const string sql = """
            SELECT dp.MaDatPhong, dp.MaPhieu, dp.NgayDat, dp.NgayNhanDuKien, dp.NgayTraDuKien, dp.TrangThai,
                   ISNULL((SELECT STRING_AGG(p.SoPhong, ', ')
                           FROM dbo.ChiTietDatPhong ct
                           INNER JOIN dbo.Phong p ON ct.MaPhong = p.MaPhong
                           WHERE ct.MaDatPhong = dp.MaDatPhong), N'') AS DanhSachPhong,
                   ISNULL((SELECT SUM(sd.ThanhTien) FROM dbo.SuDungDichVu sd WHERE sd.MaDatPhong = dp.MaDatPhong), 0) AS TongTienDichVu,
                   hd.TongThanhToan
            FROM dbo.DatPhong dp
            LEFT JOIN dbo.HoaDon hd ON dp.MaDatPhong = hd.MaDatPhong
            WHERE dp.MaKH = @MaKH
            ORDER BY dp.NgayDat DESC
            """;

        var list = new List<LichSuKhachHangDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@MaKH", maKH));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var idxTongTT = reader.GetOrdinal("TongThanhToan");
            list.Add(new LichSuKhachHangDto
            {
                MaDatPhong = DbHelper.GetInt32(reader, "MaDatPhong"),
                MaPhieu = DbHelper.GetString(reader, "MaPhieu"),
                DanhSachPhong = DbHelper.GetString(reader, "DanhSachPhong"),
                NgayDat = DbHelper.GetDateTime(reader, "NgayDat"),
                NgayNhanDuKien = DbHelper.GetDateTime(reader, "NgayNhanDuKien"),
                NgayTraDuKien = DbHelper.GetDateTime(reader, "NgayTraDuKien"),
                TrangThai = DbHelper.GetString(reader, "TrangThai"),
                TongTienDichVu = DbHelper.GetDecimal(reader, "TongTienDichVu"),
                TongThanhToan = reader.IsDBNull(idxTongTT) ? null : Convert.ToDecimal(reader.GetValue(idxTongTT))
            });
        }
        return list;
    }
}
