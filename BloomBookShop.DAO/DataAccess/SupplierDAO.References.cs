// Mục đích: kiểm tra tham chiếu trước khi xóa; phụ thuộc DbCommands và MySqlConnector.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu nhà cung cấp.
public sealed partial class SupplierDAO
{
 // Kiểm tra nhà cung cấp còn được dữ liệu khác tham chiếu hay không.
 public async Task<bool> HasReferences(int id,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default) => (await DbCommands.Read("SELECT EXISTS(SELECT 1 FROM GoodsReceivedNote WHERE SupplierID=@Id)",[DbCommands.P("@Id",id)],r=>r.GetBoolean(0),conn,tx,ct))[0];
}
