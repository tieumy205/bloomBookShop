// Mục đích: truy vấn bảng Employee, chỉ thao tác ADO.NET, không tính nghiệp vụ.
// Phụ thuộc: DTO, DbCommands và MySqlConnector; dùng lại conn/tx do BUS truyền.
using MySqlConnector;
using BloomBookShop.DAO.Infrastructure;
using Entity = BloomBookShop.DTO.Entities.Employee;
namespace BloomBookShop.DAO.DataAccess;
// Truy cập dữ liệu nhân viên.
public sealed partial class EmployeeDAO
{
    // Đọc danh sách nhân viên theo phạm vi được phép.
    public Task<List<Entity>> FindAll(int limit = 20, int offset = 0, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `EmployeeID`, `UserName`, `NumberPhone`, `FirstName`, `LastName`, `Email`, `Status`, `Role`, `Password` FROM `Employee` ORDER BY `EmployeeID` LIMIT @Limit OFFSET @Offset", [DbCommands.P("@Limit", limit), DbCommands.P("@Offset", offset)], conn, tx, ct);
    }
    // Tìm nhân viên theo mã.
    public async Task<Entity?> FindById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return (await Query("SELECT `EmployeeID`, `UserName`, `NumberPhone`, `FirstName`, `LastName`, `Email`, `Status`, `Role`, `Password` FROM `Employee` WHERE `EmployeeID`=@Id", [DbCommands.P("@Id", id)], conn, tx, ct)).SingleOrDefault();
    }
    // Tìm và khóa nhân viên theo mã để cập nhật trong giao dịch.
    public async Task<Entity?> FindByIdForUpdate(int id, MySqlConnection conn, MySqlTransaction tx, CancellationToken ct = default)
    {
        return (await Query("SELECT `EmployeeID`, `UserName`, `NumberPhone`, `FirstName`, `LastName`, `Email`, `Status`, `Role`, `Password` FROM `Employee` WHERE `EmployeeID`=@Id FOR UPDATE", [DbCommands.P("@Id", id)], conn, tx, ct)).SingleOrDefault();
    }
    // Tìm kiếm nhân viên theo từ khóa và phân trang.
    public Task<List<Entity>> Search(string query, int limit, int offset, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return Query("SELECT `EmployeeID`, `UserName`, `NumberPhone`, `FirstName`, `LastName`, `Email`, `Status`, `Role`, `Password` FROM `Employee` WHERE (`UserName` LIKE @Query OR `NumberPhone` LIKE @Query OR `FirstName` LIKE @Query OR `LastName` LIKE @Query OR `Email` LIKE @Query OR `Status` LIKE @Query OR `Role` LIKE @Query) ORDER BY `EmployeeID` LIMIT @Limit OFFSET @Offset", [DbCommands.P("@Query", "%" + query + "%"), DbCommands.P("@Limit", limit), DbCommands.P("@Offset", offset)], conn, tx, ct);
    }
    // Đếm nhân viên phù hợp với điều kiện tìm kiếm.
    public async Task<long> Count(string query = "", MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        var result = await DbCommands.Read("SELECT COUNT(*) FROM `Employee` WHERE (`UserName` LIKE @Query OR `NumberPhone` LIKE @Query OR `FirstName` LIKE @Query OR `LastName` LIKE @Query OR `Email` LIKE @Query OR `Status` LIKE @Query OR `Role` LIKE @Query)", [DbCommands.P("@Query", "%" + query + "%")], r => r.GetInt64(0), conn, tx, ct);
        return result[0];
    }
    // Thêm nhân viên và trả mã bản ghi mới.
    public Task<int> Insert(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("INSERT INTO `Employee` (`UserName`, `NumberPhone`, `FirstName`, `LastName`, `Email`, `Status`, `Role`, `Password`) VALUES (@UserName, @NumberPhone, @FirstName, @LastName, @Email, @Status, @Role, @Password)", [DbCommands.P("@UserName", entity.UserName), DbCommands.P("@NumberPhone", entity.NumberPhone), DbCommands.P("@FirstName", entity.FirstName), DbCommands.P("@LastName", entity.LastName), DbCommands.P("@Email", entity.Email), DbCommands.P("@Status", entity.Status), DbCommands.P("@Role", entity.Role), DbCommands.P("@Password", entity.Password)], conn, tx, true, ct);
    }
    // Cập nhật thông tin nhân viên theo quyền và ràng buộc hiện có.
    public Task<int> Update(Entity entity, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("UPDATE `Employee` SET `UserName`=@UserName, `NumberPhone`=@NumberPhone, `FirstName`=@FirstName, `LastName`=@LastName, `Email`=@Email, `Status`=@Status, `Role`=@Role, `Password`=@Password WHERE `EmployeeID`=@Id", [DbCommands.P("@UserName", entity.UserName), DbCommands.P("@NumberPhone", entity.NumberPhone), DbCommands.P("@FirstName", entity.FirstName), DbCommands.P("@LastName", entity.LastName), DbCommands.P("@Email", entity.Email), DbCommands.P("@Status", entity.Status), DbCommands.P("@Role", entity.Role), DbCommands.P("@Password", entity.Password), DbCommands.P("@Id", entity.EmployeeID)], conn, tx, false, ct);
    }
    // Xóa nhân viên theo mã, kiểm tra các ràng buộc liên quan.
    public Task<int> DeleteById(int id, MySqlConnection? conn = null, MySqlTransaction? tx = null, CancellationToken ct = default)
    {
        return DbCommands.Write("DELETE FROM `Employee` WHERE `EmployeeID`=@Id", [DbCommands.P("@Id", id)], conn, tx, false, ct);
    }
    // Thực hiện truy vấn có tham số và trả danh sách nhân viên.
    private Task<List<Entity>> Query(string sql, MySqlParameter[] parameters, MySqlConnection? conn, MySqlTransaction? tx, CancellationToken ct) => DbCommands.Read(sql,parameters,Map,conn,tx,ct);
    // Ánh xạ dòng dữ liệu truy vấn sang đối tượng nhân viên.
    private static Entity Map(MySqlDataReader r) => new()
    {
        EmployeeID = r.GetInt32(0),
        UserName = r.GetString(1),
        NumberPhone = r.GetString(2),
        FirstName = r.GetString(3),
        LastName = r.GetString(4),
        Email = r.GetString(5),
        Status = r.GetString(6),
        Role = r.GetString(7),
        Password = r.GetString(8),
    };
}
