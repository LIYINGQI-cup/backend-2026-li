namespace HabitTracker.Api.Dtos;

public class UpdateHabitRequest
{
    public string Name { get; set; } = string.Empty;
    public int TargetCount { get; set; }
}