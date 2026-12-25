using System.Text.Json;
using System.Text.Json.Serialization;
using AcademicResources.Domain.Entities;

namespace AcademicResources.Repositories;


public class JsonFileRepository<T> : IRepository<T> where T : EntityBase
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly object _lock = new();
    private readonly string _path;
    private List<T> _items;
    private int _nextId;

    public JsonFileRepository(string path)
    {
        _path = path;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        _items = File.Exists(path)
            ? JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), JsonOptions) ?? new()
            : new();
        _nextId = _items.Count == 0 ? 1 : _items.Max(i => i.Id) + 1;
    }

    public IReadOnlyList<T> GetAll()
    {
        lock (_lock) return _items.Select(Clone).ToList();
    }

    public T? GetById(int id)
    {
        lock (_lock)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            return item is null ? null : Clone(item);
        }
    }

    public IReadOnlyList<T> Find(Func<T, bool> predicate)
    {
        lock (_lock) return _items.Where(predicate).Select(Clone).ToList();
    }

    public T Add(T entity)
    {
        lock (_lock)
        {
            entity.Id = _nextId++;
            _items.Add(Clone(entity));
            Save();
            return entity;
        }
    }

    public void Update(T entity)
    {
        lock (_lock)
        {
            var index = _items.FindIndex(i => i.Id == entity.Id);
            if (index < 0) throw new KeyNotFoundException($"{typeof(T).Name} #{entity.Id} not found.");
            _items[index] = Clone(entity);
            Save();
        }
    }

    public void Delete(int id)
    {
        lock (_lock)
        {
            if (_items.RemoveAll(i => i.Id == id) > 0) Save();
        }
    }

    private void Save()
    {
        var tmp = _path + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(_items, JsonOptions));
        File.Move(tmp, _path, overwrite: true);
    }

    private static T Clone(T source) =>
        JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(source, JsonOptions), JsonOptions)!;
}
