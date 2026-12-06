// Mục đích: truy vấn bảng Carts, chỉ thao tác ADO.NET, không tính nghiệp vụ.
// Phụ thuộc: DTO, DbCommands và MySqlConnector; dùng lại conn/tx do BUS truyền.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.Cart;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu giỏ hàng.
public sealed partial class CartDAO
{
    // Thêm giỏ hàng và trả mã bản ghi mới.
    public Task<int> Insert(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("INSERT INTO `Carts` (`UserID`) VALUES (@UserID)", [DbCommands.P("@UserID", entity.UserID)], conn, tx, true, ct);
    }
    // Thực hiện truy vấn có tham số và trả danh sách giỏ hàng.
    private Task<List<Entity>> Query(string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct) => DbCommands.Read(sql,parameters,Map,conn,tx,ct);
    // Ánh xạ dòng dữ liệu truy vấn sang đối tượng giỏ hàng.
    private static Entity Map(MySqlDataReader r) => new()
    {
        CartID = r.GetInt32(0),
        UserID = r.GetInt32(1),
    };
}
