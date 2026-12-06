// Mục đích: cấu hình giao hàng/thanh toán checkout qua BUS; không thao tác database trực tiếp.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Services;
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.GUI.Controllers.Backend;
// Tiếp nhận yêu cầu và điều phối nghiệp vụ phương thức vận chuyển.
[Route("backend/shipping-methods")]
public sealed class ShippingBackendController : BackendController
{
    // Đọc phương thức vận chuyển đang hoạt động.
    [HttpGet,AllowAnonymous]
    public async Task<IActionResult> Active(CancellationToken ct)=>Ok(await new ShippingMethodBUS().GetActive(ct));
    // Đọc đầy đủ các trang dữ liệu.
    [HttpGet("admin"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> All(int limit=20,int offset=0,CancellationToken ct=default)=>Ok(await new ShippingMethodBUS().GetAll(limit,offset,ct));
    // Đọc các phương thức thanh toán hiện có.
    [HttpGet("/backend/payments"),AllowAnonymous]
    public async Task<IActionResult> Payments(CancellationToken ct)=>Ok(await new PaymentBUS().GetAll(ct));
    // Thêm phương thức vận chuyển sau khi kiểm tra dữ liệu.
    [HttpPost,Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Create(ShippingMethod request,CancellationToken ct)=>Ok(new{id=await new ShippingMethodBUS().Create(request,ActorId,ct)});
    // Cập nhật thông tin phương thức vận chuyển theo quyền và ràng buộc hiện có.
    [HttpPut("{id:int}"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Update(int id,ShippingMethod request,CancellationToken ct){request.ShippingMethodID=id;await new ShippingMethodBUS().Update(request,ActorId,ct);return NoContent();}
    // Ngừng sử dụng phương thức vận chuyển, giữ nguyên lịch sử đơn.
    [HttpDelete("{id:int}"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Disable(int id,CancellationToken ct){await new ShippingMethodBUS().Delete(id,ActorId,ct);return NoContent();}
}
