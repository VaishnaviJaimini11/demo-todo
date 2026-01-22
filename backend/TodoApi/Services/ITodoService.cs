using TodoApi.Models;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<IEnumerable<TodoDto>> GetUserTodosAsync(int userId);
    Task<TodoDto?> GetTodoByIdAsync(int id, int userId);
    Task<TodoDto> CreateTodoAsync(CreateTodoDto createDto, int userId);
    Task<TodoDto?> UpdateTodoAsync(int id, UpdateTodoDto updateDto, int userId);
    Task<bool> DeleteTodoAsync(int id, int userId);
}
