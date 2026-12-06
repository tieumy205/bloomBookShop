// Mục đích: DTO ánh xạ bảng Address, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng Address.
public sealed class Address
{
    // Khởi tạo dữ liệu địa chỉ.
    public Address()
    {
    }

    // Cột Address.AddressID.
    public int AddressID { get; set; }

    // Cột Address.UserID.
    public int UserID { get; set; }

    // Cột Address.ReceiverName.
    public string ReceiverName { get; set; } = string.Empty;

    // Cột Address.ReceiverPhone.
    public string ReceiverPhone { get; set; } = string.Empty;

    // Cột Address.DetailAddress.
    public string DetailAddress { get; set; } = string.Empty;

    // Cột Address.Province.
    public string Province { get; set; } = string.Empty;

    // Cột Address.District.
    public string District { get; set; } = string.Empty;

    // Cột Address.IsDefault.
    public bool IsDefault { get; set; }

    // Cột Address.DefaultUserID (do cơ sở dữ liệu tự tính).
    public int? DefaultUserID { get; set; }
}
