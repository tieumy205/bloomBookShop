// Mục đích: gộp giỏ hàng, kiểm tra tồn và chủ sở hữu; phụ thuộc DAO, không chứa SQL.
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
using BloomBookShop.BUS.Infrastructure;
namespace BloomBookShop.BUS.Services;
// Xử lý nghiệp vụ giỏ hàng.
public sealed class CartBUS
{
    // Đọc danh sách giỏ hàng theo phạm vi được phép.
    public async Task<List<CartDetail>> GetAll(int userId,CancellationToken ct=default)
    {
        var cart=(await new CartDAO().FindByUser(userId,ct:ct)).SingleOrDefault();
        return cart is null?[]:await new CartDetailDAO().FindByCart(cart.CartID,ct:ct);
    }
    // Thêm sách vào giỏ, gộp số lượng nếu đã có.
    public Task<int> AddItem(int userId,int bookId,int quantity,CancellationToken ct=default)=>TransactionRunner.Run(async(conn,tx)=>{
        ValidationUtil.Require(quantity>0,"Số lượng phải lớn hơn 0.");await CustomerAccess.Lock(userId,conn,tx,ct);
        var cartDao=new CartDAO();var cart=(await cartDao.FindByUser(userId,conn,tx,ct)).SingleOrDefault();
        if(cart is null){cart=new Cart{UserID=userId};cart.CartID=await cartDao.Insert(cart,conn,tx,ct);}
        var book=await new BookDAO().FindByIdForUpdate(bookId,conn,tx,ct);
        ValidationUtil.Require(book is not null&&book.Status=="show","Sách không khả dụng.");
        var detailDao=new CartDetailDAO();var old=await detailDao.FindByCartAndBook(cart.CartID,bookId,conn,tx,ct);
        var total=checked((long)(old?.Quantity??0)+quantity);ValidationUtil.Require(total<=book!.StockQuantity,"Số lượng vượt tồn kho.");
        if(old is not null){await detailDao.UpdateQuantity(old.CartDetailID,(int)total,conn,tx,ct);return old.CartDetailID;}
        return await detailDao.Insert(new CartDetail{CartID=cart.CartID,BookID=bookId,Quantity=quantity},conn,tx,ct);
    },ct);
    // Cập nhật số lượng sách thuộc giỏ của khách hàng.
    public Task<bool> UpdateItem(int userId,int detailId,int quantity,CancellationToken ct=default)=>Change(userId,detailId,quantity,false,ct);
    // Xóa sách khỏi giỏ của khách hàng.
    public Task<bool> RemoveItem(int userId,int detailId,CancellationToken ct=default)=>Change(userId,detailId,0,true,ct);
    // Kiểm tra quyền sở hữu giỏ và áp dụng thay đổi số lượng sách.
    private Task<bool> Change(int userId,int detailId,int quantity,bool remove,CancellationToken ct)=>TransactionRunner.Run(async(conn,tx)=>{
        await CustomerAccess.Lock(userId,conn,tx,ct);var cart=(await new CartDAO().FindByUser(userId,conn,tx,ct)).SingleOrDefault();
        ValidationUtil.Require(cart is not null,"Không có quyền với giỏ hàng.");var dao=new CartDetailDAO();
        var line=await dao.FindByCartIdAndDetailId(cart!.CartID,detailId,conn,tx,ct);ValidationUtil.Require(line is not null,"Không có quyền với sản phẩm trong giỏ.");
        if(remove){await dao.DeleteById(detailId,conn,tx,ct);return true;}
        var book=await new BookDAO().FindByIdForUpdate(line!.BookID,conn,tx,ct);
        ValidationUtil.Require(quantity>0&&book is not null&&book.Status=="show"&&quantity<=book.StockQuantity,"Số lượng không hợp lệ hoặc vượt tồn kho.");
        await dao.UpdateQuantity(detailId,quantity,conn,tx,ct);return true;
    },ct);
}
