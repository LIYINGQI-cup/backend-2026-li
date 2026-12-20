namespace HabitTracker.Api.Dtos;

public class HabitStatisticsDto
{
    public Guid HabitId { get; set; }
    public string HabitName { get; set; } = string.Empty;
    public int TotalLogs { get; set; }
    public int CurrentStreak { get; set; }
}