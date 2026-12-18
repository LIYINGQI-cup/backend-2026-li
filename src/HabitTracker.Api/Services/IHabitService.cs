using HabitTracker.Api.Dtos;

namespace HabitTracker.Api.Services;

public interface IHabitService
{
    Task<PagedResult<HabitDto>> GetAllAsync(Guid userId, int page, int pageSize);
    Task<HabitDto?> GetByIdAsync(Guid userId, Guid id);
    Task<HabitDto> CreateAsync(Guid userId, CreateHabitRequest request);
    Task<HabitDto?> UpdateAsync(Guid userId, Guid id, UpdateHabitRequest request);
    Task<bool> DeleteAsync(Guid userId, Guid id);
    Task<HabitDto?> ArchiveAsync(Guid userId, Guid id);
}