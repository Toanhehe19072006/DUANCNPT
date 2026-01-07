using StudentManagement.Models;

namespace StudentManagement.Data;

/// <summary>
/// Data Store - Singleton pattern để lưu trữ dữ liệu trong memory
/// </summary>
public class DataStore
{
    private static DataStore? _instance;
    private static readonly object _lock = new();

    // Repositories
    public InMemoryRepository<User> Users { get; }
    public InMemoryRepository<Student> Students { get; }
    public InMemoryRepository<Subject> Subjects { get; }
    public InMemoryRepository<Enrollment> Enrollments { get; }
    public InMemoryRepository<Grade> Grades { get; }
    public InMemoryRepository<Faculty> Faculties { get; }

    private DataStore()
    {
        Users = new InMemoryRepository<User>(u => u.Id);
        Students = new InMemoryRepository<Student>(s => s.Id);
        Subjects = new InMemoryRepository<Subject>(s => s.Id);
        Enrollments = new InMemoryRepository<Enrollment>(e => e.Id);
        Grades = new InMemoryRepository<Grade>(g => g.Id);
        Faculties = new InMemoryRepository<Faculty>(f => f.Id);

        // Khởi tạo dữ liệu mẫu
        InitializeSampleData();
    }

    public static DataStore Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    _instance ??= new DataStore();
                }
            }
            return _instance;
        }
    }

    private void InitializeSampleData()
    {
        // Thêm các Khoa
        var faculties = new List<Faculty>
        {
            new() { Id = "CNTT", FacultyCode = "CNTT", FacultyName = "Công nghệ thông tin" },
            new() { Id = "KTPM", FacultyCode = "KTPM", FacultyName = "Kỹ thuật phần mềm" },
            new() { Id = "DTVT", FacultyCode = "DTVT", FacultyName = "Điện tử viễn thông" },
            new() { Id = "QTKD", FacultyCode = "QTKD", FacultyName = "Quản trị kinh doanh" }
        };
        faculties.ForEach(f => Faculties.Add(f));

        // Thêm Admin mặc định
        var admin = new Admin
        {
            Id = "admin-001",
            Username = "admin",
            Password = "admin123",
            FullName = "Nguyễn Thái Toàn",
            Email = "admin@university.edu.vn",
            Phone = "0901234567",
            Department = "Phòng Đào Tạo"
        };
        Users.Add(admin);

        // Thêm Quản lý Khoa mẫu
        var facultyManagers = new List<FacultyManager>
        {
            new()
            {
                Id = "fm-001",
                Username = "qlkhoa_cntt",
                Password = "cntt123",
                FullName = "Trần Thị Khoa",
                Email = "khoa.cntt@university.edu.vn",
                Phone = "0912345678",
                FacultyId = "CNTT",
                FacultyName = "Công nghệ thông tin"
            },
            new()
            {
                Id = "fm-002",
                Username = "qlkhoa_ktpm",
                Password = "ktpm123",
                FullName = "Lê Văn Khoa",
                Email = "khoa.ktpm@university.edu.vn",
                Phone = "0923456789",
                FacultyId = "KTPM",
                FacultyName = "Kỹ thuật phần mềm"
            }
        };
        facultyManagers.ForEach(fm => Users.Add(fm));

        // Thêm một số môn học mẫu
        var subjects = new List<Subject>
        {
            new() { Id = "CS101", SubjectCode = "CS101", SubjectName = "Nhập môn lập trình", Credits = 3, FacultyId = "CNTT", Semester = "HK1", AcademicYear = 2025 },
            new() { Id = "CS102", SubjectCode = "CS102", SubjectName = "Cấu trúc dữ liệu và giải thuật", Credits = 4, FacultyId = "CNTT", Semester = "HK2", AcademicYear = 2025 },
            new() { Id = "CS201", SubjectCode = "CS201", SubjectName = "Lập trình hướng đối tượng", Credits = 3, FacultyId = "CNTT", Semester = "HK1", AcademicYear = 2026 },
            new() { Id = "CS202", SubjectCode = "CS202", SubjectName = "Cơ sở dữ liệu", Credits = 4, FacultyId = "CNTT", Semester = "HK2", AcademicYear = 2026 },
            new() { Id = "SE101", SubjectCode = "SE101", SubjectName = "Nhập môn công nghệ phần mềm", Credits = 3, FacultyId = "KTPM", Semester = "HK1", AcademicYear = 2025 },
            new() { Id = "SE201", SubjectCode = "SE201", SubjectName = "Phân tích thiết kế hệ thống", Credits = 4, FacultyId = "KTPM", Semester = "HK1", AcademicYear = 2026 }
        };
        subjects.ForEach(s => Subjects.Add(s));

        // Thêm sinh viên mẫu
        var students = new List<Student>
        {
            new()
            {
                Id = "sv-001",
                StudentCode = "SV001",
                Username = "sv001",
                Password = "sv001",
                FullName = "Nguyễn Văn An",
                Email = "an.nv@student.edu.vn",
                Phone = "0987654321",
                DateOfBirth = new DateTime(2004, 5, 15),
                FacultyId = "CNTT",
                ClassName = "CNTT-K20A",
                EnrollmentYear = 2022,
                Address = "Hà Nội"
            },
            new()
            {
                Id = "sv-002",
                StudentCode = "SV002",
                Username = "sv002",
                Password = "sv002",
                FullName = "Trần Thị Bình",
                Email = "binh.tt@student.edu.vn",
                Phone = "0976543210",
                DateOfBirth = new DateTime(2004, 8, 20),
                FacultyId = "CNTT",
                ClassName = "CNTT-K20A",
                EnrollmentYear = 2022,
                Address = "Hải Phòng"
            },
            new()
            {
                Id = "sv-003",
                StudentCode = "SV003",
                Username = "sv003",
                Password = "sv003",
                FullName = "Lê Văn Cường",
                Email = "cuong.lv@student.edu.vn",
                Phone = "0965432109",
                DateOfBirth = new DateTime(2003, 12, 10),
                FacultyId = "KTPM",
                ClassName = "KTPM-K19B",
                EnrollmentYear = 2021,
                Address = "Đà Nẵng"
            }
        };
        students.ForEach(s =>
        {
            Students.Add(s);
            Users.Add(s);
        });

        // Đăng ký môn học mẫu
        var enrollments = new List<Enrollment>
        {
            new() { StudentId = "sv-001", SubjectId = "CS101" },
            new() { StudentId = "sv-001", SubjectId = "CS102" },
            new() { StudentId = "sv-001", SubjectId = "CS201" },
            new() { StudentId = "sv-002", SubjectId = "CS101" },
            new() { StudentId = "sv-002", SubjectId = "CS201" },
            new() { StudentId = "sv-003", SubjectId = "SE101" },
            new() { StudentId = "sv-003", SubjectId = "SE201" }
        };
        enrollments.ForEach(e => Enrollments.Add(e));

        // Thêm điểm mẫu
        var grades = new List<Grade>
        {
            new() { StudentId = "sv-001", SubjectId = "CS101", AttendanceScore = 9, MidtermScore = 8, FinalScore = 8.5, UpdatedBy = "fm-001" },
            new() { StudentId = "sv-001", SubjectId = "CS102", AttendanceScore = 8, MidtermScore = 7.5, FinalScore = 8, UpdatedBy = "fm-001" },
            new() { StudentId = "sv-002", SubjectId = "CS101", AttendanceScore = 10, MidtermScore = 9, FinalScore = 9.5, UpdatedBy = "fm-001" },
            new() { StudentId = "sv-003", SubjectId = "SE101", AttendanceScore = 7, MidtermScore = 6.5, FinalScore = 7, UpdatedBy = "fm-002" }
        };
        grades.ForEach(g => Grades.Add(g));
    }
}
