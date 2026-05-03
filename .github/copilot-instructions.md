# Copilot Instructions for Robotack

## Build, Test, and Run

```powershell
# Build the engine and tests (the App requires VS MSBuild due to PRI task issues with dotnet build)
dotnet build src/Robotack.Engine
dotnet build tests/Robotack.Engine.Tests

# Run all tests
dotnet test

# Run a single test by name
dotnet test --filter "FullyQualifiedName~GameStateTests.TryPlayerMove_BlockedByObstacle_ReturnsFalse"

# Run all tests in one class
dotnet test --filter "FullyQualifiedName~ShootTests"

# Build the WinUI app (stop it first — the running app locks the Engine DLL)
# Get-Process Robotack.App -ErrorAction SilentlyContinue | Stop-Process
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" Robotack.slnx

# Run the game
dotnet run --project src/Robotack.App
```

## Architecture

Robotack is a WinUI 3 implementation of the classic terminal "Robots" game, split into two layers:

- **Robotack.Engine** — Pure game logic with zero UI dependencies. Contains the board model, movement/collision rules, scoring, and level progression. This is the primary target for unit testing and new game features.
- **Robotack.App** — WinUI 3 frontend that consumes the engine. Renders the board on a Canvas with procedural drawing, handles keyboard input (vim-style keybindings), and manages game phases (difficulty selection → playing → game over).

**Game loop flow:** Player action → `GameState` method (move/shoot/teleport) → `GameRules.ResolveTurn()` static collision resolution → `GameState` applies effects (scoring, junk, respawn) → `MainWindow.Render()` draws the updated state.

**Key types and relationships:**
- `Position` (readonly record struct) — immutable grid coordinate, used everywhere
- `Board` — mutable 2D grid of `CellType` enum (Empty, Obstacle, Junk); owns spatial queries like `InBounds()`, `IsEmpty()`, `BlocksPlayer()`
- `GameState` — primary orchestrator; owns the Board, player position, robot positions, score, lives, and level config. Entry point for all player actions
- `GameRules` — static class with pure functions for collision detection and robot movement resolution
- `LevelConfig` — immutable record with static factory properties (`Default`, `Easy`, `Normal`, `Hard`) for difficulty presets
- `LevelGenerator` — spawns robots and obstacles for each level using injected `Random`

## WinUI 3 Pitfalls

- **Building requires stopping the app first.** The running app locks `Robotack.Engine.dll`, causing MSBuild to fail with MSB3027. Always `Stop-Process` the app before building.
- **VirtualKey casts:** Named constants like `VirtualKey.Number190` don't exist. Use hex casts: period = `(VirtualKey)0xBE`, backslash = `(VirtualKey)0xDC`.
- **Color namespace:** `Color` and `Colors` are in `Windows.UI`, not `Microsoft.UI`.
- **Shift key detection:** Use `Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Shift)` and check `.HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down)`.
- **Null-guard game state in UI handlers:** The app has phases where `_game` is null (e.g., difficulty selection before any game starts). Any event handler triggered by the framework (like `SizeChanged`) that accesses `_game` must check for null first.

## Keybinding Architecture

All directional keys flow through `MapKeyToDirection()` which returns a `Direction?` (including `Direction.Stay` for the `.` key). Any new input guard or feature branch in `OnKeyDown` must preserve the full movement set — in particular, `Direction.Stay` must still reach `TryPlayerMove`. When adding conditional paths (e.g., Shift+key for shooting), only exclude `Stay` from the new path, never from the shared flow.

## Conventions

**C# style:**
- .NET 10 with nullable annotations and implicit usings enabled across all projects
- Records and readonly record structs for immutable value types (`Position`, `LevelConfig`, `TurnResult`, `ShotResult`)
- Static classes for pure logic (`GameRules`, `DirectionExtensions`)
- Expression-bodied members for simple getters; switch expressions for direction mapping
- Private fields use underscore prefix (`_cells`, `_rng`, `_robots`)
- Boolean methods/properties read as predicates: `InBounds()`, `IsEmpty()`, `BlocksPlayer()`, `IsGameOver`
- Try-pattern for fallible operations: `TryPlayerMove()`, `TryShoot()`
- XML doc comments (`/// <summary>`) on public API

**Testing (xUnit):**
- Test naming: `MethodName_Condition_Expected` (e.g., `InBounds_ValidPosition_ReturnsTrue`)
- Deterministic randomness via seeded `Random(42)` — never use unseeded Random in tests
- Helper factory methods like `CreateTestGame()` to reduce boilerplate
- No mocking — engine types are pure enough to test directly
- Minimal setup: use small boards (10×10 or 20×20), zero robots when testing movement only, place obstacles manually
- Global `<Using Include="Xunit" />` in the test csproj — no need for `using Xunit;` in test files
