// Mục đích: truy vấn quan hệ của Book; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.Book;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu sách.
public sealed partial class BookDAO
{
    // Cập nhật số lượng tồn của sách.
    public Task<int> UpdateStock(int id, int stock, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE Books SET StockQuantity=@Stock WHERE BookID=@Id", [DbCommands.P("@Stock", stock), DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
    // Cập nhật tồn kho và giá nhập bình quân của sách.
    public Task<int> UpdateStockAndCost(int id, int stock, decimal cost, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE Books SET StockQuantity=@Stock, AverageCost=@Cost WHERE BookID=@Id", [DbCommands.P("@Stock", stock), DbCommands.P("@Cost", cost), DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
    // Cập nhật trạng thái sách.
    public Task<int> UpdateStatus(int id, string status, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE Books SET Status=@Status WHERE BookID=@Id", [DbCommands.P("@Status", status), DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
}
