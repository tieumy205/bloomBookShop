// Mục đích: đọc dữ liệu liên quan báo cáo theo kỳ; chỉ truy vấn, không tính nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity=BloomBookShop.DTO.Entities.Book;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu sách.
public sealed partial class BookDAO
{
 // Lấy sách xuất hiện trong giao dịch của kỳ thống kê.
 public Task<List<Entity>> FindUsedInPeriod(DateTime from,DateTime to,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default)=>Query("SELECT DISTINCT b.* FROM Books b JOIN OrderDetail d ON d.BookID=b.BookID JOIN `Order` o ON o.OrderID=d.OrderID WHERE o.CreateAt>=@From AND o.CreateAt<@To",[DbCommands.P("@From",from),DbCommands.P("@To",to)],conn,tx,ct);
}
