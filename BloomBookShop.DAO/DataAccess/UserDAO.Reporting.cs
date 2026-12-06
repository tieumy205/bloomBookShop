// Mục đích: đọc dữ liệu liên quan báo cáo theo kỳ; chỉ truy vấn, không tính nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity=BloomBookShop.DTO.Entities.User;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu khách hàng.
public sealed partial class UserDAO
{
 // Lấy khách hàng xuất hiện trong giao dịch của kỳ thống kê.
 public Task<List<Entity>> FindUsedInPeriod(DateTime from,DateTime to,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default)=>Query("SELECT DISTINCT u.* FROM Users u JOIN `Order` o ON o.UserID=u.UserID WHERE o.CreateAt>=@From AND o.CreateAt<@To",[DbCommands.P("@From",from),DbCommands.P("@To",to)],conn,tx,ct);
}
