using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;
using TodoApi.Constants;

namespace TodoApi.Controllers;

[ApiController]
[Route(ApiRoutes.ApiBase)]
[Authorize]
public class TodosController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodosController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? TokenSettings.DefaultUserId);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();
        var todos = await _todoService.GetUserTodosAsync(userId);
        return Ok(todos);
    }

    [HttpGet(ApiRoutes.Todos.GetById)]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetUserId();
        var todo = await _todoService.GetTodoByIdAsync(id, userId);
        
        if (todo == null)
        {
            return NotFound();
        }

        return Ok(todo);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTodoDto createDto)
    {
        var userId = GetUserId();
        var todo = await _todoService.CreateTodoAsync(createDto, userId);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    [HttpPut(ApiRoutes.Todos.GetById)]
    public async Task<IActionResult> Update(int id, UpdateTodoDto updateDto)
    {
        var userId = GetUserId();
        var todo = await _todoService.UpdateTodoAsync(id, updateDto, userId);
        
        if (todo == null)
        {
            return NotFound();
        }

        return Ok(todo);
    }

    [HttpDelete(ApiRoutes.Todos.GetById)]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var result = await _todoService.DeleteTodoAsync(id, userId);
        
        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
}
