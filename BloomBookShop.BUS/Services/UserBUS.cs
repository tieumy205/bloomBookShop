// Mục đích: hồ sơ/đăng ký và mật khẩu khách hàng; phụ thuộc UserDAO và BCrypt đã duyệt.
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
using BloomBookShop.BUS.Infrastructure;
namespace BloomBookShop.BUS.Services;
// Xử lý nghiệp vụ khách hàng.
public sealed class UserBUS
{
    private readonly UserDAO dao=new();
    // Xác thực tên đăng nhập, mật khẩu và trạng thái tài khoản.
    public async Task<User> Login(string userName,string password,CancellationToken ct=default)
    {
        var user=await dao.FindByUserName(userName,ct:ct);
        ValidationUtil.Require(user is not null&&user.Status=="Active"&&ValidationUtil.VerifyPassword(password,user.Password),"Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản đã bị khóa.");
        user!.Password=string.Empty;return user;
    }
    // Thêm khách hàng sau khi kiểm tra dữ liệu.
    public async Task<int> Create(User user,CancellationToken ct=default)
    {
        user.Status="Active";Validate(user);ValidationUtil.Require(await dao.FindByUserName(user.UserName,ct:ct) is null,"Tên đăng nhập đã tồn tại.");
        user.Password=ValidationUtil.HashPassword(user.Password);user.Status="Active";return await dao.Insert(user,ct:ct);
    }
    // Kiểm tra thông tin và ràng buộc của khách hàng.
    public static void Validate(User user)
    {
        ValidationUtil.Account(user.UserName,user.NumberPhone,user.FirstName,user.LastName);
        ValidationUtil.Require(user.Email.Length<=255&&user.Gender.Length<=5&&user.Status is "Active" or "Lock","Email, giới tính hoặc trạng thái không hợp lệ.");
    }
    // Tìm khách hàng theo mã.
    public async Task<User> GetById(int userId,CancellationToken ct=default)
    {
        var user=await dao.FindById(userId,ct:ct);ValidationUtil.Require(user is not null,"Không tìm thấy khách hàng.");user!.Password=string.Empty;return user;
    }
    // Cập nhật thông tin khách hàng theo quyền và ràng buộc hiện có.
    public async Task Update(User user,int userId,CancellationToken ct=default)
    {
        await TransactionRunner.Run(async(conn,tx)=>{
            var old=await CustomerAccess.Lock(userId,conn,tx,ct);user.UserID=userId;user.UserName=old.UserName;user.Status=old.Status;
            Validate(user);user.Password=old.Password;await dao.Update(user,conn,tx,ct);return true;
        },ct);
    }
    // Kiểm tra mật khẩu hiện tại và cập nhật mật khẩu mới.
    public Task<bool> ChangePassword(int userId,string current,string next,CancellationToken ct=default)=>TransactionRunner.Run(async(conn,tx)=>{
        var user=await CustomerAccess.Lock(userId,conn,tx,ct);
        ValidationUtil.Require(ValidationUtil.VerifyPassword(current,user.Password),"Mật khẩu hiện tại không đúng.");
        user.Password=ValidationUtil.HashPassword(next);await dao.Update(user,conn,tx,ct);return true;
    },ct);
    // Tìm kiếm khách hàng theo từ khóa và phân trang.
    public async Task<List<User>> Search(string query,int actorId,int? limit=20,int offset=0,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);var users=await dao.Search(query,ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct:ct);users.ForEach(x=>x.Password=string.Empty);return users;
    }
    // Đếm khách hàng phù hợp với điều kiện tìm kiếm.
    public async Task<long> Count(string query,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);return await dao.Count(query,ct:ct);
    }
    // Khóa hoặc mở khóa tài khoản khách hàng.
    public async Task SetStatus(int id,bool active,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);
        await TransactionRunner.Run(async(conn,tx)=>{var user=await dao.FindByIdForUpdate(id,conn,tx,ct);ValidationUtil.Require(user is not null,"Không tìm thấy khách hàng.");user!.Status=active?"Active":"Lock";await dao.Update(user,conn,tx,ct);return true;},ct);
    }
    // Cập nhật thông tin khách hàng theo quyền và ràng buộc hiện có.
    public async Task UpdateAdmin(User user,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);Validate(user);
        await TransactionRunner.Run(async(conn,tx)=>{var old=await dao.FindByIdForUpdate(user.UserID,conn,tx,ct);ValidationUtil.Require(old is not null,"Khách hàng không tồn tại.");var duplicate=await dao.FindByUserName(user.UserName,conn,tx,ct);ValidationUtil.Require(duplicate is null||duplicate.UserID==user.UserID,"Tên đăng nhập đã tồn tại.");user.Password=old!.Password;await dao.Update(user,conn,tx,ct);return true;},ct);
    }
}
