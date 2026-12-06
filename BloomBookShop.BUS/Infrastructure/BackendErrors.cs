// Mục đích: phân loại lỗi để GUI không tham chiếu trực tiếp DAO; phụ thuộc DAOException.
using BloomBookShop.DAO.Exceptions;
namespace BloomBookShop.BUS.Infrastructure;
// Phân loại lỗi truy cập cơ sở dữ liệu.
public static class BackendErrors
{
    // Kiểm tra lỗi có bắt nguồn từ truy cập cơ sở dữ liệu hay không.
    public static bool IsDatabaseError(Exception exception)=>exception is DAOException;
}
