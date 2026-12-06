// Mục đích: truy vấn quan hệ của User; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.User;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu khách hàng.
public sealed partial class UserDAO
{
    // Tìm khách hàng theo tên đăng nhập.
    public async Task<Entity?> FindByUserName(string userName, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return (await Query("SELECT `UserID`, `UserName`, `NumberPhone`, `FirstName`, `LastName`, `Email`, `Gender`, `Status`, `Password` FROM `Users` WHERE `UserName`=@Name", [DbCommands.P("@Name", userName)], conn, tx, ct)).SingleOrDefault();
    }
}
