using DigitDetective.Services;

namespace DigitDetective.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage() => InitializeComponent();

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        SongName.Text = MusicService.SongName;
        await RefreshCountAsync();
    }

    void OnBack(object sender, EventArgs e)
    {
        _ = AppShell.GoToAsync("game");
    }

    // ----- My music -----
    async void OnUploadSong(object sender, EventArgs e)
    {
        try
        {
            if (await MusicService.PickSongAsync())
            {
                SongName.Text = MusicService.SongName;
                await DisplayAlert("Song added", "It will play while you solve a case.", "OK");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Music] {ex}");
            await DisplayAlert("Couldn't add song", "Please try a different audio file.", "OK");
        }
    }

    // ----- Game history -----
    async void OnClearHistory(object sender, EventArgs e)
    {
        bool ok = await DisplayAlert("Clear history?", "This deletes every saved game. It cannot be undone.", "Clear", "Cancel");
        if (!ok) return;

        try
        {
            // Actually delete the rows from the SQLite database.
            await GameRepository.ClearAllAsync();
            await RefreshCountAsync();
            await DisplayAlert("Done", "Game history cleared.", "OK");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Clear] {ex}");
            await DisplayAlert("Couldn't clear history", "Something went wrong. Please try again.", "OK");
        }
    }

    // Reads the real number of stored games from the database.
    async Task RefreshCountAsync()
    {
        try
        {
            int n = await GameRepository.CountAsync();
            DbStats.Text = $"{n} game{(n == 1 ? "" : "s")} stored";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Count] {ex}");
            DbStats.Text = "—";
        }
    }
}
