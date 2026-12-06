// Mục đích: dữ liệu layout từ BUS; thông tin nội bộ không được trả cho khách vãng lai.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Services;
using BloomBookShop.GUI.Models;
namespace BloomBookShop.GUI.Controllers.Backend;

// Các tập dữ liệu đọc cho giao diện dùng chung.
[Route("backend/presentation")]
public sealed class PresentationBackendController:BackendController
{
    // Đọc sách đang hiện, giá và ưu đãi công khai, không trả giá vốn.
    [HttpGet("catalog"),AllowAnonymous]
    public async Task<IActionResult> Catalog(CancellationToken ct)
    {
        var bus=new PresentationBUS();var books=await PresentationBUS.All(offset=>new BookBUS().SearchPublic("",100,offset,ct));
        var ids=books.Select(x=>x.BookID).ToHashSet();
        var offers=await bus.Offers(ct);
        return Ok(new{books=books.Select(book=>BookView.From(book) with{SalePrice=PromotionBUS.ProductPrice(book.SalePrice,offers.SelectMany(x=>x.Products).Where(x=>x.BookID==book.BookID).Select(x=>x.DiscountPercent).DefaultIfEmpty(0).Max())}),categories=await PresentationBUS.All(offset=>new CategoryBUS().GetAll(100,offset,ct)),categoryLinks=(await bus.Categories(ct)).Where(x=>ids.Contains(x.BookID)),offers,sales=await bus.Sales(ct),payments=await new PaymentBUS().GetAll(ct),shipping=await new ShippingMethodBUS().GetActive(ct)});
    }
    // Đọc hồ sơ, giỏ và giao dịch của khách hàng đang đăng nhập.
    [HttpGet("customer"),Authorize(Roles="Customer")]
    public async Task<IActionResult> Customer(CancellationToken ct)
    {
        var orders=await PresentationBUS.All(offset=>new OrderBUS().GetAll(ActorId,100,offset,ct));
        var items=new List<BloomBookShop.DTO.Entities.OrderDetail>();foreach(var order in orders)items.AddRange(await new OrderBUS().GetDetails(order.OrderID,ActorId,ct));
        var cart=await new CartBUS().GetAll(ActorId,ct);var books=new List<object>();
        foreach(var id in items.Select(x=>x.BookID).Concat(cart.Select(x=>x.BookID)).Distinct())
        {var book=await new BookBUS().GetById(id,ct);if(book is not null)books.Add(new{book=BookView.From(book),available=book.Status=="show"});}
        return Ok(new{profile=await new UserBUS().GetById(ActorId,ct),addresses=await new AddressBUS().GetAll(ActorId,ct),cart,orders,
            orderItems=items.Select(x=>new{x.OrderID,x.OrderDetailID,x.BookID,x.Quantity,x.SalePrice,x.UnitPrice}),books});
    }
    // Đọc dữ liệu quản trị theo vai trò nhân viên.
    [HttpGet("admin"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Admin(CancellationToken ct)=>Ok(await new PresentationBUS().Admin(ActorId,ct));
}
