// Mục đích: DTO ánh xạ bảng CartDetail, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng CartDetail.
public sealed class CartDetail
{
    // Khởi tạo dữ liệu chi tiết giỏ hàng.
    public CartDetail()
    {
    }

    // Cột CartDetail.CartDetailID.
    public int CartDetailID { get; set; }

    // Cột CartDetail.CartID.
    public int CartID { get; set; }

    // Cột CartDetail.BookID.
    public int BookID { get; set; }

    // Cột CartDetail.Quantity.
    public int Quantity { get; set; }
}
