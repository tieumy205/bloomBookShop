// Mục đích: danh mục thanh toán chỉ đọc, phục vụ checkout; phụ thuộc PaymentDAO.
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.BUS.Services;
// Xử lý nghiệp vụ phương thức thanh toán.
public sealed class PaymentBUS
{
    // Đọc danh sách phương thức thanh toán theo phạm vi được phép.
    public Task<List<Payment>> GetAll(CancellationToken ct=default)=>new PaymentDAO().FindAll(100,0,ct:ct);
}
