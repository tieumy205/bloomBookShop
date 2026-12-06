// Mục đích: quản lý suppliers qua BUS; không gọi trực tiếp DAO.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Services;
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.GUI.Controllers.Backend;
// Tiếp nhận yêu cầu và điều phối nghiệp vụ nhà cung cấp.
[Route("backend/suppliers"),Authorize(Roles="Admin,SuperAdmin")]
public sealed class SuppliersBackendController : BackendController
{
    // Đọc danh sách nhà cung cấp theo phạm vi được phép.
    [HttpGet]
    public async Task<IActionResult> Get(string query="",int limit=20,int offset=0,CancellationToken ct=default)=>Ok(new{rows=await new SupplierBUS().Search(query,limit,offset,ct),total=await new SupplierBUS().Count(query,ct)});
    // Thêm nhà cung cấp sau khi kiểm tra dữ liệu.
    [HttpPost]
    public async Task<IActionResult> Create(Supplier request,CancellationToken ct)=>Ok(new{id=await new SupplierBUS().Create(request,ActorId,ct)});
    // Cập nhật thông tin nhà cung cấp theo quyền và ràng buộc hiện có.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id,Supplier request,CancellationToken ct){request.SupplierID=id;await new SupplierBUS().Update(request,ActorId,ct);return NoContent();}
    // Xóa nhà cung cấp theo mã, kiểm tra các ràng buộc liên quan.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id,CancellationToken ct){await new SupplierBUS().Delete(id,ActorId,ct);return NoContent();}
}
