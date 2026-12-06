// Mục đích: truy vấn bảng Payments, chỉ thao tác ADO.NET, không tính nghiệp vụ.
// Phụ thuộc: DTO, DbCommands và MySqlConnector; dùng lại conn/tx do BUS truyền.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.Payment;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu phương thức thanh toán.
public sealed partial class PaymentDAO
{
    // Đọc danh sách phương thức thanh toán theo phạm vi được phép.
    public Task<List<Entity>> FindAll(int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `PaymentID`, `PaymentName` FROM `Payments` ORDER BY `PaymentID` LIMIT @Limit OFFSET @Offset", [DbCommands.P("@Limit", limit), DbCommands.P("@Offset", offset)], conn, tx, ct);
    }
    // Tìm phương thức thanh toán theo mã.
    public async Task<Entity?> FindById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return (await Query("SELECT `PaymentID`, `PaymentName` FROM `Payments` WHERE `PaymentID`=@Id", [DbCommands.P("@Id", id)], conn, tx, ct)).SingleOrDefault();
    }
    // Thực hiện truy vấn có tham số và trả danh sách phương thức thanh toán.
    private Task<List<Entity>> Query(string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct) => DbCommands.Read(sql,parameters,Map,conn,tx,ct);
    // Ánh xạ dòng dữ liệu truy vấn sang đối tượng phương thức thanh toán.
    private static Entity Map(MySqlDataReader r) => new()
    {
        PaymentID = r.GetInt32(0),
        PaymentName = r.GetString(1),
    };
}
