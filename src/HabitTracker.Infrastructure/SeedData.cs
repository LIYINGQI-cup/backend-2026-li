using HabitTracker.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Infrastructure;

public static class SeedData
{
    public static readonly Guid DemoUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static async Task InitializeAsync(
        AppDbContext db,
        UserManager<ApplicationUser> userManager)
    {
        if (await db.Users.AnyAsync())
        {
            return;
        }

        var user = new ApplicationUser
        {
            Id = DemoUserId,
            Email = "demo@habit.local",
            UserName = "demo@habit.local",
            Name = "Demo User",
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, "Demo12345");
        if (!result.Succeeded)
        {
        var errors = string.Join("; ", result.Errors.Select(e => e.Description));
        throw new Exception($"Failed to create demo user: {errors}");
           
        }

        var habit1Id = Guid.NewGuid();
        var habit2Id = Guid.NewGuid();
        var habit3Id = Guid.NewGuid();

        var habits = new List<Habit>
        {
            new() { Id = habit1Id, UserId = DemoUserId, Name = "Read 30 minutes", Frequency = HabitFrequency.Daily, TargetCount = 30, IsArchived = false, CreatedAt = DateTime.UtcNow },
            new() { Id = habit2Id, UserId = DemoUserId, Name = "Drink 2L water", Frequency = HabitFrequency.Daily, TargetCount = 8, IsArchived = false, CreatedAt = DateTime.UtcNow },
            new() { Id = habit3Id, UserId = DemoUserId, Name = "Exercise", Frequency = HabitFrequency.Daily, TargetCount = 1, IsArchived = false, CreatedAt = DateTime.UtcNow }
        };
        db.Habits.AddRange(habits);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var logs = new List<HabitLog>
        {
            new() { Id = Guid.NewGuid(), HabitId = habit1Id, Date = today.AddDays(-2), Count = 30, CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), HabitId = habit1Id, Date = today.AddDays(-1), Count = 30, CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), HabitId = habit1Id, Date = today, Count = 30, CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), HabitId = habit2Id, Date = today.AddDays(-1), Count = 8, CreatedAt = DateTime.UtcNow },
            new() { Id = Guid.NewGuid(), HabitId = habit2Id, Date = today, Count = 8, CreatedAt = DateTime.UtcNow }
        };
        db.HabitLogs.AddRange(logs);

        await db.SaveChangesAsync();
    }
}