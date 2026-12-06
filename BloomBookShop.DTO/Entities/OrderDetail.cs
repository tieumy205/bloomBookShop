// Mục đích: DTO ánh xạ bảng OrderDetail, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng OrderDetail.
public sealed class OrderDetail
{
    // Khởi tạo dữ liệu chi tiết đơn hàng.
    public OrderDetail()
    {
    }

    // Cột OrderDetail.OrderDetailID.
    public int OrderDetailID { get; set; }

    // Cột OrderDetail.OrderID.
    public int OrderID { get; set; }

    // Cột OrderDetail.BookID.
    public int BookID { get; set; }

    // Cột OrderDetail.Quantity.
    public int Quantity { get; set; }

    // Cột OrderDetail.SalePrice.
    public decimal SalePrice { get; set; }

    // Cột OrderDetail.UnitPrice.
    public decimal UnitPrice { get; set; }

    // Cột OrderDetail.CostPrice.
    public decimal CostPrice { get; set; }
}
