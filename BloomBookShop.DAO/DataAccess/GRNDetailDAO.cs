// Mục đích: truy vấn bảng GRN_Detail, chỉ thao tác ADO.NET, không tính nghiệp vụ.
// Phụ thuộc: DTO, DbCommands và MySqlConnector; dùng lại conn/tx do BUS truyền.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.GRNDetail;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu chi tiết phiếu nhập.
public sealed partial class GRNDetailDAO
{
    // Tìm chi tiết phiếu nhập theo mã.
    public async Task<Entity?> FindById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return (await Query("SELECT `GRNDetailID`, `GRNID`, `BookID`, `Quantity`, `PurchaseCost`, `DiscountRate` FROM `GRN_Detail` WHERE `GRNDetailID`=@Id", [DbCommands.P("@Id", id)], conn, tx, ct)).SingleOrDefault();
    }
    // Thêm chi tiết phiếu nhập và trả mã bản ghi mới.
    public Task<int> Insert(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("INSERT INTO `GRN_Detail` (`GRNID`, `BookID`, `Quantity`, `PurchaseCost`, `DiscountRate`) VALUES (@GRNID, @BookID, @Quantity, @PurchaseCost, @DiscountRate)", [DbCommands.P("@GRNID", entity.GRNID), DbCommands.P("@BookID", entity.BookID), DbCommands.P("@Quantity", entity.Quantity), DbCommands.P("@PurchaseCost", entity.PurchaseCost), DbCommands.P("@DiscountRate", entity.DiscountRate)], conn, tx, true, ct);
    }
    // Cập nhật thông tin chi tiết phiếu nhập theo quyền và ràng buộc hiện có.
    public Task<int> Update(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE `GRN_Detail` SET `GRNID`=@GRNID, `BookID`=@BookID, `Quantity`=@Quantity, `PurchaseCost`=@PurchaseCost, `DiscountRate`=@DiscountRate WHERE `GRNDetailID`=@Id", [DbCommands.P("@GRNID", entity.GRNID), DbCommands.P("@BookID", entity.BookID), DbCommands.P("@Quantity", entity.Quantity), DbCommands.P("@PurchaseCost", entity.PurchaseCost), DbCommands.P("@DiscountRate", entity.DiscountRate), DbCommands.P("@Id", entity.GRNDetailID)], conn, tx, false, ct);
    }
    // Xóa chi tiết phiếu nhập theo mã, kiểm tra các ràng buộc liên quan.
    public Task<int> DeleteById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("DELETE FROM `GRN_Detail` WHERE `GRNDetailID`=@Id", [DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
    // Thực hiện truy vấn có tham số và trả danh sách chi tiết phiếu nhập.
    private Task<List<Entity>> Query(string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct) => DbCommands.Read(sql,parameters,Map,conn,tx,ct);
    // Ánh xạ dòng dữ liệu truy vấn sang đối tượng chi tiết phiếu nhập.
    private static Entity Map(MySqlDataReader r) => new()
    {
        GRNDetailID = r.GetInt32(0),
        GRNID = r.GetInt32(1),
        BookID = r.GetInt32(2),
        Quantity = r.GetInt32(3),
        PurchaseCost = r.GetDecimal(4),
        DiscountRate = r.GetDecimal(5),
    };
}
