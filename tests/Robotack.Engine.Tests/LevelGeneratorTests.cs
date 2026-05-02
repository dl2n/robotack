using Robotack.Engine;

namespace Robotack.Engine.Tests;

public class LevelGeneratorTests
{
    [Fact]
    public void GenerateRobotPositions_ReturnsCorrectCount()
    {
        var board = new Board(40, 40);
        var gen = new LevelGenerator(new Random(42));
        var positions = gen.GenerateRobotPositions(board, board.Center, 20, 3);
        Assert.Equal(20, positions.Count);
    }

    [Fact]
    public void GenerateRobotPositions_AllWithinBounds()
    {
        var board = new Board(40, 40);
        var gen = new LevelGenerator(new Random(42));
        var positions = gen.GenerateRobotPositions(board, board.Center, 20, 3);

        foreach (var pos in positions)
        {
            Assert.True(board.InBounds(pos), $"Position {pos} is out of bounds");
        }
    }

    [Fact]
    public void GenerateRobotPositions_AllRespectMinDistance()
    {
        var board = new Board(40, 40);
        var gen = new LevelGenerator(new Random(42));
        var player = board.Center;
        var positions = gen.GenerateRobotPositions(board, player, 20, 5);

        foreach (var pos in positions)
        {
            Assert.True(pos.ChebyshevDistance(player) >= 5,
                $"Robot at {pos} is {pos.ChebyshevDistance(player)} cells from player, expected >= 5");
        }
    }

    [Fact]
    public void GenerateRobotPositions_NoDuplicates()
    {
        var board = new Board(40, 40);
        var gen = new LevelGenerator(new Random(42));
        var positions = gen.GenerateRobotPositions(board, board.Center, 30, 3);
        Assert.Equal(positions.Count, positions.Distinct().Count());
    }

    [Fact]
    public void GenerateRobotPositions_AvoidsObstacles()
    {
        var board = new Board(20, 20);
        // Fill a ring of obstacles
        for (int x = 5; x <= 15; x++)
        {
            board.PlaceObstacle(new Position(x, 5));
            board.PlaceObstacle(new Position(x, 15));
        }

        var gen = new LevelGenerator(new Random(42));
        var positions = gen.GenerateRobotPositions(board, board.Center, 10, 3);

        foreach (var pos in positions)
        {
            Assert.True(board.IsEmpty(pos), $"Robot placed on non-empty cell at {pos}");
        }
    }

    [Fact]
    public void GenerateRobotPositions_DoesNotPlaceOnPlayer()
    {
        var board = new Board(40, 40);
        var gen = new LevelGenerator(new Random(42));
        var player = board.Center;
        var positions = gen.GenerateRobotPositions(board, player, 50, 0); // min distance 0

        Assert.DoesNotContain(player, positions);
    }
}
