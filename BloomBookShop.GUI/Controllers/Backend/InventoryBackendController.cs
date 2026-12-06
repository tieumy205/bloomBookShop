// Mục đích: đọc tồn/lịch sử và báo cáo thực tế từ BUS; không chứa SQL hoặc phép tính nghiệp vụ.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Services;
namespace BloomBookShop.GUI.Controllers.Backend;
// Tiếp nhận yêu cầu và điều phối nghiệp vụ tồn kho.
[Route("backend/inventory"),Authorize(Roles="Admin,SuperAdmin")]
public sealed class InventoryBackendController : BackendController
{
    // Đọc danh sách tồn kho theo phạm vi được phép.
    [HttpGet]
    public async Task<IActionResult> Get(string range="",int limit=20,int offset=0,CancellationToken ct=default)=>Ok(new{rows=await new BookBUS().SearchStock(range,limit,offset,ct),total=await new BookBUS().CountStock(range,ct)});
    // Đọc lịch sử nhập, xuất và hoàn kho của sách.
    [HttpGet("{bookId:int}/history")]
    public async Task<IActionResult> History(int bookId,int limit=20,int offset=0,CancellationToken ct=default)=>Ok(new{rows=await new InventoryBUS().GetByBook(bookId,ActorId,limit,offset,ct),total=await new InventoryBUS().CountByBook(bookId,ActorId,ct)});
    // Lấy số liệu thống kê theo bộ lọc và quyền quản trị.
    [HttpGet("/backend/reports")]
    public async Task<IActionResult> Report(DateTime from,DateTime to,string group="revenue",string period="month",CancellationToken ct=default)=>Ok(await new ReportBUS().GetSales(from,to,group,period,ActorId,ct));
    // Lấy danh sách sách đang hiện có tồn không vượt ngưỡng tối thiểu.
    [HttpGet("low-stock")]
    public async Task<IActionResult> LowStock(int limit=4,int offset=0,CancellationToken ct=default)=>Ok(new{rows=await new BookBUS().GetLowStock(limit,offset,ct),total=await new BookBUS().CountLowStock(ct)});
}
