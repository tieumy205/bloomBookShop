// Mục đích: transaction đa DAO do BUS sở hữu; phụ thuộc DAO và MySqlConnector, không chứa SQL.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using BloomBookShop.DAO.Exceptions;
namespace BloomBookShop.BUS.Infrastructure;
// Quản lý giao dịch và hoàn tác khi xử lý thất bại.
internal static class TransactionRunner
{
    // Thực hiện tác vụ trong giao dịch, tự hoàn tác khi có lỗi.
    internal static async Task<T> Run<T>(Func<MySqlConnection,MySqlTransaction,Task<T>> action, CancellationToken ct)
    {
        await using var conn = DbConnectionFactory.CreateConnection();
        try
        {
            await conn.OpenAsync(ct);
            await using var tx = await conn.BeginTransactionAsync(ct);
            try { var result = await action(conn,tx); await tx.CommitAsync(ct); return result; }
            catch { await tx.RollbackAsync(CancellationToken.None); throw; }
        }
        catch (MySqlException ex) { throw new DAOException("Giao dịch MySQL không thể hoàn tất.",ex); }
    }
}
