// Mục đích: truy vấn quan hệ của CartDetail; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.CartDetail;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu chi tiết giỏ hàng.
public sealed partial class CartDetailDAO
{
    // Tìm chi tiết giỏ hàng theo mã giỏ hàng.
    public Task<List<Entity>> FindByCart(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `CartDetailID`, `CartID`, `BookID`, `Quantity` FROM `CartDetail` WHERE `CartID`=@Id", [DbCommands.P("@Id", id)], conn, tx, ct);
    }
    // Tìm sách trong giỏ hàng theo mã giỏ và mã sách.
    public async Task<Entity?> FindByCartAndBook(int cartId, int bookId, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return (await Query("SELECT `CartDetailID`, `CartID`, `BookID`, `Quantity` FROM `CartDetail` WHERE `CartID`=@CartID AND `BookID`=@BookID", [DbCommands.P("@CartID", cartId), DbCommands.P("@BookID", bookId)], conn, tx, ct)).SingleOrDefault();
    }
    // Tìm dòng chi tiết thuộc đúng giỏ hàng.
    public async Task<Entity?> FindByCartIdAndDetailId(int cartId, int detailId, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return (await Query("SELECT `CartDetailID`, `CartID`, `BookID`, `Quantity` FROM `CartDetail` WHERE `CartID`=@CartID AND `CartDetailID`=@Id", [DbCommands.P("@CartID", cartId), DbCommands.P("@Id", detailId)], conn, tx, ct)).SingleOrDefault();
    }
    // Cập nhật số lượng sách trong dòng giỏ hàng.
    public Task<int> UpdateQuantity(int id, int quantity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE CartDetail SET Quantity=@Quantity WHERE CartDetailID=@Id", [DbCommands.P("@Quantity", quantity), DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
}
