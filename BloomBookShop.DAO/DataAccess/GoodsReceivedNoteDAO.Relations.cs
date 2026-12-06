// Mục đích: truy vấn quan hệ của GoodsReceivedNote; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.GoodsReceivedNote;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu phiếu nhập hàng.
public sealed partial class GoodsReceivedNoteDAO
{
    // Lấy phiếu nhập hoàn thành trong kỳ theo ngày hoàn thành.
    public Task<List<Entity>> FindCompletedInPeriod(DateTime from,DateTime end,MySqlConnection? conn=null,MySqlTransaction? tx=null,CancellationToken ct=default)
    {
        return Query("SELECT `GRNID`, `SupplierID`, `EmployeeID`, `SubTotal`, `CreateAt`, `Status`, `CompletedDate`, `FinalAmount` FROM `GoodsReceivedNote` WHERE Status='Completed' AND CompletedDate>=@From AND CompletedDate<@End ORDER BY CompletedDate,GRNID",[DbCommands.P("@From",from),DbCommands.P("@End",end)],conn,tx,ct);
    }
    // Đánh dấu phiếu nhập đã hoàn thành và ghi thời gian hoàn thành.
    public Task<int> MarkCompleted(int id, DateTime completed, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE GoodsReceivedNote SET Status='Completed',CompletedDate=@At WHERE GRNID=@Id AND Status='Draft'", [DbCommands.P("@At", completed), DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
}
