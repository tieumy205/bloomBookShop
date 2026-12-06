// Mục đích: địa chỉ mặc định và quyền sở hữu BR-04/11; phụ thuộc AddressDAO, UserDAO và transaction BUS.
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
using BloomBookShop.BUS.Infrastructure;
namespace BloomBookShop.BUS.Services;
// Xử lý nghiệp vụ địa chỉ.
public sealed class AddressBUS
{
    private readonly AddressDAO dao=new();
    // Đọc danh sách địa chỉ theo phạm vi được phép.
    public Task<List<Address>> GetAll(int userId,CancellationToken ct=default)=>dao.FindByUser(userId,ct:ct);
    // Ghép địa chỉ nhận hàng, bỏ các phần còn trống.
    public static string Format(Address address)=>string.Join(", ",new[]{address.DetailAddress,address.District,address.Province}.Where(x=>!string.IsNullOrWhiteSpace(x)));
    // Kiểm tra thông tin và ràng buộc của địa chỉ.
    public static void Validate(Address address)
    {
        ValidationUtil.Text(address.ReceiverName,"Người nhận");ValidationUtil.Phone(address.ReceiverPhone);
        ValidationUtil.Text(address.DetailAddress,"Địa chỉ",500);ValidationUtil.Text(address.Province,"Tỉnh/thành phố");ValidationUtil.Require(address.District.Length<=255,"Quận/huyện vượt độ dài.");
    }
    // Thêm địa chỉ sau khi kiểm tra dữ liệu.
    public Task<int> Create(Address address,int userId,CancellationToken ct=default)
    {
        Validate(address);address.UserID=userId;
        return TransactionRunner.Run(async(conn,tx)=>{
            await CustomerAccess.Lock(userId,conn,tx,ct);var current=await dao.FindByUser(userId,conn,tx,ct);
            address.IsDefault=address.IsDefault||current.Count==0;
            if(address.IsDefault)await dao.ResetDefault(userId,conn,tx,ct);
            return await dao.Insert(address,conn,tx,ct);
        },ct);
    }
    // Cập nhật thông tin địa chỉ theo quyền và ràng buộc hiện có.
    public Task<bool> Update(Address address,int userId,CancellationToken ct=default)
    {
        Validate(address);address.UserID=userId;
        return TransactionRunner.Run(async(conn,tx)=>{
            await CustomerAccess.Lock(userId,conn,tx,ct);var old=await dao.FindByIdForUpdate(address.AddressID,conn,tx,ct);
            ValidationUtil.Require(old is not null && old.UserID==userId,"Không có quyền với địa chỉ.");
            ValidationUtil.Require(!old!.IsDefault||address.IsDefault,"Phải có ít nhất một địa chỉ mặc định.");
            if(address.IsDefault)await dao.ResetDefault(userId,conn,tx,ct);
            await dao.Update(address,conn,tx,ct);return true;
        },ct);
    }
    // Xóa địa chỉ theo mã, kiểm tra các ràng buộc liên quan.
    public Task<bool> Delete(int id,int userId,CancellationToken ct=default)=>TransactionRunner.Run(async(conn,tx)=>{
        await CustomerAccess.Lock(userId,conn,tx,ct);var old=await dao.FindByIdForUpdate(id,conn,tx,ct);
        ValidationUtil.Require(old is not null&&old.UserID==userId,"Không có quyền với địa chỉ.");
        if(old!.IsDefault)await dao.ResetDefault(userId,conn,tx,ct);
        await dao.DeleteById(id,conn,tx,ct);
        var others=await dao.FindByUser(userId,conn,tx,ct);
        if(old.IsDefault&&others.Count>0){var first=others.OrderBy(x=>x.AddressID).First();first.IsDefault=true;await dao.Update(first,conn,tx,ct);}
        return true;
    },ct);
}
