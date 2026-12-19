namespace HabitTracker.Api.Dtos;

public class CreateHabitLogRequest
{
    public Guid HabitId { get; set; }
    public DateOnly Date { get; set; }
    public int Count { get; set; }
}