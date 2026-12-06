// Mục đích: truy vấn bảng Suppliers, chỉ thao tác ADO.NET, không tính nghiệp vụ.
// Phụ thuộc: DTO, DbCommands và MySqlConnector; dùng lại conn/tx do BUS truyền.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.Supplier;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu nhà cung cấp.
public sealed partial class SupplierDAO
{
    // Đọc danh sách nhà cung cấp theo phạm vi được phép.
    public Task<List<Entity>> FindAll(int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `SupplierID`, `SupplierName`, `NumberPhone`, `Address` FROM `Suppliers` ORDER BY `SupplierID` LIMIT @Limit OFFSET @Offset", [DbCommands.P("@Limit", limit), DbCommands.P("@Offset", offset)], conn, tx, ct);
    }
    // Tìm nhà cung cấp theo mã.
    public async Task<Entity?> FindById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return (await Query("SELECT `SupplierID`, `SupplierName`, `NumberPhone`, `Address` FROM `Suppliers` WHERE `SupplierID`=@Id", [DbCommands.P("@Id", id)], conn, tx, ct)).SingleOrDefault();
    }
    // Tìm và khóa nhà cung cấp theo mã để cập nhật trong giao dịch.
    public async Task<Entity?> FindByIdForUpdate(int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default)
    {
        return (await Query("SELECT `SupplierID`, `SupplierName`, `NumberPhone`, `Address` FROM `Suppliers` WHERE `SupplierID`=@Id FOR UPDATE", [DbCommands.P("@Id", id)], conn, tx, ct)).SingleOrDefault();
    }
    // Tìm kiếm nhà cung cấp theo từ khóa và phân trang.
    public Task<List<Entity>> Search(string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `SupplierID`, `SupplierName`, `NumberPhone`, `Address` FROM `Suppliers` WHERE (`SupplierName` LIKE @Query OR `NumberPhone` LIKE @Query OR `Address` LIKE @Query) ORDER BY `SupplierID` LIMIT @Limit OFFSET @Offset", [DbCommands.P("@Query", "%" + query + "%"), DbCommands.P("@Limit", limit), DbCommands.P("@Offset", offset)], conn, tx, ct);
    }
    // Đếm nhà cung cấp phù hợp với điều kiện tìm kiếm.
    public async Task<long> Count(string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        var result = await DbCommands.Read("SELECT COUNT(*) FROM `Suppliers` WHERE (`SupplierName` LIKE @Query OR `NumberPhone` LIKE @Query OR `Address` LIKE @Query)", [DbCommands.P("@Query", "%" + query + "%")], r => r.GetInt64(0), conn, tx, ct);
        return result[0];
    }
    // Thêm nhà cung cấp và trả mã bản ghi mới.
    public Task<int> Insert(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("INSERT INTO `Suppliers` (`SupplierName`, `NumberPhone`, `Address`) VALUES (@SupplierName, @NumberPhone, @Address)", [DbCommands.P("@SupplierName", entity.SupplierName), DbCommands.P("@NumberPhone", entity.NumberPhone), DbCommands.P("@Address", entity.Address)], conn, tx, true, ct);
    }
    // Cập nhật thông tin nhà cung cấp theo quyền và ràng buộc hiện có.
    public Task<int> Update(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE `Suppliers` SET `SupplierName`=@SupplierName, `NumberPhone`=@NumberPhone, `Address`=@Address WHERE `SupplierID`=@Id", [DbCommands.P("@SupplierName", entity.SupplierName), DbCommands.P("@NumberPhone", entity.NumberPhone), DbCommands.P("@Address", entity.Address), DbCommands.P("@Id", entity.SupplierID)], conn, tx, false, ct);
    }
    // Xóa nhà cung cấp theo mã, kiểm tra các ràng buộc liên quan.
    public Task<int> DeleteById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("DELETE FROM `Suppliers` WHERE `SupplierID`=@Id", [DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
    // Thực hiện truy vấn có tham số và trả danh sách nhà cung cấp.
    private Task<List<Entity>> Query(string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct) => DbCommands.Read(sql,parameters,Map,conn,tx,ct);
    // Ánh xạ dòng dữ liệu truy vấn sang đối tượng nhà cung cấp.
    private static Entity Map(MySqlDataReader r) => new()
    {
        SupplierID = r.GetInt32(0),
        SupplierName = r.GetString(1),
        NumberPhone = r.GetString(2),
        Address = r.GetString(3),
    };
}
