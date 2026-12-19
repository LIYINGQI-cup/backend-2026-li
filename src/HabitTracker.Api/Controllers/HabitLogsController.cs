using System.Security.Claims;
using HabitTracker.Api.Dtos;
using HabitTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HabitTracker.Api.Controllers;

[ApiController]
[Route("api/habitlogs")]
[Authorize]
public class HabitLogsController : ControllerBase
{
    private readonly IHabitLogService _habitLogService;

    public HabitLogsController(IHabitLogService habitLogService)
    {
        _habitLogService = habitLogService;
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetByHabit([FromQuery] Guid habitId)
    {
        try
        {
            var result = await _habitLogService.GetByHabitAsync(GetUserId(), habitId);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (UnauthorizedAccessException)
        {
            return Problem(title: "Forbidden", statusCode: 403);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        try
        {
            var result = await _habitLogService.GetByIdAsync(GetUserId(), id);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (UnauthorizedAccessException)
        {
            return Problem(title: "Forbidden", statusCode: 403);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateHabitLogRequest request)
    {
        try
        {
            var result = await _habitLogService.CreateAsync(GetUserId(), request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (UnauthorizedAccessException)
        {
            return Problem(title: "Forbidden", statusCode: 403);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("validation", ex.Message);
            return ValidationProblem(ModelState);
        }
        catch (InvalidOperationException ex)
        {
            return Problem(title: "Conflict", detail: ex.Message, statusCode: 409);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var deleted = await _habitLogService.DeleteAsync(GetUserId(), id);
            if (!deleted) return NotFound();
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (UnauthorizedAccessException)
        {
            return Problem(title: "Forbidden", statusCode: 403);
        }
    }
}