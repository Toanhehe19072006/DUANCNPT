using System.Text;
using StudentManagement.Interfaces;
using StudentManagement.Models;

namespace StudentManagement.Services;

/// <summary>
/// Service xử lý import/export CSV
/// </summary>
public class CsvImportService : ICsvImportService
{
    /// <summary>
    /// Import sinh viên từ file CSV - PLINQ
    /// </summary>
    public IEnumerable<Student> ImportStudentsFromCsv(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Không tìm thấy file: {filePath}");
        }

        var lines = File.ReadAllLines(filePath, Encoding.UTF8);

        // Sử dụng PLINQ để xử lý song song
        return lines
            .Skip(1)  // Bỏ header
            .AsParallel()
            .WithDegreeOfParallelism(Environment.ProcessorCount)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line =>
            {
                try
                {
                    var fields = line.Split(',');
                    if (fields.Length >= 8)
                    {
                        return Student.FromCsvLine(fields);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Lỗi khi xử lý dòng: {line}. Error: {ex.Message}");
                }
                return null;
            })
            .Where(s => s != null)
            .Cast<Student>()
            .ToList();
    }

    /// <summary>
    /// Import môn học từ file CSV
    /// </summary>
    public IEnumerable<Subject> ImportSubjectsFromCsv(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Không tìm thấy file: {filePath}");
        }

        var lines = File.ReadAllLines(filePath, Encoding.UTF8);

        return lines
            .Skip(1)
            .AsParallel()
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line =>
            {
                try
                {
                    var fields = line.Split(',');
                    if (fields.Length >= 5)
                    {
                        return new Subject
                        {
                            SubjectCode = fields[0].Trim(),
                            SubjectName = fields[1].Trim(),
                            Credits = int.TryParse(fields[2].Trim(), out var credits) ? credits : 3,
                            FacultyId = fields[3].Trim(),
                            Semester = fields[4].Trim(),
                            AcademicYear = fields.Length > 5 && int.TryParse(fields[5].Trim(), out var year) ? year : DateTime.Now.Year
                        };
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Lỗi khi xử lý dòng: {line}. Error: {ex.Message}");
                }
                return null;
            })
            .Where(s => s != null)
            .Cast<Subject>()
            .ToList();
    }

    /// <summary>
    /// Export danh sách sinh viên ra file CSV
    /// </summary>
    public void ExportStudentsToCsv(IEnumerable<Student> students, string filePath)
    {
        var sb = new StringBuilder();

        // Header
        sb.AppendLine("MaSV,HoTen,Email,SoDT,NgaySinh,MaKhoa,Lop,NamNhapHoc,DiaChi");

        // Data - sử dụng PLINQ để xử lý song song
        var lines = students
            .AsParallel()
            .Select(s => $"{s.StudentCode},{s.FullName},{s.Email},{s.Phone},{s.DateOfBirth:dd/MM/yyyy},{s.FacultyId},{s.ClassName},{s.EnrollmentYear},{s.Address}")
            .ToList();

        foreach (var line in lines)
        {
            sb.AppendLine(line);
        }

        File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        Console.WriteLine($"✅ Đã export {students.Count()} sinh viên ra file: {filePath}");
    }

    /// <summary>
    /// Export bảng điểm ra file CSV
    /// </summary>
    public void ExportGradesToCsv(IEnumerable<(Student, Subject, Grade)> grades, string filePath)
    {
        var sb = new StringBuilder();

        // Header
        sb.AppendLine("MaSV,HoTen,MaMon,TenMon,DiemCC,DiemGK,DiemCK,DiemTB,XepLoai");

        // Data
        foreach (var (student, subject, grade) in grades)
        {
            var finalGrade = grade.CalculateFinalGrade();
            var letterGrade = grade.GetLetterGrade();
            sb.AppendLine($"{student.StudentCode},{student.FullName},{subject.SubjectCode},{subject.SubjectName},{grade.AttendanceScore},{grade.MidtermScore},{grade.FinalScore},{finalGrade},{letterGrade}");
        }

        File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        Console.WriteLine($"✅ Đã export bảng điểm ra file: {filePath}");
    }
}
