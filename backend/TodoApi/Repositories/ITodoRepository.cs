using TodoApi.Models;

namespace TodoApi.Repositories;

public interface ITodoRepository : IRepository<Todo>
{
    Task<IEnumerable<Todo>> GetByUserIdAsync(int userId);
}
