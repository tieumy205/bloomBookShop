// Mục đích: lưu metadata sách và liên kết danh mục nguyên tử, không nhận tồn/giá vốn từ GUI.
using BloomBookShop.BUS.Infrastructure;
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.BUS.Services;

// Điều phối form sách với danh mục.
public sealed class BookManagementBUS
{
    // Lưu thông tin sách và danh mục trong cùng giao dịch.
    public async Task<int> Save(Book book,IReadOnlyList<int> categoryIds,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);BookBUS.ValidateBook(book);
        ValidationUtil.Require(categoryIds.Count>0&&categoryIds.Distinct().Count()==categoryIds.Count,"Chọn danh mục hợp lệ, không trùng nhau.");
        return await TransactionRunner.Run(async(conn,tx)=>{
            foreach(var id in categoryIds)ValidationUtil.Require(await new CategoryDAO().FindById(id,conn,tx,ct) is not null,"Danh mục không tồn tại.");
            var dao=new BookDAO();
            if(book.BookID==0){book.StockQuantity=0;book.AverageCost=0;book.BookID=await dao.Insert(book,conn,tx,ct);}
            else{var old=await dao.FindByIdForUpdate(book.BookID,conn,tx,ct);ValidationUtil.Require(old is not null,"Không tìm thấy sách.");book.StockQuantity=old!.StockQuantity;book.AverageCost=old.AverageCost;await dao.Update(book,conn,tx,ct);}
            var links=new BookCategoryDAO();await links.DeleteByBook(book.BookID,conn,tx,ct);foreach(var id in categoryIds)await links.Insert(new BookCategory{BookID=book.BookID,CategoryID=id},conn,tx,ct);
            return book.BookID;
        },ct);
    }
}
