// Mua ngay dùng cùng quy tắc giá, khuyến mãi và kho; không đọc/ghi giỏ hàng.
using BloomBookShop.BUS.Infrastructure;
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.BUS.Services;

public sealed partial class OrderBUS
{
    // Kiểm tra sách, số lượng và tạo dòng mua ngay tạm trong bộ nhớ.
    private static List<CartDetail> DirectLines(int bookId,int quantity)
    {
        ValidationUtil.Require(bookId>0&&quantity>0,"Sách và số lượng mua không hợp lệ.");
        return [new CartDetail{BookID=bookId,Quantity=quantity}];
    }

    // Báo giá riêng sách mua ngay, giữ nguyên giỏ và tồn kho.
    public Task<object> QuoteDirect(int userId,int bookId,int quantity,int shippingMethodId,int? promotionId,CancellationToken ct=default)=>TransactionRunner.Run<object>(async(conn,tx)=>{
        await CustomerAccess.Lock(userId,conn,tx,ct);
        var at=DateTime.Now;
        var details=await PrepareDetails(DirectLines(bookId,quantity),at,conn,tx,ct);
        return await BuildQuote(details,shippingMethodId,promotionId,at,conn,tx,ct);
    },ct);

    // Tạo đơn mua ngay và trừ kho, giữ nguyên giỏ hàng.
    public Task<int> CreateDirectOrder(int userId,int bookId,int quantity,int addressId,int paymentId,int shippingMethodId,int? promotionId,CancellationToken ct=default)=>TransactionRunner.Run(async(conn,tx)=>{
        await CustomerAccess.Lock(userId,conn,tx,ct);
        var at=DateTime.Now;
        var details=await PrepareDetails(DirectLines(bookId,quantity),at,conn,tx,ct);
        var order=await BuildOrder(userId,addressId,paymentId,shippingMethodId,promotionId,details,at,conn,tx,ct);
        order.OrderID=await dao.Insert(order,conn,tx,ct);
        await PersistItems(order,details,[],conn,tx,ct);
        return order.OrderID;
    },ct);
}
