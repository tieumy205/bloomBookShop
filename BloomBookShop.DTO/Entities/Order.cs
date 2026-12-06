// Mục đích: DTO ánh xạ bảng Order, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng Order.
public sealed class Order
{
    // Khởi tạo dữ liệu đơn hàng.
    public Order()
    {
    }

    // Cột Order.OrderID.
    public int OrderID { get; set; }

    // Cột Order.UserID.
    public int UserID { get; set; }

    // Cột Order.AddressID.
    public int? AddressID { get; set; }

    // Cột Order.ReceiverName.
    public string ReceiverName { get; set; } = string.Empty;

    // Cột Order.ReceiverPhone.
    public string ReceiverPhone { get; set; } = string.Empty;

    // Cột Order.ShippingAddress.
    public string ShippingAddress { get; set; } = string.Empty;

    // Cột Order.PaymentID.
    public int PaymentID { get; set; }

    // Cột Order.ShippingMethodID.
    public int? ShippingMethodID { get; set; }

    // Cột Order.PaymentStatus.
    public string PaymentStatus { get; set; } = string.Empty;

    // Cột Order.EmployeeID.
    public int? EmployeeID { get; set; }

    // Cột Order.ShippingFee.
    public decimal ShippingFee { get; set; }

    // Cột Order.CreateAt.
    public DateTime CreateAt { get; set; }

    // Cột Order.Status.
    public string Status { get; set; } = string.Empty;

    // Cột Order.AppliedPromotionID.
    public int? AppliedPromotionID { get; set; }

    // Cột Order.SubTotal.
    public decimal SubTotal { get; set; }

    // Cột Order.DiscountAmount.
    public decimal DiscountAmount { get; set; }

    // Cột Order.FinalAmount (do cơ sở dữ liệu tự tính).
    public decimal FinalAmount { get; set; }
}
