# Student Management System - C# 14

Hệ thống quản lý sinh viên được xây dựng bằng C# 14 với các nguyên tắc OOP và SOLID.

## 🎯 Tính năng

### Quản trị viên (Admin)
- Import sinh viên từ file CSV
- Thêm danh sách môn học
- Gán sinh viên vào môn học
- Xem thống kê

### Quản lý Khoa (Faculty Manager)
- Xem sinh viên trong khoa
- Cập nhật điểm cho sinh viên theo môn học
- Xem bảng điểm môn học

### Sinh viên (Student)
- Xem kết quả học tập
- Chỉnh sửa thông tin cá nhân
- Đổi mật khẩu

## 🔐 Tài khoản mặc định

| Vai trò | Username | Password |
|---------|----------|----------|
| Admin | admin | admin123 |
| Quản lý Khoa CNTT | qlkhoa_cntt | cntt123 |
| Quản lý Khoa KTPM | qlkhoa_ktpm | ktpm123 |
| Sinh viên | sv001 | sv001 |

## 🛠️ Công nghệ sử dụng

- **C# 14** (LangVersion: preview)
- **.NET 10**
- **OOP**: Encapsulation, Inheritance, Polymorphism, Abstraction
- **SOLID Principles**
- **LINQ & PLINQ**

## 📁 Cấu trúc dự án

```
StudentManagement/
├── Models/          # Các entity classes
├── Interfaces/      # Interfaces (SOLID)
├── Services/        # Business logic + LINQ/PLINQ
├── Data/            # Data store & CSV files
└── Program.cs       # Main entry point
```

## 🚀 Cách chạy

```bash
cd StudentManagement
dotnet run
```

## 📝 Import sinh viên từ CSV

Format file CSV:
```
MaSV,HoTen,Email,SoDT,NgaySinh,MaKhoa,Lop,NamNhapHoc,DiaChi
```

## 👨‍💻 Tác giả

Nguyễn Thái Toàn
