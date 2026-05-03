namespace Robotack.Engine;

/// <summary>
/// Tunable game parameters that control difficulty and fun-factor.
/// </summary>
public record LevelConfig
{
    /// <summary>Board width in cells.</summary>
    public int BoardWidth { get; init; } = 80;

    /// <summary>Board height in cells.</summary>
    public int BoardHeight { get; init; } = 40;

    /// <summary>Number of robots on level 1.</summary>
    public int InitialRobotCount { get; init; } = 10;

    /// <summary>Additional robots added per level.</summary>
    public int RobotsPerLevel { get; init; } = 5;

    /// <summary>Minimum Chebyshev distance from player for robot spawns.</summary>
    public int MinSpawnDistance { get; init; } = 3;

    /// <summary>Number of teleports available per level.</summary>
    public int TeleportsPerLevel { get; init; } = 3;

    /// <summary>Number of shots available per level.</summary>
    public int ShotsPerLevel { get; init; } = 1;

    /// <summary>Number of lives the player starts with.</summary>
    public int StartingLives { get; init; } = 3;

    /// <summary>Display name for the difficulty preset.</summary>
    public string DifficultyName { get; init; } = "Normal";

    /// <summary>
    /// Computes the number of robots for a given level number.
    /// </summary>
    public int RobotCountForLevel(int level) =>
        InitialRobotCount + (level - 1) * RobotsPerLevel;

    /// <summary>Default (Normal) configuration.</summary>
    public static LevelConfig Default { get; } = new();

    /// <summary>Easy: 5 shots per level.</summary>
    public static LevelConfig Easy { get; } = new() { ShotsPerLevel = 5, DifficultyName = "Easy" };

    /// <summary>Normal: 1 shot per level.</summary>
    public static LevelConfig Normal { get; } = Default;

    /// <summary>Hard: no shots.</summary>
    public static LevelConfig Hard { get; } = new() { ShotsPerLevel = 0, DifficultyName = "Hard" };
}
