// Mục đích: DTO ánh xạ bảng Users, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng Users.
public sealed class User
{
    // Khởi tạo dữ liệu khách hàng.
    public User()
    {
    }

    // Cột Users.UserID.
    public int UserID { get; set; }

    // Cột Users.UserName.
    public string UserName { get; set; } = string.Empty;

    // Cột Users.NumberPhone.
    public string NumberPhone { get; set; } = string.Empty;

    // Cột Users.FirstName.
    public string FirstName { get; set; } = string.Empty;

    // Cột Users.LastName.
    public string LastName { get; set; } = string.Empty;

    // Cột Users.Email.
    public string Email { get; set; } = string.Empty;

    // Cột Users.Gender.
    public string Gender { get; set; } = string.Empty;

    // Cột Users.Status.
    public string Status { get; set; } = string.Empty;

    // Cột Users.Password.
    public string Password { get; set; } = string.Empty;
}
