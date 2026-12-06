// Mục đích: đọc sổ kho bất biến cho trang quản trị; phụ thuộc InventoryTransactionDAO, BookDAO.
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
using BloomBookShop.BUS.Infrastructure;
namespace BloomBookShop.BUS.Services;
// Xử lý nghiệp vụ tồn kho.
public sealed class InventoryBUS
{
    // Đọc lịch sử nhập, xuất và hoàn kho của sách.
    public async Task<List<InventoryTransaction>> GetByBook(int bookId,int actorId,int? limit=20,int offset=0,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);return await new InventoryTransactionDAO().FindByBook(bookId,ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct);
    }
    // Đếm giao dịch kho của sách theo mã sách.
    public async Task<long> CountByBook(int bookId,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);return await new InventoryTransactionDAO().CountByBook(bookId,ct);
    }
}
