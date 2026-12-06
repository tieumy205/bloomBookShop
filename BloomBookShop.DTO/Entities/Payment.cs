// Mục đích: DTO ánh xạ bảng Payments, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng Payments.
public sealed class Payment
{
    // Khởi tạo dữ liệu phương thức thanh toán.
    public Payment()
    {
    }

    // Cột Payments.PaymentID.
    public int PaymentID { get; set; }

    // Cột Payments.PaymentName.
    public string PaymentName { get; set; } = string.Empty;
}
