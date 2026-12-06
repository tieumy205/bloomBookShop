// Mục đích: phiếu nhập Draft, tổng sau chiết khấu và hoàn thành bất biến; phụ thuộc DAO và transaction BUS.
using MySqlConnector;
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
using BloomBookShop.BUS.Infrastructure;
namespace BloomBookShop.BUS.Services;
// Xử lý nghiệp vụ phiếu nhập hàng.
public sealed partial class GoodsReceivedNoteBUS
{
    private readonly GoodsReceivedNoteDAO dao=new();
    // Đọc danh sách phiếu nhập hàng theo phạm vi được phép.
    public Task<List<GoodsReceivedNote>> GetAll(int? limit=20,int offset=0,CancellationToken ct=default)=>dao.FindAll(ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct:ct);
    // Tìm phiếu nhập hàng theo mã.
    public Task<GoodsReceivedNote?> GetById(int id,CancellationToken ct=default)=>dao.FindById(id,ct:ct);
    // Đọc chi tiết phiếu nhập và các sách nhập.
    public Task<List<GRNDetail>> GetDetails(int id,CancellationToken ct=default)=>new GRNDetailDAO().FindByGRN(id,ct:ct);
    // Thêm phiếu nhập hàng sau khi kiểm tra dữ liệu.
    public async Task<int> Create(int supplierId,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);ValidationUtil.Require(await new SupplierDAO().FindById(supplierId,ct:ct) is not null,"Nhà cung cấp không tồn tại.");
        return await dao.Insert(new GoodsReceivedNote{SupplierID=supplierId,EmployeeID=actorId,Status="Draft",CreateAt=DateTime.Now,SubTotal=0,FinalAmount=0},ct:ct);
    }
    // Khóa phiếu nhập để sửa và kiểm tra phiếu còn ở trạng thái nháp.
    private async Task<GoodsReceivedNote> LockDraft(int id,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct)
    {
        var note=await dao.FindByIdForUpdate(id,conn,tx,ct);ValidationUtil.Require(note is not null&&note.Status=="Draft","Chỉ được thay đổi phiếu nháp.");return note!;
    }
    // Cập nhật thông tin phiếu nhập khi phiếu còn ở trạng thái nháp.
    public async Task UpdateDraft(int id,int supplierId,int employeeId,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);await AuthorizationUtil.Staff(employeeId,ct:ct);
        await TransactionRunner.Run(async(conn,tx)=>{
            var note=await LockDraft(id,conn,tx,ct);ValidationUtil.Require(await new SupplierDAO().FindById(supplierId,conn,tx,ct) is not null,"Nhà cung cấp không tồn tại.");
            note.SupplierID=supplierId;note.EmployeeID=employeeId;await dao.Update(note,conn,tx,ct);return true;
        },ct);
    }
    // Tính tổng tiền nhập hàng sau chiết khấu từng dòng.
    public static decimal CalculateTotal(IEnumerable<GRNDetail> details)=>ValidationUtil.Money(details.Sum(x=>x.Quantity*x.PurchaseCost*(1-x.DiscountRate/100)));
    // Tính giá nhập bình quân gia quyền sau chiết khấu.
    public static decimal CalculateAverage(int stock,decimal oldAverage,int quantity,decimal cost,decimal discount)
    {
        ValidationUtil.Require(stock>=0&&quantity>=0&&cost>=0&&oldAverage>=0&&discount is >=0 and <=100,"Dữ liệu tính giá vốn không hợp lệ.");
        ValidationUtil.Require((long)stock+quantity<=int.MaxValue,"Tồn kho vượt giới hạn số nguyên.");
        return stock+quantity==0?oldAverage:ValidationUtil.Money((stock*oldAverage+quantity*cost*(1-discount/100))/(stock+quantity));
    }
    // Thêm hoặc sửa chi tiết phiếu nhập và tính lại tổng tiền.
    public async Task<int> SaveDetail(int noteId,GRNDetail detail,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);
        ValidationUtil.Require(detail.Quantity>0&&detail.PurchaseCost>=0&&detail.DiscountRate is >=0 and <=100,"Số lượng, giá nhập hoặc chiết khấu không hợp lệ.");
        return await TransactionRunner.Run(async(conn,tx)=>{
            var note=await LockDraft(noteId,conn,tx,ct);var detailDao=new GRNDetailDAO();
            ValidationUtil.Require(await new BookDAO().FindById(detail.BookID,conn,tx,ct) is not null,"Sách không tồn tại.");
            var all=await detailDao.FindByGRN(noteId,conn,tx,ct);detail.GRNID=noteId;
            ValidationUtil.Require(!all.Any(x=>x.BookID==detail.BookID&&x.GRNDetailID!=detail.GRNDetailID),"Sách đã có trong phiếu nhập.");
            int id;
            if(detail.GRNDetailID==0)id=await detailDao.Insert(detail,conn,tx,ct);
            else{ValidationUtil.Require(all.Any(x=>x.GRNDetailID==detail.GRNDetailID),"Chi tiết không thuộc phiếu nhập.");await detailDao.Update(detail,conn,tx,ct);id=detail.GRNDetailID;}
            await Recalculate(note,conn,tx,ct);return id;
        },ct);
    }
    // Tính lại tổng tiền phiếu nhập sau chiết khấu.
    private async Task Recalculate(GoodsReceivedNote note,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct)
    {
        note.SubTotal=CalculateTotal(await new GRNDetailDAO().FindByGRN(note.GRNID,conn,tx,ct));note.FinalAmount=note.SubTotal;await dao.Update(note,conn,tx,ct);
    }
    // Xóa chi tiết phiếu nhập và tính lại tổng tiền.
    public async Task RemoveDetail(int noteId,int detailId,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);
        await TransactionRunner.Run(async(conn,tx)=>{
            var note=await LockDraft(noteId,conn,tx,ct);var details=new GRNDetailDAO();var item=await details.FindById(detailId,conn,tx,ct);
            ValidationUtil.Require(item is not null&&item.GRNID==noteId,"Chi tiết không thuộc phiếu nhập.");
            await details.DeleteById(detailId,conn,tx,ct);await Recalculate(note,conn,tx,ct);return true;
        },ct);
    }
    // Xóa phiếu nhập hàng theo mã, kiểm tra các ràng buộc liên quan.
    public async Task Delete(int id,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);
        await TransactionRunner.Run(async(conn,tx)=>{await LockDraft(id,conn,tx,ct);await dao.DeleteById(id,conn,tx,ct);return true;},ct);
    }
    // Hoàn thành phiếu nhập và cập nhật tồn, giá vốn.
    public async Task Complete(int id,int actorId,CancellationToken ct=default)
    {
        await AuthorizationUtil.Staff(actorId,ct:ct);
        await TransactionRunner.Run(async(conn,tx)=>{
            var note=await LockDraft(id,conn,tx,ct);var details=await new GRNDetailDAO().FindByGRN(id,conn,tx,ct);
            ValidationUtil.Require(details.Count>0,"Phiếu nhập chưa có sách.");
            ValidationUtil.Require(note.SubTotal==note.FinalAmount,"Phiếu cũ khác quy tắc BR-22; cần lưu lại phiếu nháp trước khi hoàn thành.");
            foreach(var line in details.OrderBy(x=>x.BookID))await Import(line,conn,tx,ct);
            await dao.MarkCompleted(id,DateTime.Now,conn,tx,ct);return true;
        },ct);
    }
    // Cộng tồn, tính giá vốn bình quân và ghi sổ nhập kho trong cùng giao dịch.
    private static async Task Import(GRNDetail line,MySqlConnection conn,MySqlTransaction tx,CancellationToken ct)
    {
        var books=new BookDAO();var book=await books.FindByIdForUpdate(line.BookID,conn,tx,ct);ValidationUtil.Require(book is not null,"Sách nhập không tồn tại.");
        ValidationUtil.Require((long)book!.StockQuantity+line.Quantity<=int.MaxValue,"Tồn kho vượt giới hạn số nguyên.");
        var stock=checked(book.StockQuantity+line.Quantity);var average=CalculateAverage(book.StockQuantity,book.AverageCost,line.Quantity,line.PurchaseCost,line.DiscountRate);
        await books.UpdateStockAndCost(book.BookID,stock,average,conn,tx,ct);
        await new InventoryTransactionDAO().Insert(new InventoryTransaction{BookID=book.BookID,TransactionType="import",OldValue=book.StockQuantity,Quantity=line.Quantity,NewValue=stock,GRNID=line.GRNID,CreateAt=DateTime.Now},conn,tx,ct);
    }
    // Tìm kiếm phiếu nhập hàng theo từ khóa và phân trang.
    public Task<List<GoodsReceivedNote>> Search(string query,int? limit=20,int offset=0,CancellationToken ct=default)=>dao.Search(query,ValidationUtil.Limit(limit),ValidationUtil.Offset(offset),ct:ct);
    // Đếm phiếu nhập hàng phù hợp với điều kiện tìm kiếm.
    public Task<long> Count(string query="",CancellationToken ct=default)=>dao.Count(query,ct:ct);
}
