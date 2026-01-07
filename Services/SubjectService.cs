using StudentManagement.Data;
using StudentManagement.Interfaces;
using StudentManagement.Models;

namespace StudentManagement.Services;

/// <summary>
/// Service quản lý môn học
/// </summary>
public class SubjectService : ISubjectService
{
    private readonly DataStore _dataStore;

    public SubjectService()
    {
        _dataStore = DataStore.Instance;
    }

    /// <summary>
    /// Lấy tất cả môn học - LINQ với sắp xếp
    /// </summary>
    public IEnumerable<Subject> GetAllSubjects()
    {
        return _dataStore.Subjects.GetAll()
            .OrderBy(s => s.FacultyId)
            .ThenBy(s => s.SubjectCode);
    }

    public Subject? GetSubjectById(string id)
    {
        return _dataStore.Subjects.GetById(id);
    }

    /// <summary>
    /// Tìm môn học theo mã - LINQ
    /// </summary>
    public Subject? GetSubjectByCode(string subjectCode)
    {
        return _dataStore.Subjects.GetAll()
            .FirstOrDefault(s => s.SubjectCode.Equals(subjectCode, StringComparison.OrdinalIgnoreCase));
    }

    public void AddSubject(Subject subject)
    {
        _dataStore.Subjects.Add(subject);
    }

    public void UpdateSubject(Subject subject)
    {
        _dataStore.Subjects.Update(subject);
    }

    public void DeleteSubject(string id)
    {
        _dataStore.Subjects.Delete(id);
    }

    /// <summary>
    /// Lấy môn học theo khoa - LINQ
    /// </summary>
    public IEnumerable<Subject> GetSubjectsByFaculty(string facultyId)
    {
        return _dataStore.Subjects.GetAll()
            .Where(s => s.FacultyId.Equals(facultyId, StringComparison.OrdinalIgnoreCase))
            .OrderBy(s => s.SubjectCode);
    }
}
