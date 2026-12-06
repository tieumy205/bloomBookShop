// Mục đích: truy vấn quan hệ của Cart; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.Cart;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu giỏ hàng.
public sealed partial class CartDAO
{
    // Tìm giỏ hàng theo mã khách hàng.
    public Task<List<Entity>> FindByUser(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `CartID`, `UserID` FROM `Carts` WHERE `UserID`=@Id", [DbCommands.P("@Id", id)], conn, tx, ct);
    }
}
