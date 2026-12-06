// Mục đích: đọc quan hệ theo lô cho giao diện; không chứa nghiệp vụ hoặc SQL động.
using BloomBookShop.DAO.Infrastructure;
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.DAO.DataAccess;

// Đọc các bảng con để tránh một request cho mỗi dòng trên giao diện.
public sealed class PresentationDAO
{
    // Đọc danh mục và các liên kết với sách.
    public Task<List<BookCategory>> Categories(CancellationToken ct=default)=>DbCommands.Read("SELECT BookID,CategoryID FROM Book_Category ORDER BY BookID,CategoryID",[],r=>new BookCategory{BookID=r.GetInt32(0),CategoryID=r.GetInt32(1)},null,null,ct);
    // Đọc chi tiết đơn hàng phục vụ giao diện quản trị.
    public Task<List<OrderDetail>> OrderItems(CancellationToken ct=default)=>DbCommands.Read("SELECT OrderDetailID,OrderID,BookID,Quantity,SalePrice,UnitPrice,CostPrice FROM OrderDetail",[],r=>new OrderDetail{OrderDetailID=r.GetInt32(0),OrderID=r.GetInt32(1),BookID=r.GetInt32(2),Quantity=r.GetInt32(3),SalePrice=r.GetDecimal(4),UnitPrice=r.GetDecimal(5),CostPrice=r.GetDecimal(6)},null,null,ct);
    // Đọc chi tiết phiếu nhập theo lô.
    public Task<List<GRNDetail>> ReceiptItems(CancellationToken ct=default)=>DbCommands.Read("SELECT GRNDetailID,GRNID,BookID,Quantity,PurchaseCost,DiscountRate FROM GRN_Detail",[],r=>new GRNDetail{GRNDetailID=r.GetInt32(0),GRNID=r.GetInt32(1),BookID=r.GetInt32(2),Quantity=r.GetInt32(3),PurchaseCost=r.GetDecimal(4),DiscountRate=r.GetDecimal(5)},null,null,ct);
    // Đọc sổ nhập, xuất và hoàn kho theo thời gian.
    public Task<List<InventoryTransaction>> Ledger(CancellationToken ct=default)=>DbCommands.Read("SELECT InventoryTransactionID,BookID,TransactionType,OldValue,Quantity,NewValue,GRNID,OrderID,CreateAt FROM InventoryTransaction ORDER BY CreateAt DESC,InventoryTransactionID DESC",[],r=>new InventoryTransaction{InventoryTransactionID=r.GetInt32(0),BookID=r.GetInt32(1),TransactionType=r.GetString(2),OldValue=r.GetInt32(3),Quantity=r.GetInt32(4),NewValue=r.GetInt32(5),GRNID=r.IsDBNull(6)?null:r.GetInt32(6),OrderID=r.IsDBNull(7)?null:r.GetInt32(7),CreateAt=r.GetDateTime(8)},null,null,ct);
    // Đọc số lượng sách đã bán, không trả thông tin riêng của đơn.
    public Task<List<(int BookID,int Quantity)>> Sales(CancellationToken ct=default)=>DbCommands.Read("SELECT d.BookID,CAST(SUM(d.Quantity) AS SIGNED) FROM OrderDetail d JOIN `Order` o ON o.OrderID=d.OrderID WHERE o.Status='Completed' GROUP BY d.BookID",[],r=>(r.GetInt32(0),r.GetInt32(1)),null,null,ct);
    // Đọc tên nhân viên phục vụ bộ lọc, không trả mật khẩu hoặc quyền.
    public Task<List<Employee>> StaffNames(CancellationToken ct=default)=>DbCommands.Read("SELECT EmployeeID,FirstName,LastName,Status FROM Employee",[],r=>new Employee{EmployeeID=r.GetInt32(0),FirstName=r.GetString(1),LastName=r.GetString(2),Status=r.GetString(3)},null,null,ct);
}
