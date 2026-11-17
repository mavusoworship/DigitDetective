using System.Collections.ObjectModel;
using System.Diagnostics;
using DigitDetective.Services;

namespace DigitDetective.Views;

public partial class GamePage : ContentPage
{
    // ----- State -----
    int[] _secret = Array.Empty<int>();
    readonly List<int> _guess = new();
    readonly List<int> _hintPositions = new();
    readonly Stopwatch _clock = new();      // accurate across pause/resume (no lost seconds)
    GameStatus _status = GameStatus.Idle;
    int _guesses;
    int _hintsLeft = GameLogic.MaxHints;
    int _wins;
    IDispatcherTimer? _timer;
    Window? _hookedWindow;

    int ElapsedSeconds => (int)_clock.Elapsed.TotalSeconds;
    int HintsUsed => GameLogic.MaxHints - _hintsLeft;

    public ObservableCollection<HistoryItem> History { get; } = new();

    public GamePage()
    {
        InitializeComponent();
        HistoryList.ItemsSource = History;
        NewGame();                    // start in idle
    }

    // ========== Lifecycle ==========
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        BtnSound.Text = MusicService.Muted ? "🔇" : "🔊";
        HookWindow();
        await RefreshWinsAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        // Navigating to Stats/Settings must not leak time.
        if (_status == GameStatus.Playing) PauseGame();
        UnhookWindow();
    }

    // Android hardware Back: pause instead of leaving mid-round.
    protected override bool OnBackButtonPressed()
    {
        if (_status == GameStatus.Playing)
        {
            PauseGame();
            return true;
        }
        return base.OnBackButtonPressed();
    }

    void HookWindow()
    {
        if (ReferenceEquals(_hookedWindow, Window)) return;
        UnhookWindow();
        _hookedWindow = Window;
        if (_hookedWindow is not null) _hookedWindow.Deactivated += OnWindowDeactivated;
    }

    void UnhookWindow()
    {
        if (_hookedWindow is not null) _hookedWindow.Deactivated -= OnWindowDeactivated;
        _hookedWindow = null;
    }

    // App sent to background -> auto-pause. Player resumes manually.
    void OnWindowDeactivated(object? sender, EventArgs e) =>
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (_status == GameStatus.Playing) PauseGame();
        });

    async Task RefreshWinsAsync()
    {
        try
        {
            var stats = await GameRepository.GetStatsAsync(AuthService.CurrentUserId);
            _wins = stats.Wins;
            HudWins.Text = _wins.ToString();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Stats] {ex}");
        }
    }

    // ========== HIGHLY RECOMMENDED: keep overlay full-screen ==========
    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        if (WinOverlay != null && width > 0 && height > 0)
        {
            AbsoluteLayout.SetLayoutBounds(WinOverlay, new Rect(0, 0, width, height));
        }
    }

    // ========== Navigation ==========
    async void OnStats(object s, EventArgs e) => await AppShell.GoToAsync("stats");
    async void OnSettings(object s, EventArgs e) => await AppShell.GoToAsync("settings");

    // Mutes / unmutes the player's song. (Vibration is not affected.)
    void OnToggleSound(object s, EventArgs e)
    {
        MusicService.Muted = !MusicService.Muted;
        BtnSound.Text = MusicService.Muted ? "🔇" : "🔊";
        if (!MusicService.Muted && _status == GameStatus.Playing) MusicService.Play();
    }

    // ========== Start / Pause / Resume ==========
    void OnStartPause(object s, EventArgs e)
    {
        switch (_status)
        {
            case GameStatus.Idle: BeginPlaying(); break;
            case GameStatus.Playing: PauseGame(); break;
            case GameStatus.Paused: ResumeGame(); break;
            case GameStatus.Finished: NewGame(); break;
        }
    }

    void BeginPlaying()
    {
        _status = GameStatus.Playing;
        StartTimer();
        MusicService.Play();
        UpdateStartPauseButton();
        UpdateControls();
        SetMessage("Good luck, Detective. Enter your first guess.");
    }

    void PauseGame()
    {
        _status = GameStatus.Paused;
        StopTimer();
        MusicService.Pause();
        HudTime.Text = GameLogic.FormatTime(ElapsedSeconds);
        UpdateStartPauseButton();
        UpdateControls();
        SetMessage("Game paused — timer frozen, keypad locked.", isError: true);
    }

    void ResumeGame()
    {
        _status = GameStatus.Playing;
        StartTimer();
        MusicService.Play();
        UpdateStartPauseButton();
        UpdateControls();
        SetMessage("Back on the case. Good luck, Detective.", isGood: true);
    }

    // ========== New Game ==========
    async void OnNewGame(object s, EventArgs e)
    {
        // Don't silently throw away a round in progress.
        if (_status is GameStatus.Playing or GameStatus.Paused && _guesses > 0)
        {
            bool ok = await DisplayAlert("Start a new case?", "Your current case won't be saved.", "New case", "Keep playing");
            if (!ok) return;
        }
        NewGame();
    }

    void NewGame()
    {
        StopTimer();
        MusicService.Stop();
        _clock.Reset();
        _secret = GameLogic.GenerateSecret();
        _guess.Clear();
        _guesses = 0;
        _hintsLeft = GameLogic.MaxHints;
        _hintPositions.Clear();
        History.Clear();
        _status = GameStatus.Idle;

        RenderSlots();
        HudGuesses.Text = "0";
        HudTime.Text = "00:00";
        HistoryCount.Text = "0 guesses";

        UpdateStartPauseButton();
        UpdateControls();
        SetMessage("New case opened. Press Start Game to begin.");

#if DEBUG
        Debug.WriteLine($"[DEBUG] Secret = {string.Join("", _secret)}");
#endif
    }

    // ========== Keypad ==========
    void OnDigit(object s, EventArgs e)
    {
        if (_status != GameStatus.Playing) return;
        if (_guess.Count >= GameLogic.CodeLength) return;

        var btn = (Button)s;
        if (!int.TryParse(btn.Text, out int digit)) return;

        if (_guess.Contains(digit))
        {
            SetMessage(GameLogic.Describe(GuessError.DuplicateDigit), isError: true);
            FeedbackService.Wrong();
            return;
        }

        FeedbackService.KeyTap();
        _guess.Add(digit);
        RenderSlots();
        UpdateControls();
    }

    void OnBackspace(object s, EventArgs e)
    {
        if (_status != GameStatus.Playing || _guess.Count == 0) return;

        FeedbackService.KeyTap();
        _guess.RemoveAt(_guess.Count - 1);
        RenderSlots();
        UpdateControls();
    }

    void OnSubmit(object s, EventArgs e)
    {
        if (_status != GameStatus.Playing) return;

        var guessArr = _guess.ToArray();
        var error = GameLogic.Validate(guessArr);
        if (error != GuessError.None)
        {
            SetMessage(GameLogic.Describe(error), isError: true);
            FeedbackService.Wrong();
            return;
        }

        string digits = string.Join(" ", guessArr);

        // Repeating an earlier guess wastes a turn, so reject it without counting.
        if (History.Any(h => h.Digits == digits))
        {
            _guess.Clear();
            RenderSlots();
            UpdateControls();
            SetMessage($"You already tried {digits}. Try something new.", isError: true);
            FeedbackService.Wrong();
            return;
        }

        var result = GameLogic.Evaluate(_secret, guessArr);

        _guesses++;
        History.Insert(0, new HistoryItem
        {
            Number = _guesses,
            Digits = digits,
            Hits = result.Hits,
            Matches = result.Matches
        });
        HistoryCount.Text = $"{_guesses} guess{(_guesses == 1 ? "" : "es")}";
        HudGuesses.Text = _guesses.ToString();
        HistoryList.ScrollTo(0, position: ScrollToPosition.Start, animate: true);

        if (result.IsWin)
        {
            EndGame(won: true);
            return;
        }

        _guess.Clear();
        RenderSlots();
        UpdateControls();
        FeedbackService.Wrong();      // wrong code -> double buzz

        string summary = GameLogic.DescribeResult(result);
        SetMessage(summary.Length > 0
            ? $"Result: {summary}. Keep digging!"
            : "No hits, no matches. Try again.");
        SemanticScreenReader.Announce(summary.Length > 0 ? summary : "No hits, no matches");
    }

    // ========== Hint / Quit ==========
    void OnHint(object s, EventArgs e)
    {
        if (_status != GameStatus.Playing) return;
        if (_hintsLeft <= 0)
        {
            SetMessage("No hints remaining, Detective.", isError: true);
            FeedbackService.Wrong();
            return;
        }

        int? pos = GameLogic.PickHintPosition(_hintPositions);
        if (pos is null) return;

        _hintPositions.Add(pos.Value);
        _hintsLeft--;
        FeedbackService.KeyTap();

        RenderSlots();
        UpdateControls();
        SetMessage($"Hint: position {pos.Value + 1} is {_secret[pos.Value]}.", isGood: true);
    }

    async void OnQuit(object s, EventArgs e)
    {
        if (_status != GameStatus.Playing) return;

        bool confirm = await DisplayAlert("Give Up?", "Reveal the secret code and end this case?", "Yes", "No");
        if (confirm && _status is GameStatus.Playing or GameStatus.Paused)
            EndGame(won: false);
    }

    void EndGame(bool won)
    {
        _status = GameStatus.Finished;
        StopTimer();
        MusicService.Pause();
        UpdateStartPauseButton();
        UpdateControls();

        int seconds = ElapsedSeconds;
        string secretStr = string.Join(" ", _secret);
        string timeStr = GameLogic.FormatTime(seconds);
        HudTime.Text = timeStr;

        _ = SaveResultAsync(won, secretStr, seconds);

        if (won)
        {
            FeedbackService.Win();       // victory vibration
            SetMessage($"Solved! The code was {secretStr}.", isGood: true);
            ShowWinCelebration(_guesses, HintsUsed, timeStr, secretStr);
        }
        else
        {
            SetMessage("Case closed — you gave up.");
            _ = DisplayAlert("Case Unsolved",
                $"The secret code was: {secretStr}\nGuesses: {_guesses}  •  Hints: {HintsUsed}  •  Time: {timeStr}",
                "Try a New Code");
        }
    }

    async Task SaveResultAsync(bool won, string secretStr, int seconds)
    {
        try
        {
            await GameRepository.SaveAsync(new GameRecord
            {
                UserId = AuthService.CurrentUserId,
                PlayedAtUtc = DateTime.UtcNow,
                Won = won,
                Guesses = _guesses,
                HintsUsed = HintsUsed,
                DurationSeconds = seconds,
                Secret = secretStr
            });
            await RefreshWinsAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Save] {ex}");
        }
    }

    // ========== CUSTOM GOLDEN CELEBRATION ==========
    async void ShowWinCelebration(int guesses, int hintsUsed, string timeStr, string secret)
    {
        WinGuesses.Text = guesses.ToString();
        WinTime.Text = timeStr;
        WinSecret.Text = $"Code: {secret}";
        WinSubtitle.Text = guesses == 1
            ? "Perfect! One-shot detective!"
            : hintsUsed == 0
                ? $"Cracked in {guesses} guesses — pure detective work, no hints!"
                : $"Cracked in {guesses} guesses with {hintsUsed} hint{(hintsUsed == 1 ? "" : "s")}.";

        SparkleLayer.Children.Clear();

        WinOverlay.IsVisible = true;
        WinCard.Opacity = 0;
        WinCard.Scale = 0.7;

        await Task.WhenAll(
            WinCard.FadeTo(1, 350, Easing.CubicOut),
            WinCard.ScaleTo(1, 450, Easing.SpringOut)
        );

        LaunchSparkles();
    }

    void LaunchSparkles()
    {
        var random = Random.Shared;
        string[] symbols = { "★", "✦", "✧", "✨", "⋆", "✶", "✵" };
        Color[] golds =
        {
            Color.FromArgb("#FFD700"),
            Color.FromArgb("#FFC107"),
            Color.FromArgb("#FFEC8B"),
            Color.FromArgb("#FFA500"),
            Color.FromArgb("#FFF8DC"),
            Color.FromArgb("#FFE55C")
        };

        double centerX = Width / 2;
        double centerY = Height / 2;
        if (centerX <= 0) centerX = 200;
        if (centerY <= 0) centerY = 400;

        for (int i = 0; i < 48; i++)
        {
            var sparkle = new Label
            {
                Text = symbols[random.Next(symbols.Length)],
                FontSize = random.Next(18, 34),
                TextColor = golds[random.Next(golds.Length)],
                Opacity = 0,
                Scale = 0.4,
                HorizontalOptions = LayoutOptions.Start,
                VerticalOptions = LayoutOptions.Start
            };

            double startX = centerX + random.Next(-50, 50);
            double startY = centerY + random.Next(-40, 40);

            AbsoluteLayout.SetLayoutBounds(sparkle, new Rect(startX, startY, AbsoluteLayout.AutoSize, AbsoluteLayout.AutoSize));
            SparkleLayer.Children.Add(sparkle);

            double angle = random.NextDouble() * Math.PI * 2;
            double distance = random.Next(140, 320);
            double endX = startX + Math.Cos(angle) * distance;
            double endY = startY + Math.Sin(angle) * distance - random.Next(60, 160);

            uint duration = (uint)random.Next(700, 1500);

            _ = AnimateSparkle(sparkle, endX - startX, endY - startY, duration);
        }
    }

    async Task AnimateSparkle(Label sparkle, double deltaX, double deltaY, uint duration)
    {
        await Task.WhenAll(
            sparkle.FadeTo(1, 100),
            sparkle.ScaleTo(1.1, 120, Easing.CubicOut)
        );

        await Task.WhenAll(
            sparkle.TranslateTo(deltaX, deltaY, duration, Easing.CubicOut),
            sparkle.FadeTo(0, duration, Easing.CubicIn),
            sparkle.ScaleTo(0.2, duration, Easing.CubicIn)
        );

        if (SparkleLayer.Children.Contains(sparkle))
            SparkleLayer.Children.Remove(sparkle);
    }

    async void OnPlayAgain(object sender, EventArgs e)
    {
        await Task.WhenAll(
            WinCard.FadeTo(0, 220, Easing.CubicIn),
            WinCard.ScaleTo(0.8, 220, Easing.CubicIn)
        );

        WinOverlay.IsVisible = false;
        SparkleLayer.Children.Clear();

        NewGame();
    }

    // ========== Rendering helpers ==========
    static Color Res(string key) => (Color)Application.Current!.Resources[key];

    void RenderSlots()
    {
        var slots = new[] { Slot0, Slot1, Slot2 };

        for (int i = 0; i < slots.Length; i++)
        {
            var border = slots[i];
            border.Content = null;

            if (i < _guess.Count)
            {
                border.Content = new Label
                {
                    Text = _guess[i].ToString(),
                    FontSize = 36,
                    FontFamily = "Vademecu",
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Res("Txt"),
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                };
                border.Stroke = Res("Accent");
            }
            else if (_hintPositions.Contains(i) && _status != GameStatus.Idle)
            {
                border.Content = new Label
                {
                    Text = _secret[i].ToString(),
                    FontSize = 36,
                    FontFamily = "Vademecu",
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Res("Accent2"),
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                };
                border.Stroke = Res("Accent2");
            }
            else
            {
                border.Stroke = Res("BorderStrong");
            }
        }
    }

    /// <summary>Single place that decides which buttons are usable in the current state.</summary>
    void UpdateControls()
    {
        bool playing = _status == GameStatus.Playing;
        bool guessFull = _guess.Count >= GameLogic.CodeLength;

        foreach (var child in Keypad.Children)
        {
            if (child is not Button b) continue;

            bool enabled = playing;
            // Digit keys: grey out digits already used in this guess (can't repeat) or when all slots are full.
            if (playing && int.TryParse(b.Text, out int d))
                enabled = !guessFull && !_guess.Contains(d);

            b.IsEnabled = enabled;
        }

        BtnGo.IsEnabled = playing && guessFull;

        BtnHint.IsEnabled = playing && _hintsLeft > 0;
        BtnHint.Text = $"💡 Hint ({_hintsLeft})";
        BtnQuit.IsEnabled = playing;

        // Same glass button for every state, so show "disabled" with opacity.
        BtnHint.Opacity = BtnHint.IsEnabled ? 1 : 0.5;
        BtnQuit.Opacity = BtnQuit.IsEnabled ? 1 : 0.5;
    }

    // Only the text changes — colours come from the shared ActionBtn style so all
    // four buttons (Start/Pause, New, Hint, Give up) always look the same.
    void UpdateStartPauseButton()
    {
        BtnStartPause.Text = _status switch
        {
            GameStatus.Playing => "⏸  Pause",
            GameStatus.Paused => "▶  Resume",
            GameStatus.Finished => "↻  New Game",
            _ => "▶  Start Game"
        };
    }

    void SetMessage(string text, bool isError = false, bool isGood = false)
    {
        LblMessage.Text = text;
        LblMessage.TextColor = isError
            ? Res("Danger")
            : isGood
                ? Res("Accent2")
                : Colors.PapayaWhip;      // "Result: … Keep digging!" and other normal messages
    }

    // ========== Timer ==========
    void StartTimer()
    {
        _clock.Start();
        if (_timer is null)
        {
            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += (_, _) => HudTime.Text = GameLogic.FormatTime(ElapsedSeconds);
        }
        _timer.Start();
    }

    void StopTimer()
    {
        _clock.Stop();
        _timer?.Stop();
    }
}

// One row of the guess-history grid (Guess #, Code tried, Hits, Matches)
public class HistoryItem
{
    public int Number { get; set; }
    public string Digits { get; set; } = "";
    public int Hits { get; set; }
    public int Matches { get; set; }

}
