namespace HabitTracker.Domain.Entities;

public enum HabitFrequency
{
    Daily = 0
}

public class Habit
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public HabitFrequency Frequency { get; set; }
    public int TargetCount { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public ICollection<HabitLog> Logs { get; set; } = new List<HabitLog>();
}