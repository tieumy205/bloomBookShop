// Mục đích: truy vấn quan hệ/khóa tham chiếu của Employee; chỉ truy cập dữ liệu.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.Employee;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu nhân viên.
public sealed partial class EmployeeDAO
{
// Kiểm tra nhân viên đã phát sinh giao dịch hay chưa.
public async Task<bool> HasTransactions(int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default) => (await DbCommands.Read("SELECT EXISTS(SELECT 1 FROM `Order` WHERE EmployeeID=@Id) OR EXISTS(SELECT 1 FROM GoodsReceivedNote WHERE EmployeeID=@Id)",[DbCommands.P("@Id",id)],r=>r.GetBoolean(0),conn,tx,ct))[0];
}
