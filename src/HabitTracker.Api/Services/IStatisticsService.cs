using HabitTracker.Api.Dtos;

namespace HabitTracker.Api.Services;

public interface IStatisticsService
{
    Task<HabitStatisticsDto> GetHabitStatisticsAsync(Guid userId, Guid habitId);
}