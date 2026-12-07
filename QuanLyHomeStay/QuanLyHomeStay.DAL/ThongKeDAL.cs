using Microsoft.Data.SqlClient;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.DAL;

public class ThongKeDAL
{
    public DashboardSummaryDto GetDashboardSummary()
    {
        const string sql = """
            SELECT
                (SELECT COUNT(1) FROM dbo.Phong) AS TongSoPhong,
                (SELECT COUNT(1) FROM dbo.Phong WHERE TrangThai = N'Đang sử dụng') AS PhongDangSuDung,
                (SELECT COUNT(1) FROM dbo.Phong WHERE TrangThai = N'Trống') AS PhongConTrong,
                (SELECT COUNT(1) FROM dbo.Phong WHERE TrangThai = N'Đã đặt trước') AS PhongDaDatTruoc,
                (SELECT COUNT(1) FROM dbo.Phong WHERE TrangThai = N'Đang dọn dẹp') AS PhongDangDonDep,
                (SELECT COUNT(1) FROM dbo.Phong WHERE TrangThai = N'Bảo trì') AS PhongBaoTri,
                ISNULL((SELECT SUM(tt.SoTien) FROM dbo.ThanhToan tt WHERE CAST(tt.NgayThanhToan AS DATE) = CAST(GETDATE() AS DATE)), 0) AS DoanhThuHomNay,
                ISNULL((SELECT SUM(dp.SoKhach) FROM dbo.DatPhong dp WHERE CAST(dp.NgayNhanDuKien AS DATE) = CAST(GETDATE() AS DATE) AND dp.TrangThai <> N'Đã hủy'), 0) AS LuotKhachHomNay
            """;

        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return new DashboardSummaryDto();

        return new DashboardSummaryDto
        {
            TongSoPhong = DbHelper.GetInt32(reader, "TongSoPhong"),
            PhongDangSuDung = DbHelper.GetInt32(reader, "PhongDangSuDung"),
            PhongConTrong = DbHelper.GetInt32(reader, "PhongConTrong"),
            PhongDaDatTruoc = DbHelper.GetInt32(reader, "PhongDaDatTruoc"),
            PhongDangDonDep = DbHelper.GetInt32(reader, "PhongDangDonDep"),
            PhongBaoTri = DbHelper.GetInt32(reader, "PhongBaoTri"),
            DoanhThuHomNay = DbHelper.GetDecimal(reader, "DoanhThuHomNay"),
            LuotKhachHomNay = DbHelper.GetInt32(reader, "LuotKhachHomNay")
        };
    }

    public List<RevenueStatDto> GetRevenueByDay(DateTime tuNgay, DateTime denNgay)
    {
        const string sql = """
            SELECT CONVERT(VARCHAR(10), CAST(NgayLap AS DATE), 103) AS NhanThoiGian,
                   CAST(NgayLap AS DATE) AS NgaySort,
                   ISNULL(SUM(TongThanhToan), 0) AS DoanhThu,
                   COUNT(1) AS SoHoaDon
            FROM dbo.HoaDon
            WHERE TrangThai <> N'Đã hủy'
              AND CAST(NgayLap AS DATE) >= CAST(@TuNgay AS DATE)
              AND CAST(NgayLap AS DATE) <= CAST(@DenNgay AS DATE)
            GROUP BY CAST(NgayLap AS DATE)
            ORDER BY NgaySort ASC
            """;

        var list = new List<RevenueStatDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@TuNgay", tuNgay));
        cmd.Parameters.Add(DbHelper.Param("@DenNgay", denNgay));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new RevenueStatDto
            {
                NhanThoiGian = DbHelper.GetString(reader, "NhanThoiGian"),
                DoanhThu = DbHelper.GetDecimal(reader, "DoanhThu"),
                SoHoaDon = DbHelper.GetInt32(reader, "SoHoaDon")
            });
        }
        return list;
    }

    public List<RevenueStatDto> GetRevenueByMonth(int nam)
    {
        const string sql = """
            SELECT CONCAT(N'Tháng ', MONTH(NgayLap)) AS NhanThoiGian,
                   MONTH(NgayLap) AS ThangSort,
                   ISNULL(SUM(TongThanhToan), 0) AS DoanhThu,
                   COUNT(1) AS SoHoaDon
            FROM dbo.HoaDon
            WHERE TrangThai <> N'Đã hủy'
              AND YEAR(NgayLap) = @Nam
            GROUP BY MONTH(NgayLap)
            ORDER BY ThangSort ASC
            """;

        var list = new List<RevenueStatDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@Nam", nam));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new RevenueStatDto
            {
                NhanThoiGian = DbHelper.GetString(reader, "NhanThoiGian"),
                DoanhThu = DbHelper.GetDecimal(reader, "DoanhThu"),
                SoHoaDon = DbHelper.GetInt32(reader, "SoHoaDon")
            });
        }
        return list;
    }

    public List<RevenueStatDto> GetRevenueByYear()
    {
        const string sql = """
            SELECT CAST(YEAR(NgayLap) AS NVARCHAR(10)) AS NhanThoiGian,
                   YEAR(NgayLap) AS NamSort,
                   ISNULL(SUM(TongThanhToan), 0) AS DoanhThu,
                   COUNT(1) AS SoHoaDon
            FROM dbo.HoaDon
            WHERE TrangThai <> N'Đã hủy'
            GROUP BY YEAR(NgayLap)
            ORDER BY NamSort ASC
            """;

        var list = new List<RevenueStatDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new RevenueStatDto
            {
                NhanThoiGian = DbHelper.GetString(reader, "NhanThoiGian"),
                DoanhThu = DbHelper.GetDecimal(reader, "DoanhThu"),
                SoHoaDon = DbHelper.GetInt32(reader, "SoHoaDon")
            });
        }
        return list;
    }

    public List<RoomStatusStatDto> GetRoomStatusStats()
    {
        const string sql = """
            SELECT TrangThai, COUNT(1) AS SoLuong
            FROM dbo.Phong
            GROUP BY TrangThai
            ORDER BY SoLuong DESC
            """;

        var list = new List<RoomStatusStatDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new RoomStatusStatDto
            {
                TrangThai = DbHelper.GetString(reader, "TrangThai"),
                SoLuong = DbHelper.GetInt32(reader, "SoLuong")
            });
        }
        return list;
    }

    public List<TopRoomStatDto> GetTopRooms(DateTime tuNgay, DateTime denNgay, int topN = 10)
    {
        const string sql = """
            SELECT TOP (@TopN) p.SoPhong, p.TenPhong, lp.TenLoai,
                   COUNT(ct.MaCTDP) AS SoLuotThue,
                   ISNULL(SUM(ct.DonGiaApDung), 0) AS TongDoanhThu
            FROM dbo.ChiTietDatPhong ct
            INNER JOIN dbo.DatPhong dp ON ct.MaDatPhong = dp.MaDatPhong
            INNER JOIN dbo.Phong p ON ct.MaPhong = p.MaPhong
            INNER JOIN dbo.LoaiPhong lp ON p.MaLoai = lp.MaLoai
            WHERE dp.TrangThai <> N'Đã hủy'
              AND CAST(dp.NgayDat AS DATE) >= CAST(@TuNgay AS DATE)
              AND CAST(dp.NgayDat AS DATE) <= CAST(@DenNgay AS DATE)
            GROUP BY p.SoPhong, p.TenPhong, lp.TenLoai
            ORDER BY SoLuotThue DESC, TongDoanhThu DESC
            """;

        var list = new List<TopRoomStatDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@TopN", topN));
        cmd.Parameters.Add(DbHelper.Param("@TuNgay", tuNgay));
        cmd.Parameters.Add(DbHelper.Param("@DenNgay", denNgay));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new TopRoomStatDto
            {
                SoPhong = DbHelper.GetString(reader, "SoPhong"),
                TenPhong = DbHelper.GetString(reader, "TenPhong"),
                TenLoai = DbHelper.GetString(reader, "TenLoai"),
                SoLuotThue = DbHelper.GetInt32(reader, "SoLuotThue"),
                TongDoanhThu = DbHelper.GetDecimal(reader, "TongDoanhThu")
            });
        }
        return list;
    }

    public List<TopServiceStatDto> GetTopServices(DateTime tuNgay, DateTime denNgay, int topN = 10)
    {
        const string sql = """
            SELECT TOP (@TopN) dv.TenDV, dv.LoaiDV,
                   ISNULL(SUM(sd.SoLuong), 0) AS TongSoLuong,
                   ISNULL(SUM(sd.ThanhTien), 0) AS TongThanhTien
            FROM dbo.SuDungDichVu sd
            INNER JOIN dbo.DichVu dv ON sd.MaDV = dv.MaDV
            WHERE CAST(sd.ThoiGianSuDung AS DATE) >= CAST(@TuNgay AS DATE)
              AND CAST(sd.ThoiGianSuDung AS DATE) <= CAST(@DenNgay AS DATE)
            GROUP BY dv.TenDV, dv.LoaiDV
            ORDER BY TongSoLuong DESC, TongThanhTien DESC
            """;

        var list = new List<TopServiceStatDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@TopN", topN));
        cmd.Parameters.Add(DbHelper.Param("@TuNgay", tuNgay));
        cmd.Parameters.Add(DbHelper.Param("@DenNgay", denNgay));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new TopServiceStatDto
            {
                TenDV = DbHelper.GetString(reader, "TenDV"),
                LoaiDV = DbHelper.GetString(reader, "LoaiDV"),
                TongSoLuong = DbHelper.GetInt32(reader, "TongSoLuong"),
                TongThanhTien = DbHelper.GetDecimal(reader, "TongThanhTien")
            });
        }
        return list;
    }

    public (int SoLuotDat, int TongSoKhach) GetGuestStats(DateTime tuNgay, DateTime denNgay)
    {
        const string sql = """
            SELECT COUNT(1) AS SoLuotDat, ISNULL(SUM(SoKhach), 0) AS TongSoKhach
            FROM dbo.DatPhong
            WHERE TrangThai <> N'Đã hủy'
              AND CAST(NgayNhanDuKien AS DATE) >= CAST(@TuNgay AS DATE)
              AND CAST(NgayNhanDuKien AS DATE) <= CAST(@DenNgay AS DATE)
            """;

        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@TuNgay", tuNgay));
        cmd.Parameters.Add(DbHelper.Param("@DenNgay", denNgay));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return (0, 0);

        return (DbHelper.GetInt32(reader, "SoLuotDat"), DbHelper.GetInt32(reader, "TongSoKhach"));
    }
}
