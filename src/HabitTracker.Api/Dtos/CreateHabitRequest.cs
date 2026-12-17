namespace HabitTracker.Api.Dtos;

public class CreateHabitRequest
{
    public string Name { get; set; } = string.Empty;
    public int TargetCount { get; set; }
}