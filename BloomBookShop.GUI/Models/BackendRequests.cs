// Mục đích: request HTTP của GUI, không phải DTO database; phụ thuộc DTO và kiểu .NET.
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.GUI.Models;
// Tham số báo giá, không nhận đơn giá hay tổng tiền từ trình duyệt.
public sealed record QuoteRequest(int ShippingMethodId,int? PromotionId,int[]? CartDetailIds);
// Tham số mua ngay một sách; giá và tổng tiền luôn được tính tại server.
public sealed record DirectQuoteRequest(int BookId,int Quantity,int ShippingMethodId,int? PromotionId);
// Tạo đơn độc lập với giỏ, chỉ chọn một ưu đãi cấp đơn.
public sealed record DirectCheckoutRequest(int BookId,int Quantity,int AddressId,int PaymentId,int ShippingMethodId,int? PromotionId);
// Form phiếu nhập với các dòng có chiết khấu theo schema.
public sealed record ReceiptDraftRequest(int Id,int SupplierId,int EmployeeId,List<GRNDetail> Items);
// Form quản trị khách hàng kèm địa chỉ mặc định.
public sealed record CustomerProfileRequest(User Customer,Address Address);
// Metadata sách và danh mục được lưu chung một giao dịch.
public sealed record BookProfileRequest(Book Book,int[] CategoryIds);
// Dữ liệu thông tin đăng nhập.
public sealed record LoginRequest(string UserName,string Password,bool Employee=false);
// Dữ liệu thông tin đổi mật khẩu.
public sealed record PasswordRequest(string Current,string Next);
// Dữ liệu sách và số lượng thêm vào giỏ.
public sealed record CartItemRequest(int BookId,int Quantity);
// Dữ liệu số lượng cần cập nhật.
public sealed record QuantityRequest(int Quantity);
// Dữ liệu thông tin đặt hàng từ giỏ.
public sealed record CheckoutRequest(int AddressId,int PaymentId,int ShippingMethodId,int[]? PromotionIds,int[]? CartDetailIds);
// Dữ liệu thông tin phiếu nhập nháp.
public sealed record DraftRequest(int SupplierId,int? EmployeeId);
// Dữ liệu dữ liệu.
public sealed record PromotionRequest(Promotion Promotion,BillBasedPromotion? Bill,VoucherPromotion? Voucher,List<ProductPromotion>? Products);
// Dữ liệu trạng thái cần cập nhật.
public sealed record StatusRequest(bool Active);
// Dữ liệu thông tin sách công khai.
public sealed record BookView(int BookID,string BookName,string? ISBN,int PublicationYear,string PublisherName,decimal QuotedPrice,string? AuthorName,string ImageURL,int? PageCount,string? Description,string CoverType,decimal SalePrice,int StockQuantity)
{
    // Chuyển dữ liệu sách sang thông tin công khai, không kèm giá vốn.
    public static BookView From(Book book)=>new(book.BookID,book.BookName,book.ISBN,book.PublicationYear,book.PublisherName,book.QuotedPrice,book.AuthorName,book.ImageURL,book.PageCount,book.Description,book.CoverType,book.SalePrice,book.StockQuantity);
}
