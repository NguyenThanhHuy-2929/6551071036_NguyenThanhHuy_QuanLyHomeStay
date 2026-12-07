using Microsoft.Data.SqlClient;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.DAL;

public class PhongDAL
{
    public List<PhongDto> GetAll(string? keyword = null, string? trangThai = null, int? maLoai = null)
    {
        const string sql = """
            SELECT p.MaPhong, p.SoPhong, p.TenPhong, p.MaLoai, lp.TenLoai,
                   lp.GiaTheoNgay, lp.GiaTheoGio, p.Tang, p.GiaPhong, p.SoKhachToiDa,
                   p.TrangThai, p.GhiChu
            FROM dbo.Phong p
            INNER JOIN dbo.LoaiPhong lp ON p.MaLoai = lp.MaLoai
            WHERE (@Keyword IS NULL OR p.SoPhong LIKE N'%' + @Keyword + N'%' OR p.TenPhong LIKE N'%' + @Keyword + N'%')
              AND (@TrangThai IS NULL OR p.TrangThai = @TrangThai)
              AND (@MaLoai IS NULL OR p.MaLoai = @MaLoai)
            ORDER BY p.Tang ASC, p.SoPhong ASC
            """;

        var list = new List<PhongDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@Keyword", string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim()));
        cmd.Parameters.Add(DbHelper.Param("@TrangThai", string.IsNullOrWhiteSpace(trangThai) ? null : trangThai));
        cmd.Parameters.Add(DbHelper.Param("@MaLoai", maLoai));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapPhong(reader));
        return list;
    }

    public List<PhongDto> GetAvailableRooms(DateTime ngayNhan, DateTime ngayTra, int? excludeMaDatPhong = null)
    {
        const string sql = """
            SELECT p.MaPhong, p.SoPhong, p.TenPhong, p.MaLoai, lp.TenLoai,
                   lp.GiaTheoNgay, lp.GiaTheoGio, p.Tang, p.GiaPhong, p.SoKhachToiDa,
                   p.TrangThai, p.GhiChu
            FROM dbo.Phong p
            INNER JOIN dbo.LoaiPhong lp ON p.MaLoai = lp.MaLoai
            WHERE p.TrangThai <> N'Bảo trì'
              AND NOT EXISTS (
                  SELECT 1
                  FROM dbo.ChiTietDatPhong ct
                  INNER JOIN dbo.DatPhong dp ON ct.MaDatPhong = dp.MaDatPhong
                  WHERE ct.MaPhong = p.MaPhong
                    AND (@ExcludeMaDatPhong IS NULL OR dp.MaDatPhong <> @ExcludeMaDatPhong)
                    AND dp.TrangThai IN (N'Đã đặt', N'Đã nhận phòng')
                    AND ct.TrangThaiChiTiet IN (N'Chờ nhận phòng', N'Đang ở')
                    AND dp.NgayNhanDuKien < @NgayTra
                    AND dp.NgayTraDuKien > @NgayNhan
              )
            ORDER BY p.Tang ASC, p.SoPhong ASC
            """;

        var list = new List<PhongDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@NgayNhan", ngayNhan));
        cmd.Parameters.Add(DbHelper.Param("@NgayTra", ngayTra));
        cmd.Parameters.Add(DbHelper.Param("@ExcludeMaDatPhong", excludeMaDatPhong));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapPhong(reader));
        return list;
    }

    public bool SoPhongExists(string soPhong, int? excludeMaPhong = null)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.Phong
            WHERE SoPhong = @SoPhong AND (@ExcludeMaPhong IS NULL OR MaPhong <> @ExcludeMaPhong)
            """;
        var count = Convert.ToInt32(DbHelper.ExecuteScalar(
            sql,
            DbHelper.Param("@SoPhong", soPhong),
            DbHelper.Param("@ExcludeMaPhong", excludeMaPhong)));
        return count > 0;
    }

    public int Insert(PhongDto dto)
    {
        const string sql = """
            INSERT INTO dbo.Phong (SoPhong, TenPhong, MaLoai, Tang, GiaPhong, SoKhachToiDa, TrangThai, GhiChu)
            VALUES (@SoPhong, @TenPhong, @MaLoai, @Tang, @GiaPhong, @SoKhachToiDa, @TrangThai, @GhiChu);
            SELECT SCOPE_IDENTITY();
            """;
        var id = DbHelper.ExecuteScalar(
            sql,
            DbHelper.Param("@SoPhong", dto.SoPhong),
            DbHelper.Param("@TenPhong", dto.TenPhong),
            DbHelper.Param("@MaLoai", dto.MaLoai),
            DbHelper.Param("@Tang", dto.Tang),
            DbHelper.Param("@GiaPhong", dto.GiaPhong),
            DbHelper.Param("@SoKhachToiDa", dto.SoKhachToiDa),
            DbHelper.Param("@TrangThai", dto.TrangThai),
            DbHelper.Param("@GhiChu", dto.GhiChu));
        return Convert.ToInt32(id);
    }

    public void Update(PhongDto dto)
    {
        const string sql = """
            UPDATE dbo.Phong
            SET SoPhong = @SoPhong,
                TenPhong = @TenPhong,
                MaLoai = @MaLoai,
                Tang = @Tang,
                GiaPhong = @GiaPhong,
                SoKhachToiDa = @SoKhachToiDa,
                TrangThai = @TrangThai,
                GhiChu = @GhiChu
            WHERE MaPhong = @MaPhong
            """;
        DbHelper.ExecuteNonQuery(
            sql,
            DbHelper.Param("@MaPhong", dto.MaPhong),
            DbHelper.Param("@SoPhong", dto.SoPhong),
            DbHelper.Param("@TenPhong", dto.TenPhong),
            DbHelper.Param("@MaLoai", dto.MaLoai),
            DbHelper.Param("@Tang", dto.Tang),
            DbHelper.Param("@GiaPhong", dto.GiaPhong),
            DbHelper.Param("@SoKhachToiDa", dto.SoKhachToiDa),
            DbHelper.Param("@TrangThai", dto.TrangThai),
            DbHelper.Param("@GhiChu", dto.GhiChu));
    }

    public void UpdateStatus(int maPhong, string trangThai)
    {
        const string sql = "UPDATE dbo.Phong SET TrangThai = @TrangThai WHERE MaPhong = @MaPhong";
        DbHelper.ExecuteNonQuery(
            sql,
            DbHelper.Param("@TrangThai", trangThai),
            DbHelper.Param("@MaPhong", maPhong));
    }

    public bool IsInUse(int maPhong)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.ChiTietDatPhong WHERE MaPhong = @MaPhong";
        return Convert.ToInt32(DbHelper.ExecuteScalar(sql, DbHelper.Param("@MaPhong", maPhong))) > 0;
    }

    public void Delete(int maPhong)
    {
        const string sql = "DELETE FROM dbo.Phong WHERE MaPhong = @MaPhong";
        DbHelper.ExecuteNonQuery(sql, DbHelper.Param("@MaPhong", maPhong));
    }

    private static PhongDto MapPhong(SqlDataReader reader) => new()
    {
        MaPhong = DbHelper.GetInt32(reader, "MaPhong"),
        SoPhong = DbHelper.GetString(reader, "SoPhong"),
        TenPhong = DbHelper.GetString(reader, "TenPhong"),
        MaLoai = DbHelper.GetInt32(reader, "MaLoai"),
        TenLoai = DbHelper.GetString(reader, "TenLoai"),
        GiaTheoNgay = DbHelper.GetDecimal(reader, "GiaTheoNgay"),
        GiaTheoGio = DbHelper.GetDecimal(reader, "GiaTheoGio"),
        Tang = DbHelper.GetInt32(reader, "Tang"),
        GiaPhong = DbHelper.GetDecimal(reader, "GiaPhong"),
        SoKhachToiDa = DbHelper.GetInt32(reader, "SoKhachToiDa"),
        TrangThai = DbHelper.GetString(reader, "TrangThai"),
        GhiChu = DbHelper.GetNullableString(reader, "GhiChu")
    };
}
