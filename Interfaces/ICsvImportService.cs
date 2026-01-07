using StudentManagement.Models;

namespace StudentManagement.Interfaces;

/// <summary>
/// Interface import dữ liệu từ file - Interface Segregation (SOLID)
/// </summary>
public interface ICsvImportService
{
    IEnumerable<Student> ImportStudentsFromCsv(string filePath);
    IEnumerable<Subject> ImportSubjectsFromCsv(string filePath);
    void ExportStudentsToCsv(IEnumerable<Student> students, string filePath);
    void ExportGradesToCsv(IEnumerable<(Student, Subject, Grade)> grades, string filePath);
}
