// Mục đích: DTO ánh xạ bảng Carts, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng Carts.
public sealed class Cart
{
    // Khởi tạo dữ liệu giỏ hàng.
    public Cart()
    {
    }

    // Cột Carts.CartID.
    public int CartID { get; set; }

    // Cột Carts.UserID.
    public int UserID { get; set; }
}
