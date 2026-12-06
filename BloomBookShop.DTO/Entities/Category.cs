// Mục đích: DTO ánh xạ bảng Category, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng Category.
public sealed class Category
{
    // Khởi tạo dữ liệu danh mục.
    public Category()
    {
    }

    // Cột Category.CategoryID.
    public int CategoryID { get; set; }

    // Cột Category.CategoryName.
    public string CategoryName { get; set; } = string.Empty;
}
