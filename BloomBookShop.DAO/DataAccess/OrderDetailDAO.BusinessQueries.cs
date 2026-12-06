// Mục đích: truy vấn quan hệ/khóa tham chiếu của OrderDetail; chỉ truy cập dữ liệu.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.OrderDetail;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu chi tiết đơn hàng.
public sealed partial class OrderDetailDAO
{
// Lấy chi tiết đơn hàng trong khoảng thời gian được chỉ định.
public Task<List<Entity>> FindByDateRange(DateTime from, DateTime to, MySqlConnection? conn=null, MySqlTransaction? tx=null, CancellationToken ct = default) => Query("SELECT d.* FROM OrderDetail d JOIN `Order` o ON o.OrderID=d.OrderID WHERE o.CreateAt>=@From AND o.CreateAt<@To",[DbCommands.P("@From",from),DbCommands.P("@To",to)],conn,tx,ct);
}
