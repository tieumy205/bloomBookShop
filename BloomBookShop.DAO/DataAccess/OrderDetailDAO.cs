// Mục đích: truy vấn bảng OrderDetail, chỉ thao tác ADO.NET, không tính nghiệp vụ.
// Phụ thuộc: DTO, DbCommands và MySqlConnector; dùng lại conn/tx do BUS truyền.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.OrderDetail;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu chi tiết đơn hàng.
public sealed partial class OrderDetailDAO
{
    // Thêm chi tiết đơn hàng và trả mã bản ghi mới.
    public Task<int> Insert(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("INSERT INTO `OrderDetail` (`OrderID`, `BookID`, `Quantity`, `SalePrice`, `UnitPrice`, `CostPrice`) VALUES (@OrderID, @BookID, @Quantity, @SalePrice, @UnitPrice, @CostPrice)", [DbCommands.P("@OrderID", entity.OrderID), DbCommands.P("@BookID", entity.BookID), DbCommands.P("@Quantity", entity.Quantity), DbCommands.P("@SalePrice", entity.SalePrice), DbCommands.P("@UnitPrice", entity.UnitPrice), DbCommands.P("@CostPrice", entity.CostPrice)], conn, tx, true, ct);
    }
    // Thực hiện truy vấn có tham số và trả danh sách chi tiết đơn hàng.
    private Task<List<Entity>> Query(string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct) => DbCommands.Read(sql,parameters,Map,conn,tx,ct);
    // Ánh xạ dòng dữ liệu truy vấn sang đối tượng chi tiết đơn hàng.
    private static Entity Map(MySqlDataReader r) => new()
    {
        OrderDetailID = r.GetInt32(0),
        OrderID = r.GetInt32(1),
        BookID = r.GetInt32(2),
        Quantity = r.GetInt32(3),
        SalePrice = r.GetDecimal(4),
        UnitPrice = r.GetDecimal(5),
        CostPrice = r.GetDecimal(6),
    };
}
