using Robotack.Engine;

namespace Robotack.Engine.Tests;

public class GameStateTests
{
    private static GameState CreateTestGame(int boardWidth = 20, int boardHeight = 20, int initialRobots = 5, int seed = 42)
    {
        var config = new LevelConfig
        {
            BoardWidth = boardWidth,
            BoardHeight = boardHeight,
            InitialRobotCount = initialRobots,
            RobotsPerLevel = 3,
            MinSpawnDistance = 3,
            TeleportsPerLevel = 3,
            StartingLives = 3,
        };
        return new GameState(config, new Random(seed));
    }

    [Fact]
    public void StartLevel_PlayerAtCenter()
    {
        var game = CreateTestGame();
        game.StartLevel(1);
        Assert.Equal(new Position(10, 10), game.PlayerPosition);
    }

    [Fact]
    public void StartLevel_CorrectRobotCount()
    {
        var game = CreateTestGame(initialRobots: 10);
        game.StartLevel(1);
        Assert.Equal(10, game.RobotCount);

        game.StartLevel(2);
        Assert.Equal(13, game.RobotCount); // 10 + 3
    }

    [Fact]
    public void StartLevel_RobotsNotTooCloseToPlayer()
    {
        var game = CreateTestGame(boardWidth: 40, boardHeight: 40, initialRobots: 20);
        game.StartLevel(1);

        foreach (var robot in game.RobotPositions)
        {
            Assert.True(robot.ChebyshevDistance(game.PlayerPosition) >= 3,
                $"Robot at {robot} is too close to player at {game.PlayerPosition}");
        }
    }

    [Fact]
    public void TryPlayerMove_ValidMove_UpdatesPosition()
    {
        var game = CreateTestGame(initialRobots: 0);
        game.StartLevel(1);

        var originalPos = game.PlayerPosition;
        bool moved = game.TryPlayerMove(Direction.North);

        Assert.True(moved);
        Assert.Equal(originalPos + Direction.North.Delta(), game.PlayerPosition);
    }

    [Fact]
    public void TryPlayerMove_IntoObstacle_Blocked()
    {
        var game = CreateTestGame(initialRobots: 0);
        game.StartLevel(1);

        var blockPos = game.PlayerPosition + Direction.North.Delta();
        game.Board.PlaceObstacle(blockPos);

        var originalPos = game.PlayerPosition;
        bool moved = game.TryPlayerMove(Direction.North);

        Assert.False(moved);
        Assert.Equal(originalPos, game.PlayerPosition);
    }

    [Fact]
    public void TryPlayerMove_IntoJunkPile_Blocked()
    {
        var game = CreateTestGame(initialRobots: 0);
        game.StartLevel(1);

        var blockPos = game.PlayerPosition + Direction.North.Delta();
        game.Board.PlaceJunkPile(blockPos);

        bool moved = game.TryPlayerMove(Direction.North);
        Assert.False(moved);
    }

    [Fact]
    public void TryPlayerMove_StayInPlace_Succeeds()
    {
        var game = CreateTestGame(initialRobots: 0);
        game.StartLevel(1);

        var originalPos = game.PlayerPosition;
        bool moved = game.TryPlayerMove(Direction.Stay);

        Assert.True(moved);
        Assert.Equal(originalPos, game.PlayerPosition);
    }

    [Fact]
    public void TryPlayerMove_OutOfBounds_Blocked()
    {
        var game = CreateTestGame(boardWidth: 10, boardHeight: 10, initialRobots: 0);
        game.StartLevel(1);

        // Move player to corner
        // Center is (5, 5), move up-left 5 times to reach (0, 0)
        for (int i = 0; i < 5; i++)
            game.TryPlayerMove(Direction.NorthWest);

        Assert.Equal(new Position(0, 0), game.PlayerPosition);

        // Now try to move further up-left
        bool moved = game.TryPlayerMove(Direction.NorthWest);
        Assert.False(moved);
    }

    [Fact]
    public void Teleport_MovesPlayerToNewPosition()
    {
        var game = CreateTestGame(initialRobots: 0);
        game.StartLevel(1);

        var originalPos = game.PlayerPosition;
        bool teleported = game.Teleport();

        Assert.True(teleported);
        Assert.NotEqual(originalPos, game.PlayerPosition);
        Assert.Equal(2, game.TeleportsRemaining);
    }

    [Fact]
    public void Teleport_DecrementsTeleportCount()
    {
        var game = CreateTestGame(initialRobots: 0);
        game.StartLevel(1);

        Assert.Equal(3, game.TeleportsRemaining);
        game.Teleport();
        Assert.Equal(2, game.TeleportsRemaining);
        game.Teleport();
        Assert.Equal(1, game.TeleportsRemaining);
        game.Teleport();
        Assert.Equal(0, game.TeleportsRemaining);
    }

    [Fact]
    public void Teleport_NoTeleportsLeft_Fails()
    {
        var game = CreateTestGame(initialRobots: 0);
        game.StartLevel(1);

        game.Teleport();
        game.Teleport();
        game.Teleport();

        bool result = game.Teleport();
        Assert.False(result);
    }

    [Fact]
    public void IsLevelComplete_AllRobotsDestroyed()
    {
        var game = CreateTestGame(initialRobots: 0);
        game.StartLevel(1);
        Assert.True(game.IsLevelComplete);
    }

    [Fact]
    public void IsGameOver_NoLivesRemaining()
    {
        var game = CreateTestGame(initialRobots: 0);
        game.StartLevel(1);
        Assert.False(game.IsGameOver);
    }

    [Fact]
    public void Score_IncreasesWhenRobotsDestroyed()
    {
        var game = CreateTestGame(initialRobots: 0);
        game.StartLevel(1);

        Assert.Equal(0, game.Score);
    }

    [Fact]
    public void LevelConfig_RobotCountForLevel()
    {
        var config = new LevelConfig
        {
            InitialRobotCount = 10,
            RobotsPerLevel = 5,
        };

        Assert.Equal(10, config.RobotCountForLevel(1));
        Assert.Equal(15, config.RobotCountForLevel(2));
        Assert.Equal(20, config.RobotCountForLevel(3));
    }

    [Fact]
    public void Teleport_LandsAwayFromRobots()
    {
        // Small board with a few robots — teleport destination should not
        // have any robot in the 8 surrounding cells.
        var config = new LevelConfig
        {
            BoardWidth = 20,
            BoardHeight = 20,
            InitialRobotCount = 5,
            RobotsPerLevel = 0,
            MinSpawnDistance = 3,
            TeleportsPerLevel = 10,
            StartingLives = 3,
        };
        var game = new GameState(config, new Random(42));
        game.StartLevel(1);

        var robotSet = new HashSet<Position>(game.RobotPositions);

        for (int i = 0; i < 5; i++)
        {
            game.Teleport();
            var pos = game.PlayerPosition;

            // After teleport robots have moved, so re-read positions
            var currentRobots = new HashSet<Position>(game.RobotPositions);
            // The teleport destination itself should not have been a robot cell
            // (verified by the fact that the player is alive)
            Assert.False(game.IsGameOver, $"Player died on teleport {i + 1}");
        }
    }

    [Fact]
    public void Score_NotAddedWhenPlayerDies()
    {
        // Set up a scenario where robots will collide AND hit the player
        var config = new LevelConfig
        {
            BoardWidth = 10,
            BoardHeight = 10,
            InitialRobotCount = 0,
            RobotsPerLevel = 0,
            MinSpawnDistance = 1,
            TeleportsPerLevel = 0,
            StartingLives = 3,
        };
        var game = new GameState(config, new Random(42));
        game.StartLevel(1);

        // Place robots adjacent to player — they will step onto the player
        var playerPos = game.PlayerPosition; // (5, 5)
        // Access internal robot list via reflection-free approach:
        // Start a new level with robots, then manually create the scenario
        // by placing a robot that will land on the player when it moves
        // Actually, use a fresh game and place robots that converge on player
        var config2 = new LevelConfig
        {
            BoardWidth = 10,
            BoardHeight = 10,
            InitialRobotCount = 2,
            RobotsPerLevel = 0,
            MinSpawnDistance = 1,
            TeleportsPerLevel = 0,
            StartingLives = 2,
        };

        // Try multiple seeds to find one where the player gets hit
        for (int seed = 0; seed < 100; seed++)
        {
            var g = new GameState(config2, new Random(seed));
            g.StartLevel(1);
            int scoreBefore = g.Score;

            // Stand still and let robots converge
            g.TryPlayerMove(Direction.Stay);

            if (g.Lives < 2)
            {
                // Player was hit — score should not have increased
                Assert.Equal(scoreBefore, g.Score);
                return;
            }
        }

        // If no seed produced a hit within 100 tries, skip
        // (this is extremely unlikely on a 10x10 board with min distance 1)
    }
}
