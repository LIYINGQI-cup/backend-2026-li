using HabitTracker.Api.Dtos;
using HabitTracker.Domain.Entities;
using HabitTracker.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Api.Services;

public class HabitLogService : IHabitLogService
{
    private readonly AppDbContext _db;

    public HabitLogService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<HabitLogDto>> GetByHabitAsync(Guid userId, Guid habitId)
    {
        var habit = await _db.Habits.FirstOrDefaultAsync(h => h.Id == habitId);
        if (habit is null) throw new KeyNotFoundException();
        if (habit.UserId != userId) throw new UnauthorizedAccessException();

        return await _db.HabitLogs
            .Where(l => l.HabitId == habitId)
            .OrderByDescending(l => l.Date)
            .Select(l => ToDto(l, habit.Name))
            .ToListAsync();
    }

    public async Task<HabitLogDto?> GetByIdAsync(Guid userId, Guid id)
    {
        var log = await _db.HabitLogs
            .Include(l => l.Habit)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (log is null) throw new KeyNotFoundException();
        if (log.Habit.UserId != userId) throw new UnauthorizedAccessException();

        return ToDto(log, log.Habit.Name);
    }

    public async Task<HabitLogDto> CreateAsync(Guid userId, CreateHabitLogRequest request)
    {
        var habit = await _db.Habits.FirstOrDefaultAsync(h => h.Id == request.HabitId);
        if (habit is null) throw new KeyNotFoundException();
        if (habit.UserId != userId) throw new UnauthorizedAccessException();

        // R3: archived habit cannot receive new logs
        if (habit.IsArchived)
            throw new InvalidOperationException("Cannot log an archived habit.");

        // R2: date cannot be in the future
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (request.Date > today)
            throw new ArgumentException("Log date cannot be in the future.");

        if (request.Count <= 0)
            throw new ArgumentException("Count must be greater than 0.");

        // R5: one log per habit per day
        var exists = await _db.HabitLogs
            .AnyAsync(l => l.HabitId == request.HabitId && l.Date == request.Date);
        if (exists)
            throw new InvalidOperationException("A log for this date already exists.");

        var log = new HabitLog
        {
            Id = Guid.NewGuid(),
            HabitId = request.HabitId,
            Date = request.Date,
            Count = request.Count,
            CreatedAt = DateTime.UtcNow
        };

        _db.HabitLogs.Add(log);
        await _db.SaveChangesAsync();

        return ToDto(log, habit.Name);
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid id)
    {
        var log = await _db.HabitLogs
            .Include(l => l.Habit)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (log is null) return false;
        if (log.Habit.UserId != userId) throw new UnauthorizedAccessException();

        _db.HabitLogs.Remove(log);
        await _db.SaveChangesAsync();
        return true;
    }

    private static HabitLogDto ToDto(HabitLog l, string habitName) => new()
    {
        Id = l.Id,
        HabitId = l.HabitId,
        HabitName = habitName,
        Date = l.Date,
        Count = l.Count,
        CreatedAt = l.CreatedAt
    };
}