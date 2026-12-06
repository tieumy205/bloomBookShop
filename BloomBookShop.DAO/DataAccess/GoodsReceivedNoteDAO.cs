// Mục đích: truy vấn bảng GoodsReceivedNote, chỉ thao tác ADO.NET, không tính nghiệp vụ.
// Phụ thuộc: DTO, DbCommands và MySqlConnector; dùng lại conn/tx do BUS truyền.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.GoodsReceivedNote;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu phiếu nhập hàng.
public sealed partial class GoodsReceivedNoteDAO
{
    // Đọc danh sách phiếu nhập hàng theo phạm vi được phép.
    public Task<List<Entity>> FindAll(int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `GRNID`, `SupplierID`, `EmployeeID`, `SubTotal`, `CreateAt`, `Status`, `CompletedDate`, `FinalAmount` FROM `GoodsReceivedNote` ORDER BY `GRNID` LIMIT @Limit OFFSET @Offset", [DbCommands.P("@Limit", limit), DbCommands.P("@Offset", offset)], conn, tx, ct);
    }
    // Tìm phiếu nhập hàng theo mã.
    public async Task<Entity?> FindById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return (await Query("SELECT `GRNID`, `SupplierID`, `EmployeeID`, `SubTotal`, `CreateAt`, `Status`, `CompletedDate`, `FinalAmount` FROM `GoodsReceivedNote` WHERE `GRNID`=@Id", [DbCommands.P("@Id", id)], conn, tx, ct)).SingleOrDefault();
    }
    // Tìm và khóa phiếu nhập hàng theo mã để cập nhật trong giao dịch.
    public async Task<Entity?> FindByIdForUpdate(int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default)
    {
        return (await Query("SELECT `GRNID`, `SupplierID`, `EmployeeID`, `SubTotal`, `CreateAt`, `Status`, `CompletedDate`, `FinalAmount` FROM `GoodsReceivedNote` WHERE `GRNID`=@Id FOR UPDATE", [DbCommands.P("@Id", id)], conn, tx, ct)).SingleOrDefault();
    }
    // Tìm kiếm phiếu nhập hàng theo từ khóa và phân trang.
    public Task<List<Entity>> Search(string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `GRNID`, `SupplierID`, `EmployeeID`, `SubTotal`, `CreateAt`, `Status`, `CompletedDate`, `FinalAmount` FROM `GoodsReceivedNote` WHERE (`Status` LIKE @Query) ORDER BY `GRNID` LIMIT @Limit OFFSET @Offset", [DbCommands.P("@Query", "%" + query + "%"), DbCommands.P("@Limit", limit), DbCommands.P("@Offset", offset)], conn, tx, ct);
    }
    // Đếm phiếu nhập hàng phù hợp với điều kiện tìm kiếm.
    public async Task<long> Count(string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        var result = await DbCommands.Read("SELECT COUNT(*) FROM `GoodsReceivedNote` WHERE (`Status` LIKE @Query)", [DbCommands.P("@Query", "%" + query + "%")], r => r.GetInt64(0), conn, tx, ct);
        return result[0];
    }
    // Thêm phiếu nhập hàng và trả mã bản ghi mới.
    public Task<int> Insert(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("INSERT INTO `GoodsReceivedNote` (`SupplierID`, `EmployeeID`, `SubTotal`, `CreateAt`, `Status`, `CompletedDate`, `FinalAmount`) VALUES (@SupplierID, @EmployeeID, @SubTotal, @CreateAt, @Status, @CompletedDate, @FinalAmount)", [DbCommands.P("@SupplierID", entity.SupplierID), DbCommands.P("@EmployeeID", entity.EmployeeID), DbCommands.P("@SubTotal", entity.SubTotal), DbCommands.P("@CreateAt", entity.CreateAt), DbCommands.P("@Status", entity.Status), DbCommands.P("@CompletedDate", entity.CompletedDate), DbCommands.P("@FinalAmount", entity.FinalAmount)], conn, tx, true, ct);
    }
    // Cập nhật thông tin phiếu nhập hàng theo quyền và ràng buộc hiện có.
    public Task<int> Update(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE `GoodsReceivedNote` SET `SupplierID`=@SupplierID, `EmployeeID`=@EmployeeID, `SubTotal`=@SubTotal, `CreateAt`=@CreateAt, `Status`=@Status, `CompletedDate`=@CompletedDate, `FinalAmount`=@FinalAmount WHERE `GRNID`=@Id", [DbCommands.P("@SupplierID", entity.SupplierID), DbCommands.P("@EmployeeID", entity.EmployeeID), DbCommands.P("@SubTotal", entity.SubTotal), DbCommands.P("@CreateAt", entity.CreateAt), DbCommands.P("@Status", entity.Status), DbCommands.P("@CompletedDate", entity.CompletedDate), DbCommands.P("@FinalAmount", entity.FinalAmount), DbCommands.P("@Id", entity.GRNID)], conn, tx, false, ct);
    }
    // Xóa phiếu nhập hàng theo mã, kiểm tra các ràng buộc liên quan.
    public Task<int> DeleteById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("DELETE FROM `GoodsReceivedNote` WHERE `GRNID`=@Id", [DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
    // Thực hiện truy vấn có tham số và trả danh sách phiếu nhập hàng.
    private Task<List<Entity>> Query(string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct) => DbCommands.Read(sql,parameters,Map,conn,tx,ct);
    // Ánh xạ dòng dữ liệu truy vấn sang đối tượng phiếu nhập hàng.
    private static Entity Map(MySqlDataReader r) => new()
    {
        GRNID = r.GetInt32(0),
        SupplierID = r.GetInt32(1),
        EmployeeID = r.GetInt32(2),
        SubTotal = r.GetDecimal(3),
        CreateAt = r.GetDateTime(4),
        Status = r.GetString(5),
        CompletedDate = r.IsDBNull(6) ? null : r.GetDateTime(6),
        FinalAmount = r.GetDecimal(7),
    };
}
