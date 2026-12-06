// Mục đích: đọc lịch sử đơn để đối chiếu xuất/hoàn; chỉ truy cập ADO.NET.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.InventoryTransaction;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu giao dịch kho.
public sealed partial class InventoryTransactionDAO
{
 // Tìm giao dịch kho theo mã đơn hàng.
 public Task<List<Entity>> FindByOrder(int orderId,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default)=>Query("SELECT * FROM InventoryTransaction WHERE OrderID=@Id ORDER BY InventoryTransactionID",[DbCommands.P("@Id",orderId)],conn,tx,ct);
 // Tìm giao dịch kho theo mã sách.
 public Task<List<Entity>> FindByBook(int bookId,int limit,int offset,CancellationToken ct=default)=>Query("SELECT * FROM InventoryTransaction WHERE BookID=@Id ORDER BY CreateAt DESC,InventoryTransactionID DESC LIMIT @Limit OFFSET @Offset",[DbCommands.P("@Id",bookId),DbCommands.P("@Limit",limit),DbCommands.P("@Offset",offset)],null,null,ct);
 // Đếm giao dịch kho của sách theo mã sách.
 public async Task<long> CountByBook(int bookId,CancellationToken ct=default)=>(await DbCommands.Read("SELECT COUNT(*) FROM InventoryTransaction WHERE BookID=@Id",[DbCommands.P("@Id",bookId)],r=>r.GetInt64(0),null,null,ct))[0];
}
