namespace StudentManagement.Models;

/// <summary>
/// Base class cho tất cả người dùng - Thể hiện tính kế thừa (Inheritance)
/// </summary>
public abstract class User
{
    public string Id { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public UserRole Role { get; protected set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Abstract method - buộc các class con phải implement (Abstraction)
    public abstract string GetRoleDescription();

    // Virtual method - có thể override (Polymorphism)
    public virtual string GetDisplayInfo()
    {
        return $"[{Role}] {FullName} - {Email}";
    }
}

/// <summary>
/// Enum phân quyền người dùng
/// </summary>
public enum UserRole
{
    Admin,          // Quản trị viên
    FacultyManager, // Quản lý Khoa
    Student         // Sinh viên
}
