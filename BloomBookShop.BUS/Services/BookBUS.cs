// Mục đích: CRUD sách, bảo toàn giá vốn/tồn kho; phụ thuộc BookDAO, validation và transaction BUS.
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
using BloomBookShop.BUS.Infrastructure;
namespace BloomBookShop.BUS.Services;
// Xử lý nghiệp vụ sách.
public sealed class BookBUS
{
    private readonly BookDAO dao = new();
    // Tìm sách theo mã.
    public Task<Book?> GetById(int id, CancellationToken ct = default) => dao.FindById(id,ct:ct);
    // Đọc danh sách sách theo phạm vi được phép.
    public Task<List<Book>> GetAll(int? limit = 20, int offset = 0, CancellationToken ct = default) => dao.FindAll(ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct:ct);
    // Tìm kiếm sách theo từ khóa và phân trang.
    public Task<List<Book>> Search(string query, int? limit = 20, int offset = 0, CancellationToken ct = default) => dao.Search(query,ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct:ct);
    // Đếm sách phù hợp với điều kiện tìm kiếm.
    public Task<long> Count(string query = "", CancellationToken ct = default) => dao.Count(query,ct:ct);
    // Kiểm tra thông tin và ràng buộc của sách.
    public static void ValidateBook(Book book)
    {
        book.ISBN=string.IsNullOrWhiteSpace(book.ISBN)?null:book.ISBN.Trim();
        ValidationUtil.Text(book.BookName,"Tên sách"); ValidationUtil.Text(book.PublisherName,"Nhà xuất bản");
        ValidationUtil.Require(book.QuotedPrice>=0 && book.SalePrice>=0 && book.SalePrice<=book.QuotedPrice,"Giá bán phải không âm và không vượt giá bìa.");
        ValidationUtil.Require(book.PublicationYear is >=1450 and <=9999 && (book.PageCount is null or >0),"Năm xuất bản hoặc số trang không hợp lệ.");
        ValidationUtil.Require(book.Status is "show" or "hide" && book.CoverType is "HardCover" or "PaperBack" && book.MinStock>=0,"Trạng thái, loại bìa hoặc tồn tối thiểu không hợp lệ.");
        ValidationUtil.Require(book.ImageURL.Length<=500 && (book.ISBN is null || book.ISBN.Length<=20),"URL ảnh hoặc ISBN vượt độ dài.");
    }
    // Thêm sách sau khi kiểm tra dữ liệu.
    public async Task<int> Create(Book book, int actorId, CancellationToken ct = default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct); ValidateBook(book);
        book.StockQuantity=0; book.AverageCost=0;
        return await dao.Insert(book,ct:ct);
    }
    // Cập nhật thông tin sách theo quyền và ràng buộc hiện có.
    public async Task Update(Book book, int actorId, CancellationToken ct = default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct); ValidateBook(book);
        await TransactionRunner.Run(async (conn,tx)=> {
            var old=await dao.FindByIdForUpdate(book.BookID,conn,tx,ct);
            ValidationUtil.Require(old is not null,"Không tìm thấy sách.");
            book.StockQuantity=old!.StockQuantity; book.AverageCost=old.AverageCost;
            await dao.Update(book,conn,tx,ct); return true;
        },ct);
    }
    // Xóa sách chưa phát sinh giao dịch; sách có lịch sử được chuyển sang ẩn.
    public async Task<string> Delete(int id, int actorId, CancellationToken ct = default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);
        return await TransactionRunner.Run(async (conn,tx)=> {
            ValidationUtil.Require(await dao.FindByIdForUpdate(id,conn,tx,ct) is not null,"Không tìm thấy sách.");
            if(await dao.HasHistory(id,conn,tx,ct)) { await dao.UpdateStatus(id,"hide",conn,tx,ct); return "hidden"; }
            await new ProductPromotionDAO().DeleteByBook(id,conn,tx,ct);
            await dao.DeleteById(id,conn,tx,ct); return "deleted";
        },ct);
    }
    // Tìm kiếm sách đang hiển thị tại cửa hàng.
    public Task<List<Book>> SearchPublic(string query,int? limit=20,int offset=0,CancellationToken ct=default)=>dao.SearchPublic(query,ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct);
    // Đếm sách đang hiển thị tại cửa hàng.
    public Task<long> CountPublic(string query,CancellationToken ct=default)=>dao.CountPublic(query,ct);
    // Tìm kiếm sách theo tình trạng tồn kho.
    public Task<List<Book>> SearchStock(string range,int? limit=20,int offset=0,CancellationToken ct=default)
    {
        ValidationUtil.Require(range is "" or "in_stock" or "low_stock" or "out_of_stock","Bộ lọc tồn kho không hợp lệ.");return dao.SearchStock(range,ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct);
    }
    // Đếm sách theo tình trạng tồn kho.
    public Task<long> CountStock(string range,CancellationToken ct=default)=>dao.CountStock(range,ct);
    // Thay thế danh mục của sách sau khi kiểm tra các mã liên kết.
    public async Task SetCategories(int bookId,IReadOnlyList<int> categoryIds,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);ValidationUtil.Require(categoryIds.Count>0&&categoryIds.Distinct().Count()==categoryIds.Count,"Danh mục trống hoặc bị trùng.");
        await TransactionRunner.Run(async(conn,tx)=>{
            ValidationUtil.Require(await dao.FindByIdForUpdate(bookId,conn,tx,ct) is not null,"Sách không tồn tại.");
            var relations=new BookCategoryDAO();await relations.DeleteByBook(bookId,conn,tx,ct);
            foreach(var id in categoryIds.Order())
            {
                ValidationUtil.Require(await new CategoryDAO().FindById(id,conn,tx,ct) is not null,"Danh mục không tồn tại.");await relations.Insert(new BookCategory{BookID=bookId,CategoryID=id},conn,tx,ct);
            }
            return true;
        },ct);
    }
    // Lấy sách đang hiện có tồn không vượt ngưỡng tối thiểu.
    public Task<List<Book>> GetLowStock(int? limit=20,int offset=0,CancellationToken ct=default)=>dao.FindLowStock(ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct);
    // Đếm sách đang hiện có tồn không vượt ngưỡng tối thiểu.
    public Task<long> CountLowStock(CancellationToken ct=default)=>dao.CountLowStock(ct);
}
