using HabitTracker.Api.Dtos;
using HabitTracker.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Api.Services;

public class StatisticsService : IStatisticsService
{
    private readonly AppDbContext _db;

    public StatisticsService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<HabitStatisticsDto> GetHabitStatisticsAsync(Guid userId, Guid habitId)
    {
        var habit = await _db.Habits.FirstOrDefaultAsync(h => h.Id == habitId);
        if (habit is null) throw new KeyNotFoundException();
        if (habit.UserId != userId) throw new UnauthorizedAccessException();

        var logs = await _db.HabitLogs
            .Where(l => l.HabitId == habitId)
            .OrderByDescending(l => l.Date)
            .ToListAsync();

        var totalLogs = logs.Count;
        var currentStreak = 0;

        if (totalLogs > 0)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var dateSet = logs.Select(l => l.Date).ToHashSet();

            var cursor = dateSet.Contains(today) ? today : today.AddDays(-1);

            while (dateSet.Contains(cursor))
            {
                currentStreak++;
                cursor = cursor.AddDays(-1);
            }
        }

        return new HabitStatisticsDto
        {
            HabitId = habit.Id,
            HabitName = habit.Name,
            TotalLogs = totalLogs,
            CurrentStreak = currentStreak
        };
    }
}