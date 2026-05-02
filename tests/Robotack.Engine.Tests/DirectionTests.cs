using Robotack.Engine;

namespace Robotack.Engine.Tests;

public class DirectionTests
{
    [Theory]
    [InlineData(Direction.Stay, 0, 0)]
    [InlineData(Direction.North, 0, -1)]
    [InlineData(Direction.South, 0, 1)]
    [InlineData(Direction.East, 1, 0)]
    [InlineData(Direction.West, -1, 0)]
    [InlineData(Direction.NorthEast, 1, -1)]
    [InlineData(Direction.NorthWest, -1, -1)]
    [InlineData(Direction.SouthEast, 1, 1)]
    [InlineData(Direction.SouthWest, -1, 1)]
    public void Delta_ReturnsCorrectOffset(Direction dir, int expectedX, int expectedY)
    {
        var delta = dir.Delta();
        Assert.Equal(new Position(expectedX, expectedY), delta);
    }

    [Theory]
    [InlineData(5, 5, 5, 3, Direction.North)]     // Target above
    [InlineData(5, 5, 5, 7, Direction.South)]     // Target below
    [InlineData(5, 5, 8, 5, Direction.East)]      // Target right
    [InlineData(5, 5, 2, 5, Direction.West)]      // Target left
    [InlineData(5, 5, 7, 3, Direction.NorthEast)] // Target up-right
    [InlineData(5, 5, 3, 3, Direction.NorthWest)] // Target up-left
    [InlineData(5, 5, 7, 7, Direction.SouthEast)] // Target down-right
    [InlineData(5, 5, 3, 7, Direction.SouthWest)] // Target down-left
    [InlineData(5, 5, 5, 5, Direction.Stay)]      // Same position
    public void DirectionToward_ComputesCorrectDirection(
        int fromX, int fromY, int toX, int toY, Direction expected)
    {
        var from = new Position(fromX, fromY);
        var to = new Position(toX, toY);
        Assert.Equal(expected, DirectionExtensions.DirectionToward(from, to));
    }

    [Fact]
    public void DirectionToward_DiagonalWhenBothAxesDiffer()
    {
        // Robot at (0,0), player at (3,1) — both axes differ, should move diagonally
        var dir = DirectionExtensions.DirectionToward(new Position(0, 0), new Position(3, 1));
        Assert.Equal(Direction.SouthEast, dir);
    }
}
