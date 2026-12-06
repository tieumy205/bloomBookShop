// Mục đích: truy vấn quan hệ của OrderDetail; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.OrderDetail;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu chi tiết đơn hàng.
public sealed partial class OrderDetailDAO
{
    // Tìm chi tiết đơn hàng theo mã đơn hàng.
    public Task<List<Entity>> FindByOrder(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `OrderDetailID`, `OrderID`, `BookID`, `Quantity`, `SalePrice`, `UnitPrice`, `CostPrice` FROM `OrderDetail` WHERE `OrderID`=@Id", [DbCommands.P("@Id", id)], conn, tx, ct);
    }
}
