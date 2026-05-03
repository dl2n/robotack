namespace Robotack.Engine;

/// <summary>
/// Orchestrates the full game state: board, player, robots, scoring, levels.
/// </summary>
public class GameState
{
    private readonly LevelConfig _config;
    private readonly LevelGenerator _levelGen;
    private readonly Random _rng;

    private List<Position> _robots = [];

    public Board Board { get; }
    public Position PlayerPosition { get; private set; }
    public IReadOnlyList<Position> RobotPositions => _robots;
    public int RobotCount => _robots.Count;
    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int Level { get; private set; }
    public int TeleportsRemaining { get; private set; }
    public int ShotsRemaining { get; private set; }
    public bool IsGameOver => Lives <= 0;
    public bool IsLevelComplete => _robots.Count == 0;

    public GameState(LevelConfig? config = null, Random? rng = null)
    {
        _config = config ?? LevelConfig.Default;
        _rng = rng ?? Random.Shared;
        _levelGen = new LevelGenerator(_rng);
        Board = new Board(_config.BoardWidth, _config.BoardHeight);
        Lives = _config.StartingLives;
    }

    /// <summary>
    /// Initializes a new level with the given level number.
    /// </summary>
    public void StartLevel(int level)
    {
        Level = level;
        Board.Clear();
        PlayerPosition = Board.Center;
        TeleportsRemaining = _config.TeleportsPerLevel;
        ShotsRemaining = _config.ShotsPerLevel;

        int robotCount = _config.RobotCountForLevel(level);
        _robots = _levelGen.GenerateRobotPositions(Board, PlayerPosition, robotCount, _config.MinSpawnDistance);
    }

    /// <summary>
    /// Attempts to move the player in the given direction. Returns true if the move was executed.
    /// </summary>
    public bool TryPlayerMove(Direction direction)
    {
        if (IsGameOver)
            return false;

        var newPos = PlayerPosition + direction.Delta();

        // Stay in place is always valid
        if (direction != Direction.Stay && Board.BlocksPlayer(newPos))
            return false;

        if (direction != Direction.Stay)
            PlayerPosition = newPos;

        // Execute robot turn
        ExecuteRobotTurn();
        return true;
    }

    /// <summary>
    /// Teleports the player to a random empty cell.
    /// </summary>
    public bool Teleport()
    {
        if (IsGameOver || TeleportsRemaining <= 0)
            return false;

        var emptyPositions = FindEmptyPositions();
        if (emptyPositions.Count == 0)
            return false;

        TeleportsRemaining--;

        PlayerPosition = emptyPositions[_rng.Next(emptyPositions.Count)];

        // >>
        // Robots still move after teleport
        ExecuteRobotTurn();
        return true;
    }

    /// <summary>
    /// Fires a shot in the given direction. Returns the shot result with the path
    /// for animation, or null if the shot couldn't be fired.
    /// </summary>
    public ShotResult? TryShoot(Direction direction)
    {
        if (IsGameOver || ShotsRemaining <= 0 || direction == Direction.Stay)
            return null;

        ShotsRemaining--;

        var delta = direction.Delta();
        var path = new List<Position>();
        var current = PlayerPosition;

        Position? hitPos = null;
        bool hitRobot = false;

        var robotSet = new HashSet<Position>(_robots);

        while (true)
        {
            current = current + delta;

            if (!Board.InBounds(current))
                break;

            path.Add(current);

            // Check for robot hit
            if (robotSet.Contains(current))
            {
                hitPos = current;
                hitRobot = true;
                break;
            }

            // Check for obstacle or junk pile hit
            if (Board[current] != CellType.Empty)
            {
                hitPos = current;
                break;
            }
        }

        // Apply shot effect
        if (hitRobot && hitPos is not null)
        {
            _robots.Remove(hitPos.Value);
            Board.PlaceJunkPile(hitPos.Value);
            Score++;
        }

        // Shooting consumes the turn — robots move
        ExecuteRobotTurn();

        return new ShotResult(path, hitPos, hitRobot);
    }

    private void ExecuteRobotTurn()
    {
        var result = GameRules.ResolveTurn(Board, PlayerPosition, _robots);
        _robots = result.SurvivingRobots;

        if (result.PlayerHit)
        {
            // Player dies — no points scored this turn
            Lives--;
            if (!IsGameOver)
            {
                StartLevel(Level);
            }
        }
        else
        {
            Score += result.DestroyedCount;
        }
    }

    private List<Position> FindEmptyPositions()
    {
        var robotSet = new HashSet<Position>(_robots);
        var empty = new List<Position>();

        for (int x = 0; x < Board.Width; x++)
        {
            for (int y = 0; y < Board.Height; y++)
            {
                var pos = new Position(x, y);
                if (Board.IsEmpty(pos) && !robotSet.Contains(pos) && pos != PlayerPosition
                    && !HasAdjacentRobot(pos, robotSet))
                    empty.Add(pos);
            }
        }

        // Fall back to any empty cell if no safe positions exist
        if (empty.Count == 0)
        {
            for (int x = 0; x < Board.Width; x++)
            {
                for (int y = 0; y < Board.Height; y++)
                {
                    var pos = new Position(x, y);
                    if (Board.IsEmpty(pos) && !robotSet.Contains(pos) && pos != PlayerPosition)
                        empty.Add(pos);
                }
            }
        }

        return empty;
    }

    private static bool HasAdjacentRobot(Position pos, HashSet<Position> robots)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                if (robots.Contains(new Position(pos.X + dx, pos.Y + dy)))
                    return true;
            }
        }
        return false;
    }
}

/// <summary>
/// Result of firing a shot, including the path for animation.
/// </summary>
public record ShotResult(
    List<Position> Path,
    Position? HitPosition,
    bool HitRobot);
