// Mục đích: JSON sách cho cửa hàng và CRUD quản trị; phụ thuộc BookBUS, không gọi DAO.
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS.Services;
using BloomBookShop.DTO.Entities;
using BloomBookShop.GUI.Models;
namespace BloomBookShop.GUI.Controllers.Backend;
// Tiếp nhận yêu cầu và điều phối nghiệp vụ sách.
[Route("backend/books")]
public sealed class BooksBackendController : BackendController
{
    // Lưu thông tin sách và danh mục trong cùng giao dịch.
    [HttpPost("profile"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Save(BookProfileRequest request,CancellationToken ct)=>Ok(new{id=await new BookManagementBUS().Save(request.Book,request.CategoryIds,ActorId,ct)});

    // Kiểm tra định dạng, dung lượng và lưu ảnh bìa sách lên máy chủ.
    [HttpPost("image"),Authorize(Roles="Admin,SuperAdmin"),RequestSizeLimit(3*1024*1024)]
    public async Task<IActionResult> Image([FromForm] IFormFile file,CancellationToken ct)
    {
        if(file.Length is <=0 or >2*1024*1024)return BadRequest(new{message="Ảnh phải từ 1 byte đến 2 MB."});
        await using var source=file.OpenReadStream();var header=new byte[12];var read=await source.ReadAsync(header,ct);source.Position=0;
        var ext=read>=8&&header.Take(8).SequenceEqual(new byte[]{137,80,78,71,13,10,26,10})?".png":read>=3&&header[0]==255&&header[1]==216&&header[2]==255?".jpg":read>=12&&System.Text.Encoding.ASCII.GetString(header,0,4)=="RIFF"&&System.Text.Encoding.ASCII.GetString(header,8,4)=="WEBP"?".webp":null;
        if(ext is null)return BadRequest(new{message="Chọn ảnh PNG, JPG hoặc WebP hợp lệ."});
        var root=Path.Combine(HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().WebRootPath,"uploads","books");Directory.CreateDirectory(root);
        var name=Guid.NewGuid().ToString("N")+ext;await using var target=System.IO.File.Create(Path.Combine(root,name));await source.CopyToAsync(target,ct);
        return Ok(new{url="/uploads/books/"+name});
    }
    // Tìm kiếm sách theo từ khóa và phân trang.
    [HttpGet,AllowAnonymous]
    public async Task<IActionResult> Search(string query="",int limit=20,int offset=0,CancellationToken ct=default)=>Ok(new{rows=(await new BookBUS().SearchPublic(query,limit,offset,ct)).Select(BookView.From),total=await new BookBUS().CountPublic(query,ct)});
    // Đọc danh sách sách theo phạm vi được phép.
    [HttpGet("{id:int}"),AllowAnonymous]
    public async Task<IActionResult> Get(int id,CancellationToken ct){var book=await new BookBUS().GetById(id,ct);return book is null||book.Status!="show"?NotFound():Ok(BookView.From(book));}
    // Đọc dữ liệu sách phục vụ quản trị.
    [HttpGet("admin"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Admin(string query="",int limit=20,int offset=0,CancellationToken ct=default)=>Ok(new{rows=await new BookBUS().Search(query,limit,offset,ct),total=await new BookBUS().Count(query,ct)});
    // Thêm sách sau khi kiểm tra dữ liệu.
    [HttpPost,Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Create(Book request,CancellationToken ct)=>Ok(new{id=await new BookBUS().Create(request,ActorId,ct)});
    // Cập nhật thông tin sách theo quyền và ràng buộc hiện có.
    [HttpPut("{id:int}"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Update(int id,Book request,CancellationToken ct){request.BookID=id;await new BookBUS().Update(request,ActorId,ct);return NoContent();}
    // Xóa hoặc ẩn sách theo lịch sử giao dịch.
    [HttpDelete("{id:int}"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Delete(int id,CancellationToken ct)=>Ok(new{result=await new BookBUS().Delete(id,ActorId,ct)});
    // Đọc danh mục và các liên kết với sách.
    [HttpPut("{id:int}/categories"),Authorize(Roles="Admin,SuperAdmin")]
    public async Task<IActionResult> Categories(int id,int[] categoryIds,CancellationToken ct){await new BookBUS().SetCategories(id,categoryIds,ActorId,ct);return NoContent();}
}
