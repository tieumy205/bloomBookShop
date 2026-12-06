// Mục đích: truy vấn quan hệ của VoucherPromotion; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.VoucherPromotion;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu mã giảm giá.
public sealed partial class VoucherPromotionDAO
{
    // Tìm mã giảm giá theo mã khuyến mãi.
    public Task<List<Entity>> FindByPromotion(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `VoucherPromotionID`, `PromotionID`, `PromotionType`, `VoucherName`, `VoucherCode`, `DiscountPercent` FROM `VoucherPromotion` WHERE `PromotionID`=@Id", [DbCommands.P("@Id", id)], conn, tx, ct);
    }
// Xóa mã giảm giá theo mã khuyến mãi.
public Task<int> DeleteByPromotion(int id,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default) => DbCommands.Write("DELETE FROM VoucherPromotion WHERE PromotionID=@Id",[DbCommands.P("@Id",id)],conn,tx,false,ct);
}
