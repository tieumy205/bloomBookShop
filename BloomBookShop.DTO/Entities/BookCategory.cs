// Mục đích: DTO ánh xạ bảng Book_Category, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng Book_Category.
public sealed class BookCategory
{
    // Khởi tạo dữ liệu liên kết sách và danh mục.
    public BookCategory()
    {
    }

    // Cột Book_Category.BookID.
    public int BookID { get; set; }

    // Cột Book_Category.CategoryID.
    public int CategoryID { get; set; }
}
