namespace Robotack.Engine;

/// <summary>
/// Generates level layouts: robot spawn positions and (future) obstacle placement.
/// </summary>
public class LevelGenerator
{
    private readonly Random _rng;

    public LevelGenerator(Random? rng = null)
    {
        _rng = rng ?? Random.Shared;
    }

    /// <summary>
    /// Generates random robot positions for a level, ensuring minimum distance from the player
    /// and no overlap with obstacles, junk piles, or other robots.
    /// </summary>
    public List<Position> GenerateRobotPositions(Board board, Position playerPos, int count, int minDistance)
    {
        var positions = new List<Position>(count);
        var occupied = new HashSet<Position> { playerPos };
        int maxAttempts = count * 100;
        int attempts = 0;

        while (positions.Count < count && attempts < maxAttempts)
        {
            attempts++;
            var candidate = new Position(_rng.Next(board.Width), _rng.Next(board.Height));

            if (occupied.Contains(candidate))
                continue;

            if (!board.IsEmpty(candidate))
                continue;

            if (candidate.ChebyshevDistance(playerPos) < minDistance)
                continue;

            positions.Add(candidate);
            occupied.Add(candidate);
        }

        return positions;
    }
}
