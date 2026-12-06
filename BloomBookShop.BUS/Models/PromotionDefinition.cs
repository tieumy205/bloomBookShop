// Mục đích: kết quả phối hợp bảng khuyến mãi tại BUS, không ánh xạ bảng mới; phụ thuộc DTO.
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.BUS.Models;
// Dữ liệu khuyến mãi và điều kiện áp dụng.
public sealed record PromotionDefinition(Promotion Promotion,BillBasedPromotion? Bill,VoucherPromotion? Voucher,IReadOnlyList<ProductPromotion> Products);
