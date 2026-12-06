// Mục đích: đọc dữ liệu liên quan báo cáo theo kỳ; chỉ truy vấn, không tính nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity=BloomBookShop.DTO.Entities.Employee;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu nhân viên.
public sealed partial class EmployeeDAO
{
 // Lấy nhân viên xuất hiện trong giao dịch của kỳ thống kê.
 public Task<List<Entity>> FindUsedInPeriod(DateTime from,DateTime to,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default)=>Query("SELECT DISTINCT e.* FROM Employee e JOIN `Order` o ON o.EmployeeID=e.EmployeeID WHERE o.CreateAt>=@From AND o.CreateAt<@To",[DbCommands.P("@From",from),DbCommands.P("@To",to)],conn,tx,ct);
}
