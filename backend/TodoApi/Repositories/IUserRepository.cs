using TodoApi.Models;

namespace TodoApi.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<bool> UserExistsAsync(string email);
}
