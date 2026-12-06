// Mục đích: lưu toàn bộ phiếu nháp nguyên tử từ form master-detail; không sửa phiếu Completed.
using BloomBookShop.BUS.Infrastructure;
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.BUS.Services;

public sealed partial class GoodsReceivedNoteBUS
{
    // Lưu phiếu nhập nháp cùng toàn bộ chi tiết trong một giao dịch.
    public async Task<int> SaveDraft(int id,int supplierId,int employeeId,IReadOnlyList<GRNDetail> items,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);await AuthorizationUtil.Staff(employeeId,ct:ct);
        ValidationUtil.Require(items.Count>0&&items.Count<=500&&items.Select(x=>x.BookID).Distinct().Count()==items.Count,"Phiếu cần 1–500 đầu sách không trùng nhau.");
        foreach(var item in items)ValidationUtil.Require(item.Quantity>0&&item.PurchaseCost>=0&&item.DiscountRate is >=0 and <=100,"Số lượng, giá nhập hoặc chiết khấu không hợp lệ.");
        return await TransactionRunner.Run(async(conn,tx)=>{
            ValidationUtil.Require(await new SupplierDAO().FindById(supplierId,conn,tx,ct) is not null,"Nhà cung cấp không tồn tại.");
            var note=id>0?await LockDraft(id,conn,tx,ct):new GoodsReceivedNote{Status="Draft",CreateAt=DateTime.Now};
            note.SupplierID=supplierId;note.EmployeeID=employeeId;note.SubTotal=CalculateTotal(items);note.FinalAmount=note.SubTotal;
            foreach(var item in items)ValidationUtil.Require(await new BookDAO().FindById(item.BookID,conn,tx,ct) is not null,"Sách nhập không tồn tại.");
            if(id==0)note.GRNID=await dao.Insert(note,conn,tx,ct);else await dao.Update(note,conn,tx,ct);
            var detailDao=new GRNDetailDAO();foreach(var old in await detailDao.FindByGRN(note.GRNID,conn,tx,ct))await detailDao.DeleteById(old.GRNDetailID,conn,tx,ct);
            foreach(var item in items){item.GRNDetailID=0;item.GRNID=note.GRNID;await detailDao.Insert(item,conn,tx,ct);}
            return note.GRNID;
        },ct);
    }
}
