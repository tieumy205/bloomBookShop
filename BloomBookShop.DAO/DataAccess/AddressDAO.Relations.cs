// Mục đích: truy vấn quan hệ của Address; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.Address;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu địa chỉ.
public sealed partial class AddressDAO
{
    // Tìm địa chỉ theo mã khách hàng.
    public Task<List<Entity>> FindByUser(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `AddressID`, `UserID`, `ReceiverName`, `ReceiverPhone`, `DetailAddress`, `Province`, `District`, `IsDefault`, `DefaultUserID` FROM `Address` WHERE `UserID`=@Id", [DbCommands.P("@Id", id)], conn, tx, ct);
    }
    // Bỏ đánh dấu địa chỉ mặc định hiện tại của khách hàng.
    public Task<int> ResetDefault(int userId, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE Address SET IsDefault=0 WHERE UserID=@UserID", [DbCommands.P("@UserID", userId)], conn, tx, false, ct);
    }
}
