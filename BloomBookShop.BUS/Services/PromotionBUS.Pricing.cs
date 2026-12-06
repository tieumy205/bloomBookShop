// Mục đích: chọn và tính khuyến mãi lúc tạo đơn; phụ thuộc DAO và các quy tắc BUS.
using MySqlConnector;
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
using BloomBookShop.BUS.Infrastructure;
namespace BloomBookShop.BUS.Services;
// Xử lý nghiệp vụ khuyến mãi.
public sealed partial class PromotionBUS
{
    // Tính giá sách sau khi giảm theo phần trăm.
    public static decimal ProductPrice(decimal salePrice,decimal percent)
    {
        ValidationUtil.Require(salePrice>=0&&percent is >=0 and <=100,"Giá hoặc phần trăm giảm không hợp lệ.");
        return ValidationUtil.Money(salePrice*(1-percent/100));
    }
    // Lấy giá sách sau ưu đãi sản phẩm đang hiệu lực.
    internal async Task<decimal> GetProductPrice(Book book,DateTime at,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct)
    {
        var offers=await new ProductPromotionDAO().FindEffectiveByBook(book.BookID,at,conn,tx,ct);
        return ProductPrice(book.SalePrice,offers.Select(x=>x.DiscountPercent).DefaultIfEmpty(0).Max());
    }
    // Kiểm tra ưu đãi cấp đơn và tính số tiền giảm.
    internal async Task<decimal> GetOrderDiscount(int? promotionId,decimal subTotal,DateTime at,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct)
    {
        if(promotionId is null)return 0;
        var offer=await new PromotionDAO().FindByIdForUpdate(promotionId.Value,conn,tx,ct);
        ValidationUtil.Require(offer is not null&&offer.StartDate<=at&&offer.FinishDate>=at,"Khuyến mãi không tồn tại hoặc đã hết hiệu lực.");
        ValidationUtil.Require(offer!.PromotionType is "bill" or "voucher","Chỉ được chọn khuyến mãi hóa đơn hoặc voucher ở cấp đơn.");
        decimal percent;
        if(offer.PromotionType=="bill")
        {
            var rule=(await new BillBasedPromotionDAO().FindByPromotion(offer.PromotionID,conn,tx,ct)).SingleOrDefault();
            ValidationUtil.Require(rule is not null&&subTotal>=rule.MinOrderAmount,"Đơn hàng chưa đạt điều kiện khuyến mãi.");percent=rule!.DiscountPercent;
        }
        else
        {
            var rule=(await new VoucherPromotionDAO().FindByPromotion(offer.PromotionID,conn,tx,ct)).SingleOrDefault();
            ValidationUtil.Require(rule is not null,"Voucher không hợp lệ.");percent=rule!.DiscountPercent;
        }
        return Math.Min(subTotal,ValidationUtil.Money(subTotal*percent/100));
    }
}
