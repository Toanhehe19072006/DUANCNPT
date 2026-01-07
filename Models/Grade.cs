namespace StudentManagement.Models;

/// <summary>
/// Điểm số của sinh viên
/// </summary>
public class Grade
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string StudentId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;

    // Điểm thành phần
    public double? AttendanceScore { get; set; }    // Điểm chuyên cần (10%)
    public double? MidtermScore { get; set; }       // Điểm giữa kỳ (30%)
    public double? FinalScore { get; set; }         // Điểm cuối kỳ (60%)

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public string UpdatedBy { get; set; } = string.Empty;  // ID người cập nhật

    /// <summary>
    /// Tính điểm tổng kết (thang 10)
    /// </summary>
    public double? CalculateFinalGrade()
    {
        if (!AttendanceScore.HasValue || !MidtermScore.HasValue || !FinalScore.HasValue)
            return null;

        return Math.Round(
            AttendanceScore.Value * 0.1 +
            MidtermScore.Value * 0.3 +
            FinalScore.Value * 0.6,
            2);
    }

    /// <summary>
    /// Chuyển đổi điểm sang thang chữ
    /// </summary>
    public string GetLetterGrade()
    {
        var finalGrade = CalculateFinalGrade();
        if (!finalGrade.HasValue) return "Chưa có điểm";

        return finalGrade.Value switch
        {
            >= 9.0 => "A+ (Xuất sắc)",
            >= 8.5 => "A (Giỏi)",
            >= 8.0 => "B+ (Khá giỏi)",
            >= 7.0 => "B (Khá)",
            >= 6.5 => "C+ (Trung bình khá)",
            >= 5.5 => "C (Trung bình)",
            >= 5.0 => "D+ (Trung bình yếu)",
            >= 4.0 => "D (Yếu)",
            _ => "F (Không đạt)"
        };
    }

    /// <summary>
    /// Chuyển đổi sang thang điểm 4
    /// </summary>
    public double? GetGPA4()
    {
        var finalGrade = CalculateFinalGrade();
        if (!finalGrade.HasValue) return null;

        return finalGrade.Value switch
        {
            >= 9.0 => 4.0,
            >= 8.5 => 3.7,
            >= 8.0 => 3.5,
            >= 7.0 => 3.0,
            >= 6.5 => 2.5,
            >= 5.5 => 2.0,
            >= 5.0 => 1.5,
            >= 4.0 => 1.0,
            _ => 0.0
        };
    }
}
