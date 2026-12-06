// Mục đích: tài khoản nhân viên chỉ SuperAdmin; phụ thuộc EmployeeBUS, không gọi DAO.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Services;
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.GUI.Controllers.Backend;
// Tiếp nhận yêu cầu và điều phối nghiệp vụ nhân viên.
[Route("backend/employees"),Authorize(Roles="SuperAdmin")]
public sealed class EmployeesBackendController : BackendController
{
    // Đọc danh sách nhân viên theo phạm vi được phép.
    [HttpGet]
    public async Task<IActionResult> Get(string query="",int limit=20,int offset=0,CancellationToken ct=default)=>Ok(new{rows=await new EmployeeBUS().Search(query,ActorId,limit,offset,ct),total=await new EmployeeBUS().Count(query,ActorId,ct)});
    // Thêm nhân viên sau khi kiểm tra dữ liệu.
    [HttpPost]
    public async Task<IActionResult> Create(Employee request,CancellationToken ct)=>Ok(new{id=await new EmployeeBUS().Create(request,ActorId,ct)});
    // Cập nhật thông tin nhân viên theo quyền và ràng buộc hiện có.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id,Employee request,CancellationToken ct){request.EmployeeID=id;await new EmployeeBUS().Update(request,ActorId,ct);return NoContent();}
    // Xóa hoặc khóa nhân viên theo lịch sử giao dịch, giữ nguyên SuperAdmin.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id,CancellationToken ct){await new EmployeeBUS().Delete(id,ActorId,ct);return NoContent();}
}
