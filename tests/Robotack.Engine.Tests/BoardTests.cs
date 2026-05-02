using Robotack.Engine;

namespace Robotack.Engine.Tests;

public class BoardTests
{
    [Fact]
    public void InBounds_ValidPosition_ReturnsTrue()
    {
        var board = new Board(10, 10);
        Assert.True(board.InBounds(new Position(0, 0)));
        Assert.True(board.InBounds(new Position(9, 9)));
        Assert.True(board.InBounds(new Position(5, 5)));
    }

    [Fact]
    public void InBounds_OutOfBounds_ReturnsFalse()
    {
        var board = new Board(10, 10);
        Assert.False(board.InBounds(new Position(-1, 0)));
        Assert.False(board.InBounds(new Position(0, -1)));
        Assert.False(board.InBounds(new Position(10, 0)));
        Assert.False(board.InBounds(new Position(0, 10)));
    }

    [Fact]
    public void IsEmpty_EmptyCell_ReturnsTrue()
    {
        var board = new Board(10, 10);
        Assert.True(board.IsEmpty(new Position(5, 5)));
    }

    [Fact]
    public void IsEmpty_ObstacleCell_ReturnsFalse()
    {
        var board = new Board(10, 10);
        var pos = new Position(5, 5);
        board.PlaceObstacle(pos);
        Assert.False(board.IsEmpty(pos));
    }

    [Fact]
    public void IsEmpty_JunkPile_ReturnsFalse()
    {
        var board = new Board(10, 10);
        var pos = new Position(3, 3);
        board.PlaceJunkPile(pos);
        Assert.False(board.IsEmpty(pos));
    }

    [Fact]
    public void BlocksPlayer_EmptyCell_ReturnsFalse()
    {
        var board = new Board(10, 10);
        Assert.False(board.BlocksPlayer(new Position(5, 5)));
    }

    [Fact]
    public void BlocksPlayer_Obstacle_ReturnsTrue()
    {
        var board = new Board(10, 10);
        var pos = new Position(5, 5);
        board.PlaceObstacle(pos);
        Assert.True(board.BlocksPlayer(pos));
    }

    [Fact]
    public void BlocksPlayer_JunkPile_ReturnsTrue()
    {
        var board = new Board(10, 10);
        var pos = new Position(5, 5);
        board.PlaceJunkPile(pos);
        Assert.True(board.BlocksPlayer(pos));
    }

    [Fact]
    public void BlocksPlayer_OutOfBounds_ReturnsTrue()
    {
        var board = new Board(10, 10);
        Assert.True(board.BlocksPlayer(new Position(-1, 0)));
        Assert.True(board.BlocksPlayer(new Position(10, 5)));
    }

    [Fact]
    public void Center_ReturnsMiddlePosition()
    {
        var board = new Board(80, 40);
        Assert.Equal(new Position(40, 20), board.Center);
    }

    [Fact]
    public void Clear_RemovesAllContent()
    {
        var board = new Board(10, 10);
        board.PlaceObstacle(new Position(1, 1));
        board.PlaceJunkPile(new Position(2, 2));
        board.Clear();
        Assert.True(board.IsEmpty(new Position(1, 1)));
        Assert.True(board.IsEmpty(new Position(2, 2)));
    }
}
