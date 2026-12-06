// Mục đích: truy vấn quan hệ của GRNDetail; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.GRNDetail;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu chi tiết phiếu nhập.
public sealed partial class GRNDetailDAO
{
    // Lấy chi tiết của phiếu nhập theo mã phiếu.
    public Task<List<Entity>> FindByGRN(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `GRNDetailID`, `GRNID`, `BookID`, `Quantity`, `PurchaseCost`, `DiscountRate` FROM `GRN_Detail` WHERE `GRNID`=@Id", [DbCommands.P("@Id", id)], conn, tx, ct);
    }
}
