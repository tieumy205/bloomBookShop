// Mục đích: truy vấn quan hệ của ShippingMethod; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.ShippingMethod;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu phương thức vận chuyển.
public sealed partial class ShippingMethodDAO
{
    // Lấy các phương thức vận chuyển đang hoạt động.
    public Task<List<Entity>> FindActive(MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `ShippingMethodID`, `MethodName`, `Description`, `Fee`, `FreeShipThreshold`, `IsActive` FROM `ShippingMethod` WHERE `IsActive`=1", [], conn, tx, ct);
    }
}
