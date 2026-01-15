using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<IEnumerable<TodoItem>> GetAllTodosAsync();
    Task<TodoItem> CreateTodoAsync(CreateTodoDto dto);
    Task<bool> DeleteTodoAsync(string id);
}

