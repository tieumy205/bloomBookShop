// Mục đích: quản lý Category với validation và bảo vệ dữ liệu tham chiếu; phụ thuộc CategoryDAO.
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
using BloomBookShop.BUS.Infrastructure;
namespace BloomBookShop.BUS.Services;
// Xử lý nghiệp vụ danh mục.
public sealed class CategoryBUS
{
 private readonly CategoryDAO dao=new();
 // Đọc danh sách danh mục theo phạm vi được phép.
 public Task<List<Category>> GetAll(int? limit=20,int offset=0,CancellationToken ct=default)=>dao.FindAll(ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct:ct);
 // Tìm kiếm danh mục theo từ khóa và phân trang.
 public Task<List<Category>> Search(string query,int? limit=20,int offset=0,CancellationToken ct=default)=>dao.Search(query,ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct:ct);
 // Đếm danh mục phù hợp với điều kiện tìm kiếm.
 public Task<long> Count(string query="",CancellationToken ct=default)=>dao.Count(query,ct:ct);
 // Thêm danh mục sau khi kiểm tra dữ liệu.
 public async Task<int> Create(Category entity,int actorId,CancellationToken ct=default)
 {
  await AuthorizationUtil.Staff(actorId,ct:ct);ValidationUtil.Text(entity.CategoryName,"Tên danh mục");return await dao.Insert(entity,ct:ct);
 }
 // Cập nhật thông tin danh mục theo quyền và ràng buộc hiện có.
 public async Task Update(Category entity,int actorId,CancellationToken ct=default)
 {
  await AuthorizationUtil.Staff(actorId,ct:ct);ValidationUtil.Text(entity.CategoryName,"Tên danh mục");
  ValidationUtil.Require(await dao.FindById(entity.CategoryID,ct:ct) is not null,"Không tìm thấy dữ liệu.");await dao.Update(entity,ct:ct);
 }
 // Xóa danh mục theo mã, kiểm tra các ràng buộc liên quan.
 public async Task Delete(int id,int actorId,CancellationToken ct=default)
 {
  await AuthorizationUtil.Staff(actorId,ct:ct);
  await TransactionRunner.Run(async(conn,tx)=>{
   ValidationUtil.Require(await dao.FindByIdForUpdate(id,conn,tx,ct) is not null,"Không tìm thấy dữ liệu.");
   ValidationUtil.Require(!await dao.HasReferences(id,conn,tx,ct),"Dữ liệu đã được tham chiếu, không thể xóa.");await dao.DeleteById(id,conn,tx,ct);return true;
  },ct);
 }
}
