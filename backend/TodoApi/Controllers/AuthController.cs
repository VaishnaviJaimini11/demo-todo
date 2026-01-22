using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;
using TodoApi.Constants;

namespace TodoApi.Controllers;

[ApiController]
[Route(ApiRoutes.ApiBase)]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost(ApiRoutes.Auth.Register)]
    public async Task<IActionResult> Register(RegisterDto registerDto)
    {
        var token = await _authService.RegisterAsync(registerDto);
        if (token == null)
        {
            return BadRequest(new { message = ErrorMessages.UserAlreadyExists });
        }

        return Ok(new { token });
    }

    [HttpPost(ApiRoutes.Auth.Login)]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        var token = await _authService.LoginAsync(loginDto);
        if (token == null)
        {
            return Unauthorized(new { message = ErrorMessages.InvalidCredentials });
        }

        return Ok(new { token });
    }
}
