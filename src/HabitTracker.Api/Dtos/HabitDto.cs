namespace HabitTracker.Api.Dtos;

public class HabitDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Frequency { get; set; } = "Daily";
    public int TargetCount { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; }
}