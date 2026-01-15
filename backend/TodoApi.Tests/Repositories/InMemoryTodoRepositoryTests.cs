using TodoApi.Models;
using TodoApi.Repositories;
using Xunit;

namespace TodoApi.Tests.Repositories;

public class InMemoryTodoRepositoryTests
{
    [Fact]
    public async Task CreateAsync_AddsItemToRepository()
    {
        // Arrange
        var repository = new InMemoryTodoRepository();
        var item = new TodoItem
        {
            Id = "test-id",
            Title = "Test Todo",
            CreatedAt = DateTime.UtcNow
        };

        // Act
        var result = await repository.CreateAsync(item);

        // Assert
        Assert.Equal(item, result);
        var retrieved = await repository.GetByIdAsync("test-id");
        Assert.NotNull(retrieved);
        Assert.Equal(item.Title, retrieved.Title);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllItemsOrderedByCreatedAt()
    {
        // Arrange
        var repository = new InMemoryTodoRepository();
        var item1 = new TodoItem { Id = "1", Title = "First", CreatedAt = DateTime.UtcNow.AddMinutes(-10) };
        var item2 = new TodoItem { Id = "2", Title = "Second", CreatedAt = DateTime.UtcNow };

        await repository.CreateAsync(item1);
        await repository.CreateAsync(item2);

        // Act
        var result = (await repository.GetAllAsync()).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("First", result[0].Title);
        Assert.Equal("Second", result[1].Title);
    }

    [Fact]
    public async Task DeleteAsync_RemovesItemFromRepository()
    {
        // Arrange
        var repository = new InMemoryTodoRepository();
        var item = new TodoItem { Id = "delete-me", Title = "To Delete", CreatedAt = DateTime.UtcNow };
        await repository.CreateAsync(item);

        // Act
        var deleted = await repository.DeleteAsync("delete-me");

        // Assert
        Assert.True(deleted);
        var retrieved = await repository.GetByIdAsync("delete-me");
        Assert.Null(retrieved);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalseForNonExistentId()
    {
        // Arrange
        var repository = new InMemoryTodoRepository();

        // Act
        var deleted = await repository.DeleteAsync("non-existent");

        // Assert
        Assert.False(deleted);
    }
}

