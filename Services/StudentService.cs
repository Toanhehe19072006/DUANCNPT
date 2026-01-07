using System.Text;
using StudentManagement.Data;
using StudentManagement.Interfaces;
using StudentManagement.Models;

namespace StudentManagement.Services;

/// <summary>
/// Service quản lý sinh viên
/// Sử dụng LINQ và PLINQ để truy vấn dữ liệu
/// </summary>
public class StudentService : IStudentService
{
    private readonly DataStore _dataStore;

    public StudentService()
    {
        _dataStore = DataStore.Instance;
    }

    /// <summary>
    /// Lấy tất cả sinh viên - LINQ
    /// </summary>
    public IEnumerable<Student> GetAllStudents()
    {
        return _dataStore.Students.GetAll()
            .OrderBy(s => s.StudentCode);
    }

    public Student? GetStudentById(string id)
    {
        return _dataStore.Students.GetById(id);
    }

    /// <summary>
    /// Tìm sinh viên theo mã - LINQ
    /// </summary>
    public Student? GetStudentByCode(string studentCode)
    {
        return _dataStore.Students.GetAll()
            .FirstOrDefault(s => s.StudentCode.Equals(studentCode, StringComparison.OrdinalIgnoreCase));
    }

    public void AddStudent(Student student)
    {
        _dataStore.Students.Add(student);
        _dataStore.Users.Add(student);
    }

    /// <summary>
    /// Import sinh viên từ file CSV - Sử dụng PLINQ để xử lý song song
    /// </summary>
    public void AddStudentsFromCsv(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Không tìm thấy file: {filePath}");
        }

        var lines = File.ReadAllLines(filePath, Encoding.UTF8);

        // Bỏ qua dòng header, sử dụng PLINQ để xử lý song song
        var students = lines
            .Skip(1)  // Bỏ header
            .AsParallel()  // PLINQ - xử lý song song
            .WithDegreeOfParallelism(Environment.ProcessorCount)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line =>
            {
                var fields = line.Split(',');
                if (fields.Length >= 8)
                {
                    return Student.FromCsvLine(fields);
                }
                return null;
            })
            .Where(s => s != null)
            .Cast<Student>()
            .ToList();

        // Thêm vào repository
        foreach (var student in students)
        {
            AddStudent(student);
        }

        Console.WriteLine($"✅ Đã import {students.Count} sinh viên từ file CSV.");
    }

    public void UpdateStudent(Student student)
    {
        _dataStore.Students.Update(student);
        _dataStore.Users.Update(student);
    }

    public void DeleteStudent(string id)
    {
        _dataStore.Students.Delete(id);
        _dataStore.Users.Delete(id);
    }

    /// <summary>
    /// Tìm kiếm sinh viên - PLINQ cho hiệu suất cao
    /// </summary>
    public IEnumerable<Student> SearchStudents(string keyword)
    {
        var lowerKeyword = keyword.ToLower();

        // Sử dụng PLINQ để tìm kiếm song song
        return _dataStore.Students.GetAll()
            .AsParallel()
            .Where(s =>
                s.StudentCode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                s.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                s.Email.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                s.ClassName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .OrderBy(s => s.StudentCode)
            .ToList();
    }

    /// <summary>
    /// Lấy sinh viên theo khoa - LINQ
    /// </summary>
    public IEnumerable<Student> GetStudentsByFaculty(string facultyId)
    {
        return _dataStore.Students.GetAll()
            .Where(s => s.FacultyId.Equals(facultyId, StringComparison.OrdinalIgnoreCase))
            .OrderBy(s => s.ClassName)
            .ThenBy(s => s.StudentCode);
    }

    /// <summary>
    /// Lấy sinh viên theo lớp - LINQ
    /// </summary>
    public IEnumerable<Student> GetStudentsByClass(string className)
    {
        return _dataStore.Students.GetAll()
            .Where(s => s.ClassName.Equals(className, StringComparison.OrdinalIgnoreCase))
            .OrderBy(s => s.StudentCode);
    }
}
