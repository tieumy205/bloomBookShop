// Mục đích: tài khoản nhân viên và quyền SuperAdmin, bảo vệ SuperAdmin hiện có; phụ thuộc EmployeeDAO.
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
using BloomBookShop.BUS.Infrastructure;
namespace BloomBookShop.BUS.Services;
// Xử lý nghiệp vụ nhân viên.
public sealed class EmployeeBUS
{
    private readonly EmployeeDAO dao=new();
    // Cập nhật hồ sơ nhân viên đang đăng nhập, giữ nguyên thông tin phân quyền.
    public async Task UpdateSelf(string firstName,string lastName,string email,string phone,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);
        await TransactionRunner.Run(async(conn,tx)=>{var old=await dao.FindByIdForUpdate(actorId,conn,tx,ct);ValidationUtil.Require(old is not null,"Không tìm thấy nhân viên.");old!.FirstName=firstName;old.LastName=lastName;old.Email=email;old.NumberPhone=phone;Validate(old,true);await dao.Update(old,conn,tx,ct);return true;},ct);
    }
    // Xác thực tên đăng nhập, mật khẩu và trạng thái tài khoản.
    public async Task<Employee> Login(string userName,string password,CancellationToken ct=default)
    {
        var employee=await dao.FindByUserName(userName,ct:ct);
        ValidationUtil.Require(employee is not null&&employee.Status=="Active"&&ValidationUtil.VerifyPassword(password,employee.Password),"Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản đã bị khóa.");employee!.Password=string.Empty;return employee;
    }
    // Kiểm tra thông tin và ràng buộc của nhân viên.
    public static void Validate(Employee employee,bool existingUsername=false)
    {
        ValidationUtil.Account(existingUsername&&employee.UserName.Length==2?"existing_account":employee.UserName,employee.NumberPhone,employee.FirstName,employee.LastName);
        ValidationUtil.Require(employee.Role is "Admin" or "SuperAdmin" && employee.Status is "Active" or "Lock" && employee.Email.Length<=255,"Role, trạng thái hoặc email không hợp lệ.");
    }
    // Đọc danh sách nhân viên theo phạm vi được phép.
    public async Task<List<Employee>> GetAll(int actorId,int? limit=20,int offset=0,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,true,ct);var rows=await dao.FindAll(ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct:ct);rows.ForEach(x=>x.Password=string.Empty);return rows;
    }
    // Thêm nhân viên sau khi kiểm tra dữ liệu.
    public async Task<int> Create(Employee employee,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,true,ct);if(string.IsNullOrEmpty(employee.Status))employee.Status="Active";if(string.IsNullOrEmpty(employee.Role))employee.Role="Admin";Validate(employee);
        ValidationUtil.Require(await dao.FindByUserName(employee.UserName,ct:ct) is null,"Tên đăng nhập đã tồn tại.");
        employee.Password=ValidationUtil.HashPassword(employee.Password);return await dao.Insert(employee,ct:ct);
    }
    // Cập nhật thông tin nhân viên theo quyền và ràng buộc hiện có.
    public async Task Update(Employee employee,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,true,ct);
        await TransactionRunner.Run(async(conn,tx)=>{
            var old=await dao.FindByIdForUpdate(employee.EmployeeID,conn,tx,ct);ValidationUtil.Require(old is not null,"Không tìm thấy nhân viên.");
            ValidationUtil.Require(old!.Role!="SuperAdmin"||(employee.Role==old.Role&&employee.Status=="Active"),"Không được đổi role hoặc khóa SuperAdmin.");
            Validate(employee,employee.UserName==old.UserName);
            var duplicate=await dao.FindByUserName(employee.UserName,conn,tx,ct);ValidationUtil.Require(duplicate is null||duplicate.EmployeeID==employee.EmployeeID,"Tên đăng nhập đã tồn tại.");
            employee.Password=old.Password;await dao.Update(employee,conn,tx,ct);return true;
        },ct);
    }
    // Xóa nhân viên chưa có giao dịch; nếu đã có thì khóa tài khoản, không xóa SuperAdmin.
    public async Task Delete(int id,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,true,ct);
        await TransactionRunner.Run(async(conn,tx)=>{
            var employee=await dao.FindByIdForUpdate(id,conn,tx,ct);ValidationUtil.Require(employee is not null&&employee.Role!="SuperAdmin","Không được xóa SuperAdmin hoặc tài khoản không tồn tại.");
            if(await dao.HasTransactions(id,conn,tx,ct)){employee!.Status="Lock";await dao.Update(employee,conn,tx,ct);}
            else await dao.DeleteById(id,conn,tx,ct);return true;
        },ct);
    }
    // Đếm nhân viên phù hợp với điều kiện tìm kiếm.
    public async Task<long> Count(string query,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,true,ct);return await dao.Count(query,ct:ct);
    }
    // Tìm kiếm nhân viên theo từ khóa và phân trang.
    public async Task<List<Employee>> Search(string query,int actorId,int? limit=20,int offset=0,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,true,ct);var rows=await dao.Search(query,ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct:ct);rows.ForEach(x=>x.Password=string.Empty);return rows;
    }
    // Kiểm tra mật khẩu hiện tại và cập nhật mật khẩu mới.
    public async Task ChangePassword(int actorId,string current,string next,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);
        await TransactionRunner.Run(async(conn,tx)=>{var employee=(await dao.FindByIdForUpdate(actorId,conn,tx,ct))!;ValidationUtil.Require(ValidationUtil.VerifyPassword(current,employee.Password),"Mật khẩu hiện tại không đúng.");employee.Password=ValidationUtil.HashPassword(next);await dao.Update(employee,conn,tx,ct);return true;},ct);
    }
}
