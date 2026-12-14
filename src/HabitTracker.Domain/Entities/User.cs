using Microsoft.AspNetCore.Identity;

namespace HabitTracker.Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public ICollection<Habit> Habits { get; set; } = new List<Habit>();
}