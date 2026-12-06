// Mục đích: DTO ánh xạ bảng Books, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng Books.
public sealed class Book
{
    // Khởi tạo dữ liệu sách.
    public Book()
    {
    }

    // Cột Books.BookID.
    public int BookID { get; set; }

    // Cột Books.BookName.
    public string BookName { get; set; } = string.Empty;

    // Cột Books.ISBN.
    public string? ISBN { get; set; }

    // Cột Books.PublicationYear.
    public int PublicationYear { get; set; }

    // Cột Books.PublisherName.
    public string PublisherName { get; set; } = string.Empty;

    // Cột Books.QuotedPrice.
    public decimal QuotedPrice { get; set; }

    // Cột Books.AuthorName.
    public string? AuthorName { get; set; }

    // Cột Books.ImageURL.
    public string ImageURL { get; set; } = string.Empty;

    // Cột Books.PageCount.
    public int? PageCount { get; set; }

    // Cột Books.Description.
    public string? Description { get; set; }

    // Cột Books.Status.
    public string Status { get; set; } = string.Empty;

    // Cột Books.CoverType.
    public string CoverType { get; set; } = string.Empty;

    // Cột Books.SalePrice.
    public decimal SalePrice { get; set; }

    // Cột Books.StockQuantity.
    public int StockQuantity { get; set; }

    // Cột Books.AverageCost.
    public decimal AverageCost { get; set; }

    // Cột Books.MinStock.
    public int MinStock { get; set; }
}
