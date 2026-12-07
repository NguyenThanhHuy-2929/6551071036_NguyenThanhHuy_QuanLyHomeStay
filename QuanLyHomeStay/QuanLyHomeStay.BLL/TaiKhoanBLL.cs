using QuanLyHomeStay.DAL;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.BLL;

public class TaiKhoanBLL
{
    private readonly TaiKhoanDAL _dal = new();

    public UserSessionDto Login(string username, string password)
    {
        ValidationHelper.RequireNotEmpty(username, "Tên đăng nhập");
        ValidationHelper.RequireNotEmpty(password, "Mật khẩu");

        var tk = _dal.GetByUsername(username.Trim());
        if (tk is null || !PasswordHasher.VerifyPassword(password, tk.MatKhauHash))
            throw new BusinessException("Tên đăng nhập hoặc mật khẩu không chính xác.");

        if (!tk.TrangThai || !tk.TrangThaiNhanVien)
            throw new BusinessException("Tài khoản hoặc nhân viên này đang bị khóa. Vui lòng liên hệ quản trị viên.");

        _dal.UpdateLastLogin(tk.MaTK);

        var session = new UserSessionDto
        {
            MaTK = tk.MaTK,
            MaNV = tk.MaNV,
            TenDangNhap = tk.TenDangNhap,
            HoTen = tk.HoTenNhanVien,
            VaiTro = tk.VaiTro,
            ChucVu = tk.ChucVu
        };
        SessionContext.SetUser(session);
        return session;
    }

    public void Logout() => SessionContext.Clear();

    public void ChangePassword(int maTK, string oldPassword, string newPassword, string confirmPassword)
    {
        ValidationHelper.RequireNotEmpty(oldPassword, "Mật khẩu hiện tại");
        ValidationHelper.RequireNotEmpty(newPassword, "Mật khẩu mới");

        if (newPassword.Length < 6)
            throw new BusinessException("Mật khẩu mới phải có ít nhất 6 ký tự.");

        if (newPassword != confirmPassword)
            throw new BusinessException("Xác nhận mật khẩu mới không khớp.");

        var tk = _dal.GetById(maTK) ?? throw new BusinessException("Không tìm thấy tài khoản.");
        if (!PasswordHasher.VerifyPassword(oldPassword, tk.MatKhauHash))
            throw new BusinessException("Mật khẩu hiện tại không đúng.");

        var newHash = PasswordHasher.HashPassword(newPassword);
        _dal.UpdatePasswordHash(maTK, newHash);
    }

    public List<TaiKhoanDto> GetAllAccounts(string? keyword = null)
    {
        SessionContext.RequireAdmin();
        return _dal.GetAllAccounts(keyword);
    }

    public NhanVienDto? GetNhanVienById(int maNV)
    {
        SessionContext.RequireAdmin();
        return _dal.GetNhanVienById(maNV);
    }

    public int CreateNhanVienVaTaiKhoan(NhanVienDto nv, string tenDangNhap, string matKhau, string vaiTro, bool trangThaiTaiKhoan)
    {
        SessionContext.RequireAdmin();
        ValidateNhanVien(nv);
        ValidationHelper.RequireNotEmpty(tenDangNhap, "Tên đăng nhập");
        ValidationHelper.RequireNotEmpty(matKhau, "Mật khẩu");

        tenDangNhap = tenDangNhap.Trim();
        if (tenDangNhap.Length < 3)
            throw new BusinessException("Tên đăng nhập phải có ít nhất 3 ký tự.");

        if (matKhau.Length < 6)
            throw new BusinessException("Mật khẩu phải có ít nhất 6 ký tự.");

        if (_dal.UsernameExists(tenDangNhap))
            throw new BusinessException($"Tên đăng nhập '{tenDangNhap}' đã tồn tại.");

        if (vaiTro != AppConstants.VaiTro.Admin && vaiTro != AppConstants.VaiTro.NhanVien)
            throw new BusinessException("Vai trò không hợp lệ.");

        var tk = new TaiKhoanDto
        {
            TenDangNhap = tenDangNhap,
            MatKhauHash = PasswordHasher.HashPassword(matKhau),
            VaiTro = vaiTro,
            TrangThai = trangThaiTaiKhoan
        };

        return _dal.InsertNhanVienVaTaiKhoan(nv, tk);
    }

    public void UpdateNhanVienVaTaiKhoan(NhanVienDto nv, TaiKhoanDto tk)
    {
        var current = SessionContext.RequireAdmin();
        ValidateNhanVien(nv);

        if (tk.MaTK == current.MaTK && (!tk.TrangThai || tk.VaiTro != AppConstants.VaiTro.Admin || !nv.TrangThai))
            throw new BusinessException("Không thể tự khóa hoặc hạ quyền tài khoản quản trị đang đăng nhập.");

        _dal.UpdateNhanVienVaTaiKhoan(nv, tk);
    }

    public void ResetPassword(int maTK, string newPassword)
    {
        SessionContext.RequireAdmin();
        ValidationHelper.RequireNotEmpty(newPassword, "Mật khẩu mới");
        if (newPassword.Length < 6)
            throw new BusinessException("Mật khẩu mới phải có ít nhất 6 ký tự.");

        _dal.UpdatePasswordHash(maTK, PasswordHasher.HashPassword(newPassword));
    }

    public void ToggleAccountStatus(int maTK, bool active)
    {
        var current = SessionContext.RequireAdmin();
        if (maTK == current.MaTK && !active)
            throw new BusinessException("Không thể khóa tài khoản đang đăng nhập.");

        _dal.SetAccountStatus(maTK, active);
    }

    private static void ValidateNhanVien(NhanVienDto nv)
    {
        ValidationHelper.RequireNotEmpty(nv.HoTen, "Họ tên nhân viên");
        ValidationHelper.ValidatePhone(nv.SoDienThoai, required: true);
        ValidationHelper.ValidateEmail(nv.Email);
        ValidationHelper.RequireNotEmpty(nv.ChucVu, "Chức vụ");

        nv.HoTen = nv.HoTen.Trim();
        nv.SoDienThoai = nv.SoDienThoai.Trim();
        nv.Email = string.IsNullOrWhiteSpace(nv.Email) ? null : nv.Email.Trim();
        nv.DiaChi = string.IsNullOrWhiteSpace(nv.DiaChi) ? null : nv.DiaChi.Trim();
        nv.CCCD = string.IsNullOrWhiteSpace(nv.CCCD) ? null : nv.CCCD.Trim();
        nv.ChucVu = nv.ChucVu.Trim();
    }
}
