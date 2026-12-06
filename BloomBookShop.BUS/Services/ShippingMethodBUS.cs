// Mục đích: CRUD cấu hình giao hàng và tính phí theo BR-30..33; phụ thuộc ShippingMethodDAO.
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
using BloomBookShop.BUS.Infrastructure;
namespace BloomBookShop.BUS.Services;
// Xử lý nghiệp vụ phương thức vận chuyển.
public sealed class ShippingMethodBUS
{
    private readonly ShippingMethodDAO dao=new();
    // Đọc phương thức vận chuyển đang hoạt động.
    public Task<List<ShippingMethod>> GetActive(CancellationToken ct=default)=>dao.FindActive(ct:ct);
    // Đọc danh sách phương thức vận chuyển theo phạm vi được phép.
    public Task<List<ShippingMethod>> GetAll(int? limit=20,int offset=0,CancellationToken ct=default)=>dao.FindAll(ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct:ct);
    // Kiểm tra phương thức giao hàng và tính phí theo ngưỡng miễn phí.
    public static decimal CalculateFee(ShippingMethod method,decimal subTotal)
    {
        ValidationUtil.Require(method.IsActive,"Phương thức vận chuyển không khả dụng.");
        ValidationUtil.Require(subTotal>=0,"Tạm tính không được âm.");
        return method.FreeShipThreshold.HasValue && subTotal>=method.FreeShipThreshold.Value?0:method.Fee;
    }
    // Kiểm tra thông tin và ràng buộc của phương thức vận chuyển.
    public static void Validate(ShippingMethod method)
    {
        ValidationUtil.Text(method.MethodName,"Tên phương thức");
        ValidationUtil.Require(method.Description.Length<=500 && method.Fee>=0 && (method.FreeShipThreshold is null or >=0),"Phí, ngưỡng miễn phí hoặc mô tả không hợp lệ.");
    }
    // Thêm phương thức vận chuyển sau khi kiểm tra dữ liệu.
    public async Task<int> Create(ShippingMethod method,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);Validate(method);return await dao.Insert(method,ct:ct);
    }
    // Cập nhật thông tin phương thức vận chuyển theo quyền và ràng buộc hiện có.
    public async Task Update(ShippingMethod method,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);Validate(method);
        ValidationUtil.Require(await dao.FindById(method.ShippingMethodID,ct:ct) is not null,"Không tìm thấy phương thức vận chuyển.");await dao.Update(method,ct:ct);
    }
    // Ngừng sử dụng phương thức vận chuyển, giữ nguyên lịch sử đơn.
    public async Task Delete(int id,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);
        await TransactionRunner.Run(async(conn,tx)=>{var method=await dao.FindByIdForUpdate(id,conn,tx,ct);ValidationUtil.Require(method is not null,"Không tìm thấy phương thức vận chuyển.");method!.IsActive=false;await dao.Update(method,conn,tx,ct);return true;},ct);
    }
}
