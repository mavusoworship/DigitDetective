# Digit Detective

A number-guessing puzzle game built with .NET MAUI. Crack the secret code of unique digits using the clues you get after each guess. You can use hints, keep track of your stats, and change the theme and music settings.

## Features
- Secret codes made of unique digits (the first digit is never 0)
- Feedback after every guess, plus optional hints
- Game history and stats, saved on the device with SQLite
- Light and dark themes, music, and sound settings

## Requirements
- .NET 8 SDK with the MAUI workload (`dotnet workload install maui`)
- Visual Studio 2022 (17.8 or later) or another MAUI-capable IDE

## Running it
```bash
dotnet build
dotnet run -f net8.0-android   # or net8.0-windows10.0.19041.0, net8.0-ios, net8.0-maccatalyst
```
Or open `DigitDetective.sln` in Visual Studio and press Run.

## Project layout
- `Views/` – pages (Auth, Game, Stats, Settings)
- `Services/` – game logic, storage, theme, music, and feedback
- `Models/` – game state
- `Resources/` – images, fonts, styles, icon, and splash screen
- `Platforms/` – platform-specific code
