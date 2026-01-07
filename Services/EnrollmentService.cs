using StudentManagement.Data;
using StudentManagement.Interfaces;
using StudentManagement.Models;

namespace StudentManagement.Services;

/// <summary>
/// Service quản lý đăng ký môn học
/// Sử dụng LINQ và PLINQ
/// </summary>
public class EnrollmentService : IEnrollmentService
{
    private readonly DataStore _dataStore;

    public EnrollmentService()
    {
        _dataStore = DataStore.Instance;
    }

    /// <summary>
    /// Đăng ký sinh viên vào môn học
    /// </summary>
    public void EnrollStudent(string studentId, string subjectId)
    {
        if (IsEnrolled(studentId, subjectId))
        {
            Console.WriteLine("⚠️ Sinh viên đã đăng ký môn học này rồi!");
            return;
        }

        var enrollment = new Enrollment
        {
            StudentId = studentId,
            SubjectId = subjectId,
            EnrolledAt = DateTime.Now,
            Status = EnrollmentStatus.Active
        };

        _dataStore.Enrollments.Add(enrollment);

        // Tự động tạo bản ghi Grade rỗng
        var grade = new Grade
        {
            StudentId = studentId,
            SubjectId = subjectId
        };
        _dataStore.Grades.Add(grade);
    }

    /// <summary>
    /// Đăng ký nhiều sinh viên vào môn học - PLINQ
    /// </summary>
    public void EnrollStudents(IEnumerable<string> studentIds, string subjectId)
    {
        // Sử dụng PLINQ để lọc những sinh viên chưa đăng ký
        var newStudentIds = studentIds
            .AsParallel()
            .Where(sid => !IsEnrolled(sid, subjectId))
            .ToList();

        foreach (var studentId in newStudentIds)
        {
            EnrollStudent(studentId, subjectId);
        }

        Console.WriteLine($"✅ Đã đăng ký {newStudentIds.Count} sinh viên vào môn học.");
    }

    public void UnenrollStudent(string studentId, string subjectId)
    {
        var enrollment = _dataStore.Enrollments.GetAll()
            .FirstOrDefault(e => e.StudentId == studentId && e.SubjectId == subjectId);

        if (enrollment != null)
        {
            enrollment.Status = EnrollmentStatus.Dropped;
            _dataStore.Enrollments.Update(enrollment);
        }
    }

    /// <summary>
    /// Lấy danh sách đăng ký của sinh viên - LINQ
    /// </summary>
    public IEnumerable<Enrollment> GetEnrollmentsByStudent(string studentId)
    {
        return _dataStore.Enrollments.GetAll()
            .Where(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Active)
            .OrderBy(e => e.EnrolledAt);
    }

    /// <summary>
    /// Lấy danh sách đăng ký của môn học - LINQ
    /// </summary>
    public IEnumerable<Enrollment> GetEnrollmentsBySubject(string subjectId)
    {
        return _dataStore.Enrollments.GetAll()
            .Where(e => e.SubjectId == subjectId && e.Status == EnrollmentStatus.Active);
    }

    /// <summary>
    /// Lấy danh sách sinh viên trong môn học - LINQ Join
    /// </summary>
    public IEnumerable<Student> GetStudentsInSubject(string subjectId)
    {
        // Sử dụng LINQ Join
        return from enrollment in _dataStore.Enrollments.GetAll()
               join student in _dataStore.Students.GetAll()
                   on enrollment.StudentId equals student.Id
               where enrollment.SubjectId == subjectId && enrollment.Status == EnrollmentStatus.Active
               orderby student.StudentCode
               select student;
    }

    /// <summary>
    /// Lấy danh sách môn học của sinh viên - LINQ Join
    /// </summary>
    public IEnumerable<Subject> GetSubjectsOfStudent(string studentId)
    {
        // Sử dụng LINQ Method Syntax với Join
        return _dataStore.Enrollments.GetAll()
            .Where(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Active)
            .Join(
                _dataStore.Subjects.GetAll(),
                enrollment => enrollment.SubjectId,
                subject => subject.Id,
                (enrollment, subject) => subject
            )
            .OrderBy(s => s.SubjectCode);
    }

    /// <summary>
    /// Kiểm tra sinh viên đã đăng ký môn học chưa - LINQ Any
    /// </summary>
    public bool IsEnrolled(string studentId, string subjectId)
    {
        return _dataStore.Enrollments.GetAll()
            .Any(e => e.StudentId == studentId &&
                      e.SubjectId == subjectId &&
                      e.Status == EnrollmentStatus.Active);
    }
}
