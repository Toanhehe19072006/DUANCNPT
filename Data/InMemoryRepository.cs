using StudentManagement.Interfaces;
using StudentManagement.Models;

namespace StudentManagement.Data;

/// <summary>
/// In-Memory Repository - Implement IRepository
/// Open/Closed Principle: Có thể mở rộng (thêm DB repository) mà không sửa code hiện tại
/// </summary>
public class InMemoryRepository<T> : IRepository<T> where T : class
{
    protected readonly List<T> _data = [];
    private readonly Func<T, string> _idSelector;

    public InMemoryRepository(Func<T, string> idSelector)
    {
        _idSelector = idSelector;
    }

    public IEnumerable<T> GetAll() => _data.AsReadOnly();

    public T? GetById(string id) => _data.FirstOrDefault(x => _idSelector(x) == id);

    public void Add(T entity)
    {
        if (entity != null && !_data.Any(x => _idSelector(x) == _idSelector(entity)))
        {
            _data.Add(entity);
        }
    }

    public void AddRange(IEnumerable<T> entities)
    {
        foreach (var entity in entities)
        {
            Add(entity);
        }
    }

    public void Update(T entity)
    {
        var index = _data.FindIndex(x => _idSelector(x) == _idSelector(entity));
        if (index >= 0)
        {
            _data[index] = entity;
        }
    }

    public void Delete(string id)
    {
        var entity = GetById(id);
        if (entity != null)
        {
            _data.Remove(entity);
        }
    }

    public int Count() => _data.Count;
}
