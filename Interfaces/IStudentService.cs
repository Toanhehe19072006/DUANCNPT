using StudentManagement.Models;

namespace StudentManagement.Interfaces;

/// <summary>
/// Interface quản lý sinh viên - Interface Segregation (SOLID)
/// </summary>
public interface IStudentService
{
    IEnumerable<Student> GetAllStudents();
    Student? GetStudentById(string id);
    Student? GetStudentByCode(string studentCode);
    void AddStudent(Student student);
    void AddStudentsFromCsv(string filePath);
    void UpdateStudent(Student student);
    void DeleteStudent(string id);
    IEnumerable<Student> SearchStudents(string keyword);
    IEnumerable<Student> GetStudentsByFaculty(string facultyId);
    IEnumerable<Student> GetStudentsByClass(string className);
}
