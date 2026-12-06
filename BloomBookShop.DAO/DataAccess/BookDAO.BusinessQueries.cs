// Mục đích: truy vấn quan hệ/khóa tham chiếu của Book; chỉ truy cập dữ liệu.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.Book;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu sách.
public sealed partial class BookDAO
{
// Kiểm tra sách đã phát sinh giao dịch hay chưa.
public async Task<bool> HasHistory(int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default)
{
 var rows=await DbCommands.Read("SELECT EXISTS(SELECT 1 FROM OrderDetail WHERE BookID=@Id) OR EXISTS(SELECT 1 FROM GRN_Detail WHERE BookID=@Id) OR EXISTS(SELECT 1 FROM InventoryTransaction WHERE BookID=@Id)",[DbCommands.P("@Id",id)],r=>r.GetBoolean(0),conn,tx,ct);return rows[0];
}
// Tìm kiếm sách theo tình trạng tồn kho.
public Task<List<Entity>> SearchStock(string range, int limit, int offset, CancellationToken ct = default) => Query("SELECT * FROM Books WHERE (@Range='' OR (@Range='in_stock' AND StockQuantity>MinStock) OR (@Range='low_stock' AND StockQuantity>0 AND StockQuantity<=MinStock) OR (@Range='out_of_stock' AND StockQuantity=0)) ORDER BY BookID LIMIT @Limit OFFSET @Offset",[DbCommands.P("@Range",range),DbCommands.P("@Limit",limit),DbCommands.P("@Offset",offset)],null,null,ct);
// Đếm sách theo tình trạng tồn kho.
public async Task<long> CountStock(string range, CancellationToken ct = default) => (await DbCommands.Read("SELECT COUNT(*) FROM Books WHERE (@Range='' OR (@Range='in_stock' AND StockQuantity>MinStock) OR (@Range='low_stock' AND StockQuantity>0 AND StockQuantity<=MinStock) OR (@Range='out_of_stock' AND StockQuantity=0))",[DbCommands.P("@Range",range)],r=>r.GetInt64(0),null,null,ct))[0];
// Tìm kiếm sách đang hiển thị tại cửa hàng.
public Task<List<Entity>> SearchPublic(string query,int limit,int offset,CancellationToken ct=default)=>Query("SELECT * FROM Books WHERE Status='show' AND (BookName LIKE @Query OR AuthorName LIKE @Query OR PublisherName LIKE @Query) ORDER BY BookID LIMIT @Limit OFFSET @Offset",[DbCommands.P("@Query","%"+query+"%"),DbCommands.P("@Limit",limit),DbCommands.P("@Offset",offset)],null,null,ct);
// Đếm sách đang hiển thị tại cửa hàng.
public async Task<long> CountPublic(string query,CancellationToken ct=default)=>(await DbCommands.Read("SELECT COUNT(*) FROM Books WHERE Status='show' AND (BookName LIKE @Query OR AuthorName LIKE @Query OR PublisherName LIKE @Query)",[DbCommands.P("@Query","%"+query+"%")],r=>r.GetInt64(0),null,null,ct))[0];
    // Truy vấn sách đang hiện có tồn không vượt ngưỡng tối thiểu.
    public Task<List<Entity>> FindLowStock(int limit,int offset,CancellationToken ct=default)=>Query("SELECT * FROM Books WHERE Status='show' AND StockQuantity>0 AND StockQuantity<=MinStock ORDER BY StockQuantity,BookID LIMIT @Limit OFFSET @Offset",[DbCommands.P("@Limit",limit),DbCommands.P("@Offset",offset)],null,null,ct);
    // Đếm sách đang hiện có tồn không vượt ngưỡng tối thiểu.
    public async Task<long> CountLowStock(CancellationToken ct=default)=>(await DbCommands.Read("SELECT COUNT(*) FROM Books WHERE Status='show' AND StockQuantity>0 AND StockQuantity<=MinStock",[],r=>r.GetInt64(0),null,null,ct))[0];
}
