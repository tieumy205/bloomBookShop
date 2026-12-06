// Mục đích: truy vấn quan hệ của Employee; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.Employee;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu nhân viên.
public sealed partial class EmployeeDAO
{
    // Tìm nhân viên theo tên đăng nhập.
    public async Task<Entity?> FindByUserName(string userName, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return (await Query("SELECT `EmployeeID`, `UserName`, `NumberPhone`, `FirstName`, `LastName`, `Email`, `Status`, `Role`, `Password` FROM `Employee` WHERE `UserName`=@Name", [DbCommands.P("@Name", userName)], conn, tx, ct)).SingleOrDefault();
    }
}
