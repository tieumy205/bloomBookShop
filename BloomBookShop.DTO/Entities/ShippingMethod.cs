// Mục đích: DTO ánh xạ bảng ShippingMethod, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng ShippingMethod.
public sealed class ShippingMethod
{
    // Khởi tạo dữ liệu phương thức vận chuyển.
    public ShippingMethod()
    {
    }

    // Cột ShippingMethod.ShippingMethodID.
    public int ShippingMethodID { get; set; }

    // Cột ShippingMethod.MethodName.
    public string MethodName { get; set; } = string.Empty;

    // Cột ShippingMethod.Description.
    public string Description { get; set; } = string.Empty;

    // Cột ShippingMethod.Fee.
    public decimal Fee { get; set; }

    // Cột ShippingMethod.FreeShipThreshold.
    public decimal? FreeShipThreshold { get; set; }

    // Cột ShippingMethod.IsActive.
    public bool IsActive { get; set; }
}
