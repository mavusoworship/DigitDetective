# Digit Detective

A code-breaking puzzle game for Android, iOS, macOS and Windows, built with **.NET MAUI**. The game picks a secret three-digit code and you work it out from the clues you get after every guess, against the clock.

![.NET 8](https://img.shields.io/badge/.NET-8-512bd4) ![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-cross--platform-512bd4) ![C#](https://img.shields.io/badge/C%23-XAML-239120) ![SQLite](https://img.shields.io/badge/SQLite-local%20storage-003b57)

Designed and built by **[Worship Mavuso](https://github.com/mavusoworship)**, University of Fort Hare (2026).

---

## How to play

1. Press **Start game**. A secret code of **three different digits** is generated (the first digit is never 0).
2. Enter a guess on the keypad and press **✓**.
3. Read the clues:
   - **Hit**: a right digit in the right place.
   - **Match**: a right digit in the wrong place.
4. Keep guessing until you get **3 hits** and close the case. Fewer guesses and a faster time make a better result.
5. Stuck? Use a **hint** to reveal one digit (up to 2 per game, so one digit always stays hidden), or **give up** to see the code.

| Secret | Guess | Result |
|---|---|---|
| 4 7 2 | 1 2 3 | 0 hits, 1 match (the 2) |
| 4 7 2 | 4 2 7 | 1 hit (the 4), 2 matches (the 7 and 2) |
| 4 7 2 | 4 7 2 | 3 hits: case closed |

---

## Features

- **Game logic with input validation**: every guess must be three different digits, with clear messages when it isn't.
- **Live game HUD**: guess count, a running timer and total wins.
- **Pause and resume**: the timer stops automatically when the app goes to the background, so you are never penalised for switching apps.
- **Guess history** table showing every code tried with its hits and matches.
- **Statistics page**: games played, win rate, current winning streak, best number of guesses, best time, hints used and hint-free wins.
- **Saved on the device** with **SQLite**, so your history and stats are kept between sessions.
- **Your own music**: choose a song from your device to play while solving, with a mute button on the game screen.
- **Haptic feedback**: distinct vibration patterns for key presses, wrong guesses and wins (safely skipped on devices without a vibration motor).
- A celebratory **"Case closed!"** screen with your guesses and time.

---

## Technology

| Area | Technology |
|---|---|
| Language | C# (.NET 8) |
| UI | .NET MAUI with XAML pages, styles and resource dictionaries |
| Storage | SQLite (`sqlite-net-pcl`) |
| Audio | `Plugin.Maui.Audio` (the player's own music) |
| Platforms | Android, iOS, Mac Catalyst, Windows |

---

## Project structure

```
DigitDetective/
├── Views/          Pages: Auth (welcome), Game, Stats, Settings
├── Services/
│   ├── GameLogic.cs        Secret generation, guess validation, hit/match scoring, hints
│   ├── GameRepository.cs   SQLite storage of games and the statistics calculations
│   ├── AuthService.cs      Local player profile
│   ├── ThemeService.cs     Colour themes (aurora, ocean, sunset, forest, midnight, rose)
│   ├── MusicService.cs     Picking and playing the player's song
│   └── FeedbackService.cs  Haptic (vibration) feedback
├── Models/         Game state
├── Resources/      Fonts, images, styles, app icon and splash screen
└── Platforms/      Platform-specific start-up code
```

The game rules live in `GameLogic`, separate from the pages, so they can be changed or tested without touching the user interface.

---

## Running it

**Requirements**
- .NET 8 SDK with the MAUI workload: `dotnet workload install maui`
- Visual Studio 2022 (17.8 or later) with the **.NET Multi-platform App UI development** workload

**Visual Studio:** open `DigitDetective.sln`, choose a target (Windows Machine or an Android emulator) and press **Run**.

**Command line:**
```bash
dotnet build
dotnet run -f net8.0-android                 # Android
dotnet run -f net8.0-windows10.0.19041.0     # Windows
```
