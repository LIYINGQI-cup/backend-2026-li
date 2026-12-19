using HabitTracker.Api.Dtos;

namespace HabitTracker.Api.Services;

public interface IHabitLogService
{
    Task<List<HabitLogDto>> GetByHabitAsync(Guid userId, Guid habitId);
    Task<HabitLogDto?> GetByIdAsync(Guid userId, Guid id);
    Task<HabitLogDto> CreateAsync(Guid userId, CreateHabitLogRequest request);
    Task<bool> DeleteAsync(Guid userId, Guid id);
}