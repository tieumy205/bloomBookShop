// Mục đích: phân biệt lỗi tầng DAO với lỗi nghiệp vụ/tầng truy cập dữ liệu.
// Phụ thuộc: System.Exception; không phụ thuộc MySQL hoặc giao diện.
namespace BloomBookShop.DAO.Exceptions;

// Lỗi được báo từ tầng DAO.
public sealed class DAOException : Exception
{
    // Khởi tạo lỗi với thông báo mô tả.
    public DAOException(string message) : base(message)
    {
    }

    // Khởi tạo lỗi và giữ lại nguyên nhân gốc.
    public DAOException(string message, Exception inner) : base(message, inner)
    {
    }
}
