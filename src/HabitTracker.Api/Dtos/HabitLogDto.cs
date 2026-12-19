namespace HabitTracker.Api.Dtos;

public class HabitLogDto
{
    public Guid Id { get; set; }
    public Guid HabitId { get; set; }
    public string HabitName { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public int Count { get; set; }
    public DateTime CreatedAt { get; set; }
}