// Mục đích: truy vấn quan hệ/khóa tham chiếu của ProductPromotion; chỉ truy cập dữ liệu.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.ProductPromotion;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu khuyến mãi sách.
public sealed partial class ProductPromotionDAO
{
// Xóa khuyến mãi sách theo mã sách.
public Task<int> DeleteByBook(int bookId, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default) => DbCommands.Write("DELETE FROM ProductPromotion WHERE BookID=@Id",[DbCommands.P("@Id",bookId)],conn,tx,false,ct);
// Lấy ưu đãi sản phẩm đang hiệu lực cho sách.
public Task<List<Entity>> FindEffectiveByBook(int bookId, DateTime at, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default) => Query("SELECT d.* FROM ProductPromotion d JOIN Promotions p ON p.PromotionID=d.PromotionID WHERE d.BookID=@BookID AND p.StartDate<=@At AND p.FinishDate>=@At ORDER BY d.DiscountPercent DESC",[DbCommands.P("@BookID",bookId),DbCommands.P("@At",at)],conn,tx,ct);
}
