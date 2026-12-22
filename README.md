# Habit Tracker API

ASP.NET Core 8 + PostgreSQL backend for tracking daily habits, logs, and streaks.

## Prerequisites

- .NET 8 SDK
- PostgreSQL 15+
- EF Core CLI: `dotnet tool install --global dotnet-ef --version 8.0.4`

## Configuration

Edit `src/HabitTracker.Api/appsettings.Development.json` and fill:

- `ConnectionStrings:DefaultConnection` — your local PostgreSQL connection string
- `Jwt:Key` — at least 32 characters
- `Jwt:Issuer` — `HabitTracker.Api`
- `Jwt:Audience` — `HabitTracker.Client`
- `Jwt:AccessTokenMinutes` — default `60`

Do not commit real secrets.

## Run

```bash
git clone https://github.com/LIYINGQI-cup/backend-2026-li.git
cd backend-2026-li
dotnet restore
dotnet ef database update --project src/HabitTracker.Infrastructure --startup-project src/HabitTracker.Api
dotnet run --project src/HabitTracker.Api
On first start on an empty database, SeedData inserts a demo user:

Email: demo@habit.local

Password: Demo12345

Test
Open requests/HabitTracker.http in VS Code with the REST Client extension.

Run Login as demo user.

Paste the returned accessToken into @token.

Run the other requests (habits, habit logs, statistics, negative cases).

Project structure
src/HabitTracker.Domain — domain entities (ApplicationUser, Habit, HabitLog)

src/HabitTracker.Infrastructure — EF Core AppDbContext, migrations, seed

src/HabitTracker.Api — Controllers, Services, DTOs

Business rules
R1: Habit name required; TargetCount > 0

R2: Log date cannot be in the future

R3: Archived habits cannot receive new logs

R4: Users can only access their own habits and logs

R5: One log per habit per day (enforced by a composite unique index)