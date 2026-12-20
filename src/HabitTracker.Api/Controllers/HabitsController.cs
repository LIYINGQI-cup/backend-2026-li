using System.Security.Claims;
using HabitTracker.Api.Dtos;
using HabitTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HabitTracker.Api.Controllers;

[ApiController]
[Route("api/habits")]
[Authorize]
public class HabitsController : ControllerBase
{
    private readonly IHabitService _habitService;
    private readonly IStatisticsService _statisticsService;

    public HabitsController(IHabitService habitService, IStatisticsService statisticsService)
    {
        _habitService = habitService;
        _statisticsService = statisticsService;
    }

    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        try
        {
            var result = await _habitService.GetAllAsync(GetUserId(), page, pageSize);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("validation", ex.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        try
        {
            var result = await _habitService.GetByIdAsync(GetUserId(), id);
            return Ok(result);
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (UnauthorizedAccessException) { return Problem(title: "Forbidden", statusCode: 403); }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateHabitRequest request)
    {
        try
        {
            var result = await _habitService.CreateAsync(GetUserId(), request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("validation", ex.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateHabitRequest request)
    {
        try
        {
            var result = await _habitService.UpdateAsync(GetUserId(), id, request);
            if (result is null) return NotFound();
            return Ok(result);
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (UnauthorizedAccessException) { return Problem(title: "Forbidden", statusCode: 403); }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError("validation", ex.Message);
            return ValidationProblem(ModelState);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var deleted = await _habitService.DeleteAsync(GetUserId(), id);
            if (!deleted) return NotFound();
            return NoContent();
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (UnauthorizedAccessException) { return Problem(title: "Forbidden", statusCode: 403); }
    }

    [HttpPatch("{id}/archive")]
    public async Task<IActionResult> Archive(Guid id)
    {
        try
        {
            var result = await _habitService.ArchiveAsync(GetUserId(), id);
            if (result is null) return NotFound();
            return Ok(result);
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (UnauthorizedAccessException) { return Problem(title: "Forbidden", statusCode: 403); }
    }

    [HttpGet("{id}/statistics")]
    public async Task<IActionResult> GetStatistics(Guid id)
    {
        try
        {
            var result = await _statisticsService.GetHabitStatisticsAsync(GetUserId(), id);
            return Ok(result);
        }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (UnauthorizedAccessException) { return Problem(title: "Forbidden", statusCode: 403); }
    }
}