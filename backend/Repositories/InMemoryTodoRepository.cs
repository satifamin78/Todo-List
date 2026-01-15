using System.Collections.Concurrent;
using TodoApi.Models;

namespace TodoApi.Repositories;

public class InMemoryTodoRepository : ITodoRepository
{
    private readonly ConcurrentDictionary<string, TodoItem> _items = new();

    public Task<IEnumerable<TodoItem>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<TodoItem>>(_items.Values.OrderBy(x => x.CreatedAt));
    }

    public Task<TodoItem?> GetByIdAsync(string id)
    {
        _items.TryGetValue(id, out var item);
        return Task.FromResult(item);
    }

    public Task<TodoItem> CreateAsync(TodoItem item)
    {
        _items.TryAdd(item.Id, item);
        return Task.FromResult(item);
    }

    public Task<bool> DeleteAsync(string id)
    {
        return Task.FromResult(_items.TryRemove(id, out _));
    }
}

