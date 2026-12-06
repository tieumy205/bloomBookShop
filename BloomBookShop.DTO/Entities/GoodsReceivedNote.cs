// Mục đích: DTO ánh xạ bảng GoodsReceivedNote, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng GoodsReceivedNote.
public sealed class GoodsReceivedNote
{
    // Khởi tạo dữ liệu phiếu nhập hàng.
    public GoodsReceivedNote()
    {
    }

    // Cột GoodsReceivedNote.GRNID.
    public int GRNID { get; set; }

    // Cột GoodsReceivedNote.SupplierID.
    public int SupplierID { get; set; }

    // Cột GoodsReceivedNote.EmployeeID.
    public int EmployeeID { get; set; }

    // Cột GoodsReceivedNote.SubTotal.
    public decimal SubTotal { get; set; }

    // Cột GoodsReceivedNote.CreateAt.
    public DateTime CreateAt { get; set; }

    // Cột GoodsReceivedNote.Status.
    public string Status { get; set; } = string.Empty;

    // Cột GoodsReceivedNote.CompletedDate.
    public DateTime? CompletedDate { get; set; }

    // Cột GoodsReceivedNote.FinalAmount.
    public decimal FinalAmount { get; set; }
}
