using StudentManagement.Models;

namespace StudentManagement.Interfaces;

/// <summary>
/// Interface cho Repository Pattern - Đảm bảo Dependency Inversion (SOLID)
/// Generic interface để tái sử dụng cho nhiều entity
/// </summary>
public interface IRepository<T> where T : class
{
    IEnumerable<T> GetAll();
    T? GetById(string id);
    void Add(T entity);
    void AddRange(IEnumerable<T> entities);
    void Update(T entity);
    void Delete(string id);
    int Count();
}
