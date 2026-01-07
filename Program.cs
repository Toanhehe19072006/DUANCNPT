using System.Text;
using StudentManagement.Models;
using StudentManagement.Services;

// Cấu hình Console hỗ trợ tiếng Việt
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// =====================================================
// HỆ THỐNG QUẢN LÝ SINH VIÊN - C# 14
// Sử dụng OOP, SOLID, LINQ và PLINQ
// =====================================================

var authService = new AuthService();
var studentService = new StudentService();
var subjectService = new SubjectService();
var enrollmentService = new EnrollmentService();
var gradeService = new GradeService();
var csvService = new CsvImportService();

bool running = true;

while (running)
{
    if (!authService.IsLoggedIn())
    {
        ShowLoginMenu();
    }
    else
    {
        var user = authService.GetCurrentUser()!;
        switch (user.Role)
        {
            case UserRole.Admin:
                ShowAdminMenu();
                break;
            case UserRole.FacultyManager:
                ShowFacultyManagerMenu();
                break;
            case UserRole.Student:
                ShowStudentMenu();
                break;
        }
    }
}

// =====================================================
// MENU ĐĂNG NHẬP
// =====================================================
void ShowLoginMenu()
{
    Console.Clear();
    PrintHeader("HỆ THỐNG QUẢN LÝ SINH VIÊN");
    Console.WriteLine("\n📋 ĐĂNG NHẬP");
    Console.WriteLine("─".PadRight(40, '─'));

    Console.Write("\n👤 Tên đăng nhập: ");
    var username = Console.ReadLine() ?? "";

    Console.Write("🔒 Mật khẩu: ");
    var password = ReadPassword();

    var user = authService.Login(username, password);

    if (user != null)
    {
        Console.WriteLine($"\n✅ Đăng nhập thành công!");
        Console.WriteLine($"   Xin chào {user.FullName}!");
        Console.WriteLine($"   Vai trò: {user.GetRoleDescription()}");
        Thread.Sleep(2000);
    }
    else
    {
        Console.WriteLine("\n❌ Sai tên đăng nhập hoặc mật khẩu!");
        Console.WriteLine("\n📝 Tài khoản mẫu:");
        Console.WriteLine("   - Admin: admin / admin123");
        Console.WriteLine("   - Quản lý Khoa CNTT: qlkhoa_cntt / cntt123");
        Console.WriteLine("   - Sinh viên: sv001 / sv001");
        Console.WriteLine("\nNhấn phím bất kỳ để thử lại...");
        Console.ReadKey();
    }
}

// =====================================================
// MENU ADMIN
// =====================================================
void ShowAdminMenu()
{
    Console.Clear();
    var admin = authService.GetCurrentUser() as Admin;
    PrintHeader($"QUẢN TRỊ VIÊN - {admin?.FullName}");

    Console.WriteLine("\n📋 MENU QUẢN TRỊ");
    Console.WriteLine("─".PadRight(40, '─'));
    Console.WriteLine("1. 📥 Import sinh viên từ file CSV");
    Console.WriteLine("2. 👥 Xem danh sách sinh viên");
    Console.WriteLine("3. ➕ Thêm sinh viên mới");
    Console.WriteLine("4. 📚 Quản lý môn học");
    Console.WriteLine("5. 📝 Gán sinh viên vào môn học");
    Console.WriteLine("6. 🔍 Tìm kiếm sinh viên");
    Console.WriteLine("7. 📊 Thống kê");
    Console.WriteLine("0. 🚪 Đăng xuất");
    Console.WriteLine("─".PadRight(40, '─'));
    Console.Write("Chọn: ");

    var choice = Console.ReadLine();
    switch (choice)
    {
        case "1": ImportStudentsFromCsv(); break;
        case "2": ViewAllStudents(); break;
        case "3": AddNewStudent(); break;
        case "4": ManageSubjects(); break;
        case "5": EnrollStudentToSubject(); break;
        case "6": SearchStudents(); break;
        case "7": ShowStatistics(); break;
        case "0": authService.Logout(); break;
    }
}

// =====================================================
// MENU QUẢN LÝ KHOA
// =====================================================
void ShowFacultyManagerMenu()
{
    Console.Clear();
    var manager = authService.GetCurrentUser() as FacultyManager;
    PrintHeader($"QUẢN LÝ KHOA - {manager?.FacultyName}");

    Console.WriteLine("\n📋 MENU QUẢN LÝ KHOA");
    Console.WriteLine("─".PadRight(40, '─'));
    Console.WriteLine("1. 👥 Xem sinh viên trong khoa");
    Console.WriteLine("2. 📚 Xem môn học của khoa");
    Console.WriteLine("3. 📝 Cập nhật điểm sinh viên");
    Console.WriteLine("4. 📊 Xem bảng điểm môn học");
    Console.WriteLine("5. 🔍 Tìm kiếm sinh viên");
    Console.WriteLine("0. 🚪 Đăng xuất");
    Console.WriteLine("─".PadRight(40, '─'));
    Console.Write("Chọn: ");

    var choice = Console.ReadLine();
    switch (choice)
    {
        case "1": ViewStudentsByFaculty(manager?.FacultyId ?? ""); break;
        case "2": ViewSubjectsByFaculty(manager?.FacultyId ?? ""); break;
        case "3": UpdateStudentGrade(); break;
        case "4": ViewSubjectGrades(); break;
        case "5": SearchStudents(); break;
        case "0": authService.Logout(); break;
    }
}

// =====================================================
// MENU SINH VIÊN
// =====================================================
void ShowStudentMenu()
{
    Console.Clear();
    var student = authService.GetCurrentUser() as Student;
    PrintHeader($"SINH VIÊN - {student?.FullName}");

    Console.WriteLine("\n📋 MENU SINH VIÊN");
    Console.WriteLine("─".PadRight(40, '─'));
    Console.WriteLine("1. 👤 Xem thông tin cá nhân");
    Console.WriteLine("2. ✏️ Chỉnh sửa thông tin cá nhân");
    Console.WriteLine("3. 📊 Xem kết quả học tập");
    Console.WriteLine("4. 📚 Xem môn học đã đăng ký");
    Console.WriteLine("5. 🔑 Đổi mật khẩu");
    Console.WriteLine("0. 🚪 Đăng xuất");
    Console.WriteLine("─".PadRight(40, '─'));
    Console.Write("Chọn: ");

    var choice = Console.ReadLine();
    switch (choice)
    {
        case "1": ViewPersonalInfo(student!); break;
        case "2": EditPersonalInfo(student!); break;
        case "3": ViewTranscript(student!.Id); break;
        case "4": ViewEnrolledSubjects(student!.Id); break;
        case "5": ChangePassword(student!); break;
        case "0": authService.Logout(); break;
    }
}

// =====================================================
// CÁC CHỨC NĂNG ADMIN
// =====================================================

void ImportStudentsFromCsv()
{
    Console.Clear();
    PrintHeader("IMPORT SINH VIÊN TỪ FILE CSV");

    Console.WriteLine("\n📁 Format file CSV:");
    Console.WriteLine("   MaSV,HoTen,Email,SoDT,NgaySinh,MaKhoa,Lop,NamNhapHoc,DiaChi");
    Console.WriteLine("\n   Ví dụ:");
    Console.WriteLine("   SV004,Phạm Văn D,d.pv@student.edu.vn,0911111111,01/01/2004,CNTT,CNTT-K20B,2022,Hà Nội");

    Console.Write("\n📂 Nhập đường dẫn file CSV: ");
    var filePath = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(filePath))
    {
        // Tạo file mẫu
        Console.WriteLine("\n⚠️ Không có đường dẫn. Tạo file mẫu...");
        CreateSampleCsvFile();
        return;
    }

    try
    {
        studentService.AddStudentsFromCsv(filePath);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n❌ Lỗi: {ex.Message}");
    }

    Pause();
}

void CreateSampleCsvFile()
{
    var samplePath = "students_sample.csv";
    var content = """
        MaSV,HoTen,Email,SoDT,NgaySinh,MaKhoa,Lop,NamNhapHoc,DiaChi
        SV004,Phạm Văn Dũng,dung.pv@student.edu.vn,0911111111,15/03/2004,CNTT,CNTT-K20B,2022,Hà Nội
        SV005,Hoàng Thị Em,em.ht@student.edu.vn,0922222222,20/07/2004,CNTT,CNTT-K20B,2022,Nam Định
        SV006,Ngô Văn Phú,phu.nv@student.edu.vn,0933333333,10/11/2003,KTPM,KTPM-K19A,2021,TP.HCM
        """;
    File.WriteAllText(samplePath, content, Encoding.UTF8);
    Console.WriteLine($"✅ Đã tạo file mẫu: {Path.GetFullPath(samplePath)}");
    Pause();
}

void ViewAllStudents()
{
    Console.Clear();
    PrintHeader("DANH SÁCH SINH VIÊN");

    var students = studentService.GetAllStudents().ToList();

    if (!students.Any())
    {
        Console.WriteLine("\n📭 Chưa có sinh viên nào trong hệ thống.");
    }
    else
    {
        Console.WriteLine($"\n📊 Tổng số: {students.Count} sinh viên\n");
        PrintStudentTable(students);
    }

    Pause();
}

void AddNewStudent()
{
    Console.Clear();
    PrintHeader("THÊM SINH VIÊN MỚI");

    var student = new Student { Id = Guid.NewGuid().ToString() };

    Console.Write("\n📝 Mã sinh viên: ");
    student.StudentCode = Console.ReadLine() ?? "";
    student.Username = student.StudentCode.ToLower();
    student.Password = student.StudentCode;

    Console.Write("👤 Họ và tên: ");
    student.FullName = Console.ReadLine() ?? "";

    Console.Write("📧 Email: ");
    student.Email = Console.ReadLine() ?? "";

    Console.Write("📱 Số điện thoại: ");
    student.Phone = Console.ReadLine() ?? "";

    Console.Write("📅 Ngày sinh (dd/MM/yyyy): ");
    if (DateTime.TryParse(Console.ReadLine(), out var dob))
        student.DateOfBirth = dob;

    Console.Write("🏛️ Mã khoa (CNTT/KTPM/DTVT/QTKD): ");
    student.FacultyId = Console.ReadLine() ?? "";

    Console.Write("📚 Lớp: ");
    student.ClassName = Console.ReadLine() ?? "";

    Console.Write("📆 Năm nhập học: ");
    if (int.TryParse(Console.ReadLine(), out var year))
        student.EnrollmentYear = year;

    Console.Write("🏠 Địa chỉ: ");
    student.Address = Console.ReadLine() ?? "";

    studentService.AddStudent(student);
    Console.WriteLine($"\n✅ Đã thêm sinh viên: {student.FullName}");
    Console.WriteLine($"   Tài khoản: {student.Username} / {student.Password}");

    Pause();
}

void ManageSubjects()
{
    Console.Clear();
    PrintHeader("QUẢN LÝ MÔN HỌC");

    Console.WriteLine("\n1. 📋 Xem danh sách môn học");
    Console.WriteLine("2. ➕ Thêm môn học mới");
    Console.Write("\nChọn: ");

    var choice = Console.ReadLine();

    if (choice == "1")
    {
        var subjects = subjectService.GetAllSubjects().ToList();
        Console.WriteLine($"\n📊 Tổng số: {subjects.Count} môn học\n");
        PrintSubjectTable(subjects);
    }
    else if (choice == "2")
    {
        var subject = new Subject();

        Console.Write("\n📝 Mã môn học: ");
        subject.SubjectCode = Console.ReadLine() ?? "";
        subject.Id = subject.SubjectCode;

        Console.Write("📚 Tên môn học: ");
        subject.SubjectName = Console.ReadLine() ?? "";

        Console.Write("🔢 Số tín chỉ: ");
        if (int.TryParse(Console.ReadLine(), out var credits))
            subject.Credits = credits;

        Console.Write("🏛️ Mã khoa: ");
        subject.FacultyId = Console.ReadLine() ?? "";

        Console.Write("📅 Học kỳ (HK1/HK2): ");
        subject.Semester = Console.ReadLine() ?? "";

        Console.Write("📆 Năm học: ");
        if (int.TryParse(Console.ReadLine(), out var year))
            subject.AcademicYear = year;

        subjectService.AddSubject(subject);
        Console.WriteLine($"\n✅ Đã thêm môn học: {subject}");
    }

    Pause();
}

void EnrollStudentToSubject()
{
    Console.Clear();
    PrintHeader("GÁN SINH VIÊN VÀO MÔN HỌC");

    // Hiển thị danh sách môn học
    Console.WriteLine("\n📚 Danh sách môn học:");
    var subjects = subjectService.GetAllSubjects().ToList();
    foreach (var s in subjects)
    {
        Console.WriteLine($"   {s.SubjectCode} - {s.SubjectName}");
    }

    Console.Write("\n📝 Nhập mã môn học: ");
    var subjectCode = Console.ReadLine() ?? "";
    var subject = subjectService.GetSubjectByCode(subjectCode);

    if (subject == null)
    {
        Console.WriteLine("❌ Không tìm thấy môn học!");
        Pause();
        return;
    }

    Console.WriteLine($"\n✅ Môn học: {subject}");
    Console.WriteLine("\n1. Gán một sinh viên");
    Console.WriteLine("2. Gán nhiều sinh viên (theo lớp)");
    Console.Write("Chọn: ");

    var choice = Console.ReadLine();

    if (choice == "1")
    {
        Console.Write("\n📝 Nhập mã sinh viên: ");
        var studentCode = Console.ReadLine() ?? "";
        var student = studentService.GetStudentByCode(studentCode);

        if (student != null)
        {
            enrollmentService.EnrollStudent(student.Id, subject.Id);
            Console.WriteLine($"✅ Đã gán {student.FullName} vào môn {subject.SubjectName}");
        }
        else
        {
            Console.WriteLine("❌ Không tìm thấy sinh viên!");
        }
    }
    else if (choice == "2")
    {
        Console.Write("\n📝 Nhập tên lớp: ");
        var className = Console.ReadLine() ?? "";
        var students = studentService.GetStudentsByClass(className).ToList();

        if (students.Any())
        {
            var studentIds = students.Select(s => s.Id);
            enrollmentService.EnrollStudents(studentIds, subject.Id);
        }
        else
        {
            Console.WriteLine("❌ Không tìm thấy sinh viên trong lớp!");
        }
    }

    Pause();
}

void SearchStudents()
{
    Console.Clear();
    PrintHeader("TÌM KIẾM SINH VIÊN");

    Console.Write("\n🔍 Nhập từ khóa (mã SV, tên, email, lớp): ");
    var keyword = Console.ReadLine() ?? "";

    var results = studentService.SearchStudents(keyword).ToList();

    if (results.Any())
    {
        Console.WriteLine($"\n📊 Tìm thấy {results.Count} kết quả:\n");
        PrintStudentTable(results);
    }
    else
    {
        Console.WriteLine("\n📭 Không tìm thấy sinh viên nào.");
    }

    Pause();
}

void ShowStatistics()
{
    Console.Clear();
    PrintHeader("THỐNG KÊ");

    var students = studentService.GetAllStudents().ToList();
    var subjects = subjectService.GetAllSubjects().ToList();

    // Sử dụng LINQ để thống kê
    Console.WriteLine($"\n📊 THỐNG KÊ TỔNG QUAN");
    Console.WriteLine("─".PadRight(40, '─'));
    Console.WriteLine($"   👥 Tổng sinh viên: {students.Count}");
    Console.WriteLine($"   📚 Tổng môn học: {subjects.Count}");

    // Thống kê theo khoa - LINQ GroupBy
    Console.WriteLine($"\n📊 SINH VIÊN THEO KHOA");
    Console.WriteLine("─".PadRight(40, '─'));
    var byFaculty = students
        .GroupBy(s => s.FacultyId)
        .Select(g => new { Faculty = g.Key, Count = g.Count() })
        .OrderByDescending(x => x.Count);

    foreach (var item in byFaculty)
    {
        Console.WriteLine($"   🏛️ {item.Faculty}: {item.Count} sinh viên");
    }

    // Thống kê theo năm nhập học - LINQ GroupBy
    Console.WriteLine($"\n📊 SINH VIÊN THEO NĂM NHẬP HỌC");
    Console.WriteLine("─".PadRight(40, '─'));
    var byYear = students
        .GroupBy(s => s.EnrollmentYear)
        .Select(g => new { Year = g.Key, Count = g.Count() })
        .OrderByDescending(x => x.Year);

    foreach (var item in byYear)
    {
        Console.WriteLine($"   📆 Năm {item.Year}: {item.Count} sinh viên");
    }

    Pause();
}

// =====================================================
// CÁC CHỨC NĂNG QUẢN LÝ KHOA
// =====================================================

void ViewStudentsByFaculty(string facultyId)
{
    Console.Clear();
    PrintHeader($"SINH VIÊN KHOA {facultyId}");

    var students = studentService.GetStudentsByFaculty(facultyId).ToList();

    if (students.Any())
    {
        Console.WriteLine($"\n📊 Tổng số: {students.Count} sinh viên\n");
        PrintStudentTable(students);
    }
    else
    {
        Console.WriteLine("\n📭 Chưa có sinh viên nào trong khoa.");
    }

    Pause();
}

void ViewSubjectsByFaculty(string facultyId)
{
    Console.Clear();
    PrintHeader($"MÔN HỌC KHOA {facultyId}");

    var subjects = subjectService.GetSubjectsByFaculty(facultyId).ToList();

    if (subjects.Any())
    {
        Console.WriteLine($"\n📊 Tổng số: {subjects.Count} môn học\n");
        PrintSubjectTable(subjects);
    }
    else
    {
        Console.WriteLine("\n📭 Chưa có môn học nào trong khoa.");
    }

    Pause();
}

void UpdateStudentGrade()
{
    Console.Clear();
    PrintHeader("CẬP NHẬT ĐIỂM SINH VIÊN");

    var manager = authService.GetCurrentUser() as FacultyManager;

    // Hiển thị môn học của khoa
    Console.WriteLine("\n📚 Môn học trong khoa:");
    var subjects = subjectService.GetSubjectsByFaculty(manager?.FacultyId ?? "").ToList();
    foreach (var s in subjects)
    {
        Console.WriteLine($"   {s.SubjectCode} - {s.SubjectName}");
    }

    Console.Write("\n📝 Nhập mã môn học: ");
    var subjectCode = Console.ReadLine() ?? "";
    var subject = subjectService.GetSubjectByCode(subjectCode);

    if (subject == null)
    {
        Console.WriteLine("❌ Không tìm thấy môn học!");
        Pause();
        return;
    }

    // Hiển thị sinh viên trong môn
    Console.WriteLine($"\n👥 Sinh viên đăng ký môn {subject.SubjectName}:");
    var studentsInSubject = enrollmentService.GetStudentsInSubject(subject.Id).ToList();

    if (!studentsInSubject.Any())
    {
        Console.WriteLine("   📭 Chưa có sinh viên đăng ký.");
        Pause();
        return;
    }

    foreach (var s in studentsInSubject)
    {
        Console.WriteLine($"   {s.StudentCode} - {s.FullName}");
    }

    Console.Write("\n📝 Nhập mã sinh viên cần cập nhật điểm: ");
    var studentCode = Console.ReadLine() ?? "";
    var student = studentService.GetStudentByCode(studentCode);

    if (student == null || !studentsInSubject.Any(s => s.StudentCode == studentCode))
    {
        Console.WriteLine("❌ Sinh viên không hợp lệ!");
        Pause();
        return;
    }

    // Hiển thị điểm hiện tại
    var currentGrade = gradeService.GetGrade(student.Id, subject.Id);
    Console.WriteLine($"\n📊 Điểm hiện tại của {student.FullName}:");
    Console.WriteLine($"   Chuyên cần (10%): {currentGrade?.AttendanceScore ?? 0}");
    Console.WriteLine($"   Giữa kỳ (30%): {currentGrade?.MidtermScore ?? 0}");
    Console.WriteLine($"   Cuối kỳ (60%): {currentGrade?.FinalScore ?? 0}");

    Console.WriteLine("\n📝 Nhập điểm mới (để trống nếu không thay đổi):");

    Console.Write("   Điểm chuyên cần (0-10): ");
    double? attendance = null;
    if (double.TryParse(Console.ReadLine(), out var att)) attendance = att;

    Console.Write("   Điểm giữa kỳ (0-10): ");
    double? midterm = null;
    if (double.TryParse(Console.ReadLine(), out var mid)) midterm = mid;

    Console.Write("   Điểm cuối kỳ (0-10): ");
    double? final = null;
    if (double.TryParse(Console.ReadLine(), out var fin)) final = fin;

    gradeService.UpdateGrade(student.Id, subject.Id, attendance, midterm, final, manager?.Id ?? "");

    // Hiển thị kết quả
    var newGrade = gradeService.GetGrade(student.Id, subject.Id);
    Console.WriteLine($"\n✅ Đã cập nhật điểm cho {student.FullName}:");
    Console.WriteLine($"   Điểm tổng kết: {newGrade?.CalculateFinalGrade()}");
    Console.WriteLine($"   Xếp loại: {newGrade?.GetLetterGrade()}");

    Pause();
}

void ViewSubjectGrades()
{
    Console.Clear();
    PrintHeader("BẢNG ĐIỂM MÔN HỌC");

    var manager = authService.GetCurrentUser() as FacultyManager;
    var subjects = subjectService.GetSubjectsByFaculty(manager?.FacultyId ?? "").ToList();

    Console.WriteLine("\n📚 Môn học trong khoa:");
    foreach (var s in subjects)
    {
        Console.WriteLine($"   {s.SubjectCode} - {s.SubjectName}");
    }

    Console.Write("\n📝 Nhập mã môn học: ");
    var subjectCode = Console.ReadLine() ?? "";
    var subject = subjectService.GetSubjectByCode(subjectCode);

    if (subject == null)
    {
        Console.WriteLine("❌ Không tìm thấy môn học!");
        Pause();
        return;
    }

    Console.WriteLine($"\n📊 BẢNG ĐIỂM MÔN: {subject.SubjectName}");
    Console.WriteLine("─".PadRight(100, '─'));
    Console.WriteLine($"{"Mã SV",-10} {"Họ tên",-25} {"CC",-6} {"GK",-6} {"CK",-6} {"TB",-6} {"Xếp loại",-20}");
    Console.WriteLine("─".PadRight(100, '─'));

    var grades = gradeService.GetSubjectGrades(subject.Id);
    foreach (var (student, grade) in grades)
    {
        var finalGrade = grade.CalculateFinalGrade()?.ToString("F2") ?? "-";
        var letterGrade = grade.GetLetterGrade();
        Console.WriteLine($"{student.StudentCode,-10} {student.FullName,-25} {grade.AttendanceScore?.ToString("F1") ?? "-",-6} {grade.MidtermScore?.ToString("F1") ?? "-",-6} {grade.FinalScore?.ToString("F1") ?? "-",-6} {finalGrade,-6} {letterGrade,-20}");
    }
    Console.WriteLine("─".PadRight(100, '─'));

    Pause();
}

// =====================================================
// CÁC CHỨC NĂNG SINH VIÊN
// =====================================================

void ViewPersonalInfo(Student student)
{
    Console.Clear();
    PrintHeader("THÔNG TIN CÁ NHÂN");

    Console.WriteLine($"\n👤 THÔNG TIN SINH VIÊN");
    Console.WriteLine("─".PadRight(40, '─'));
    Console.WriteLine($"   Mã SV: {student.StudentCode}");
    Console.WriteLine($"   Họ tên: {student.FullName}");
    Console.WriteLine($"   Email: {student.Email}");
    Console.WriteLine($"   Số ĐT: {student.Phone}");
    Console.WriteLine($"   Ngày sinh: {student.DateOfBirth:dd/MM/yyyy}");
    Console.WriteLine($"   Khoa: {student.FacultyId}");
    Console.WriteLine($"   Lớp: {student.ClassName}");
    Console.WriteLine($"   Năm nhập học: {student.EnrollmentYear}");
    Console.WriteLine($"   Địa chỉ: {student.Address}");
    Console.WriteLine("─".PadRight(40, '─'));

    // Tính GPA
    var gpa = gradeService.CalculateGPA(student.Id);
    if (gpa.HasValue)
    {
        Console.WriteLine($"\n📊 GPA hiện tại: {gpa:F2}/4.0");
    }

    Pause();
}

void EditPersonalInfo(Student student)
{
    Console.Clear();
    PrintHeader("CHỈNH SỬA THÔNG TIN CÁ NHÂN");

    Console.WriteLine("\n📝 Nhập thông tin mới (để trống nếu không thay đổi):\n");

    Console.Write($"📧 Email [{student.Email}]: ");
    var email = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(email)) student.Email = email;

    Console.Write($"📱 Số ĐT [{student.Phone}]: ");
    var phone = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(phone)) student.Phone = phone;

    Console.Write($"🏠 Địa chỉ [{student.Address}]: ");
    var address = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(address)) student.Address = address;

    studentService.UpdateStudent(student);
    Console.WriteLine("\n✅ Đã cập nhật thông tin cá nhân!");

    Pause();
}

void ViewTranscript(string studentId)
{
    Console.Clear();
    PrintHeader("KẾT QUẢ HỌC TẬP");

    var transcript = gradeService.GetTranscript(studentId).ToList();

    if (!transcript.Any())
    {
        Console.WriteLine("\n📭 Chưa có kết quả học tập.");
        Pause();
        return;
    }

    Console.WriteLine("\n📊 BẢNG ĐIỂM");
    Console.WriteLine("─".PadRight(100, '─'));
    Console.WriteLine($"{"Mã môn",-10} {"Tên môn học",-30} {"TC",-4} {"CC",-6} {"GK",-6} {"CK",-6} {"TB",-6} {"Xếp loại",-15}");
    Console.WriteLine("─".PadRight(100, '─'));

    double totalCredits = 0;
    double weightedSum = 0;

    foreach (var (subject, grade) in transcript)
    {
        var finalGrade = grade.CalculateFinalGrade();
        var letterGrade = grade.GetLetterGrade();
        var gpa4 = grade.GetGPA4();

        Console.WriteLine($"{subject.SubjectCode,-10} {subject.SubjectName,-30} {subject.Credits,-4} {grade.AttendanceScore?.ToString("F1") ?? "-",-6} {grade.MidtermScore?.ToString("F1") ?? "-",-6} {grade.FinalScore?.ToString("F1") ?? "-",-6} {finalGrade?.ToString("F2") ?? "-",-6} {letterGrade,-15}");

        if (gpa4.HasValue)
        {
            totalCredits += subject.Credits;
            weightedSum += gpa4.Value * subject.Credits;
        }
    }

    Console.WriteLine("─".PadRight(100, '─'));

    if (totalCredits > 0)
    {
        var gpa = weightedSum / totalCredits;
        Console.WriteLine($"\n📈 Tổng tín chỉ: {totalCredits}");
        Console.WriteLine($"📊 GPA: {gpa:F2}/4.0");
    }

    Pause();
}

void ViewEnrolledSubjects(string studentId)
{
    Console.Clear();
    PrintHeader("MÔN HỌC ĐÃ ĐĂNG KÝ");

    var subjects = enrollmentService.GetSubjectsOfStudent(studentId).ToList();

    if (!subjects.Any())
    {
        Console.WriteLine("\n📭 Chưa đăng ký môn học nào.");
        Pause();
        return;
    }

    Console.WriteLine($"\n📊 Tổng số: {subjects.Count} môn học\n");
    PrintSubjectTable(subjects);

    Pause();
}

void ChangePassword(Student student)
{
    Console.Clear();
    PrintHeader("ĐỔI MẬT KHẨU");

    Console.Write("\n🔒 Mật khẩu hiện tại: ");
    var currentPassword = ReadPassword();

    if (currentPassword != student.Password)
    {
        Console.WriteLine("\n❌ Mật khẩu hiện tại không đúng!");
        Pause();
        return;
    }

    Console.Write("🔑 Mật khẩu mới: ");
    var newPassword = ReadPassword();

    Console.Write("🔑 Xác nhận mật khẩu mới: ");
    var confirmPassword = ReadPassword();

    if (newPassword != confirmPassword)
    {
        Console.WriteLine("\n❌ Mật khẩu xác nhận không khớp!");
        Pause();
        return;
    }

    student.Password = newPassword;
    studentService.UpdateStudent(student);
    Console.WriteLine("\n✅ Đã đổi mật khẩu thành công!");

    Pause();
}

// =====================================================
// HELPER METHODS
// =====================================================

void PrintHeader(string title)
{
    Console.WriteLine("╔" + "═".PadRight(58, '═') + "╗");
    Console.WriteLine("║" + title.PadLeft((58 + title.Length) / 2).PadRight(58) + "║");
    Console.WriteLine("╚" + "═".PadRight(58, '═') + "╝");
}

void PrintStudentTable(List<Student> students)
{
    Console.WriteLine("─".PadRight(100, '─'));
    Console.WriteLine($"{"Mã SV",-10} {"Họ tên",-25} {"Lớp",-15} {"Khoa",-10} {"Email",-30}");
    Console.WriteLine("─".PadRight(100, '─'));

    foreach (var s in students)
    {
        Console.WriteLine($"{s.StudentCode,-10} {s.FullName,-25} {s.ClassName,-15} {s.FacultyId,-10} {s.Email,-30}");
    }
    Console.WriteLine("─".PadRight(100, '─'));
}

void PrintSubjectTable(List<Subject> subjects)
{
    Console.WriteLine("─".PadRight(80, '─'));
    Console.WriteLine($"{"Mã môn",-10} {"Tên môn học",-35} {"Tín chỉ",-8} {"Khoa",-10} {"Học kỳ",-10}");
    Console.WriteLine("─".PadRight(80, '─'));

    foreach (var s in subjects)
    {
        Console.WriteLine($"{s.SubjectCode,-10} {s.SubjectName,-35} {s.Credits,-8} {s.FacultyId,-10} {s.Semester} {s.AcademicYear}");
    }
    Console.WriteLine("─".PadRight(80, '─'));
}

string ReadPassword()
{
    var password = new StringBuilder();
    while (true)
    {
        var key = Console.ReadKey(true);
        if (key.Key == ConsoleKey.Enter)
        {
            Console.WriteLine();
            break;
        }
        else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
        {
            password.Remove(password.Length - 1, 1);
            Console.Write("\b \b");
        }
        else if (!char.IsControl(key.KeyChar))
        {
            password.Append(key.KeyChar);
            Console.Write("*");
        }
    }
    return password.ToString();
}

void Pause()
{
    Console.WriteLine("\n📌 Nhấn phím bất kỳ để tiếp tục...");
    Console.ReadKey();
}
