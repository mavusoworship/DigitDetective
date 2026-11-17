using DigitDetective.Services;

namespace DigitDetective.Views;

public partial class AuthPage : ContentPage
{
    bool _navigating;

    public AuthPage() => InitializeComponent();

    // Returning players go straight to the game.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (AuthService.IsSignedIn) await GoToGameAsync();
    }

    async void OnEnter(object s, EventArgs e)
    {
        AuthService.Enter();
        await GoToGameAsync();
    }

    async Task GoToGameAsync()
    {
        if (_navigating) return;
        _navigating = true;
        try { await AppShell.GoToAsync("game"); }
        finally { _navigating = false; }
    }
}
