using StudentManagement.Data;
using StudentManagement.Interfaces;
using StudentManagement.Models;

namespace StudentManagement.Services;

/// <summary>
/// Service xác thực người dùng
/// Single Responsibility: Chỉ xử lý authentication
/// </summary>
public class AuthService : IAuthService
{
    private readonly DataStore _dataStore;
    private User? _currentUser;

    public AuthService()
    {
        _dataStore = DataStore.Instance;
    }

    /// <summary>
    /// Đăng nhập - Sử dụng LINQ để tìm user
    /// </summary>
    public User? Login(string username, string password)
    {
        // Sử dụng LINQ để tìm kiếm user
        _currentUser = _dataStore.Users.GetAll()
            .FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);

        return _currentUser;
    }

    public void Logout()
    {
        _currentUser = null;
    }

    public User? GetCurrentUser() => _currentUser;

    public bool IsLoggedIn() => _currentUser != null;

    /// <summary>
    /// Kiểm tra quyền - Polymorphism qua Role
    /// </summary>
    public bool HasPermission(UserRole requiredRole)
    {
        if (_currentUser == null) return false;

        // Admin có tất cả quyền
        if (_currentUser.Role == UserRole.Admin) return true;

        // FacultyManager có quyền của chính mình và Student
        if (_currentUser.Role == UserRole.FacultyManager &&
            (requiredRole == UserRole.FacultyManager || requiredRole == UserRole.Student))
            return true;

        // Student chỉ có quyền của chính mình
        return _currentUser.Role == requiredRole;
    }
}
