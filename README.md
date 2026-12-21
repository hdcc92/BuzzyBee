# Buzzy Bee

A Flappy Bird style browser game with a high-score API

# Requirements
- [.NET 9 SDK](https://dotnet.microsoft.com/download)

# Run
1. Open a terminal in this folder.
2. Run `dotnet run`.
3. Open https://localhost:59800 to play.

High scores are stored locally in `highscores.db`, which is created on first run. Delete file to reset high scores.

Opening `index.html` directly will not load high scores, because the backend must be running.