// Mục đích: quản lý categories qua BUS; không gọi trực tiếp DAO.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Services;
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.GUI.Controllers.Backend;
// Tiếp nhận yêu cầu và điều phối nghiệp vụ danh mục.
[Route("backend/categories"),Authorize(Roles="Admin,SuperAdmin")]
public sealed class CategoriesBackendController : BackendController
{
    // Đọc danh sách danh mục theo phạm vi được phép.
    [HttpGet]
    public async Task<IActionResult> Get(string query="",int limit=20,int offset=0,CancellationToken ct=default)=>Ok(new{rows=await new CategoryBUS().Search(query,limit,offset,ct),total=await new CategoryBUS().Count(query,ct)});
    // Thêm danh mục sau khi kiểm tra dữ liệu.
    [HttpPost]
    public async Task<IActionResult> Create(Category request,CancellationToken ct)=>Ok(new{id=await new CategoryBUS().Create(request,ActorId,ct)});
    // Cập nhật thông tin danh mục theo quyền và ràng buộc hiện có.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id,Category request,CancellationToken ct){request.CategoryID=id;await new CategoryBUS().Update(request,ActorId,ct);return NoContent();}
    // Xóa danh mục theo mã, kiểm tra các ràng buộc liên quan.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id,CancellationToken ct){await new CategoryBUS().Delete(id,ActorId,ct);return NoContent();}
    // Đọc danh mục sách công khai.
    [HttpGet("public"),AllowAnonymous]
    public async Task<IActionResult> Public(CancellationToken ct)=>Ok(await new CategoryBUS().GetAll(100,0,ct));
}
