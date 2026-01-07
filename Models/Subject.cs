namespace StudentManagement.Models;

/// <summary>
/// Môn học
/// Single Responsibility: Chỉ quản lý thông tin môn học
/// </summary>
public class Subject
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string SubjectCode { get; set; } = string.Empty;  // Mã môn học
    public string SubjectName { get; set; } = string.Empty;  // Tên môn học
    public int Credits { get; set; }                          // Số tín chỉ
    public string FacultyId { get; set; } = string.Empty;    // Thuộc khoa nào
    public string Semester { get; set; } = string.Empty;     // Học kỳ
    public int AcademicYear { get; set; }                    // Năm học

    public override string ToString()
    {
        return $"{SubjectCode} - {SubjectName} ({Credits} tín chỉ)";
    }
}
