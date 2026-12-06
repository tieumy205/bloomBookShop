// Mục đích: quản lý khuyến mãi qua BUS, giữ validation/cấu trúc giao dịch ngoài GUI.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Services;
using BloomBookShop.GUI.Models;
namespace BloomBookShop.GUI.Controllers.Backend;
// Tiếp nhận yêu cầu và điều phối nghiệp vụ khuyến mãi.
[Route("backend/promotions")]
public sealed class PromotionsBackendController : BackendController
{
    // Đọc khuyến mãi đang hiệu lực.
    [HttpGet("effective"),AllowAnonymous]
    public async Task<IActionResult> Effective(CancellationToken ct)=>Ok(await new PromotionBUS().GetEffective(ct));
    // Đọc danh sách khuyến mãi theo phạm vi được phép.
    [HttpGet,Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Get(string query="",int limit=20,int offset=0,CancellationToken ct=default)=>Ok(new{rows=await new PromotionBUS().Search(query,limit,offset,ct),total=await new PromotionBUS().Count(query,ct)});
    // Đọc chi tiết khuyến mãi theo mã và quyền truy cập.
    [HttpGet("{id:int}"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Detail(int id,CancellationToken ct)=>Ok(await new PromotionBUS().GetById(id,ct));
    // Thêm khuyến mãi sau khi kiểm tra dữ liệu.
    [HttpPost,Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Create(PromotionRequest request,CancellationToken ct)=>Ok(new{id=await new PromotionBUS().Create(request.Promotion,request.Bill,request.Voucher,request.Products,ActorId,ct)});
    // Cập nhật thông tin khuyến mãi theo quyền và ràng buộc hiện có.
    [HttpPut("{id:int}"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Update(int id,PromotionRequest request,CancellationToken ct){request.Promotion.PromotionID=id;await new PromotionBUS().Update(request.Promotion,request.Bill,request.Voucher,request.Products,ActorId,ct);return NoContent();}
    // Xóa khuyến mãi theo mã, kiểm tra các ràng buộc liên quan.
    [HttpDelete("{id:int}"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Delete(int id,CancellationToken ct){await new PromotionBUS().Delete(id,ActorId,ct);return NoContent();}
}
