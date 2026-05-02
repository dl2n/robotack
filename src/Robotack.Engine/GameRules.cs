namespace Robotack.Engine;

/// <summary>
/// Handles collision resolution after robots move.
/// </summary>
public static class GameRules
{
    /// <summary>
    /// Computes the next position for a robot moving toward the player.
    /// </summary>
    public static Position ComputeRobotMove(Position robotPos, Position playerPos)
    {
        var dir = DirectionExtensions.DirectionToward(robotPos, playerPos);
        return robotPos + dir.Delta();
    }

    /// <summary>
    /// Resolves a full turn: moves all robots, detects collisions, creates junk piles,
    /// and returns the result of the turn.
    /// </summary>
    public static TurnResult ResolveTurn(Board board, Position playerPos, List<Position> robots)
    {
        // Move all robots one step toward the player
        var newPositions = new List<Position>(robots.Count);
        foreach (var robot in robots)
        {
            newPositions.Add(ComputeRobotMove(robot, playerPos));
        }

        return ResolveCollisions(board, playerPos, newPositions);
    }

    /// <summary>
    /// Resolves collisions after robots have moved to their new positions.
    /// </summary>
    public static TurnResult ResolveCollisions(Board board, Position playerPos, List<Position> robotPositions)
    {
        int destroyedCount = 0;
        bool playerHit = false;

        // Group robots by position to find collisions
        var positionGroups = new Dictionary<Position, int>();
        foreach (var pos in robotPositions)
        {
            positionGroups.TryGetValue(pos, out int count);
            positionGroups[pos] = count + 1;
        }

        var survivingRobots = new List<Position>();

        foreach (var (pos, count) in positionGroups)
        {
            // Check if robot(s) hit the player
            if (pos == playerPos)
            {
                playerHit = true;
                destroyedCount += count;
                continue;
            }

            // Check if robot(s) hit an obstacle or junk pile
            var cellType = board.InBounds(pos) ? board[pos] : CellType.Empty;
            if (cellType == CellType.Obstacle || cellType == CellType.JunkPile)
            {
                destroyedCount += count;
                continue;
            }

            // Multiple robots on same cell — all destroyed, leave junk pile
            if (count > 1)
            {
                destroyedCount += count;
                board.PlaceJunkPile(pos);
                continue;
            }

            // Single robot, no collision — survives
            survivingRobots.Add(pos);
        }

        return new TurnResult(survivingRobots, destroyedCount, playerHit);
    }
}

/// <summary>
/// Result of resolving a single turn.
/// </summary>
public record TurnResult(
    List<Position> SurvivingRobots,
    int DestroyedCount,
    bool PlayerHit);
