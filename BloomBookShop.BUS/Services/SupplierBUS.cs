// Mục đích: quản lý Suppliers với validation và bảo vệ dữ liệu tham chiếu; phụ thuộc SupplierDAO.
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
using BloomBookShop.BUS.Infrastructure;
namespace BloomBookShop.BUS.Services;
// Xử lý nghiệp vụ nhà cung cấp.
public sealed class SupplierBUS
{
 private readonly SupplierDAO dao=new();
 // Đọc danh sách nhà cung cấp theo phạm vi được phép.
 public Task<List<Supplier>> GetAll(int? limit=20,int offset=0,CancellationToken ct=default)=>dao.FindAll(ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct:ct);
 // Tìm kiếm nhà cung cấp theo từ khóa và phân trang.
 public Task<List<Supplier>> Search(string query,int? limit=20,int offset=0,CancellationToken ct=default)=>dao.Search(query,ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct:ct);
 // Đếm nhà cung cấp phù hợp với điều kiện tìm kiếm.
 public Task<long> Count(string query="",CancellationToken ct=default)=>dao.Count(query,ct:ct);
 // Thêm nhà cung cấp sau khi kiểm tra dữ liệu.
 public async Task<int> Create(Supplier entity,int actorId,CancellationToken ct=default)
 {
  await AuthorizationUtil.Staff(actorId,ct:ct);ValidationUtil.Text(entity.SupplierName,"Tên nhà cung cấp");ValidationUtil.Phone(entity.NumberPhone);ValidationUtil.Text(entity.Address,"Địa chỉ",500);return await dao.Insert(entity,ct:ct);
 }
 // Cập nhật thông tin nhà cung cấp theo quyền và ràng buộc hiện có.
 public async Task Update(Supplier entity,int actorId,CancellationToken ct=default)
 {
  await AuthorizationUtil.Staff(actorId,ct:ct);ValidationUtil.Text(entity.SupplierName,"Tên nhà cung cấp");ValidationUtil.Phone(entity.NumberPhone);ValidationUtil.Text(entity.Address,"Địa chỉ",500);
  ValidationUtil.Require(await dao.FindById(entity.SupplierID,ct:ct) is not null,"Không tìm thấy dữ liệu.");await dao.Update(entity,ct:ct);
 }
 // Xóa nhà cung cấp theo mã, kiểm tra các ràng buộc liên quan.
 public async Task Delete(int id,int actorId,CancellationToken ct=default)
 {
  await AuthorizationUtil.Staff(actorId,ct:ct);
  await TransactionRunner.Run(async(conn,tx)=>{
   ValidationUtil.Require(await dao.FindByIdForUpdate(id,conn,tx,ct) is not null,"Không tìm thấy dữ liệu.");
   ValidationUtil.Require(!await dao.HasReferences(id,conn,tx,ct),"Dữ liệu đã được tham chiếu, không thể xóa.");await dao.DeleteById(id,conn,tx,ct);return true;
  },ct);
 }
}
