// Mục đích: đăng nhập cookie, CSRF và hồ sơ; GUI chỉ gọi BUS, không chứa SQL.
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Services;
using BloomBookShop.BUS.Infrastructure;
using BloomBookShop.DTO.Entities;
using BloomBookShop.GUI.Models;
namespace BloomBookShop.GUI.Controllers.Backend;
// Tiếp nhận yêu cầu và điều phối nghiệp vụ tài khoản.
[Route("backend/account")]
public sealed class AccountBackendController : BackendController
{
    // Cấp mã chống giả mạo cho các yêu cầu thay đổi dữ liệu.
    [HttpGet("token"),AllowAnonymous]
    public IActionResult Token([FromServices] IAntiforgery antiforgery)=>Ok(new{token=antiforgery.GetAndStoreTokens(HttpContext).RequestToken});
    // Xác thực tên đăng nhập, mật khẩu và trạng thái tài khoản.
    [HttpPost("login"),AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request,CancellationToken ct)
    {
        int id;string name;string role;
        if(request.Employee){var e=await new EmployeeBUS().Login(request.UserName,request.Password,ct);id=e.EmployeeID;name=e.LastName+" "+e.FirstName;role=e.Role;}
        else{var u=await new UserBUS().Login(request.UserName,request.Password,ct);id=u.UserID;name=u.LastName+" "+u.FirstName;role="Customer";}
        var identity=new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,id.ToString()),new Claim(ClaimTypes.Name,name),new Claim(ClaimTypes.Role,role)],CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,new ClaimsPrincipal(identity));return Ok(new{id,name,role});
    }
    // Đăng ký tài khoản khách hàng sau khi kiểm tra thông tin.
    [HttpPost("register"),AllowAnonymous]
    public async Task<IActionResult> Register(User request,CancellationToken ct)=>Ok(new{id=await new UserBUS().Create(request,ct)});
    // Kết thúc phiên đăng nhập hiện tại.
    [HttpPost("logout"),Authorize]
    public async Task<IActionResult> Logout(){await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);return NoContent();}
    // Đọc thông tin tài khoản đang đăng nhập.
    [HttpGet("me"),Authorize]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        if(User.IsInRole("Customer"))return Ok(await new UserBUS().GetById(ActorId,ct));
        var employee=await AuthorizationUtil.Staff(ActorId,ct:ct);employee.Password=string.Empty;return Ok(employee);
    }
    // Cập nhật thông tin tài khoản theo quyền và ràng buộc hiện có.
    [HttpPut("me"),Authorize]
    public async Task<IActionResult> Update(User request,CancellationToken ct){if(User.IsInRole("Customer"))await new UserBUS().Update(request,ActorId,ct);else await new EmployeeBUS().UpdateSelf(request.FirstName,request.LastName,request.Email,request.NumberPhone,ActorId,ct);return NoContent();}
    // Đổi mật khẩu của tài khoản đang đăng nhập.
    [HttpPost("password"),Authorize]
    public async Task<IActionResult> Password(PasswordRequest request,CancellationToken ct)
    {
        if(User.IsInRole("Customer"))await new UserBUS().ChangePassword(ActorId,request.Current,request.Next,ct);
        else await new EmployeeBUS().ChangePassword(ActorId,request.Current,request.Next,ct);return NoContent();
    }
    // Đọc danh sách địa chỉ của khách hàng đang đăng nhập.
    [HttpGet("addresses"),Authorize(Roles="Customer")]
    public async Task<IActionResult> Addresses(CancellationToken ct)=>Ok(await new AddressBUS().GetAll(ActorId,ct));
    // Thêm địa chỉ nhận hàng cho khách hàng đang đăng nhập.
    [HttpPost("addresses"),Authorize(Roles="Customer")]
    public async Task<IActionResult> AddAddress(Address request,CancellationToken ct)=>Ok(new{id=await new AddressBUS().Create(request,ActorId,ct)});
    // Sửa địa chỉ thuộc khách hàng đang đăng nhập.
    [HttpPut("addresses/{id:int}"),Authorize(Roles="Customer")]
    public async Task<IActionResult> UpdateAddress(int id,Address request,CancellationToken ct){request.AddressID=id;await new AddressBUS().Update(request,ActorId,ct);return NoContent();}
    // Xóa địa chỉ thuộc khách hàng đang đăng nhập.
    [HttpDelete("addresses/{id:int}"),Authorize(Roles="Customer")]
    public async Task<IActionResult> DeleteAddress(int id,CancellationToken ct){await new AddressBUS().Delete(id,ActorId,ct);return NoContent();}
}
