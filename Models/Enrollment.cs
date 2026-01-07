namespace StudentManagement.Models;

/// <summary>
/// Đăng ký môn học - Liên kết giữa Sinh viên và Môn học
/// </summary>
public class Enrollment
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string StudentId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public DateTime EnrolledAt { get; set; } = DateTime.Now;
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
}

public enum EnrollmentStatus
{
    Active,     // Đang học
    Completed,  // Đã hoàn thành
    Dropped     // Đã hủy
}
