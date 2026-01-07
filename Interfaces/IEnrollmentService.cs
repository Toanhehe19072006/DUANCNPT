using StudentManagement.Models;

namespace StudentManagement.Interfaces;

/// <summary>
/// Interface quản lý đăng ký môn học - Interface Segregation (SOLID)
/// </summary>
public interface IEnrollmentService
{
    void EnrollStudent(string studentId, string subjectId);
    void EnrollStudents(IEnumerable<string> studentIds, string subjectId);
    void UnenrollStudent(string studentId, string subjectId);
    IEnumerable<Enrollment> GetEnrollmentsByStudent(string studentId);
    IEnumerable<Enrollment> GetEnrollmentsBySubject(string subjectId);
    IEnumerable<Student> GetStudentsInSubject(string subjectId);
    IEnumerable<Subject> GetSubjectsOfStudent(string studentId);
    bool IsEnrolled(string studentId, string subjectId);
}
