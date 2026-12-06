// Mục đích: truy vấn bảng InventoryTransaction, chỉ thao tác ADO.NET, không tính nghiệp vụ.
// Phụ thuộc: DTO, DbCommands và MySqlConnector; dùng lại conn/tx do BUS truyền.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.InventoryTransaction;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu giao dịch kho.
public sealed partial class InventoryTransactionDAO
{
    // Thêm giao dịch kho và trả mã bản ghi mới.
    public Task<int> Insert(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("INSERT INTO `InventoryTransaction` (`BookID`, `TransactionType`, `OldValue`, `Quantity`, `NewValue`, `GRNID`, `OrderID`, `CreateAt`) VALUES (@BookID, @TransactionType, @OldValue, @Quantity, @NewValue, @GRNID, @OrderID, @CreateAt)", [DbCommands.P("@BookID", entity.BookID), DbCommands.P("@TransactionType", entity.TransactionType), DbCommands.P("@OldValue", entity.OldValue), DbCommands.P("@Quantity", entity.Quantity), DbCommands.P("@NewValue", entity.NewValue), DbCommands.P("@GRNID", entity.GRNID), DbCommands.P("@OrderID", entity.OrderID), DbCommands.P("@CreateAt", entity.CreateAt)], conn, tx, true, ct);
    }
    // Thực hiện truy vấn có tham số và trả danh sách giao dịch kho.
    private Task<List<Entity>> Query(string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct) => DbCommands.Read(sql,parameters,Map,conn,tx,ct);
    // Ánh xạ dòng dữ liệu truy vấn sang đối tượng giao dịch kho.
    private static Entity Map(MySqlDataReader r) => new()
    {
        InventoryTransactionID = r.GetInt32(0),
        BookID = r.GetInt32(1),
        TransactionType = r.GetString(2),
        OldValue = r.GetInt32(3),
        Quantity = r.GetInt32(4),
        NewValue = r.GetInt32(5),
        GRNID = r.IsDBNull(6) ? null : r.GetInt32(6),
        OrderID = r.IsDBNull(7) ? null : r.GetInt32(7),
        CreateAt = r.GetDateTime(8),
    };
}
