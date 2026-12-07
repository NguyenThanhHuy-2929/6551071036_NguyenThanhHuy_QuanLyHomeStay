using Microsoft.Data.SqlClient;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.DAL;

public class DatPhongDAL
{
    public List<DatPhongDto> GetAll(string? keyword = null, string? trangThai = null, DateTime? tuNgay = null, DateTime? denNgay = null)
    {
        const string sql = """
            SELECT dp.MaDatPhong, dp.MaPhieu, dp.MaKH, kh.HoTen AS TenKhachHang, kh.SoDienThoai AS SDTKhach,
                   dp.MaNV, nv.HoTen AS TenNhanVien, dp.NgayDat, dp.NgayNhanDuKien, dp.NgayTraDuKien,
                   dp.HinhThucThue, dp.SoKhach, dp.TienCoc, dp.TrangThai, dp.GhiChu,
                   ISNULL((SELECT STRING_AGG(p.SoPhong, ', ')
                           FROM dbo.ChiTietDatPhong ct
                           INNER JOIN dbo.Phong p ON ct.MaPhong = p.MaPhong
                           WHERE ct.MaDatPhong = dp.MaDatPhong), N'') AS DanhSachPhong,
                   (SELECT MIN(ct.NgayNhanThucTe) FROM dbo.ChiTietDatPhong ct WHERE ct.MaDatPhong = dp.MaDatPhong) AS NgayNhanThucTe,
                   (SELECT MAX(ct.NgayTraThucTe) FROM dbo.ChiTietDatPhong ct WHERE ct.MaDatPhong = dp.MaDatPhong) AS NgayTraThucTe,
                   ISNULL((SELECT SUM(sd.ThanhTien) FROM dbo.SuDungDichVu sd WHERE sd.MaDatPhong = dp.MaDatPhong), 0) AS TongTienDichVu
            FROM dbo.DatPhong dp
            INNER JOIN dbo.KhachHang kh ON dp.MaKH = kh.MaKH
            INNER JOIN dbo.NhanVien nv ON dp.MaNV = nv.MaNV
            WHERE (@Keyword IS NULL
                   OR dp.MaPhieu LIKE N'%' + @Keyword + N'%'
                   OR kh.HoTen LIKE N'%' + @Keyword + N'%'
                   OR kh.SoDienThoai LIKE N'%' + @Keyword + N'%'
                   OR EXISTS (SELECT 1 FROM dbo.ChiTietDatPhong ct2
                              INNER JOIN dbo.Phong p2 ON ct2.MaPhong = p2.MaPhong
                              WHERE ct2.MaDatPhong = dp.MaDatPhong AND p2.SoPhong LIKE N'%' + @Keyword + N'%'))
              AND (@TrangThai IS NULL OR dp.TrangThai = @TrangThai)
              AND (@TuNgay IS NULL OR CAST(dp.NgayNhanDuKien AS DATE) >= CAST(@TuNgay AS DATE))
              AND (@DenNgay IS NULL OR CAST(dp.NgayNhanDuKien AS DATE) <= CAST(@DenNgay AS DATE))
            ORDER BY dp.MaDatPhong DESC
            """;

        var list = new List<DatPhongDto>();
        using var conn = DbHelper.CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add(DbHelper.Param("@Keyword", string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim()));
        cmd.Parameters.Add(DbHelper.Param("@TrangThai", string.IsNullOrWhiteSpace(trangThai) ? null : trangThai));
        cmd.Parameters.Add(DbHelper.Param("@TuNgay", tuNgay));
        cmd.Parameters.Add(DbHelper.Param("@DenNgay", denNgay));
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            list.Add(MapDatPhong(reader));
        return list;
    }

    public DatPhongDto? GetById(int maDatPhong)
    {
        const string sql = """
            SELECT dp.MaDatPhong, dp.MaPhieu, dp.MaKH, kh.HoTen AS TenKhachHang, kh.SoDienThoai AS SDTKhach,
                   dp.MaNV, nv.HoTen AS TenNhanVien, dp.NgayDat, dp.NgayNhanDuKien, dp.NgayTraDuKien,
                   dp.HinhThucThue, dp.SoKhach, dp.TienCoc, dp.TrangThai, dp.GhiChu,
                   ISNULL((SELECT STRING_AGG(p.SoPhong, ', ')
                           FROM dbo.ChiTietDatPhong ct
                           INNER JOIN dbo.Phong p ON ct.MaPhong = p.MaPhong
                           WHERE ct.MaDatPhong = dp.MaDatPhong), N'') AS DanhSachPhong,
                   (SELECT MIN(ct.NgayNhanThucTe) FROM dbo.ChiTietDatPhong ct WHERE ct.MaDatPhong = dp.MaDatPhong) AS NgayNhanThucTe,
                   (SELECT MAX(ct.NgayTraThucTe) FROM dbo.ChiTietDatPhong ct WHERE ct.MaDatPhong = dp.MaDatPhong) AS NgayTraThucTe,
                   ISNULL((SELECT SUM(sd.ThanhTien) FROM dbo.SuDungDichVu sd WHERE sd.MaDatPhong = dp.MaDatPhong), 0) AS TongTienDichVu
            FROM dbo.DatPhong dp
            INNER JOIN dbo.KhachHang kh ON dp.MaKH = kh.MaKH
            INNER JOIN dbo.NhanVien nv ON dp.MaNV = nv.MaNV
            WHERE dp.MaDatPhong = @MaDatPhong
            """;

        DatPhongDto? dto = null;
        using var conn = DbHelper.CreateConnection();
        using (var cmd = new SqlCommand(sql, conn))
        {
            cmd.Parameters.Add(DbHelper.Param("@MaDatPhong", maDatPhong));
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
                dto = MapDatPhong(reader);
        }

        if (dto is null)
            return null;

        dto.ChiTietPhongs = GetChiTietByMaDatPhong(maDatPhong, conn);
        return dto;
    }

    public List<ChiTietDatPhongDto> GetChiTietByMaDatPhong(int maDatPhong, SqlConnection? existingConn = null)
    {
        const string sql = """
            SELECT ct.MaCTDP, ct.MaDatPhong, ct.MaPhong, p.SoPhong, p.TenPhong, lp.TenLoai,
                   ct.DonGiaApDung, lp.GiaTheoNgay, lp.GiaTheoGio,
                   ct.NgayNhanThucTe, ct.NgayTraThucTe, ct.TrangThaiChiTiet, ct.GhiChu
            FROM dbo.ChiTietDatPhong ct
            INNER JOIN dbo.Phong p ON ct.MaPhong = p.MaPhong
            INNER JOIN dbo.LoaiPhong lp ON p.MaLoai = lp.MaLoai
            WHERE ct.MaDatPhong = @MaDatPhong
            ORDER BY p.SoPhong ASC
            """;

        var list = new List<ChiTietDatPhongDto>();
        var ownConn = existingConn is null;
        var conn = existingConn ?? DbHelper.CreateConnection();
        try
        {
            if (ownConn) conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add(DbHelper.Param("@MaDatPhong", maDatPhong));
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ChiTietDatPhongDto
                {
                    MaCTDP = DbHelper.GetInt32(reader, "MaCTDP"),
                    MaDatPhong = DbHelper.GetInt32(reader, "MaDatPhong"),
                    MaPhong = DbHelper.GetInt32(reader, "MaPhong"),
                    SoPhong = DbHelper.GetString(reader, "SoPhong"),
                    TenPhong = DbHelper.GetString(reader, "TenPhong"),
                    TenLoai = DbHelper.GetString(reader, "TenLoai"),
                    DonGiaApDung = DbHelper.GetDecimal(reader, "DonGiaApDung"),
                    GiaTheoNgay = DbHelper.GetDecimal(reader, "GiaTheoNgay"),
                    GiaTheoGio = DbHelper.GetDecimal(reader, "GiaTheoGio"),
                    NgayNhanThucTe = DbHelper.GetNullableDateTime(reader, "NgayNhanThucTe"),
                    NgayTraThucTe = DbHelper.GetNullableDateTime(reader, "NgayTraThucTe"),
                    TrangThaiChiTiet = DbHelper.GetString(reader, "TrangThaiChiTiet"),
                    GhiChu = DbHelper.GetNullableString(reader, "GhiChu")
                });
            }
        }
        finally
        {
            if (ownConn) conn.Dispose();
        }
        return list;
    }

    public bool IsRoomAvailable(int maPhong, DateTime ngayNhan, DateTime ngayTra, int? excludeMaDatPhong = null)
    {
        const string sql = """
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM dbo.Phong WHERE MaPhong = @MaPhong AND TrangThai = N'Bảo trì'
            ) THEN 0
            WHEN EXISTS (
                SELECT 1
                FROM dbo.ChiTietDatPhong ct
                INNER JOIN dbo.DatPhong dp ON ct.MaDatPhong = dp.MaDatPhong
                WHERE ct.MaPhong = @MaPhong
                  AND (@ExcludeMaDatPhong IS NULL OR dp.MaDatPhong <> @ExcludeMaDatPhong)
                  AND dp.TrangThai IN (N'Đã đặt', N'Đã nhận phòng')
                  AND ct.TrangThaiChiTiet IN (N'Chờ nhận phòng', N'Đang ở')
                  AND dp.NgayNhanDuKien < @NgayTra
                  AND dp.NgayTraDuKien > @NgayNhan
            ) THEN 0 ELSE 1 END
            """;

        var result = Convert.ToInt32(DbHelper.ExecuteScalar(
            sql,
            DbHelper.Param("@MaPhong", maPhong),
            DbHelper.Param("@NgayNhan", ngayNhan),
            DbHelper.Param("@NgayTra", ngayTra),
            DbHelper.Param("@ExcludeMaDatPhong", excludeMaDatPhong)));
        return result == 1;
    }

    public int CreateBooking(DatPhongDto dto, bool nhanPhongNgay)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var tran = conn.BeginTransaction();
        try
        {
            var trangThaiDP = nhanPhongNgay ? AppConstants.TrangThaiDatPhong.DaNhanPhong : AppConstants.TrangThaiDatPhong.DaDat;
            var trangThaiCT = nhanPhongNgay ? "Đang ở" : "Chờ nhận phòng";
            DateTime? ngayNhanThucTe = nhanPhongNgay ? DateTime.Now : null;

            const string sqlDP = """
                INSERT INTO dbo.DatPhong (MaPhieu, MaKH, MaNV, NgayNhanDuKien, NgayTraDuKien, HinhThucThue, SoKhach, TienCoc, TrangThai, GhiChu)
                VALUES (@MaPhieu, @MaKH, @MaNV, @NgayNhanDuKien, @NgayTraDuKien, @HinhThucThue, @SoKhach, @TienCoc, @TrangThai, @GhiChu);
                SELECT SCOPE_IDENTITY();
                """;
            using var cmdDP = new SqlCommand(sqlDP, conn, tran);
            cmdDP.Parameters.Add(DbHelper.Param("@MaPhieu", dto.MaPhieu));
            cmdDP.Parameters.Add(DbHelper.Param("@MaKH", dto.MaKH));
            cmdDP.Parameters.Add(DbHelper.Param("@MaNV", dto.MaNV));
            cmdDP.Parameters.Add(DbHelper.Param("@NgayNhanDuKien", dto.NgayNhanDuKien));
            cmdDP.Parameters.Add(DbHelper.Param("@NgayTraDuKien", dto.NgayTraDuKien));
            cmdDP.Parameters.Add(DbHelper.Param("@HinhThucThue", dto.HinhThucThue));
            cmdDP.Parameters.Add(DbHelper.Param("@SoKhach", dto.SoKhach));
            cmdDP.Parameters.Add(DbHelper.Param("@TienCoc", dto.TienCoc));
            cmdDP.Parameters.Add(DbHelper.Param("@TrangThai", trangThaiDP));
            cmdDP.Parameters.Add(DbHelper.Param("@GhiChu", dto.GhiChu));
            var maDatPhong = Convert.ToInt32(cmdDP.ExecuteScalar());

            const string sqlCT = """
                INSERT INTO dbo.ChiTietDatPhong (MaDatPhong, MaPhong, DonGiaApDung, NgayNhanThucTe, TrangThaiChiTiet, GhiChu)
                VALUES (@MaDatPhong, @MaPhong, @DonGiaApDung, @NgayNhanThucTe, @TrangThaiChiTiet, @GhiChu)
                """;
            const string sqlUpdatePhongCheckIn = """
                UPDATE dbo.Phong SET TrangThai = N'Đang sử dụng' WHERE MaPhong = @MaPhong
                """;
            const string sqlUpdatePhongReserved = """
                UPDATE dbo.Phong SET TrangThai = N'Đã đặt trước'
                WHERE MaPhong = @MaPhong AND TrangThai = N'Trống'
                """;

            foreach (var ct in dto.ChiTietPhongs)
            {
                using var cmdCT = new SqlCommand(sqlCT, conn, tran);
                cmdCT.Parameters.Add(DbHelper.Param("@MaDatPhong", maDatPhong));
                cmdCT.Parameters.Add(DbHelper.Param("@MaPhong", ct.MaPhong));
                cmdCT.Parameters.Add(DbHelper.Param("@DonGiaApDung", ct.DonGiaApDung));
                cmdCT.Parameters.Add(DbHelper.Param("@NgayNhanThucTe", ngayNhanThucTe));
                cmdCT.Parameters.Add(DbHelper.Param("@TrangThaiChiTiet", trangThaiCT));
                cmdCT.Parameters.Add(DbHelper.Param("@GhiChu", ct.GhiChu));
                cmdCT.ExecuteNonQuery();

                using var cmdP = new SqlCommand(nhanPhongNgay ? sqlUpdatePhongCheckIn : sqlUpdatePhongReserved, conn, tran);
                cmdP.Parameters.Add(DbHelper.Param("@MaPhong", ct.MaPhong));
                cmdP.ExecuteNonQuery();
            }

            tran.Commit();
            return maDatPhong;
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    public void CheckIn(int maDatPhong, DateTime thoiGianNhan)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var tran = conn.BeginTransaction();
        try
        {
            const string sqlDP = "UPDATE dbo.DatPhong SET TrangThai = N'Đã nhận phòng' WHERE MaDatPhong = @MaDatPhong";
            using (var cmd = new SqlCommand(sqlDP, conn, tran))
            {
                cmd.Parameters.Add(DbHelper.Param("@MaDatPhong", maDatPhong));
                cmd.ExecuteNonQuery();
            }

            const string sqlCT = """
                UPDATE dbo.ChiTietDatPhong
                SET NgayNhanThucTe = @ThoiGianNhan, TrangThaiChiTiet = N'Đang ở'
                WHERE MaDatPhong = @MaDatPhong AND TrangThaiChiTiet = N'Chờ nhận phòng'
                """;
            using (var cmd = new SqlCommand(sqlCT, conn, tran))
            {
                cmd.Parameters.Add(DbHelper.Param("@ThoiGianNhan", thoiGianNhan));
                cmd.Parameters.Add(DbHelper.Param("@MaDatPhong", maDatPhong));
                cmd.ExecuteNonQuery();
            }

            const string sqlPhong = """
                UPDATE dbo.Phong
                SET TrangThai = N'Đang sử dụng'
                WHERE MaPhong IN (SELECT MaPhong FROM dbo.ChiTietDatPhong WHERE MaDatPhong = @MaDatPhong)
                """;
            using (var cmd = new SqlCommand(sqlPhong, conn, tran))
            {
                cmd.Parameters.Add(DbHelper.Param("@MaDatPhong", maDatPhong));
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

    public void CancelBooking(int maDatPhong, string? lyDo)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var tran = conn.BeginTransaction();
        try
        {
            const string sqlDP = """
                UPDATE dbo.DatPhong
                SET TrangThai = N'Đã hủy',
                    GhiChu = CASE WHEN @LyDo IS NULL THEN GhiChu ELSE CONCAT(ISNULL(GhiChu, N''), N' [Hủy: ', @LyDo, N']') END
                WHERE MaDatPhong = @MaDatPhong
                """;
            using (var cmd = new SqlCommand(sqlDP, conn, tran))
            {
                cmd.Parameters.Add(DbHelper.Param("@MaDatPhong", maDatPhong));
                cmd.Parameters.Add(DbHelper.Param("@LyDo", string.IsNullOrWhiteSpace(lyDo) ? null : lyDo.Trim()));
                cmd.ExecuteNonQuery();
            }

            const string sqlCT = """
                UPDATE dbo.ChiTietDatPhong
                SET TrangThaiChiTiet = N'Đã hủy'
                WHERE MaDatPhong = @MaDatPhong
                """;
            using (var cmd = new SqlCommand(sqlCT, conn, tran))
            {
                cmd.Parameters.Add(DbHelper.Param("@MaDatPhong", maDatPhong));
                cmd.ExecuteNonQuery();
            }

            const string sqlPhong = """
                UPDATE dbo.Phong
                SET TrangThai = N'Trống'
                WHERE TrangThai = N'Đã đặt trước'
                  AND MaPhong IN (SELECT MaPhong FROM dbo.ChiTietDatPhong WHERE MaDatPhong = @MaDatPhong)
                  AND NOT EXISTS (
                      SELECT 1 FROM dbo.ChiTietDatPhong ct2
                      INNER JOIN dbo.DatPhong dp2 ON ct2.MaDatPhong = dp2.MaDatPhong
                      WHERE ct2.MaPhong = dbo.Phong.MaPhong
                        AND dp2.MaDatPhong <> @MaDatPhong
                        AND dp2.TrangThai = N'Đã đặt'
                  )
                """;
            using (var cmd = new SqlCommand(sqlPhong, conn, tran))
            {
                cmd.Parameters.Add(DbHelper.Param("@MaDatPhong", maDatPhong));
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

    public int CheckOutAndCreateInvoice(
        DatPhongDto booking,
        DateTime thoiGianTra,
        string trangThaiPhongSauTra,
        HoaDonDto hoaDon)
    {
        using var conn = DbHelper.CreateConnection();
        conn.Open();
        using var tran = conn.BeginTransaction();
        try
        {
            const string sqlDP = "UPDATE dbo.DatPhong SET TrangThai = N'Đã trả phòng' WHERE MaDatPhong = @MaDatPhong";
            using (var cmd = new SqlCommand(sqlDP, conn, tran))
            {
                cmd.Parameters.Add(DbHelper.Param("@MaDatPhong", booking.MaDatPhong));
                cmd.ExecuteNonQuery();
            }

            const string sqlCT = """
                UPDATE dbo.ChiTietDatPhong
                SET NgayTraThucTe = @NgayTraThucTe,
                    NgayNhanThucTe = ISNULL(NgayNhanThucTe, @NgayNhanFallback),
                    TrangThaiChiTiet = N'Đã trả phòng'
                WHERE MaDatPhong = @MaDatPhong
                """;
            using (var cmd = new SqlCommand(sqlCT, conn, tran))
            {
                cmd.Parameters.Add(DbHelper.Param("@NgayTraThucTe", thoiGianTra));
                cmd.Parameters.Add(DbHelper.Param("@NgayNhanFallback", booking.NgayNhanDuKien));
                cmd.Parameters.Add(DbHelper.Param("@MaDatPhong", booking.MaDatPhong));
                cmd.ExecuteNonQuery();
            }

            const string sqlPhong = """
                UPDATE dbo.Phong
                SET TrangThai = @TrangThaiPhong
                WHERE MaPhong IN (SELECT MaPhong FROM dbo.ChiTietDatPhong WHERE MaDatPhong = @MaDatPhong)
                """;
            using (var cmd = new SqlCommand(sqlPhong, conn, tran))
            {
                cmd.Parameters.Add(DbHelper.Param("@TrangThaiPhong", trangThaiPhongSauTra));
                cmd.Parameters.Add(DbHelper.Param("@MaDatPhong", booking.MaDatPhong));
                cmd.ExecuteNonQuery();
            }

            const string sqlHD = """
                INSERT INTO dbo.HoaDon (SoHoaDon, MaDatPhong, MaKH, MaNV, NgayLap, TongTienPhong, TongTienDichVu, PhuPhi, GiamGia, TienCocTru, TongThanhToan, TrangThai, GhiChu)
                VALUES (@SoHoaDon, @MaDatPhong, @MaKH, @MaNV, @NgayLap, @TongTienPhong, @TongTienDichVu, @PhuPhi, @GiamGia, @TienCocTru, @TongThanhToan, @TrangThai, @GhiChu);
                SELECT SCOPE_IDENTITY();
                """;
            int maHD;
            using (var cmd = new SqlCommand(sqlHD, conn, tran))
            {
                cmd.Parameters.Add(DbHelper.Param("@SoHoaDon", hoaDon.SoHoaDon));
                cmd.Parameters.Add(DbHelper.Param("@MaDatPhong", hoaDon.MaDatPhong));
                cmd.Parameters.Add(DbHelper.Param("@MaKH", hoaDon.MaKH));
                cmd.Parameters.Add(DbHelper.Param("@MaNV", hoaDon.MaNV));
                cmd.Parameters.Add(DbHelper.Param("@NgayLap", hoaDon.NgayLap));
                cmd.Parameters.Add(DbHelper.Param("@TongTienPhong", hoaDon.TongTienPhong));
                cmd.Parameters.Add(DbHelper.Param("@TongTienDichVu", hoaDon.TongTienDichVu));
                cmd.Parameters.Add(DbHelper.Param("@PhuPhi", hoaDon.PhuPhi));
                cmd.Parameters.Add(DbHelper.Param("@GiamGia", hoaDon.GiamGia));
                cmd.Parameters.Add(DbHelper.Param("@TienCocTru", hoaDon.TienCocTru));
                cmd.Parameters.Add(DbHelper.Param("@TongThanhToan", hoaDon.TongThanhToan));
                cmd.Parameters.Add(DbHelper.Param("@TrangThai", hoaDon.TrangThai));
                cmd.Parameters.Add(DbHelper.Param("@GhiChu", hoaDon.GhiChu));
                maHD = Convert.ToInt32(cmd.ExecuteScalar());
            }

            const string sqlCTHD = """
                INSERT INTO dbo.ChiTietHoaDon (MaHD, LoaiKhoan, NoiDung, SoLuong, DonGia, ThanhTien)
                VALUES (@MaHD, @LoaiKhoan, @NoiDung, @SoLuong, @DonGia, @ThanhTien)
                """;
            foreach (var item in hoaDon.ChiTietHoaDons)
            {
                using var cmd = new SqlCommand(sqlCTHD, conn, tran);
                cmd.Parameters.Add(DbHelper.Param("@MaHD", maHD));
                cmd.Parameters.Add(DbHelper.Param("@LoaiKhoan", item.LoaiKhoan));
                cmd.Parameters.Add(DbHelper.Param("@NoiDung", item.NoiDung));
                cmd.Parameters.Add(DbHelper.Param("@SoLuong", item.SoLuong));
                cmd.Parameters.Add(DbHelper.Param("@DonGia", item.DonGia));
                cmd.Parameters.Add(DbHelper.Param("@ThanhTien", item.ThanhTien));
                cmd.ExecuteNonQuery();
            }

            tran.Commit();
            return maHD;
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    private static DatPhongDto MapDatPhong(SqlDataReader reader) => new()
    {
        MaDatPhong = DbHelper.GetInt32(reader, "MaDatPhong"),
        MaPhieu = DbHelper.GetString(reader, "MaPhieu"),
        MaKH = DbHelper.GetInt32(reader, "MaKH"),
        TenKhachHang = DbHelper.GetString(reader, "TenKhachHang"),
        SoDienThoaiKhach = DbHelper.GetString(reader, "SDTKhach"),
        MaNV = DbHelper.GetInt32(reader, "MaNV"),
        TenNhanVien = DbHelper.GetString(reader, "TenNhanVien"),
        NgayDat = DbHelper.GetDateTime(reader, "NgayDat"),
        NgayNhanDuKien = DbHelper.GetDateTime(reader, "NgayNhanDuKien"),
        NgayTraDuKien = DbHelper.GetDateTime(reader, "NgayTraDuKien"),
        HinhThucThue = DbHelper.GetString(reader, "HinhThucThue"),
        SoKhach = DbHelper.GetInt32(reader, "SoKhach"),
        TienCoc = DbHelper.GetDecimal(reader, "TienCoc"),
        TrangThai = DbHelper.GetString(reader, "TrangThai"),
        GhiChu = DbHelper.GetNullableString(reader, "GhiChu"),
        DanhSachPhong = DbHelper.GetString(reader, "DanhSachPhong"),
        NgayNhanThucTe = DbHelper.GetNullableDateTime(reader, "NgayNhanThucTe"),
        NgayTraThucTe = DbHelper.GetNullableDateTime(reader, "NgayTraThucTe"),
        TongTienDichVu = DbHelper.GetDecimal(reader, "TongTienDichVu")
    };
}
