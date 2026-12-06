// Mục đích: truy vấn quan hệ/khóa tham chiếu của Order; chỉ truy cập dữ liệu.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.Order;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu đơn hàng.
public sealed partial class OrderDAO
{
// Đếm đơn hàng của khách hàng.
public async Task<long> CountByUser(int userId, CancellationToken ct = default) => (await DbCommands.Read("SELECT COUNT(*) FROM `Order` WHERE UserID=@Id",[DbCommands.P("@Id",userId)],r=>r.GetInt64(0),null,null,ct))[0];
// Đếm đơn hàng có áp dụng khuyến mãi.
public async Task<long> CountByPromotion(int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default) => (await DbCommands.Read("SELECT COUNT(*) FROM `Order` WHERE AppliedPromotionID=@Id",[DbCommands.P("@Id",id)],r=>r.GetInt64(0),conn,tx,ct))[0];
}
