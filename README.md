# Digit Detective

**Crack the code. Close the case.**

Cross-platform code-breaking puzzle game built with .NET MAUI: crack a secret 3-digit code from hit and match clues, with stats, timer and SQLite storage.

![.NET 8](https://img.shields.io/badge/.NET-8-512bd4) ![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-cross--platform-512bd4) ![C#](https://img.shields.io/badge/C%23-XAML-239120) ![SQLite](https://img.shields.io/badge/SQLite-local%20storage-003b57) ![Platforms](https://img.shields.io/badge/runs%20on-Android%20%7C%20iOS%20%7C%20Windows%20%7C%20macOS-555)

Designed and built by **[Worship Mavuso](https://github.com/mavusoworship)**, University of Fort Hare (2026).

---

## Contents

1. [Screenshots](#screenshots)
2. [How it works](#how-it-works)
3. [How to play](#how-to-play)
4. [Features](#features)
5. [How to run it](#how-to-run-it)
6. [A quick test](#a-quick-test)
7. [Technology](#technology)
8. [Project structure](#project-structure)

---

## Screenshots

Running on Android.

<table>
  <tr>
    <td align="center"><img src="docs/screenshots/welcome.jpg" width="250" alt="Welcome screen"></td>
    <td align="center"><img src="docs/screenshots/new-case.jpg" width="250" alt="Entering the first guess"></td>
    <td align="center"><img src="docs/screenshots/game-in-progress.jpg" width="250" alt="Game in progress with the guess history"></td>
  </tr>
  <tr>
    <td align="center"><b>Welcome</b><br>Enter the world of digits.</td>
    <td align="center"><b>New case</b><br>Enter a guess on the keypad; the timer is running.</td>
    <td align="center"><b>Detective work</b><br>Hits and matches for every guess in the history.</td>
  </tr>
  <tr>
    <td align="center"><img src="docs/screenshots/case-closed.jpg" width="250" alt="Case closed screen"></td>
    <td align="center"><img src="docs/screenshots/statistics.jpg" width="250" alt="Statistics page"></td>
    <td align="center"><img src="docs/screenshots/settings.jpg" width="250" alt="Settings page"></td>
  </tr>
  <tr>
    <td align="center"><b>Case closed!</b><br>Guesses, time and the code once you crack it.</td>
    <td align="center"><b>Statistics</b><br>Win rate, streak, best guesses, best time and recent matches.</td>
    <td align="center"><b>Settings</b><br>Your own music and saved game history.</td>
  </tr>
</table>

---

## How it works

Every game is a new "case". The app creates a secret code, and you solve it by making guesses and reading the clues.

```
Start game
    |
    v
Secret code created: 3 different digits, first digit never 0   (e.g. 4 7 2)
    |
    v
You enter a guess on the keypad  <-----------------------------.
    |                                                          |
    v                                                          |
Guess is checked: 3 digits? all different?                     |
    |-- no  -> a clear message explains what to fix -----------|
    |                                                          |
    v                                                          |
Clues: HITS (right digit, right place)                         |
       MATCHES (right digit, wrong place)                      |
    |                                                          |
    |-- fewer than 3 hits -> added to the guess history -------'
    |
    '-- 3 hits -> "Case closed!" -> game saved on the device -> stats updated
```

- The **timer** runs while you play and **pauses automatically** if you switch to another app.
- A **hint** reveals one digit of the code. You get **two per game**, so at least one digit always stays hidden.
- **Give up** reveals the code and ends the case.
- Every finished game is **saved on the device** (SQLite), and your statistics are worked out from that history.

### Clues explained

| Secret | Guess | Clues | Why |
|---|---|---|---|
| 4 7 2 | 1 2 3 | 0 hits, 1 match | 2 is in the code, but in a different place |
| 4 7 2 | 4 2 7 | 1 hit, 2 matches | 4 is in the right place; 7 and 2 are in the code but swapped |
| 4 7 2 | 4 7 2 | 3 hits | Case closed |

---

## How to play

1. Open the app and tap **Enter World of Digits**.
2. Press **Start game**.
3. Tap three **different** digits on the keypad (use **⌫** to correct) and press **✓**.
4. Read the hits and matches in the **guess history**, and use them to narrow down the code.
5. Keep going until you get **3 hits**. Try to win in as few guesses and as little time as possible.
6. Use **Hint** if you're stuck, **New** to start a fresh case, or **Give up** to see the answer.
7. Tap **📊** for your statistics and **⚙️** for settings.

---

## Features

**Gameplay**
- Random secret codes of three unique digits (the first is never 0)
- Input validation with clear messages: wrong length, invalid digit, repeated digit
- Live HUD: number of guesses, running timer and total wins
- Guess history table: every code tried, with its hits and matches
- Up to two hints per game, plus a give-up option
- Auto-pause when the app goes to the background, so you're never penalised for switching apps
- A "Case closed!" screen with your guesses and time

**Statistics** (saved on the device with SQLite)
- Games played and win rate
- Current winning streak
- Best (fewest) guesses and best (fastest) time
- Hints used, hint-free wins and average hints per win

**Settings and feel**
- Play **your own music** while solving: pick a song from your device, with a mute button on the game screen
- **Haptic feedback**: distinct vibration patterns for key presses, wrong guesses and wins (skipped safely on devices without vibration)
- See how many games are stored, and clear your history

---

## How to run it

### 1. Install the tools
1. **.NET 8 SDK** ([download](https://dotnet.microsoft.com/download/dotnet/8.0)).
2. **Visual Studio 2022** (17.8 or later; Community is free) with the **".NET Multi-platform App UI development"** workload.
3. For Android: an **Android emulator** (*Tools → Android → Android Device Manager* in Visual Studio) or an Android phone with developer mode on.

### 2. Get the code
- **Clone** this repository in Visual Studio (*Git → Clone Repository*), or
- **Download ZIP** from GitHub and extract it.

### 3. Build and run
1. Open `DigitDetective.sln`.
2. Choose a target at the top: **Windows Machine** or an **Android emulator**.
3. Press **Run** (F5). The NuGet packages are restored automatically.

Or from the command line:
```bash
dotnet build
dotnet run -f net8.0-android                 # Android
dotnet run -f net8.0-windows10.0.19041.0     # Windows
```

No database server or internet connection is needed: everything is stored on the device.

---

## A quick test

1. Run the app, tap **Enter World of Digits**, then **Start game**.
2. Enter **1 1 2** and press ✓: a message explains that each digit must be different.
3. Enter **1 2 3**: a row appears in the guess history with its hits and matches.
4. Tap **Hint**: one digit is revealed and the button changes to *Hint (1)*.
5. Switch to another app for a few seconds and come back: the timer has paused.
6. Keep guessing until you get **3 hits** (or tap **Give up**).
7. Open **📊**: the game is counted in your statistics, with your guesses, time and win rate.

---

## Technology

| Area | Technology |
|---|---|
| Language | C# (.NET 8) |
| UI | .NET MAUI with XAML pages, styles and resource dictionaries |
| Storage | SQLite (`sqlite-net-pcl`) |
| Audio | `Plugin.Maui.Audio` (the player's own music) |
| Device features | MAUI Essentials: preferences, haptics and vibration, file picker |
| Platforms | Android, iOS, Mac Catalyst, Windows |

---

## Project structure

```
DigitDetective/
├── Views/                  Pages
│   ├── AuthPage            Welcome screen
│   ├── GamePage            Keypad, HUD, guess history, hints, win screen
│   ├── StatsPage           Statistics
│   └── SettingsPage        Music and game history
├── Services/
│   ├── GameLogic.cs        Secret generation, guess validation, hit/match scoring, hints
│   ├── GameRepository.cs   SQLite storage of games and the statistics calculations
│   ├── AuthService.cs      Local player profile
│   ├── ThemeService.cs     Colour themes
│   ├── MusicService.cs     Picking and playing the player's song
│   └── FeedbackService.cs  Haptic (vibration) feedback
├── Models/                 Game state
├── Resources/              Fonts, images, styles, app icon and splash screen
└── Platforms/              Platform-specific start-up code
```

The game rules live in `GameLogic`, separate from the pages, so they can be changed or tested without touching the user interface.
