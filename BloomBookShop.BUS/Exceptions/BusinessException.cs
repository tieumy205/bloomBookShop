// Mục đích: phân biệt lỗi tầng BUS với lỗi nghiệp vụ/tầng truy cập dữ liệu.
// Phụ thuộc: System.Exception; không phụ thuộc MySQL hoặc giao diện.
namespace BloomBookShop.BUS.Exceptions;

// Lỗi được báo từ tầng BUS.
public sealed class BusinessException : Exception
{
    // Khởi tạo lỗi với thông báo mô tả.
    public BusinessException(string message) : base(message)
    {
    }

    // Khởi tạo lỗi và giữ lại nguyên nhân gốc.
    public BusinessException(string message, Exception inner) : base(message, inner)
    {
    }
}
