// Mục đích: ánh xạ sách và danh mục; phụ thuộc DTO và MySqlConnector.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu liên kết sách và danh mục.
public sealed class BookCategoryDAO
{
 // Tìm liên kết sách và danh mục theo mã sách.
 public Task<List<BookCategory>> FindByBook(int bookId, MySqlConnection? conn=null,MySqlTransaction? tx=null,CancellationToken ct=default) => DbCommands.Read("SELECT BookID,CategoryID FROM Book_Category WHERE BookID=@Id",[DbCommands.P("@Id",bookId)],r=>new BookCategory{BookID=r.GetInt32(0),CategoryID=r.GetInt32(1)},conn,tx,ct);
 // Thêm liên kết sách và danh mục và trả mã bản ghi mới.
 public Task<int> Insert(BookCategory entity,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default) => DbCommands.Write("INSERT INTO Book_Category(BookID,CategoryID) VALUES(@BookID,@CategoryID)",[DbCommands.P("@BookID",entity.BookID),DbCommands.P("@CategoryID",entity.CategoryID)],conn,tx,false,ct);
 // Xóa liên kết sách và danh mục theo mã sách.
 public Task<int> DeleteByBook(int bookId,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct=default) => DbCommands.Write("DELETE FROM Book_Category WHERE BookID=@Id",[DbCommands.P("@Id",bookId)],conn,tx,false,ct);
}
