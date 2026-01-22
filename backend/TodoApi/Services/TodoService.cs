using TodoApi.Models;
using TodoApi.Repositories;

namespace TodoApi.Services;

public class TodoService : ITodoService
{
    private readonly ITodoRepository _todoRepository;

    public TodoService(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<IEnumerable<TodoDto>> GetUserTodosAsync(int userId)
    {
        var todos = await _todoRepository.GetByUserIdAsync(userId);
        return todos.Select(t => new TodoDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            IsCompleted = t.IsCompleted,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt
        });
    }

    public async Task<TodoDto?> GetTodoByIdAsync(int id, int userId)
    {
        var todo = await _todoRepository.GetByIdAsync(id);
        if (todo == null || todo.UserId != userId)
        {
            return null;
        }

        return new TodoDto
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt,
            UpdatedAt = todo.UpdatedAt
        };
    }

    public async Task<TodoDto> CreateTodoAsync(CreateTodoDto createDto, int userId)
    {
        var todo = new Todo
        {
            Title = createDto.Title,
            Description = createDto.Description,
            UserId = userId
        };

        await _todoRepository.AddAsync(todo);
        await _todoRepository.SaveChangesAsync();

        return new TodoDto
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt,
            UpdatedAt = todo.UpdatedAt
        };
    }

    public async Task<TodoDto?> UpdateTodoAsync(int id, UpdateTodoDto updateDto, int userId)
    {
        var todo = await _todoRepository.GetByIdAsync(id);
        if (todo == null || todo.UserId != userId)
        {
            return null;
        }

        todo.Title = updateDto.Title;
        todo.Description = updateDto.Description;
        todo.IsCompleted = updateDto.IsCompleted;
        todo.UpdatedAt = DateTime.UtcNow;

        _todoRepository.Update(todo);
        await _todoRepository.SaveChangesAsync();

        return new TodoDto
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt,
            UpdatedAt = todo.UpdatedAt
        };
    }

    public async Task<bool> DeleteTodoAsync(int id, int userId)
    {
        var todo = await _todoRepository.GetByIdAsync(id);
        if (todo == null || todo.UserId != userId)
        {
            return false;
        }

        _todoRepository.Delete(todo);
        return await _todoRepository.SaveChangesAsync();
    }
}
