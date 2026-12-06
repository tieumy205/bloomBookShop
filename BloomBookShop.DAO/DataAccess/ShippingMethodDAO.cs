// Mục đích: truy vấn bảng ShippingMethod, chỉ thao tác ADO.NET, không tính nghiệp vụ.
// Phụ thuộc: DTO, DbCommands và MySqlConnector; dùng lại conn/tx do BUS truyền.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.ShippingMethod;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu phương thức vận chuyển.
public sealed partial class ShippingMethodDAO
{
    // Đọc danh sách phương thức vận chuyển theo phạm vi được phép.
    public Task<List<Entity>> FindAll(int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `ShippingMethodID`, `MethodName`, `Description`, `Fee`, `FreeShipThreshold`, `IsActive` FROM `ShippingMethod` ORDER BY `ShippingMethodID` LIMIT @Limit OFFSET @Offset", [DbCommands.P("@Limit", limit), DbCommands.P("@Offset", offset)], conn, tx, ct);
    }
    // Tìm phương thức vận chuyển theo mã.
    public async Task<Entity?> FindById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return (await Query("SELECT `ShippingMethodID`, `MethodName`, `Description`, `Fee`, `FreeShipThreshold`, `IsActive` FROM `ShippingMethod` WHERE `ShippingMethodID`=@Id", [DbCommands.P("@Id", id)], conn, tx, ct)).SingleOrDefault();
    }
    // Tìm và khóa phương thức vận chuyển theo mã để cập nhật trong giao dịch.
    public async Task<Entity?> FindByIdForUpdate(int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default)
    {
        return (await Query("SELECT `ShippingMethodID`, `MethodName`, `Description`, `Fee`, `FreeShipThreshold`, `IsActive` FROM `ShippingMethod` WHERE `ShippingMethodID`=@Id FOR UPDATE", [DbCommands.P("@Id", id)], conn, tx, ct)).SingleOrDefault();
    }
    // Tìm kiếm phương thức vận chuyển theo từ khóa và phân trang.
    public Task<List<Entity>> Search(string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `ShippingMethodID`, `MethodName`, `Description`, `Fee`, `FreeShipThreshold`, `IsActive` FROM `ShippingMethod` WHERE (`MethodName` LIKE @Query OR `Description` LIKE @Query) ORDER BY `ShippingMethodID` LIMIT @Limit OFFSET @Offset", [DbCommands.P("@Query", "%" + query + "%"), DbCommands.P("@Limit", limit), DbCommands.P("@Offset", offset)], conn, tx, ct);
    }
    // Đếm phương thức vận chuyển phù hợp với điều kiện tìm kiếm.
    public async Task<long> Count(string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        var result = await DbCommands.Read("SELECT COUNT(*) FROM `ShippingMethod` WHERE (`MethodName` LIKE @Query OR `Description` LIKE @Query)", [DbCommands.P("@Query", "%" + query + "%")], r => r.GetInt64(0), conn, tx, ct);
        return result[0];
    }
    // Thêm phương thức vận chuyển và trả mã bản ghi mới.
    public Task<int> Insert(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("INSERT INTO `ShippingMethod` (`MethodName`, `Description`, `Fee`, `FreeShipThreshold`, `IsActive`) VALUES (@MethodName, @Description, @Fee, @FreeShipThreshold, @IsActive)", [DbCommands.P("@MethodName", entity.MethodName), DbCommands.P("@Description", entity.Description), DbCommands.P("@Fee", entity.Fee), DbCommands.P("@FreeShipThreshold", entity.FreeShipThreshold), DbCommands.P("@IsActive", entity.IsActive)], conn, tx, true, ct);
    }
    // Cập nhật thông tin phương thức vận chuyển theo quyền và ràng buộc hiện có.
    public Task<int> Update(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE `ShippingMethod` SET `MethodName`=@MethodName, `Description`=@Description, `Fee`=@Fee, `FreeShipThreshold`=@FreeShipThreshold, `IsActive`=@IsActive WHERE `ShippingMethodID`=@Id", [DbCommands.P("@MethodName", entity.MethodName), DbCommands.P("@Description", entity.Description), DbCommands.P("@Fee", entity.Fee), DbCommands.P("@FreeShipThreshold", entity.FreeShipThreshold), DbCommands.P("@IsActive", entity.IsActive), DbCommands.P("@Id", entity.ShippingMethodID)], conn, tx, false, ct);
    }
    // Xóa phương thức vận chuyển theo mã, kiểm tra các ràng buộc liên quan.
    public Task<int> DeleteById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("DELETE FROM `ShippingMethod` WHERE `ShippingMethodID`=@Id", [DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
    // Thực hiện truy vấn có tham số và trả danh sách phương thức vận chuyển.
    private Task<List<Entity>> Query(string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct) => DbCommands.Read(sql,parameters,Map,conn,tx,ct);
    // Ánh xạ dòng dữ liệu truy vấn sang đối tượng phương thức vận chuyển.
    private static Entity Map(MySqlDataReader r) => new()
    {
        ShippingMethodID = r.GetInt32(0),
        MethodName = r.GetString(1),
        Description = r.GetString(2),
        Fee = r.GetDecimal(3),
        FreeShipThreshold = r.IsDBNull(4) ? null : r.GetDecimal(4),
        IsActive = r.GetBoolean(5),
    };
}
