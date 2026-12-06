// Mục đích: đọc hồ sơ/lịch sử và quản lý trạng thái khách hàng qua BUS.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Services;
using BloomBookShop.DTO.Entities;
using BloomBookShop.GUI.Models;
namespace BloomBookShop.GUI.Controllers.Backend;
// Tiếp nhận yêu cầu và điều phối nghiệp vụ khách hàng.
[Route("backend/customers"),Authorize(Roles="Admin,SuperAdmin")]
public sealed class CustomersBackendController : BackendController
{
    // Lưu khách hàng và địa chỉ mặc định trong cùng giao dịch.
    [HttpPost("profile")]
    public async Task<IActionResult> Save(CustomerProfileRequest request,CancellationToken ct)=>Ok(new{id=await new CustomerManagementBUS().Save(request.Customer,request.Address,ActorId,ct)});
    // Tìm kiếm khách hàng theo từ khóa và phân trang.
    [HttpGet]
    public async Task<IActionResult> Search(string query="",int limit=20,int offset=0,CancellationToken ct=default)=>Ok(new{rows=await new UserBUS().Search(query,ActorId,limit,offset,ct),total=await new UserBUS().Count(query,ActorId,ct)});
    // Đọc chi tiết khách hàng theo mã và quyền truy cập.
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detail(int id,CancellationToken ct)=>Ok(new{customer=await new UserBUS().GetById(id,ct),orders=await new OrderBUS().GetAll(id,20,0,ct)});
    // Thêm khách hàng sau khi kiểm tra dữ liệu.
    [HttpPost]
    public async Task<IActionResult> Create(User request,CancellationToken ct)=>Ok(new{id=await new UserBUS().Create(request,ct)});
    // Cập nhật thông tin khách hàng theo quyền và ràng buộc hiện có.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id,User request,CancellationToken ct){request.UserID=id;await new UserBUS().UpdateAdmin(request,ActorId,ct);return NoContent();}
    // Khóa hoặc mở khóa tài khoản khách hàng.
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> Status(int id,StatusRequest request,CancellationToken ct){await new UserBUS().SetStatus(id,request.Active,ActorId,ct);return NoContent();}
}
