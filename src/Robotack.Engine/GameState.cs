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

        TeleportsRemaining--;

        var emptyPositions = FindEmptyPositions();
        if (emptyPositions.Count == 0)
            return false;

        PlayerPosition = emptyPositions[_rng.Next(emptyPositions.Count)];

        // Robots still move after teleport
        ExecuteRobotTurn();
        return true;
    }

    private void ExecuteRobotTurn()
    {
        var result = GameRules.ResolveTurn(Board, PlayerPosition, _robots);
        _robots = result.SurvivingRobots;
        Score += result.DestroyedCount;

        if (result.PlayerHit)
        {
            Lives--;
            if (!IsGameOver)
            {
                // Respawn on the current level
                StartLevel(Level);
            }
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
                if (Board.IsEmpty(pos) && !robotSet.Contains(pos) && pos != PlayerPosition)
                    empty.Add(pos);
            }
        }

        return empty;
    }
}
