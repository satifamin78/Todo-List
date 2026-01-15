using Moq;
using Microsoft.Extensions.Logging;
using TodoApi.DTOs;
using TodoApi.Models;
using TodoApi.Repositories;
using TodoApi.Services;
using Xunit;

namespace TodoApi.Tests.Services;

public class TodoServiceTests
{
    private readonly Mock<ITodoRepository> _mockRepository;
    private readonly Mock<ILogger<TodoService>> _mockLogger;
    private readonly TodoService _service;

    public TodoServiceTests()
    {
        _mockRepository = new Mock<ITodoRepository>();
        _mockLogger = new Mock<ILogger<TodoService>>();
        _service = new TodoService(_mockRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetAllTodosAsync_ReturnsAllTodos()
    {
        // Arrange
        var expectedTodos = new List<TodoItem>
        {
            new() { Id = "1", Title = "Test 1", CreatedAt = DateTime.UtcNow },
            new() { Id = "2", Title = "Test 2", CreatedAt = DateTime.UtcNow }
        };

        _mockRepository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(expectedTodos);

        // Act
        var result = await _service.GetAllTodosAsync();

        // Assert
        Assert.Equal(expectedTodos, result);
        _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateTodoAsync_CreatesTodoWithGeneratedId()
    {
        // Arrange
        var dto = new CreateTodoDto { Title = "New Todo" };
        TodoItem? capturedItem = null;

        _mockRepository.Setup(r => r.CreateAsync(It.IsAny<TodoItem>()))
            .Callback<TodoItem>(item => capturedItem = item)
            .ReturnsAsync((TodoItem item) => item);

        // Act
        var result = await _service.CreateTodoAsync(dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(dto.Title, result.Title);
        Assert.False(string.IsNullOrEmpty(result.Id));
        Assert.True(Guid.TryParse(result.Id, out _));
        Assert.True(result.CreatedAt <= DateTime.UtcNow);
        Assert.True(result.CreatedAt >= DateTime.UtcNow.AddSeconds(-1));
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<TodoItem>()), Times.Once);
    }

    [Fact]
    public async Task DeleteTodoAsync_ReturnsTrueWhenDeleted()
    {
        // Arrange
        var id = "test-id";
        _mockRepository.Setup(r => r.DeleteAsync(id))
            .ReturnsAsync(true);

        // Act
        var result = await _service.DeleteTodoAsync(id);

        // Assert
        Assert.True(result);
        _mockRepository.Verify(r => r.DeleteAsync(id), Times.Once);
    }

    [Fact]
    public async Task DeleteTodoAsync_ReturnsFalseWhenNotFound()
    {
        // Arrange
        var id = "non-existent-id";
        _mockRepository.Setup(r => r.DeleteAsync(id))
            .ReturnsAsync(false);

        // Act
        var result = await _service.DeleteTodoAsync(id);

        // Assert
        Assert.False(result);
        _mockRepository.Verify(r => r.DeleteAsync(id), Times.Once);
    }
}

