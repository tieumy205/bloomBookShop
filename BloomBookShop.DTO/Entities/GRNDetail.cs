// Mục đích: DTO ánh xạ bảng GRN_Detail, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng GRN_Detail.
public sealed class GRNDetail
{
    // Khởi tạo dữ liệu chi tiết phiếu nhập.
    public GRNDetail()
    {
    }

    // Cột GRN_Detail.GRNDetailID.
    public int GRNDetailID { get; set; }

    // Cột GRN_Detail.GRNID.
    public int GRNID { get; set; }

    // Cột GRN_Detail.BookID.
    public int BookID { get; set; }

    // Cột GRN_Detail.Quantity.
    public int Quantity { get; set; }

    // Cột GRN_Detail.PurchaseCost.
    public decimal PurchaseCost { get; set; }

    // Cột GRN_Detail.DiscountRate.
    public decimal DiscountRate { get; set; }
}
