// Mục đích: DTO ánh xạ bảng Suppliers, không chứa nghiệp vụ hoặc SQL.
// Phụ thuộc: kiểu dữ liệu chuẩn .NET; nullable bám theo schema MySQL hiện tại.
namespace BloomBookShop.DTO.Entities;

// Dữ liệu của bảng Suppliers.
public sealed class Supplier
{
    // Khởi tạo dữ liệu nhà cung cấp.
    public Supplier()
    {
    }

    // Cột Suppliers.SupplierID.
    public int SupplierID { get; set; }

    // Cột Suppliers.SupplierName.
    public string SupplierName { get; set; } = string.Empty;

    // Cột Suppliers.NumberPhone.
    public string NumberPhone { get; set; } = string.Empty;

    // Cột Suppliers.Address.
    public string Address { get; set; } = string.Empty;
}
