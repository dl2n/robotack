# Robotack

A modern WinUI 3 implementation of the classic terminal "Robots" game. Outsmart increasingly numerous robots on a grid-based board using strategic movement.

## Game Rules

- **You** (green) start at the center of an 80×40 grid
- **Robots** (red) blindly chase you one step per turn
- When robots collide with each other, obstacles, or junk piles — they're destroyed and you score points
- Destroyed robots leave **junk piles** (brown) that block your movement but destroy more robots
- **Obstacles** (gray) block movement and destroy robots
- You lose a life when a robot reaches you
- Clear all robots to advance to the next level

## Controls

| Key | Action |
|-----|--------|
| `h` | Move left |
| `l` | Move right |
| `k` | Move up |
| `j` | Move down |
| `y` | Move up-left |
| `u` | Move up-right |
| `b` | Move down-left |
| `n` | Move down-right |
| `.` | Stand still (wait) |
| `t` | Teleport (random location) |
| `r` | Restart (after game over) |

## Building

### Prerequisites
- .NET 10 SDK
- Visual Studio 2025 with Windows App SDK workload

### Build & Run
```bash
# Build everything
msbuild Robotack.sln

# Run the game
dotnet run --project src/Robotack.App

# Run tests
dotnet test
```

### Using Visual Studio MSBuild (if dotnet build has PRI task issues)
```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" Robotack.sln
```

## Project Structure

- `src/Robotack.Engine/` — Pure game logic (board, movement, collisions, scoring)
- `src/Robotack.App/` — WinUI 3 application (rendering, input)
- `tests/Robotack.Engine.Tests/` — xUnit tests for game engine

## License

MIT
