namespace StudentManagement.Models;

/// <summary>
/// Khoa
/// </summary>
public class Faculty
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string FacultyCode { get; set; } = string.Empty;
    public string FacultyName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"{FacultyCode} - {FacultyName}";
    }
}
