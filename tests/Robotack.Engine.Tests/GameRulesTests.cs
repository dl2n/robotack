using Robotack.Engine;

namespace Robotack.Engine.Tests;

public class GameRulesTests
{
    [Fact]
    public void ComputeRobotMove_MovesTowardPlayer()
    {
        var robot = new Position(0, 0);
        var player = new Position(5, 5);
        var newPos = GameRules.ComputeRobotMove(robot, player);
        Assert.Equal(new Position(1, 1), newPos);
    }

    [Fact]
    public void ComputeRobotMove_HorizontalOnly()
    {
        var robot = new Position(0, 5);
        var player = new Position(5, 5);
        var newPos = GameRules.ComputeRobotMove(robot, player);
        Assert.Equal(new Position(1, 5), newPos);
    }

    [Fact]
    public void ComputeRobotMove_AlreadyAtPlayer_Stays()
    {
        var pos = new Position(5, 5);
        var newPos = GameRules.ComputeRobotMove(pos, pos);
        Assert.Equal(pos, newPos);
    }

    [Fact]
    public void ResolveTurn_RobotsCollide_CreateJunkPile()
    {
        var board = new Board(20, 20);
        var player = new Position(10, 10);

        // Two robots equidistant on opposite sides — they'll meet
        var robots = new List<Position>
        {
            new(9, 9),  // will move to (10, 10) - hits player
            new(11, 11) // will move to (10, 10) - hits player
        };

        var result = GameRules.ResolveTurn(board, player, robots);
        Assert.True(result.PlayerHit);
        Assert.Equal(2, result.DestroyedCount);
    }

    [Fact]
    public void ResolveTurn_TwoRobotsMeetOnEmptyCell_JunkPile()
    {
        var board = new Board(20, 20);
        var player = new Position(10, 10);

        // Both robots will step to (8, 10) heading toward player at (10,10)
        // Robot A at (6, 10) → moves east to (7, 10)
        // Robot B at (8, 10) → moves east to (9, 10)
        // These won't collide. Let's pick positions that converge.

        // Robot A at (7, 9) → moves to (8, 10) 
        // Robot B at (7, 11) → moves to (8, 10)
        var robots = new List<Position>
        {
            new(7, 9),
            new(7, 11)
        };

        var result = GameRules.ResolveTurn(board, player, robots);
        Assert.False(result.PlayerHit);
        Assert.Equal(2, result.DestroyedCount);
        Assert.Empty(result.SurvivingRobots);
        Assert.Equal(CellType.JunkPile, board[new Position(8, 10)]);
    }

    [Fact]
    public void ResolveTurn_RobotHitsObstacle_Destroyed()
    {
        var board = new Board(20, 20);
        var player = new Position(10, 10);
        board.PlaceObstacle(new Position(9, 10));

        // Robot at (8, 10) moves east toward player, hits obstacle at (9, 10)
        var robots = new List<Position> { new(8, 10) };

        var result = GameRules.ResolveTurn(board, player, robots);
        Assert.False(result.PlayerHit);
        Assert.Equal(1, result.DestroyedCount);
        Assert.Empty(result.SurvivingRobots);
    }

    [Fact]
    public void ResolveTurn_RobotHitsJunkPile_Destroyed()
    {
        var board = new Board(20, 20);
        var player = new Position(10, 10);
        board.PlaceJunkPile(new Position(9, 10));

        var robots = new List<Position> { new(8, 10) };

        var result = GameRules.ResolveTurn(board, player, robots);
        Assert.False(result.PlayerHit);
        Assert.Equal(1, result.DestroyedCount);
        Assert.Empty(result.SurvivingRobots);
        // Junk pile should still be there
        Assert.Equal(CellType.JunkPile, board[new Position(9, 10)]);
    }

    [Fact]
    public void ResolveTurn_SingleRobotNoCollision_Survives()
    {
        var board = new Board(20, 20);
        var player = new Position(10, 10);
        var robots = new List<Position> { new(5, 5) };

        var result = GameRules.ResolveTurn(board, player, robots);
        Assert.False(result.PlayerHit);
        Assert.Equal(0, result.DestroyedCount);
        Assert.Single(result.SurvivingRobots);
        Assert.Equal(new Position(6, 6), result.SurvivingRobots[0]);
    }

    [Fact]
    public void ResolveTurn_RobotReachesPlayer_PlayerHit()
    {
        var board = new Board(20, 20);
        var player = new Position(10, 10);
        var robots = new List<Position> { new(9, 10) }; // Adjacent, will step onto player

        var result = GameRules.ResolveTurn(board, player, robots);
        Assert.True(result.PlayerHit);
        Assert.Equal(1, result.DestroyedCount);
    }

    [Fact]
    public void ResolveTurn_ThreeRobotsCollide_AllDestroyed()
    {
        var board = new Board(20, 20);
        var player = new Position(10, 10);

        // Three robots that all converge on the same cell
        // All at distance 1 from (8, 10), heading toward player at (10, 10)
        // (7, 9) → (8, 10)
        // (7, 10) → (8, 10)
        // (7, 11) → (8, 10)
        var robots = new List<Position>
        {
            new(7, 9),
            new(7, 10),
            new(7, 11),
        };

        var result = GameRules.ResolveTurn(board, player, robots);
        Assert.False(result.PlayerHit);
        Assert.Equal(3, result.DestroyedCount);
        Assert.Empty(result.SurvivingRobots);
        Assert.Equal(CellType.JunkPile, board[new Position(8, 10)]);
    }
}
