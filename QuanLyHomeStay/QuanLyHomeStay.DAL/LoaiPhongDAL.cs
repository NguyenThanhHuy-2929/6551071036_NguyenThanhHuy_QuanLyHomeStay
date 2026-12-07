using Microsoft.Data.SqlClient;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.DAL;

public class LoaiPhongDAL
{
    public List<LoaiPhongDto> GetAll(string? keyword = null)
    {
        const string sql = """
            SELECT lp.MaLoai, lp.TenLoai, lp.GiaTheoNgay, lp.GiaTheoGio, lp.SucChuaToiDa,
                   lp.TienNghi, lp.MoTa, COUNT(p.MaPhong) AS SoPhongHienCo
            FROM dbo.LoaiPhong lp
            LEFT JOIN dbo.Phong p ON lp.MaLoai = p.MaLoai
            WHERE (@Keyword IS NULL OR lp.TenLoai LIKE N'%' + @Keyword + N'%' OR lp.TienNghi LIKE N'%' + @Keyword + N'%')
            GROUP BY lp.MaLoai, lp.TenLoai, lp.GiaTheoNgay, lp.GiaTheoGio, lp.SucChuaToiDa, lp.TienNghi, lp.MoTa
            ORDER BY lp.GiaTheoNgay ASC
            """;

        var list = new List<LoaiPhongDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@Keyword", string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim()));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new LoaiPhongDto
            {
                MaLoai = DbHelper.GetInt32(reader, "MaLoai"),
                TenLoai = DbHelper.GetString(reader, "TenLoai"),
                GiaTheoNgay = DbHelper.GetDecimal(reader, "GiaTheoNgay"),
                GiaTheoGio = DbHelper.GetDecimal(reader, "GiaTheoGio"),
                SucChuaToiDa = DbHelper.GetInt32(reader, "SucChuaToiDa"),
                TienNghi = DbHelper.GetNullableString(reader, "TienNghi"),
                MoTa = DbHelper.GetNullableString(reader, "MoTa"),
                SoPhongHienCo = DbHelper.GetInt32(reader, "SoPhongHienCo")
            });
        }
        return list;
    }

    public bool TenLoaiExists(string tenLoai, int? excludeMaLoai = null)
    {
        const string sql = """
            SELECT COUNT(1) FROM dbo.LoaiPhong
            WHERE TenLoai = @TenLoai AND (@ExcludeMaLoai IS NULL OR MaLoai <> @ExcludeMaLoai)
            """;
        var count = Convert.ToInt32(DbHelper.ExecuteScalar(
            sql,
            DbHelper.Param("@TenLoai", tenLoai),
            DbHelper.Param("@ExcludeMaLoai", excludeMaLoai)));
        return count > 0;
    }

    public int Insert(LoaiPhongDto dto)
    {
        const string sql = """
            INSERT INTO dbo.LoaiPhong (TenLoai, GiaTheoNgay, GiaTheoGio, SucChuaToiDa, TienNghi, MoTa)
            VALUES (@TenLoai, @GiaTheoNgay, @GiaTheoGio, @SucChuaToiDa, @TienNghi, @MoTa);
            SELECT SCOPE_IDENTITY();
            """;
        var id = DbHelper.ExecuteScalar(
            sql,
            DbHelper.Param("@TenLoai", dto.TenLoai),
            DbHelper.Param("@GiaTheoNgay", dto.GiaTheoNgay),
            DbHelper.Param("@GiaTheoGio", dto.GiaTheoGio),
            DbHelper.Param("@SucChuaToiDa", dto.SucChuaToiDa),
            DbHelper.Param("@TienNghi", dto.TienNghi),
            DbHelper.Param("@MoTa", dto.MoTa));
        return Convert.ToInt32(id);
    }

    public void Update(LoaiPhongDto dto)
    {
        const string sql = """
            UPDATE dbo.LoaiPhong
            SET TenLoai = @TenLoai,
                GiaTheoNgay = @GiaTheoNgay,
                GiaTheoGio = @GiaTheoGio,
                SucChuaToiDa = @SucChuaToiDa,
                TienNghi = @TienNghi,
                MoTa = @MoTa
            WHERE MaLoai = @MaLoai
            """;
        DbHelper.ExecuteNonQuery(
            sql,
            DbHelper.Param("@MaLoai", dto.MaLoai),
            DbHelper.Param("@TenLoai", dto.TenLoai),
            DbHelper.Param("@GiaTheoNgay", dto.GiaTheoNgay),
            DbHelper.Param("@GiaTheoGio", dto.GiaTheoGio),
            DbHelper.Param("@SucChuaToiDa", dto.SucChuaToiDa),
            DbHelper.Param("@TienNghi", dto.TienNghi),
            DbHelper.Param("@MoTa", dto.MoTa));
    }

    public bool IsInUse(int maLoai)
    {
        const string sql = "SELECT COUNT(1) FROM dbo.Phong WHERE MaLoai = @MaLoai";
        return Convert.ToInt32(DbHelper.ExecuteScalar(sql, DbHelper.Param("@MaLoai", maLoai))) > 0;
    }

    public void Delete(int maLoai)
    {
        const string sql = "DELETE FROM dbo.LoaiPhong WHERE MaLoai = @MaLoai";
        DbHelper.ExecuteNonQuery(sql, DbHelper.Param("@MaLoai", maLoai));
    }
}
