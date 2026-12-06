// Mục đích: định danh từ cookie đã xác thực, không lấy actor/user từ JSON; phụ thuộc ASP.NET Core.
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Exceptions;
namespace BloomBookShop.GUI.Controllers.Backend;
// Tiếp nhận yêu cầu và điều phối nghiệp vụ dữ liệu.
[ApiController]
public abstract class BackendController : ControllerBase
{
    protected int ActorId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier),out var id)?id:throw new BusinessException("Cần đăng nhập.");
}
