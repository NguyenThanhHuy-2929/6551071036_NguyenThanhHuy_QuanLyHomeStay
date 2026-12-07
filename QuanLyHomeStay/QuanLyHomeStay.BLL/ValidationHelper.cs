using System.Text.RegularExpressions;

namespace QuanLyHomeStay.BLL;

public static partial class ValidationHelper
{
    public static void RequireNotEmpty(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new BusinessException($"{fieldName} không được để trống.");
    }

    public static void ValidatePhone(string? phone, bool required = true)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            if (required)
                throw new BusinessException("Số điện thoại không được để trống.");
            return;
        }

        var cleaned = phone.Trim();
        if (!PhoneRegex().IsMatch(cleaned))
            throw new BusinessException("Số điện thoại không hợp lệ (cần từ 9 đến 15 chữ số).");
    }

    public static void ValidateEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return;

        if (!EmailRegex().IsMatch(email.Trim()))
            throw new BusinessException("Địa chỉ email không đúng định dạng.");
    }

    [GeneratedRegex(@"^\+?[0-9]{9,15}$")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}
