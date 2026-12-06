// Mục đích: cấu hình kết nối qua BUS để GUI không tham chiếu DAO; phụ thuộc DbConnectionFactory.
using BloomBookShop.DAO.Infrastructure;
namespace BloomBookShop.BUS;
// Cấu hình kết nối cơ sở dữ liệu cho các tầng nghiệp vụ.
public static class BackendConfiguration
{
    // Nhận cấu hình kết nối cơ sở dữ liệu từ ứng dụng.
    public static void Configure(string connectionString) => DbConnectionFactory.Configure(connectionString);
}
