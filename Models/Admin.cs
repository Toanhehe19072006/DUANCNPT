namespace StudentManagement.Models;

/// <summary>
/// Quản trị viên - Kế thừa từ User
/// Single Responsibility: Chỉ quản lý thông tin Admin
/// </summary>
public class Admin : User
{
    public string Department { get; set; } = "Phòng Đào Tạo";

    public Admin()
    {
        Role = UserRole.Admin;
    }

    public override string GetRoleDescription()
    {
        return "Quản trị viên hệ thống - Có quyền thêm sinh viên, môn học và gán sinh viên vào môn học";
    }

    public override string GetDisplayInfo()
    {
        return $"👑 Admin: {FullName} - {Department}";
    }
}
