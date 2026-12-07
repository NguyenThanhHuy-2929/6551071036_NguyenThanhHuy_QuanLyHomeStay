using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.BLL;

public class BusinessException(string message) : Exception(message);

public static class SessionContext
{
    public static UserSessionDto? CurrentUser { get; private set; }

    public static void SetUser(UserSessionDto user) => CurrentUser = user;

    public static void Clear() => CurrentUser = null;

    public static UserSessionDto RequireLogin()
    {
        return CurrentUser ?? throw new BusinessException("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.");
    }

    public static UserSessionDto RequireAdmin()
    {
        var user = RequireLogin();
        if (!user.IsAdmin)
            throw new BusinessException("Bạn không có quyền quản trị viên để thực hiện chức năng này.");
        return user;
    }
}
