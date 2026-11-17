using SQLite;

namespace DigitDetective.Services;

public class GameRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public string UserId { get; set; } = "guest";

    public DateTime PlayedAtUtc { get; set; }
    public bool Won { get; set; }
    public int Guesses { get; set; }
    public int HintsUsed { get; set; }
    public int DurationSeconds { get; set; }
    public string Secret { get; set; } = "";
}

public sealed record PlayerStats(
    int Played,
    int Wins,
    int WinRatePercent,
    int CurrentStreak,
    int? BestGuesses,
    int? BestSeconds,
    int TotalHints,
    int HintFreeWins,
    double AvgHintsPerWin);

public static class GameRepository
{
    static SQLiteAsyncConnection? _db;
    static readonly SemaphoreSlim InitLock = new(1, 1);

    static async Task<SQLiteAsyncConnection> GetDbAsync()
    {
        if (_db is not null) return _db;

        await InitLock.WaitAsync();
        try
        {
            if (_db is null)
            {
                var path = Path.Combine(FileSystem.AppDataDirectory, "digitdetective.db3");
                var db = new SQLiteAsyncConnection(path);
                await db.CreateTableAsync<GameRecord>();
                _db = db;
            }
            return _db;
        }
        finally
        {
            InitLock.Release();
        }
    }

    public static async Task SaveAsync(GameRecord record)
    {
        var db = await GetDbAsync();
        await db.InsertAsync(record);
    }

    public static async Task<List<GameRecord>> GetRecentAsync(string userId, int count = 25)
    {
        var db = await GetDbAsync();
        return await db.Table<GameRecord>()
            .Where(g => g.UserId == userId)
            .OrderByDescending(g => g.PlayedAtUtc)
            .Take(count)
            .ToListAsync();
    }

    public static async Task<PlayerStats> GetStatsAsync(string userId)
    {
        var db = await GetDbAsync();
        var all = await db.Table<GameRecord>()
            .Where(g => g.UserId == userId)
            .OrderByDescending(g => g.PlayedAtUtc)
            .ToListAsync();

        int played = all.Count;
        var wins = all.Where(g => g.Won).ToList();

        int streak = 0;
        foreach (var g in all)          // newest first
        {
            if (!g.Won) break;
            streak++;
        }

        return new PlayerStats(
            Played: played,
            Wins: wins.Count,
            WinRatePercent: played == 0 ? 0 : (int)Math.Round(100.0 * wins.Count / played),
            CurrentStreak: streak,
            BestGuesses: wins.Count == 0 ? null : wins.Min(g => g.Guesses),
            BestSeconds: wins.Count == 0 ? null : wins.Min(g => g.DurationSeconds),
            TotalHints: all.Sum(g => g.HintsUsed),
            HintFreeWins: wins.Count(g => g.HintsUsed == 0),
            AvgHintsPerWin: wins.Count == 0 ? 0 : wins.Average(g => g.HintsUsed));
    }

    /// <summary>How many games are stored in total.</summary>
    public static async Task<int> CountAsync()
    {
        var db = await GetDbAsync();
        return await db.Table<GameRecord>().CountAsync();
    }

    /// <summary>Deletes EVERY game stored in the database.</summary>
    public static async Task ClearAllAsync()
    {
        var db = await GetDbAsync();
        await db.DeleteAllAsync<GameRecord>();
    }

    public static async Task ClearAsync(string userId)
    {
        var db = await GetDbAsync();
        await db.ExecuteAsync("DELETE FROM GameRecord WHERE UserId = ?", userId);
    }
}
