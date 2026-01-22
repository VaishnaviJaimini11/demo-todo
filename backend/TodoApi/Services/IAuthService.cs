using TodoApi.Models;

namespace TodoApi.Services;

public interface IAuthService
{
    Task<string?> RegisterAsync(RegisterDto registerDto);
    Task<string?> LoginAsync(LoginDto loginDto);
    string GenerateJwtToken(User user);
}
