// Mục đích: DTO ánh xạ bảng InventoryTransaction, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng InventoryTransaction.
public sealed class InventoryTransaction
{
    // Khởi tạo dữ liệu giao dịch kho.
    public InventoryTransaction()
    {
    }

    // Cột InventoryTransaction.InventoryTransactionID.
    public int InventoryTransactionID { get; set; }

    // Cột InventoryTransaction.BookID.
    public int BookID { get; set; }

    // Cột InventoryTransaction.TransactionType.
    public string TransactionType { get; set; } = string.Empty;

    // Cột InventoryTransaction.OldValue.
    public int OldValue { get; set; }

    // Cột InventoryTransaction.Quantity.
    public int Quantity { get; set; }

    // Cột InventoryTransaction.NewValue.
    public int NewValue { get; set; }

    // Cột InventoryTransaction.GRNID.
    public int? GRNID { get; set; }

    // Cột InventoryTransaction.OrderID.
    public int? OrderID { get; set; }

    // Cột InventoryTransaction.CreateAt.
    public DateTime CreateAt { get; set; }
}
