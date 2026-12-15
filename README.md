# Tic-Tac-Toe Game

A two-player Tic-Tac-Toe desktop game built with C# and Windows Forms. The game uses the included X, O, and question-mark images in `Resources/`.

## Run after downloading the ZIP

This is a Windows desktop application.

1. Install the **.NET 10 SDK for Windows**.
2. Download this repository as a ZIP and extract it.
3. Open a terminal in the extracted repository folder and run:

   ```powershell
   dotnet run --project "Tic-Tac-Toe Game.csproj"
   ```

The first run builds and starts the game. The images are copied automatically to the build output folder. No third-party NuGet packages are required.

You can also open `Tic-Tac-Toe Game.slnx` or `Tic-Tac-Toe Game.csproj` in a recent version of Visual Studio with Windows desktop development support, then build and run.

## Build a standalone Windows app

To publish a self-contained single-file executable for 64-bit Windows:

```powershell
dotnet publish "Tic-Tac-Toe Game.csproj" -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

The executable is written under `bin/Release/net10.0-windows/win-x64/publish/`. The image assets are copied alongside the executable. Self-contained publish includes the .NET runtime, so the recipient does not need to install .NET separately.

## Project files

- `Tic-Tac-Toe Game.slnx` — solution file.
- `Tic-Tac-Toe Game.csproj` — Windows Forms project targeting .NET 10.
- `Program.cs` — application entry point.
- `Form1.cs`, `Form1.Designer.cs`, `Form1.resx` — game window and UI.
- `Resources/X.png`, `Resources/O.png`, `Resources/question-mark-96.png` — game marks shown on the board.

## Gameplay

Player 1 uses X and Player 2 uses O. Players take turns selecting cells. The first to align three marks horizontally, vertically, or diagonally wins; a full board without a winner is a draw. Use **Restart Game** to play again.

## Author

Albaraa Gharaibeh — [@Albara2005](https://github.com/Albara2005)
