using TodoApi.DTOs;
using TodoApi.Models;
using TodoApi.Repositories;

namespace TodoApi.Services;

public class TodoService : ITodoService
{
    private readonly ITodoRepository _repository;
    private readonly ILogger<TodoService> _logger;

    public TodoService(ITodoRepository repository, ILogger<TodoService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IEnumerable<TodoItem>> GetAllTodosAsync()
    {
        _logger.LogInformation("Retrieving all todos");
        return await _repository.GetAllAsync();
    }

    public async Task<TodoItem> CreateTodoAsync(CreateTodoDto dto)
    {
        _logger.LogInformation("Creating new todo with title: {Title}", dto.Title);
        
        var item = new TodoItem
        {
            Id = Guid.NewGuid().ToString(),
            Title = dto.Title,
            CreatedAt = DateTime.UtcNow
        };

        return await _repository.CreateAsync(item);
    }

    public async Task<bool> DeleteTodoAsync(string id)
    {
        _logger.LogInformation("Deleting todo with id: {Id}", id);
        return await _repository.DeleteAsync(id);
    }
}

