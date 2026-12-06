// Mục đích: giỏ và checkout của người dùng hiện tại; phụ thuộc BUS, không nhận giá/phí từ GUI.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Services;
using BloomBookShop.GUI.Models;
namespace BloomBookShop.GUI.Controllers.Backend;
// Tiếp nhận yêu cầu và điều phối nghiệp vụ giỏ hàng.
[Route("backend/cart"),Authorize(Roles="Customer")]
public sealed class CartBackendController : BackendController
{
    // Tính giá, ưu đãi và phí giao hàng cho các dòng giỏ được chọn.
    [HttpPost("quote")]
    public async Task<IActionResult> Quote(QuoteRequest request,CancellationToken ct)=>Ok(await new OrderBUS().Quote(ActorId,request.ShippingMethodId,request.PromotionId,request.CartDetailIds,ct));
    // Đọc danh sách giỏ hàng theo phạm vi được phép.
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)=>Ok(await new CartBUS().GetAll(ActorId,ct));
    // Thêm giỏ hàng sau khi kiểm tra dữ liệu.
    [HttpPost]
    public async Task<IActionResult> Add(CartItemRequest request,CancellationToken ct)=>Ok(new{id=await new CartBUS().AddItem(ActorId,request.BookId,request.Quantity,ct)});
    // Cập nhật thông tin giỏ hàng theo quyền và ràng buộc hiện có.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id,QuantityRequest request,CancellationToken ct){await new CartBUS().UpdateItem(ActorId,id,request.Quantity,ct);return NoContent();}
    // Xóa giỏ hàng theo mã, kiểm tra các ràng buộc liên quan.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id,CancellationToken ct){await new CartBUS().RemoveItem(ActorId,id,ct);return NoContent();}
    // Tạo đơn từ các dòng giỏ đã chọn và cập nhật tồn kho.
    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(CheckoutRequest request,CancellationToken ct)=>Ok(new{id=await new OrderBUS().CreateOrder(ActorId,request.AddressId,request.PaymentId,request.ShippingMethodId,request.PromotionIds,request.CartDetailIds,ct)});
}
