// Mục đích: lưu khách hàng và địa chỉ trên form quản trị trong cùng transaction; không thay schema.
using BloomBookShop.BUS.Infrastructure;
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.BUS.Services;

// Điều phối form quản trị khách hàng.
public sealed class CustomerManagementBUS
{
    // Lưu khách hàng và địa chỉ mặc định trong cùng giao dịch.
    public async Task<int> Save(User user,Address address,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);UserBUS.Validate(user);AddressBUS.Validate(address);
        var newPassword=user.UserID==0?ValidationUtil.HashPassword(user.Password):null;
        return await TransactionRunner.Run(async(conn,tx)=>{
            var users=new UserDAO();var duplicate=await users.FindByUserName(user.UserName,conn,tx,ct);
            ValidationUtil.Require(duplicate is null||duplicate.UserID==user.UserID,"Tên đăng nhập đã tồn tại.");
            if(user.UserID==0){user.Password=newPassword!;user.UserID=await users.Insert(user,conn,tx,ct);}
            else{var old=await users.FindByIdForUpdate(user.UserID,conn,tx,ct);ValidationUtil.Require(old is not null,"Không tìm thấy khách hàng.");user.Password=old!.Password;await users.Update(user,conn,tx,ct);}
            var addresses=new AddressDAO();var all=await addresses.FindByUser(user.UserID,conn,tx,ct);var current=all.FirstOrDefault(x=>x.IsDefault)??all.FirstOrDefault();
            address.UserID=user.UserID;address.IsDefault=current?.IsDefault??true;
            if(current is null)await addresses.Insert(address,conn,tx,ct);else{address.AddressID=current.AddressID;await addresses.Update(address,conn,tx,ct);}
            return user.UserID;
        },ct);
    }
}
