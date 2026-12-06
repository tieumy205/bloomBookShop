// Mục đích: validation dùng chung; phụ thuộc DTO và BusinessException, không chứa SQL.
using System.Text.RegularExpressions;
using BloomBookShop.BUS.Exceptions;
namespace BloomBookShop.BUS.Infrastructure;
// Kiểm tra dữ liệu đầu vào dùng chung.
public static class ValidationUtil
{
    // Báo lỗi nghiệp vụ nếu điều kiện không được đáp ứng.
    public static void Require(bool condition, string message) { if (!condition) throw new BusinessException(message); }
    // Loại khoảng trắng thừa và kiểm tra độ dài nội dung.
    public static string Text(string? value, string label, int max = 255)
    {
        var text = value?.Trim() ?? string.Empty;
        Require(text.Length > 0 && text.Length <= max, $"{label} phải có từ 1 đến {max} ký tự.");
        return text;
    }
    // Kiểm tra tên đăng nhập, số điện thoại và họ tên.
    public static void Account(string userName, string phone, string firstName, string lastName)
    {
        Require(Regex.IsMatch(userName, @"^[A-Za-z_][A-Za-z0-9_]{2,49}$"), "Tên đăng nhập cần 3–50 ký tự chữ, số, gạch dưới và không bắt đầu bằng số.");
        Phone(phone); Text(firstName,"Tên"); Text(lastName,"Họ");
    }
    // Kiểm tra số điện thoại bắt đầu bằng 0 và có 10–11 chữ số.
    public static void Phone(string phone) => Require(Regex.IsMatch(phone,@"^0[0-9]{9,10}$"),"Số điện thoại cần 10–11 chữ số, bắt đầu bằng 0.");
    // Chuẩn hóa số dòng mỗi trang, tối đa 100 dòng.
    public static int Limit(int? limit) => limit is null or <= 0 ? 20 : Math.Min(100,limit.Value);
    // Chuẩn hóa vị trí bắt đầu, không nhận số âm.
    public static int Offset(int offset) => Math.Max(0,offset);
    // Làm tròn tiền đến hai chữ số thập phân.
    public static decimal Money(decimal value) => decimal.Round(value,2,MidpointRounding.AwayFromZero);
    // Kiểm tra độ dài mật khẩu và tạo mã băm BCrypt.
    public static string HashPassword(string password)
    {
        Require(password.Length >= 6 && System.Text.Encoding.UTF8.GetByteCount(password) <= 72,"Mật khẩu cần ít nhất 6 ký tự và tối đa 72 byte UTF-8.");
        return BCrypt.Net.BCrypt.HashPassword(password,10);
    }
    // Đối chiếu mật khẩu với mã băm BCrypt.
    public static bool VerifyPassword(string plain, string hash)
    {
        try { return BCrypt.Net.BCrypt.Verify(plain,hash); }
        catch (BCrypt.Net.SaltParseException) { return false; }
    }
}
