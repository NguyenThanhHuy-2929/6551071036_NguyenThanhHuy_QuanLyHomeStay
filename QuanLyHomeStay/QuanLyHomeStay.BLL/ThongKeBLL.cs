using QuanLyHomeStay.DAL;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.BLL;

public class ThongKeBLL
{
    private readonly ThongKeDAL _dal = new();

    public DashboardSummaryDto GetDashboardSummary() => _dal.GetDashboardSummary();

    public List<RevenueStatDto> GetRevenueByDay(DateTime tuNgay, DateTime denNgay) =>
        _dal.GetRevenueByDay(tuNgay, denNgay);

    public List<RevenueStatDto> GetRevenueByMonth(int nam) =>
        _dal.GetRevenueByMonth(nam);

    public List<RevenueStatDto> GetRevenueByYear() =>
        _dal.GetRevenueByYear();

    public List<RoomStatusStatDto> GetRoomStatusStats() =>
        _dal.GetRoomStatusStats();

    public List<TopRoomStatDto> GetTopRooms(DateTime tuNgay, DateTime denNgay, int topN = 10) =>
        _dal.GetTopRooms(tuNgay, denNgay, topN);

    public List<TopServiceStatDto> GetTopServices(DateTime tuNgay, DateTime denNgay, int topN = 10) =>
        _dal.GetTopServices(tuNgay, denNgay, topN);

    public (int SoLuotDat, int TongSoKhach) GetGuestStats(DateTime tuNgay, DateTime denNgay) =>
        _dal.GetGuestStats(tuNgay, denNgay);
}
