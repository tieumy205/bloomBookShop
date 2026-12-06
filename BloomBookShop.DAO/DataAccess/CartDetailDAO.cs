// Mục đích: truy vấn bảng CartDetail, chỉ thao tác ADO.NET, không tính nghiệp vụ.
// Phụ thuộc: DTO, DbCommands và MySqlConnector; dùng lại conn/tx do BUS truyền.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.CartDetail;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu chi tiết giỏ hàng.
public sealed partial class CartDetailDAO
{
    // Thêm chi tiết giỏ hàng và trả mã bản ghi mới.
    public Task<int> Insert(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("INSERT INTO `CartDetail` (`CartID`, `BookID`, `Quantity`) VALUES (@CartID, @BookID, @Quantity)", [DbCommands.P("@CartID", entity.CartID), DbCommands.P("@BookID", entity.BookID), DbCommands.P("@Quantity", entity.Quantity)], conn, tx, true, ct);
    }
    // Xóa chi tiết giỏ hàng theo mã, kiểm tra các ràng buộc liên quan.
    public Task<int> DeleteById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("DELETE FROM `CartDetail` WHERE `CartDetailID`=@Id", [DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
    // Thực hiện truy vấn có tham số và trả danh sách chi tiết giỏ hàng.
    private Task<List<Entity>> Query(string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct) => DbCommands.Read(sql,parameters,Map,conn,tx,ct);
    // Ánh xạ dòng dữ liệu truy vấn sang đối tượng chi tiết giỏ hàng.
    private static Entity Map(MySqlDataReader r) => new()
    {
        CartDetailID = r.GetInt32(0),
        CartID = r.GetInt32(1),
        BookID = r.GetInt32(2),
        Quantity = r.GetInt32(3),
    };
}
