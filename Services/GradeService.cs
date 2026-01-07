using StudentManagement.Data;
using StudentManagement.Interfaces;
using StudentManagement.Models;

namespace StudentManagement.Services;

/// <summary>
/// Service quản lý điểm
/// Sử dụng LINQ và PLINQ để tính toán
/// </summary>
public class GradeService : IGradeService
{
    private readonly DataStore _dataStore;

    public GradeService()
    {
        _dataStore = DataStore.Instance;
    }

    /// <summary>
    /// Lấy điểm của sinh viên theo môn - LINQ
    /// </summary>
    public Grade? GetGrade(string studentId, string subjectId)
    {
        return _dataStore.Grades.GetAll()
            .FirstOrDefault(g => g.StudentId == studentId && g.SubjectId == subjectId);
    }

    /// <summary>
    /// Lấy tất cả điểm của sinh viên - LINQ
    /// </summary>
    public IEnumerable<Grade> GetGradesByStudent(string studentId)
    {
        return _dataStore.Grades.GetAll()
            .Where(g => g.StudentId == studentId);
    }

    /// <summary>
    /// Lấy tất cả điểm của môn học - LINQ
    /// </summary>
    public IEnumerable<Grade> GetGradesBySubject(string subjectId)
    {
        return _dataStore.Grades.GetAll()
            .Where(g => g.SubjectId == subjectId);
    }

    /// <summary>
    /// Cập nhật điểm cho sinh viên
    /// </summary>
    public void UpdateGrade(string studentId, string subjectId, double? attendance, double? midterm, double? final, string updatedBy)
    {
        var grade = GetGrade(studentId, subjectId);

        if (grade == null)
        {
            // Tạo mới nếu chưa có
            grade = new Grade
            {
                StudentId = studentId,
                SubjectId = subjectId
            };
            _dataStore.Grades.Add(grade);
        }

        // Cập nhật điểm
        if (attendance.HasValue) grade.AttendanceScore = attendance;
        if (midterm.HasValue) grade.MidtermScore = midterm;
        if (final.HasValue) grade.FinalScore = final;
        grade.UpdatedAt = DateTime.Now;
        grade.UpdatedBy = updatedBy;

        _dataStore.Grades.Update(grade);
    }

    /// <summary>
    /// Tính GPA của sinh viên - LINQ với Aggregate
    /// </summary>
    public double? CalculateGPA(string studentId)
    {
        var grades = GetGradesByStudent(studentId).ToList();

        if (!grades.Any()) return null;

        // Sử dụng LINQ Join để lấy thông tin tín chỉ
        var gradeWithCredits = (
            from grade in grades
            join subject in _dataStore.Subjects.GetAll()
                on grade.SubjectId equals subject.Id
            where grade.CalculateFinalGrade().HasValue
            select new
            {
                GPA4 = grade.GetGPA4() ?? 0,
                Credits = subject.Credits
            }
        ).ToList();

        if (!gradeWithCredits.Any()) return null;

        // Tính GPA theo công thức: Tổng(Điểm * Tín chỉ) / Tổng tín chỉ
        var totalCredits = gradeWithCredits.Sum(g => g.Credits);
        var weightedSum = gradeWithCredits.Sum(g => g.GPA4 * g.Credits);

        return Math.Round(weightedSum / totalCredits, 2);
    }

    /// <summary>
    /// Lấy bảng điểm của sinh viên - LINQ Join
    /// </summary>
    public IEnumerable<(Subject Subject, Grade Grade)> GetTranscript(string studentId)
    {
        // Sử dụng LINQ Join
        return (
            from grade in _dataStore.Grades.GetAll()
            join subject in _dataStore.Subjects.GetAll()
                on grade.SubjectId equals subject.Id
            where grade.StudentId == studentId
            orderby subject.AcademicYear, subject.Semester, subject.SubjectCode
            select (subject, grade)
        ).ToList();
    }

    /// <summary>
    /// Lấy bảng điểm môn học - LINQ Join
    /// </summary>
    public IEnumerable<(Student Student, Grade Grade)> GetSubjectGrades(string subjectId)
    {
        // Sử dụng LINQ cho join
        return (
            from grade in _dataStore.Grades.GetAll()
            join student in _dataStore.Students.GetAll()
                on grade.StudentId equals student.Id
            where grade.SubjectId == subjectId
            orderby student.StudentCode
            select (student, grade)
        ).ToList();
    }
}
