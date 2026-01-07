using StudentManagement.Models;

namespace StudentManagement.Interfaces;

/// <summary>
/// Interface quản lý môn học - Interface Segregation (SOLID)
/// </summary>
public interface ISubjectService
{
    IEnumerable<Subject> GetAllSubjects();
    Subject? GetSubjectById(string id);
    Subject? GetSubjectByCode(string subjectCode);
    void AddSubject(Subject subject);
    void UpdateSubject(Subject subject);
    void DeleteSubject(string id);
    IEnumerable<Subject> GetSubjectsByFaculty(string facultyId);
}
