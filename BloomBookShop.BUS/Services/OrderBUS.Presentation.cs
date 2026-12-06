// Mục đích: báo giá giỏ hàng và xác nhận nhận hàng; dùng cùng quy tắc checkout/lifecycle.
using BloomBookShop.BUS.Infrastructure;
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
using MySqlConnector;
namespace BloomBookShop.BUS.Services;

public sealed partial class OrderBUS
{
    // Tính giá, ưu đãi và phí giao hàng cho các dòng giỏ được chọn.
    public Task<object> Quote(int userId,int shippingMethodId,int? promotionId,IReadOnlyList<int>? selected,CancellationToken ct=default)=>TransactionRunner.Run<object>(async(conn,tx)=>{
        await CustomerAccess.Lock(userId,conn,tx,ct);
        var cart=(await new CartDAO().FindByUser(userId,conn,tx,ct)).SingleOrDefault();ValidationUtil.Require(cart is not null,"Giỏ hàng đang trống.");
        var lines=SelectCartLines(await new CartDetailDAO().FindByCart(cart!.CartID,conn,tx,ct),selected);
        var at=DateTime.Now;var details=await PrepareDetails(lines,at,conn,tx,ct);
        return await BuildQuote(details,shippingMethodId,promotionId,at,conn,tx,ct);
    },ct);

    // Tính giá, giảm giá và phí vận chuyển, không trả giá vốn cho khách.
    private static async Task<object> BuildQuote(List<OrderDetail> details,int shippingMethodId,int? promotionId,DateTime at,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct)
    {
        var method=await new ShippingMethodDAO().FindByIdForUpdate(shippingMethodId,conn,tx,ct);ValidationUtil.Require(method is not null,"Phương thức vận chuyển không tồn tại.");
        var subtotal=ValidationUtil.Money(details.Sum(x=>x.Quantity*x.UnitPrice));
        var shipping=ShippingMethodBUS.CalculateFee(method!,subtotal);
        var discount=await new PromotionBUS().GetOrderDiscount(promotionId,subtotal,at,conn,tx,ct);
        return new{subtotal,shipping,discount,total=subtotal+shipping-discount,items=details.Select(x=>new{bookId=x.BookID,quantity=x.Quantity,unitPrice=x.UnitPrice})};
    }

    // Khách hàng xác nhận đã nhận đơn đang giao của mình.
    public Task<bool> Receive(int id,int userId,CancellationToken ct=default)=>TransactionRunner.Run(async(conn,tx)=>{
        await CustomerAccess.Lock(userId,conn,tx,ct);
        var order=await dao.FindByIdForUpdate(id,conn,tx,ct);ValidationUtil.Require(order is not null&&order.UserID==userId,"Không có quyền với đơn hàng.");
        ValidateTransition(order!.Status,"Completed");
        var payment=(await new PaymentDAO().FindById(order.PaymentID,conn,tx,ct))!;
        ValidationUtil.Require(IsCod(payment)||order.PaymentStatus=="Paid","Đơn online chưa được xác nhận thanh toán.");
        if(order.PaymentStatus=="Unpaid")await dao.UpdatePaymentStatus(id,"Paid",conn,tx,ct);
        await dao.UpdateStatus(id,"Completed",order.EmployeeID,conn,tx,ct);return true;
    },ct);
}
