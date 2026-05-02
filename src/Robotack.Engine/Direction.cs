namespace Robotack.Engine;

/// <summary>
/// Movement directions including all 8 compass directions and staying in place.
/// </summary>
public enum Direction
{
    Stay,
    North,
    NorthEast,
    East,
    SouthEast,
    South,
    SouthWest,
    West,
    NorthWest,
}

public static class DirectionExtensions
{
    private static readonly Position[] Deltas =
    [
        new(0, 0),   // Stay
        new(0, -1),  // North
        new(1, -1),  // NorthEast
        new(1, 0),   // East
        new(1, 1),   // SouthEast
        new(0, 1),   // South
        new(-1, 1),  // SouthWest
        new(-1, 0),  // West
        new(-1, -1), // NorthWest
    ];

    /// <summary>
    /// Returns the (dx, dy) delta for this direction.
    /// </summary>
    public static Position Delta(this Direction dir) => Deltas[(int)dir];

    /// <summary>
    /// Computes the direction a robot should step to move toward the target.
    /// Each axis moves by at most 1 cell, choosing the sign that reduces distance.
    /// </summary>
    public static Direction DirectionToward(Position from, Position to)
    {
        int dx = Math.Sign(to.X - from.X);
        int dy = Math.Sign(to.Y - from.Y);

        return (dx, dy) switch
        {
            (0, 0) => Direction.Stay,
            (0, -1) => Direction.North,
            (1, -1) => Direction.NorthEast,
            (1, 0) => Direction.East,
            (1, 1) => Direction.SouthEast,
            (0, 1) => Direction.South,
            (-1, 1) => Direction.SouthWest,
            (-1, 0) => Direction.West,
            (-1, -1) => Direction.NorthWest,
            _ => Direction.Stay,
        };
    }
}
