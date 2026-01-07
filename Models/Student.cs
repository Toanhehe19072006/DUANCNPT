namespace StudentManagement.Models;

/// <summary>
/// Sinh viên - Kế thừa từ User
/// Single Responsibility: Chỉ quản lý thông tin Sinh viên
/// </summary>
public class Student : User
{
    public string StudentCode { get; set; } = string.Empty;  // Mã sinh viên
    public string FacultyId { get; set; } = string.Empty;    // Khoa
    public string ClassName { get; set; } = string.Empty;    // Lớp
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public int EnrollmentYear { get; set; }                  // Năm nhập học

    public Student()
    {
        Role = UserRole.Student;
    }

    public override string GetRoleDescription()
    {
        return "Sinh viên - Có quyền xem kết quả học tập và chỉnh sửa thông tin cá nhân";
    }

    public override string GetDisplayInfo()
    {
        return $"📚 SV: {StudentCode} - {FullName} - Lớp {ClassName}";
    }

    /// <summary>
    /// Tạo Student từ dữ liệu CSV
    /// </summary>
    public static Student FromCsvLine(string[] fields)
    {
        return new Student
        {
            Id = Guid.NewGuid().ToString(),
            StudentCode = fields[0].Trim(),
            FullName = fields[1].Trim(),
            Email = fields[2].Trim(),
            Phone = fields[3].Trim(),
            DateOfBirth = DateTime.TryParse(fields[4].Trim(), out var dob) ? dob : DateTime.Now,
            FacultyId = fields[5].Trim(),
            ClassName = fields[6].Trim(),
            EnrollmentYear = int.TryParse(fields[7].Trim(), out var year) ? year : DateTime.Now.Year,
            Address = fields.Length > 8 ? fields[8].Trim() : "",
            Username = fields[0].Trim().ToLower(),  // Username = mã sinh viên
            Password = fields[0].Trim()              // Password mặc định = mã sinh viên
        };
    }
}
