namespace QuanLyHomeStay.DTO;

public static class AppConstants
{
    public static class VaiTro
    {
        public const string Admin = "Admin";
        public const string NhanVien = "NhanVien";
    }

    public static class TrangThaiPhong
    {
        public const string Trong = "Trống";
        public const string DangSuDung = "Đang sử dụng";
        public const string DaDatTruoc = "Đã đặt trước";
        public const string DangDonDep = "Đang dọn dẹp";
        public const string BaoTri = "Bảo trì";

        public static readonly string[] TatCa =
        [
            Trong,
            DangSuDung,
            DaDatTruoc,
            DangDonDep,
            BaoTri
        ];
    }

    public static class TrangThaiDatPhong
    {
        public const string DaDat = "Đã đặt";
        public const string DaNhanPhong = "Đã nhận phòng";
        public const string DaTraPhong = "Đã trả phòng";
        public const string DaHuy = "Đã hủy";

        public static readonly string[] TatCa =
        [
            DaDat,
            DaNhanPhong,
            DaTraPhong,
            DaHuy
        ];
    }

    public static class HinhThucThue
    {
        public const string TheoNgay = "Theo ngày";
        public const string TheoGio = "Theo giờ";

        public static readonly string[] TatCa = [TheoNgay, TheoGio];
    }

    public static class PhuongThucThanhToan
    {
        public const string TienMat = "Tiền mặt";
        public const string ChuyenKhoan = "Chuyển khoản";
        public const string The = "Thẻ";
        public const string ViDienTu = "Ví điện tử";

        public static readonly string[] TatCa =
        [
            TienMat,
            ChuyenKhoan,
            The,
            ViDienTu
        ];
    }

    public static class TrangThaiHoaDon
    {
        public const string ChuaThanhToan = "Chưa thanh toán";
        public const string DaThanhToan = "Đã thanh toán";
        public const string ThanhToanMotPhan = "Thanh toán một phần";
        public const string DaHuy = "Đã hủy";
    }
}
