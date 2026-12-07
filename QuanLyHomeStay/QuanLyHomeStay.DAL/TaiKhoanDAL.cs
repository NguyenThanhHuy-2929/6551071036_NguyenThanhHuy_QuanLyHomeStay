using Microsoft.Data.SqlClient;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.DAL;

public class TaiKhoanDAL
{
    public TaiKhoanDto? GetByUsername(string tenDangNhap)
    {
        const string sql = """
            SELECT tk.MaTK, tk.TenDangNhap, tk.MatKhauHash, tk.VaiTro, tk.MaNV,
                   tk.TrangThai, tk.LanDangNhapCuoi, tk.NgayTao,
                   nv.HoTen, nv.SoDienThoai, nv.Email, nv.ChucVu, nv.TrangThai AS TrangThaiNV
            FROM dbo.TaiKhoan tk
            INNER JOIN dbo.NhanVien nv ON tk.MaNV = nv.MaNV
            WHERE tk.TenDangNhap = @TenDangNhap
            """;

        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@TenDangNhap", tenDangNhap));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        return MapTaiKhoan(reader);
    }

    public TaiKhoanDto? GetById(int maTK)
    {
        const string sql = """
            SELECT tk.MaTK, tk.TenDangNhap, tk.MatKhauHash, tk.VaiTro, tk.MaNV,
                   tk.TrangThai, tk.LanDangNhapCuoi, tk.NgayTao,
                   nv.HoTen, nv.SoDienThoai, nv.Email, nv.ChucVu, nv.TrangThai AS TrangThaiNV
            FROM dbo.TaiKhoan tk
            INNER JOIN dbo.NhanVien nv ON tk.MaNV = nv.MaNV
            WHERE tk.MaTK = @MaTK
            """;

        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@MaTK", maTK));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapTaiKhoan(reader) : null;
    }

    public void UpdateLastLogin(int maTK)
    {
        const string sql = "UPDATE dbo.TaiKhoan SET LanDangNhapCuoi = GETDATE() WHERE MaTK = @MaTK";
        DbHelper.ExecuteNonQuery(sql, DbHelper.Param("@MaTK", maTK));
    }

    public void UpdatePasswordHash(int maTK, string matKhauHash)
    {
        const string sql = "UPDATE dbo.TaiKhoan SET MatKhauHash = @MatKhauHash WHERE MaTK = @MaTK";
        DbHelper.ExecuteNonQuery(
            sql,
            DbHelper.Param("@MatKhauHash", matKhauHash),
            DbHelper.Param("@MaTK", maTK));
    }

    public List<TaiKhoanDto> GetAllAccounts(string? keyword = null)
    {
        const string sql = """
            SELECT tk.MaTK, tk.TenDangNhap, tk.MatKhauHash, tk.VaiTro, tk.MaNV,
                   tk.TrangThai, tk.LanDangNhapCuoi, tk.NgayTao,
                   nv.HoTen, nv.SoDienThoai, nv.Email, nv.ChucVu, nv.TrangThai AS TrangThaiNV
            FROM dbo.TaiKhoan tk
            INNER JOIN dbo.NhanVien nv ON tk.MaNV = nv.MaNV
            WHERE (@Keyword IS NULL
                   OR tk.TenDangNhap LIKE N'%' + @Keyword + N'%'
                   OR nv.HoTen LIKE N'%' + @Keyword + N'%'
                   OR nv.SoDienThoai LIKE N'%' + @Keyword + N'%')
            ORDER BY tk.MaTK DESC
            """;

        var list = new List<TaiKhoanDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@Keyword", string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim()));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapTaiKhoan(reader));
        return list;
    }

    public NhanVienDto? GetNhanVienById(int maNV)
    {
        const string sql = """
            SELECT MaNV, HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, CCCD, ChucVu, TrangThai, NgayTao
            FROM dbo.NhanVien
            WHERE MaNV = @MaNV
            """;
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@MaNV", maNV));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        return new NhanVienDto
        {
            MaNV = DbHelper.GetInt32(reader, "MaNV"),
            HoTen = DbHelper.GetString(reader, "HoTen"),
            GioiTinh = DbHelper.GetString(reader, "GioiTinh", "Nam"),
            NgaySinh = DbHelper.GetNullableDateTime(reader, "NgaySinh"),
            SoDienThoai = DbHelper.GetString(reader, "SoDienThoai"),
            Email = DbHelper.GetNullableString(reader, "Email"),
            DiaChi = DbHelper.GetNullableString(reader, "DiaChi"),
            CCCD = DbHelper.GetNullableString(reader, "CCCD"),
            ChucVu = DbHelper.GetString(reader, "ChucVu"),
            TrangThai = DbHelper.GetBoolean(reader, "TrangThai"),
            NgayTao = DbHelper.GetDateTime(reader, "NgayTao")
        };
    }

    public bool UsernameExists(string tenDangNhap, int? excludeMaTK = null)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.TaiKhoan
            WHERE TenDangNhap = @TenDangNhap AND (@ExcludeMaTK IS NULL OR MaTK <> @ExcludeMaTK)
            """;
        var count = Convert.ToInt32(DbHelper.ExecuteScalar(
            sql,
            DbHelper.Param("@TenDangNhap", tenDangNhap),
            DbHelper.Param("@ExcludeMaTK", excludeMaTK)));
        return count > 0;
    }

    public int InsertNhanVienVaTaiKhoan(NhanVienDto nv, TaiKhoanDto tk)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var tran = conn.BeginTransaction();
        try
        {
            const string sqlNv = """
                INSERT INTO dbo.NhanVien (HoTen, GioiTinh, NgaySinh, SoDienThoai, Email, DiaChi, CCCD, ChucVu, TrangThai)
                VALUES (@HoTen, @GioiTinh, @NgaySinh, @SoDienThoai, @Email, @DiaChi, @CCCD, @ChucVu, @TrangThai);
                SELECT SCOPE_IDENTITY();
                """;
            using var cmdNv = new SqlCommand(sqlNv, conn, tran);
            cmdNv.Parameters.Add(DbHelper.Param("@HoTen", nv.HoTen));
            cmdNv.Parameters.Add(DbHelper.Param("@GioiTinh", nv.GioiTinh));
            cmdNv.Parameters.Add(DbHelper.Param("@NgaySinh", nv.NgaySinh));
            cmdNv.Parameters.Add(DbHelper.Param("@SoDienThoai", nv.SoDienThoai));
            cmdNv.Parameters.Add(DbHelper.Param("@Email", nv.Email));
            cmdNv.Parameters.Add(DbHelper.Param("@DiaChi", nv.DiaChi));
            cmdNv.Parameters.Add(DbHelper.Param("@CCCD", nv.CCCD));
            cmdNv.Parameters.Add(DbHelper.Param("@ChucVu", nv.ChucVu));
            cmdNv.Parameters.Add(DbHelper.Param("@TrangThai", nv.TrangThai));
            var maNV = Convert.ToInt32(cmdNv.ExecuteScalar());

            const string sqlTk = """
                INSERT INTO dbo.TaiKhoan (TenDangNhap, MatKhauHash, VaiTro, MaNV, TrangThai)
                VALUES (@TenDangNhap, @MatKhauHash, @VaiTro, @MaNV, @TrangThai);
                SELECT SCOPE_IDENTITY();
                """;
            using var cmdTk = new SqlCommand(sqlTk, conn, tran);
            cmdTk.Parameters.Add(DbHelper.Param("@TenDangNhap", tk.TenDangNhap));
            cmdTk.Parameters.Add(DbHelper.Param("@MatKhauHash", tk.MatKhauHash));
            cmdTk.Parameters.Add(DbHelper.Param("@VaiTro", tk.VaiTro));
            cmdTk.Parameters.Add(DbHelper.Param("@MaNV", maNV));
            cmdTk.Parameters.Add(DbHelper.Param("@TrangThai", tk.TrangThai));
            var maTK = Convert.ToInt32(cmdTk.ExecuteScalar());

            tran.Commit();
            return maTK;
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    public void UpdateNhanVienVaTaiKhoan(NhanVienDto nv, TaiKhoanDto tk)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var tran = conn.BeginTransaction();
        try
        {
            const string sqlNv = """
                UPDATE dbo.NhanVien
                SET HoTen = @HoTen,
                    GioiTinh = @GioiTinh,
                    NgaySinh = @NgaySinh,
                    SoDienThoai = @SoDienThoai,
                    Email = @Email,
                    DiaChi = @DiaChi,
                    CCCD = @CCCD,
                    ChucVu = @ChucVu,
                    TrangThai = @TrangThai
                WHERE MaNV = @MaNV
                """;
            using var cmdNv = new SqlCommand(sqlNv, conn, tran);
            cmdNv.Parameters.Add(DbHelper.Param("@MaNV", nv.MaNV));
            cmdNv.Parameters.Add(DbHelper.Param("@HoTen", nv.HoTen));
            cmdNv.Parameters.Add(DbHelper.Param("@GioiTinh", nv.GioiTinh));
            cmdNv.Parameters.Add(DbHelper.Param("@NgaySinh", nv.NgaySinh));
            cmdNv.Parameters.Add(DbHelper.Param("@SoDienThoai", nv.SoDienThoai));
            cmdNv.Parameters.Add(DbHelper.Param("@Email", nv.Email));
            cmdNv.Parameters.Add(DbHelper.Param("@DiaChi", nv.DiaChi));
            cmdNv.Parameters.Add(DbHelper.Param("@CCCD", nv.CCCD));
            cmdNv.Parameters.Add(DbHelper.Param("@ChucVu", nv.ChucVu));
            cmdNv.Parameters.Add(DbHelper.Param("@TrangThai", nv.TrangThai));
            cmdNv.ExecuteNonQuery();

            const string sqlTk = """
                UPDATE dbo.TaiKhoan
                SET VaiTro = @VaiTro,
                    TrangThai = @TrangThai
                WHERE MaTK = @MaTK
                """;
            using var cmdTk = new SqlCommand(sqlTk, conn, tran);
            cmdTk.Parameters.Add(DbHelper.Param("@MaTK", tk.MaTK));
            cmdTk.Parameters.Add(DbHelper.Param("@VaiTro", tk.VaiTro));
            cmdTk.Parameters.Add(DbHelper.Param("@TrangThai", tk.TrangThai));
            cmdTk.ExecuteNonQuery();

            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    public void SetAccountStatus(int maTK, bool active)
    {
        const string sql = "UPDATE dbo.TaiKhoan SET TrangThai = @TrangThai WHERE MaTK = @MaTK";
        DbHelper.ExecuteNonQuery(
            sql,
            DbHelper.Param("@TrangThai", active),
            DbHelper.Param("@MaTK", maTK));
    }

    private static TaiKhoanDto MapTaiKhoan(SqlDataReader reader) => new()
    {
        MaTK = DbHelper.GetInt32(reader, "MaTK"),
        TenDangNhap = DbHelper.GetString(reader, "TenDangNhap"),
        MatKhauHash = DbHelper.GetString(reader, "MatKhauHash"),
        VaiTro = DbHelper.GetString(reader, "VaiTro"),
        MaNV = DbHelper.GetInt32(reader, "MaNV"),
        TrangThai = DbHelper.GetBoolean(reader, "TrangThai"),
        LanDangNhapCuoi = DbHelper.GetNullableDateTime(reader, "LanDangNhapCuoi"),
        NgayTao = DbHelper.GetDateTime(reader, "NgayTao"),
        HoTenNhanVien = DbHelper.GetString(reader, "HoTen"),
        SoDienThoai = DbHelper.GetString(reader, "SoDienThoai"),
        Email = DbHelper.GetNullableString(reader, "Email"),
        ChucVu = DbHelper.GetString(reader, "ChucVu"),
        TrangThaiNhanVien = DbHelper.GetBoolean(reader, "TrangThaiNV")
    };
}
