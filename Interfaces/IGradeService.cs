using StudentManagement.Models;

namespace StudentManagement.Interfaces;

/// <summary>
/// Interface quản lý điểm - Interface Segregation (SOLID)
/// </summary>
public interface IGradeService
{
    Grade? GetGrade(string studentId, string subjectId);
    IEnumerable<Grade> GetGradesByStudent(string studentId);
    IEnumerable<Grade> GetGradesBySubject(string subjectId);
    void UpdateGrade(string studentId, string subjectId, double? attendance, double? midterm, double? final, string updatedBy);
    double? CalculateGPA(string studentId);
    IEnumerable<(Subject Subject, Grade Grade)> GetTranscript(string studentId);
    IEnumerable<(Student Student, Grade Grade)> GetSubjectGrades(string subjectId);
}
