// Mục đích: cấp connection mới từ cấu hình do GUI nạp; phụ thuộc MySqlConnector.
using MySqlConnector;
using BloomBookShop.DAO.Exceptions;
namespace BloomBookShop.DAO.Infrastructure;
// Tạo kết nối theo cấu hình ứng dụng.
public static class DbConnectionFactory
{
    private static string connectionString = string.Empty;
    // Nhận cấu hình kết nối cơ sở dữ liệu từ ứng dụng.
    public static void Configure(string value) => connectionString = value;
    // Tạo kết nối mới theo cấu hình hiện tại, chưa mở kết nối.
    public static MySqlConnection CreateConnection()
    {
        if (string.IsNullOrWhiteSpace(connectionString)) throw new DAOException("Chưa cấu hình ConnectionStrings:BookShop.");
        try { return new MySqlConnection(connectionString); }
        catch (ArgumentException ex) { throw new DAOException("Chuỗi kết nối BookShop không hợp lệ.",ex); }
    }
}
