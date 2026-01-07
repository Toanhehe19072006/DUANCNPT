using StudentManagement.Models;

namespace StudentManagement.Interfaces;

/// <summary>
/// Interface Service xác thực - Interface Segregation (SOLID)
/// Chỉ chứa các method liên quan đến authentication
/// </summary>
public interface IAuthService
{
    User? Login(string username, string password);
    void Logout();
    User? GetCurrentUser();
    bool IsLoggedIn();
    bool HasPermission(UserRole requiredRole);
}
