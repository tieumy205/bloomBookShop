// Mục đích: DTO ánh xạ bảng Employee, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng Employee.
public sealed class Employee
{
    // Khởi tạo dữ liệu nhân viên.
    public Employee()
    {
    }

    // Cột Employee.EmployeeID.
    public int EmployeeID { get; set; }

    // Cột Employee.UserName.
    public string UserName { get; set; } = string.Empty;

    // Cột Employee.NumberPhone.
    public string NumberPhone { get; set; } = string.Empty;

    // Cột Employee.FirstName.
    public string FirstName { get; set; } = string.Empty;

    // Cột Employee.LastName.
    public string LastName { get; set; } = string.Empty;

    // Cột Employee.Email.
    public string Email { get; set; } = string.Empty;

    // Cột Employee.Status.
    public string Status { get; set; } = string.Empty;

    // Cột Employee.Role.
    public string Role { get; set; } = string.Empty;

    // Cột Employee.Password.
    public string Password { get; set; } = string.Empty;
}
