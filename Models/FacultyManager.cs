namespace StudentManagement.Models;

/// <summary>
/// Quản lý Khoa - Kế thừa từ User
/// Single Responsibility: Chỉ quản lý thông tin Quản lý Khoa
/// </summary>
public class FacultyManager : User
{
    public string FacultyId { get; set; } = string.Empty;
    public string FacultyName { get; set; } = string.Empty;

    public FacultyManager()
    {
        Role = UserRole.FacultyManager;
    }

    public override string GetRoleDescription()
    {
        return $"Quản lý Khoa {FacultyName} - Có quyền cập nhật điểm cho sinh viên theo từng môn học";
    }

    public override string GetDisplayInfo()
    {
        return $"🎓 Quản lý Khoa: {FullName} - Khoa {FacultyName}";
    }
}
