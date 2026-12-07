using Microsoft.Data.SqlClient;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.DAL;

public class DichVuDAL
{
    public List<DichVuDto> GetAll(string? keyword = null, string? loaiDV = null, bool onlyActive = false)
    {
        const string sql = """
            SELECT MaDV, TenDV, LoaiDV, DonViTinh, DonGia, TrangThai, MoTa
            FROM dbo.DichVu
            WHERE (@Keyword IS NULL OR TenDV LIKE N'%' + @Keyword + N'%' OR MoTa LIKE N'%' + @Keyword + N'%')
              AND (@LoaiDV IS NULL OR LoaiDV = @LoaiDV)
              AND (@OnlyActive = 0 OR TrangThai = 1)
            ORDER BY LoaiDV ASC, TenDV ASC
            """;

        var list = new List<DichVuDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@Keyword", string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim()));
        cmd.Parameters.Add(DbHelper.Param("@LoaiDV", string.IsNullOrWhiteSpace(loaiDV) ? null : loaiDV));
        cmd.Parameters.Add(DbHelper.Param("@OnlyActive", onlyActive ? 1 : 0));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new DichVuDto
            {
                MaDV = DbHelper.GetInt32(reader, "MaDV"),
                TenDV = DbHelper.GetString(reader, "TenDV"),
                LoaiDV = DbHelper.GetString(reader, "LoaiDV"),
                DonViTinh = DbHelper.GetString(reader, "DonViTinh"),
                DonGia = DbHelper.GetDecimal(reader, "DonGia"),
                TrangThai = DbHelper.GetBoolean(reader, "TrangThai"),
                MoTa = DbHelper.GetNullableString(reader, "MoTa")
            });
        }
        return list;
    }

    public bool TenDVExists(string tenDV, int? excludeMaDV = null)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.DichVu
            WHERE TenDV = @TenDV AND (@ExcludeMaDV IS NULL OR MaDV <> @ExcludeMaDV)
            """;
        var count = Convert.ToInt32(DbHelper.ExecuteScalar(
            sql,
            DbHelper.Param("@TenDV", tenDV),
            DbHelper.Param("@ExcludeMaDV", excludeMaDV)));
        return count > 0;
    }

    public int Insert(DichVuDto dto)
    {
        const string sql = """
            INSERT INTO dbo.DichVu (TenDV, LoaiDV, DonViTinh, DonGia, TrangThai, MoTa)
            VALUES (@TenDV, @LoaiDV, @DonViTinh, @DonGia, @TrangThai, @MoTa);
            SELECT SCOPE_IDENTITY();
            """;
        var id = DbHelper.ExecuteScalar(
            sql,
            DbHelper.Param("@TenDV", dto.TenDV),
            DbHelper.Param("@LoaiDV", dto.LoaiDV),
            DbHelper.Param("@DonViTinh", dto.DonViTinh),
            DbHelper.Param("@DonGia", dto.DonGia),
            DbHelper.Param("@TrangThai", dto.TrangThai),
            DbHelper.Param("@MoTa", dto.MoTa));
        return Convert.ToInt32(id);
    }

    public void Update(DichVuDto dto)
    {
        const string sql = """
            UPDATE dbo.DichVu
            SET TenDV = @TenDV,
                LoaiDV = @LoaiDV,
                DonViTinh = @DonViTinh,
                DonGia = @DonGia,
                TrangThai = @TrangThai,
                MoTa = @MoTa
            WHERE MaDV = @MaDV
            """;
        DbHelper.ExecuteNonQuery(
            sql,
            DbHelper.Param("@MaDV", dto.MaDV),
            DbHelper.Param("@TenDV", dto.TenDV),
            DbHelper.Param("@LoaiDV", dto.LoaiDV),
            DbHelper.Param("@DonViTinh", dto.DonViTinh),
            DbHelper.Param("@DonGia", dto.DonGia),
            DbHelper.Param("@TrangThai", dto.TrangThai),
            DbHelper.Param("@MoTa", dto.MoTa));
    }

    public bool IsInUse(int maDV)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.SuDungDichVu WHERE MaDV = @MaDV";
        return Convert.ToInt32(DbHelper.ExecuteScalar(sql, DbHelper.Param("@MaDV", maDV))) > 0;
    }

    public void Delete(int maDV)
    {
        const string sql = "DELETE FROM dbo.DichVu WHERE MaDV = @MaDV";
        DbHelper.ExecuteNonQuery(sql, DbHelper.Param("@MaDV", maDV));
    }

    public List<SuDungDichVuDto> GetSuDungByDatPhong(int maDatPhong)
    {
        const string sql = """
            SELECT sd.MaSDDV, sd.MaDatPhong, dp.MaPhieu, sd.MaPhong, ISNULL(p.SoPhong, N'') AS SoPhong,
                   sd.MaDV, dv.TenDV, dv.DonViTinh, sd.SoLuong, sd.DonGia, sd.ThanhTien,
                   sd.ThoiGianSuDung, sd.MaNV, ISNULL(nv.HoTen, N'') AS TenNhanVien, sd.GhiChu
            FROM dbo.SuDungDichVu sd
            INNER JOIN dbo.DatPhong dp ON sd.MaDatPhong = dp.MaDatPhong
            INNER JOIN dbo.DichVu dv ON sd.MaDV = dv.MaDV
            LEFT JOIN dbo.Phong p ON sd.MaPhong = p.MaPhong
            LEFT JOIN dbo.NhanVien nv ON sd.MaNV = nv.MaNV
            WHERE sd.MaDatPhong = @MaDatPhong
            ORDER BY sd.ThoiGianSuDung DESC
            """;

        var list = new List<SuDungDichVuDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@MaDatPhong", maDatPhong));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapSuDungDichVu(reader));
        return list;
    }

    public List<SuDungDichVuDto> GetAllSuDung(string? keyword = null)
    {
        const string sql = """
            SELECT TOP 200 sd.MaSDDV, sd.MaDatPhong, dp.MaPhieu, sd.MaPhong, ISNULL(p.SoPhong, N'') AS SoPhong,
                   sd.MaDV, dv.TenDV, dv.DonViTinh, sd.SoLuong, sd.DonGia, sd.ThanhTien,
                   sd.ThoiGianSuDung, sd.MaNV, ISNULL(nv.HoTen, N'') AS TenNhanVien, sd.GhiChu
            FROM dbo.SuDungDichVu sd
            INNER JOIN dbo.DatPhong dp ON sd.MaDatPhong = dp.MaDatPhong
            INNER JOIN dbo.DichVu dv ON sd.MaDV = dv.MaDV
            LEFT JOIN dbo.Phong p ON sd.MaPhong = p.MaPhong
            LEFT JOIN dbo.NhanVien nv ON sd.MaNV = nv.MaNV
            WHERE (@Keyword IS NULL
                   OR dp.MaPhieu LIKE N'%' + @Keyword + N'%'
                   OR p.SoPhong LIKE N'%' + @Keyword + N'%'
                   OR dv.TenDV LIKE N'%' + @Keyword + N'%')
            ORDER BY sd.ThoiGianSuDung DESC
            """;

        var list = new List<SuDungDichVuDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@Keyword", string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim()));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapSuDungDichVu(reader));
        return list;
    }

    public int AddSuDungDichVu(SuDungDichVuDto dto)
    {
        const string sql = """
            INSERT INTO dbo.SuDungDichVu (MaDatPhong, MaPhong, MaDV, SoLuong, DonGia, ThoiGianSuDung, MaNV, GhiChu)
            VALUES (@MaDatPhong, @MaPhong, @MaDV, @SoLuong, @DonGia, @ThoiGianSuDung, @MaNV, @GhiChu);
            SELECT SCOPE_IDENTITY();
            """;
        var id = DbHelper.ExecuteScalar(
            sql,
            DbHelper.Param("@MaDatPhong", dto.MaDatPhong),
            DbHelper.Param("@MaPhong", dto.MaPhong),
            DbHelper.Param("@MaDV", dto.MaDV),
            DbHelper.Param("@SoLuong", dto.SoLuong),
            DbHelper.Param("@DonGia", dto.DonGia),
            DbHelper.Param("@ThoiGianSuDung", dto.ThoiGianSuDung),
            DbHelper.Param("@MaNV", dto.MaNV),
            DbHelper.Param("@GhiChu", dto.GhiChu));
        return Convert.ToInt32(id);
    }

    public void DeleteSuDungDichVu(int maSDDV)
    {
        const string sql = "DELETE FROM dbo.SuDungDichVu WHERE MaSDDV = @MaSDDV";
        DbHelper.ExecuteNonQuery(sql, DbHelper.Param("@MaSDDV", maSDDV));
    }

    private static SuDungDichVuDto MapSuDungDichVu(SqlDataReader reader) => new()
    {
        MaSDDV = DbHelper.GetInt32(reader, "MaSDDV"),
        MaDatPhong = DbHelper.GetInt32(reader, "MaDatPhong"),
        MaPhieu = DbHelper.GetString(reader, "MaPhieu"),
        MaPhong = DbHelper.GetNullableInt32(reader, "MaPhong"),
        SoPhong = DbHelper.GetString(reader, "SoPhong"),
        MaDV = DbHelper.GetInt32(reader, "MaDV"),
        TenDV = DbHelper.GetString(reader, "TenDV"),
        DonViTinh = DbHelper.GetString(reader, "DonViTinh"),
        SoLuong = DbHelper.GetInt32(reader, "SoLuong"),
        DonGia = DbHelper.GetDecimal(reader, "DonGia"),
        ThanhTien = DbHelper.GetDecimal(reader, "ThanhTien"),
        ThoiGianSuDung = DbHelper.GetDateTime(reader, "ThoiGianSuDung"),
        MaNV = DbHelper.GetNullableInt32(reader, "MaNV"),
        TenNhanVien = DbHelper.GetString(reader, "TenNhanVien"),
        GhiChu = DbHelper.GetNullableString(reader, "GhiChu")
    };
}
