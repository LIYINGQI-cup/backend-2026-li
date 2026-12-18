using HabitTracker.Api.Dtos;
using HabitTracker.Domain.Entities;
using HabitTracker.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Api.Services;

public class HabitService : IHabitService
{
    private readonly AppDbContext _db;

    public HabitService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<HabitDto>> GetAllAsync(Guid userId, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) throw new ArgumentException("pageSize must be <= 100.");

        var query = _db.Habits.Where(h => h.UserId == userId);
        var total = await query.CountAsync();

        var items = await query
            .OrderBy(h => h.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(h => ToDto(h))
            .ToListAsync();

        return new PagedResult<HabitDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total
        };
    }

    public async Task<HabitDto?> GetByIdAsync(Guid userId, Guid id)
    {
        var habit = await _db.Habits.FirstOrDefaultAsync(h => h.Id == id);
        if (habit is null) throw new KeyNotFoundException();
        if (habit.UserId != userId) throw new UnauthorizedAccessException();
        return ToDto(habit);
    }

    public async Task<HabitDto> CreateAsync(Guid userId, CreateHabitRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Habit name is required.");
        if (request.TargetCount <= 0)
            throw new ArgumentException("TargetCount must be greater than 0.");

        var habit = new Habit
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = request.Name.Trim(),
            Frequency = HabitFrequency.Daily,
            TargetCount = request.TargetCount,
            IsArchived = false,
            CreatedAt = DateTime.UtcNow
        };

        _db.Habits.Add(habit);
        await _db.SaveChangesAsync();
        return ToDto(habit);
    }

    public async Task<HabitDto?> UpdateAsync(Guid userId, Guid id, UpdateHabitRequest request)
    {
        var habit = await _db.Habits.FirstOrDefaultAsync(h => h.Id == id);
        if (habit is null) throw new KeyNotFoundException();
        if (habit.UserId != userId) throw new UnauthorizedAccessException();

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Habit name is required.");
        if (request.TargetCount <= 0)
            throw new ArgumentException("TargetCount must be greater than 0.");

        habit.Name = request.Name.Trim();
        habit.TargetCount = request.TargetCount;
        await _db.SaveChangesAsync();
        return ToDto(habit);
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid id)
    {
        var habit = await _db.Habits.FirstOrDefaultAsync(h => h.Id == id);
        if (habit is null) return false;
        if (habit.UserId != userId) throw new UnauthorizedAccessException();

        _db.Habits.Remove(habit);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<HabitDto?> ArchiveAsync(Guid userId, Guid id)
    {
        var habit = await _db.Habits.FirstOrDefaultAsync(h => h.Id == id);
        if (habit is null) return null;
        if (habit.UserId != userId) throw new UnauthorizedAccessException();

        habit.IsArchived = true;
        await _db.SaveChangesAsync();
        return ToDto(habit);
    }

    private static HabitDto ToDto(Habit h) => new()
    {
        Id = h.Id,
        Name = h.Name,
        Frequency = h.Frequency.ToString(),
        TargetCount = h.TargetCount,
        IsArchived = h.IsArchived,
        CreatedAt = h.CreatedAt
    };
}