// Mục đích: truy vấn bảng Address, chỉ thao tác ADO.NET, không tính nghiệp vụ.
// Phụ thuộc: DTO, DbCommands và MySqlConnector; dùng lại conn/tx do BUS truyền.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.Address;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu địa chỉ.
public sealed partial class AddressDAO
{
    // Đọc danh sách địa chỉ theo phạm vi được phép.
    public Task<List<Entity>> FindAll(int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `AddressID`, `UserID`, `ReceiverName`, `ReceiverPhone`, `DetailAddress`, `Province`, `District`, `IsDefault`, `DefaultUserID` FROM `Address` ORDER BY `AddressID` LIMIT @Limit OFFSET @Offset", [DbCommands.P("@Limit", limit), DbCommands.P("@Offset", offset)], conn, tx, ct);
    }
    // Tìm địa chỉ theo mã.
    public async Task<Entity?> FindById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return (await Query("SELECT `AddressID`, `UserID`, `ReceiverName`, `ReceiverPhone`, `DetailAddress`, `Province`, `District`, `IsDefault`, `DefaultUserID` FROM `Address` WHERE `AddressID`=@Id", [DbCommands.P("@Id", id)], conn, tx, ct)).SingleOrDefault();
    }
    // Tìm và khóa địa chỉ theo mã để cập nhật trong giao dịch.
    public async Task<Entity?> FindByIdForUpdate(int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default)
    {
        return (await Query("SELECT `AddressID`, `UserID`, `ReceiverName`, `ReceiverPhone`, `DetailAddress`, `Province`, `District`, `IsDefault`, `DefaultUserID` FROM `Address` WHERE `AddressID`=@Id FOR UPDATE", [DbCommands.P("@Id", id)], conn, tx, ct)).SingleOrDefault();
    }
    // Tìm kiếm địa chỉ theo từ khóa và phân trang.
    public Task<List<Entity>> Search(string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `AddressID`, `UserID`, `ReceiverName`, `ReceiverPhone`, `DetailAddress`, `Province`, `District`, `IsDefault`, `DefaultUserID` FROM `Address` WHERE (`ReceiverName` LIKE @Query OR `ReceiverPhone` LIKE @Query OR `DetailAddress` LIKE @Query OR `Province` LIKE @Query OR `District` LIKE @Query) ORDER BY `AddressID` LIMIT @Limit OFFSET @Offset", [DbCommands.P("@Query", "%" + query + "%"), DbCommands.P("@Limit", limit), DbCommands.P("@Offset", offset)], conn, tx, ct);
    }
    // Đếm địa chỉ phù hợp với điều kiện tìm kiếm.
    public async Task<long> Count(string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        var result = await DbCommands.Read("SELECT COUNT(*) FROM `Address` WHERE (`ReceiverName` LIKE @Query OR `ReceiverPhone` LIKE @Query OR `DetailAddress` LIKE @Query OR `Province` LIKE @Query OR `District` LIKE @Query)", [DbCommands.P("@Query", "%" + query + "%")], r => r.GetInt64(0), conn, tx, ct);
        return result[0];
    }
    // Thêm địa chỉ và trả mã bản ghi mới.
    public Task<int> Insert(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("INSERT INTO `Address` (`UserID`, `ReceiverName`, `ReceiverPhone`, `DetailAddress`, `Province`, `District`, `IsDefault`) VALUES (@UserID, @ReceiverName, @ReceiverPhone, @DetailAddress, @Province, @District, @IsDefault)", [DbCommands.P("@UserID", entity.UserID), DbCommands.P("@ReceiverName", entity.ReceiverName), DbCommands.P("@ReceiverPhone", entity.ReceiverPhone), DbCommands.P("@DetailAddress", entity.DetailAddress), DbCommands.P("@Province", entity.Province), DbCommands.P("@District", entity.District), DbCommands.P("@IsDefault", entity.IsDefault)], conn, tx, true, ct);
    }
    // Cập nhật thông tin địa chỉ theo quyền và ràng buộc hiện có.
    public Task<int> Update(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE `Address` SET `UserID`=@UserID, `ReceiverName`=@ReceiverName, `ReceiverPhone`=@ReceiverPhone, `DetailAddress`=@DetailAddress, `Province`=@Province, `District`=@District, `IsDefault`=@IsDefault WHERE `AddressID`=@Id", [DbCommands.P("@UserID", entity.UserID), DbCommands.P("@ReceiverName", entity.ReceiverName), DbCommands.P("@ReceiverPhone", entity.ReceiverPhone), DbCommands.P("@DetailAddress", entity.DetailAddress), DbCommands.P("@Province", entity.Province), DbCommands.P("@District", entity.District), DbCommands.P("@IsDefault", entity.IsDefault), DbCommands.P("@Id", entity.AddressID)], conn, tx, false, ct);
    }
    // Xóa địa chỉ theo mã, kiểm tra các ràng buộc liên quan.
    public Task<int> DeleteById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("DELETE FROM `Address` WHERE `AddressID`=@Id", [DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
    // Thực hiện truy vấn có tham số và trả danh sách địa chỉ.
    private Task<List<Entity>> Query(string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct) => DbCommands.Read(sql,parameters,Map,conn,tx,ct);
    // Ánh xạ dòng dữ liệu truy vấn sang đối tượng địa chỉ.
    private static Entity Map(MySqlDataReader r) => new()
    {
        AddressID = r.GetInt32(0),
        UserID = r.GetInt32(1),
        ReceiverName = r.GetString(2),
        ReceiverPhone = r.GetString(3),
        DetailAddress = r.GetString(4),
        Province = r.GetString(5),
        District = r.GetString(6),
        IsDefault = r.GetBoolean(7),
        DefaultUserID = r.IsDBNull(8) ? null : r.GetInt32(8),
    };
}
