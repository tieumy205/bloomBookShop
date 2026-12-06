// Mục đích: quản trị phiếu nhập, chỉ điều phối BUS; phụ thuộc ASP.NET Core và GoodsReceivedNoteBUS.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Services;
using BloomBookShop.DTO.Entities;
using BloomBookShop.GUI.Models;
namespace BloomBookShop.GUI.Controllers.Backend;
// Tiếp nhận yêu cầu và điều phối nghiệp vụ phiếu nhập hàng.
[Route("backend/receipts"),Authorize(Roles="Admin,SuperAdmin")]
public sealed class ReceiptsBackendController : BackendController
{
    // Lưu phiếu nhập nháp cùng toàn bộ chi tiết trong một giao dịch.
    [HttpPost("draft")]
    public async Task<IActionResult> SaveDraft(ReceiptDraftRequest request,CancellationToken ct)=>Ok(new{id=await new GoodsReceivedNoteBUS().SaveDraft(request.Id,request.SupplierId,request.EmployeeId,request.Items,ActorId,ct)});
    // Đọc danh sách phiếu nhập hàng theo phạm vi được phép.
    [HttpGet]
    public async Task<IActionResult> Get(string query="",int limit=20,int offset=0,CancellationToken ct=default)=>Ok(new{rows=await new GoodsReceivedNoteBUS().Search(query,limit,offset,ct),total=await new GoodsReceivedNoteBUS().Count(query,ct)});
    // Đọc chi tiết phiếu nhập và các sách nhập.
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detail(int id,CancellationToken ct)=>Ok(new{note=await new GoodsReceivedNoteBUS().GetById(id,ct),items=await new GoodsReceivedNoteBUS().GetDetails(id,ct)});
    // Thêm phiếu nhập hàng sau khi kiểm tra dữ liệu.
    [HttpPost]
    public async Task<IActionResult> Create(DraftRequest request,CancellationToken ct)=>Ok(new{id=await new GoodsReceivedNoteBUS().Create(request.SupplierId,ActorId,ct)});
    // Cập nhật thông tin phiếu nhập hàng theo quyền và ràng buộc hiện có.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id,DraftRequest request,CancellationToken ct){await new GoodsReceivedNoteBUS().UpdateDraft(id,request.SupplierId,request.EmployeeId??ActorId,ActorId,ct);return NoContent();}
    // Thêm hoặc sửa chi tiết phiếu nhập và tính lại tổng tiền.
    [HttpPost("{id:int}/items")]
    public async Task<IActionResult> Save(int id,GRNDetail request,CancellationToken ct)=>Ok(new{id=await new GoodsReceivedNoteBUS().SaveDetail(id,request,ActorId,ct)});
    // Xóa chi tiết phiếu nhập và tính lại tổng tiền.
    [HttpDelete("{id:int}/items/{detailId:int}")]
    public async Task<IActionResult> Remove(int id,int detailId,CancellationToken ct){await new GoodsReceivedNoteBUS().RemoveDetail(id,detailId,ActorId,ct);return NoContent();}
    // Xóa phiếu nhập hàng theo mã, kiểm tra các ràng buộc liên quan.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id,CancellationToken ct){await new GoodsReceivedNoteBUS().Delete(id,ActorId,ct);return NoContent();}
    // Hoàn thành phiếu nhập và cập nhật tồn, giá vốn.
    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id,CancellationToken ct){await new GoodsReceivedNoteBUS().Complete(id,ActorId,ct);return NoContent();}
}
