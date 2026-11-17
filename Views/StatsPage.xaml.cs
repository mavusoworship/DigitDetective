using DigitDetective.Services;

namespace DigitDetective.Views;

public partial class StatsPage : ContentPage
{
    public StatsPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    // Safe back navigation: never lets a navigation error crash the app.
    void OnBack(object sender, EventArgs e)
    {
        _ = AppShell.GoToAsync("game");
    }

    async Task LoadAsync()
    {
        try
        {
            string userId = AuthService.CurrentUserId;
            var stats = await GameRepository.GetStatsAsync(userId);
            var recent = await GameRepository.GetRecentAsync(userId, 25);

            StatWinRate.Text = $"{stats.WinRatePercent}%";
            StatStreak.Text = $"Current streak: {stats.CurrentStreak} win{(stats.CurrentStreak == 1 ? "" : "s")}";
            StatGames.Text = stats.Played.ToString();
            StatWins.Text = stats.Wins.ToString();
            StatBestGuesses.Text = stats.BestGuesses?.ToString() ?? "—";
            StatBestTime.Text = stats.BestSeconds is int s ? GameLogic.FormatTime(s) : "—";

            RecentGamesList.ItemsSource = recent.Select(g => new RecentGameItem
            {
                CodeSummary = $"Code {g.Secret}",
                MatchDetails = $"{g.PlayedAtUtc.ToLocalTime():dd MMM, HH:mm} • {g.Guesses} guess{(g.Guesses == 1 ? "" : "es")} " +
                               $"• {(g.HintsUsed == 0 ? "no hints" : $"{g.HintsUsed} hint{(g.HintsUsed == 1 ? "" : "s")}")} " +
                               $"• {GameLogic.FormatTime(g.DurationSeconds)}",
                ResultStatus = g.Won ? (g.HintsUsed == 0 ? "WON ★" : "WON") : "GAVE UP"
            }).ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Stats] {ex}");
        }
    }
}

// Matches the bindings in StatsPage.xaml
public class RecentGameItem
{
    public string CodeSummary { get; set; } = "";
    public string MatchDetails { get; set; } = "";
    public string ResultStatus { get; set; } = "";
}
