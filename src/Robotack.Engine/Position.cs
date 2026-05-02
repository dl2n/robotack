namespace Robotack.Engine;

/// <summary>
/// Represents a position on the game board grid.
/// </summary>
public readonly record struct Position(int X, int Y)
{
    public static Position operator +(Position a, Position b) => new(a.X + b.X, a.Y + b.Y);
    public static Position operator -(Position a, Position b) => new(a.X - b.X, a.Y - b.Y);

    /// <summary>
    /// Chebyshev distance (max of absolute axis differences) — the number of
    /// diagonal-allowed steps needed to reach the other position.
    /// </summary>
    public int ChebyshevDistance(Position other) =>
        Math.Max(Math.Abs(X - other.X), Math.Abs(Y - other.Y));

    /// <summary>
    /// Manhattan distance (sum of absolute axis differences).
    /// </summary>
    public int ManhattanDistance(Position other) =>
        Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
}
