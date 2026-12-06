// Mục đích: truy vấn quan hệ của Order; phụ thuộc ADO.NET và DTO, không chứa nghiệp vụ.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.Order;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu đơn hàng.
public sealed partial class OrderDAO
{
    // Tìm đơn hàng theo mã khách hàng.
    public Task<List<Entity>> FindByUser(int userId, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `OrderID`, `UserID`, `AddressID`, `ReceiverName`, `ReceiverPhone`, `ShippingAddress`, `PaymentID`, `ShippingMethodID`, `PaymentStatus`, `EmployeeID`, `ShippingFee`, `CreateAt`, `Status`, `AppliedPromotionID`, `SubTotal`, `DiscountAmount`, `FinalAmount` FROM `Order` WHERE `UserID`=@UserID ORDER BY `CreateAt` DESC LIMIT @Limit OFFSET @Offset", [DbCommands.P("@UserID", userId), DbCommands.P("@Limit", limit), DbCommands.P("@Offset", offset)], conn, tx, ct);
    }
    // Lấy đơn hàng trong khoảng thời gian được chỉ định.
    public Task<List<Entity>> FindByDateRange(DateTime from, DateTime to, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `OrderID`, `UserID`, `AddressID`, `ReceiverName`, `ReceiverPhone`, `ShippingAddress`, `PaymentID`, `ShippingMethodID`, `PaymentStatus`, `EmployeeID`, `ShippingFee`, `CreateAt`, `Status`, `AppliedPromotionID`, `SubTotal`, `DiscountAmount`, `FinalAmount` FROM `Order` WHERE `CreateAt`>=@From AND `CreateAt`<@To ORDER BY `OrderID`", [DbCommands.P("@From", from), DbCommands.P("@To", to)], conn, tx, ct);
    }
    // Cập nhật trạng thái đơn hàng.
    public Task<int> UpdateStatus(int id, string status, int? employeeId, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE `Order` SET Status=@Status,EmployeeID=@EmployeeID WHERE OrderID=@Id", [DbCommands.P("@Status", status), DbCommands.P("@EmployeeID", employeeId), DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
    // Cập nhật trạng thái thanh toán của đơn hàng.
    public Task<int> UpdatePaymentStatus(int id, string status, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE `Order` SET PaymentStatus=@Status WHERE OrderID=@Id", [DbCommands.P("@Status", status), DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
}
