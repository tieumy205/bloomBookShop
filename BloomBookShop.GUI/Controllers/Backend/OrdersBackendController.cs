// Mục đích: lịch sử đơn và chuyển trạng thái qua BUS; phụ thuộc cookie xác thực của GUI.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Services;
using BloomBookShop.GUI.Models;
namespace BloomBookShop.GUI.Controllers.Backend;
// Tiếp nhận yêu cầu và điều phối nghiệp vụ đơn hàng.
[Route("backend/orders"),Authorize]
public sealed class OrdersBackendController : BackendController
{
    // Báo giá riêng sách mua ngay, giữ nguyên giỏ và tồn kho.
    [HttpPost("direct/quote"),Authorize(Roles="Customer")]
    public async Task<IActionResult> QuoteDirect(DirectQuoteRequest request,CancellationToken ct)=>Ok(await new OrderBUS().QuoteDirect(ActorId,request.BookId,request.Quantity,request.ShippingMethodId,request.PromotionId,ct));

    // Đặt riêng sách mua ngay, kiểm tra giá và trừ kho trong cùng giao dịch.
    [HttpPost("direct/checkout"),Authorize(Roles="Customer")]
    public async Task<IActionResult> CheckoutDirect(DirectCheckoutRequest request,CancellationToken ct)=>Ok(new{id=await new OrderBUS().CreateDirectOrder(ActorId,request.BookId,request.Quantity,request.AddressId,request.PaymentId,request.ShippingMethodId,request.PromotionId,ct)});

    // Khách hàng xác nhận đã nhận đơn đang giao của mình.
    [HttpPost("{id:int}/receive"),Authorize(Roles="Customer")]
    public async Task<IActionResult> Receive(int id,CancellationToken ct){await new OrderBUS().Receive(id,ActorId,ct);return NoContent();}
    // Đọc danh sách đơn hàng theo phạm vi được phép.
    [HttpGet,Authorize(Roles="Customer")]
    public async Task<IActionResult> Get(int limit=20,int offset=0,CancellationToken ct=default)=>Ok(new{rows=await new OrderBUS().GetAll(ActorId,limit,offset,ct),total=await new OrderBUS().Count(ActorId,ct)});
    // Đọc chi tiết đơn hàng theo mã và quyền truy cập.
    [HttpGet("{id:int}"),Authorize(Roles="Customer")]
    public async Task<IActionResult> Detail(int id,CancellationToken ct)=>Ok(new{order=await new OrderBUS().GetById(id,ActorId,ct),items=(await new OrderBUS().GetDetails(id,ActorId,ct)).Select(x=>new{x.OrderDetailID,x.OrderID,x.BookID,x.Quantity,x.SalePrice,x.UnitPrice})});
    // Hủy đơn chờ xác nhận của khách hàng, chỉ hoàn lượng đã xuất kho.
    [HttpPost("{id:int}/cancel"),Authorize(Roles="Customer")]
    public async Task<IActionResult> Cancel(int id,CancellationToken ct){await new OrderBUS().Cancel(id,ActorId,ct);return NoContent();}
    // Đọc dữ liệu đơn hàng phục vụ quản trị.
    [HttpGet("admin"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Admin(string query="",int limit=20,int offset=0,CancellationToken ct=default)=>Ok(new{rows=await new OrderBUS().SearchAdmin(query,ActorId,limit,offset,ct),total=await new OrderBUS().CountAdmin(query,ActorId,ct)});
    // Đọc chi tiết đơn hàng theo mã và quyền truy cập.
    [HttpGet("admin/{id:int}"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> AdminDetail(int id,CancellationToken ct)=>Ok(new{order=await new OrderBUS().GetAdminById(id,ActorId,ct),items=await new OrderBUS().GetAdminDetails(id,ActorId,ct)});
    // Xác nhận đơn chờ xử lý và gán nhân viên phụ trách.
    [HttpPost("admin/{id:int}/confirm"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Confirm(int id,CancellationToken ct){await new OrderBUS().Confirm(id,ActorId,ct);return NoContent();}
    // Chuyển đơn đã xác nhận sang trạng thái đang giao.
    [HttpPost("admin/{id:int}/ship"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Ship(int id,CancellationToken ct){await new OrderBUS().Ship(id,ActorId,ct);return NoContent();}
    // Hoàn thành đơn đang giao và cập nhật trạng thái thanh toán.
    [HttpPost("admin/{id:int}/complete"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Complete(int id,CancellationToken ct){await new OrderBUS().Complete(id,ActorId,ct);return NoContent();}
    // Hủy đơn chờ xác nhận theo quyền quản trị.
    [HttpPost("admin/{id:int}/cancel"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> AdminCancel(int id,CancellationToken ct){await new OrderBUS().CancelAdmin(id,ActorId,ct);return NoContent();}
    // Xác nhận đã đối soát thanh toán trực tuyến của đơn hàng.
    [HttpPost("admin/{id:int}/paid"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Paid(int id,CancellationToken ct){await new OrderBUS().MarkPaid(id,ActorId,ct);return NoContent();}
}
