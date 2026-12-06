// Mục đích: xác minh nhân viên thực tế tại BUS; phụ thuộc EmployeeDAO.
using BloomBookShop.DAO.DataAccess;
using BloomBookShop.DTO.Entities;
namespace BloomBookShop.BUS.Infrastructure;
// Kiểm tra quyền truy cập nghiệp vụ.
public static class AuthorizationUtil
{
    // Kiểm tra nhân viên đang hoạt động và có vai trò được phép.
    public static async Task<Employee> Staff(int actorId, bool superAdmin = false, CancellationToken ct = default)
    {
        var employee = await new EmployeeDAO().FindById(actorId,ct:ct);
        ValidationUtil.Require(employee is not null && employee.Status=="Active","Nhân viên không tồn tại hoặc đã bị khóa.");
        ValidationUtil.Require(!superAdmin || employee!.Role=="SuperAdmin","Chỉ SuperAdmin được quản lý nhân viên.");
        return employee!;
    }
}
