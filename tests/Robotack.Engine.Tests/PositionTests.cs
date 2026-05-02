using Robotack.Engine;

namespace Robotack.Engine.Tests;

public class PositionTests
{
    [Fact]
    public void Addition_CombinesCoordinates()
    {
        var a = new Position(3, 4);
        var b = new Position(1, -2);
        Assert.Equal(new Position(4, 2), a + b);
    }

    [Fact]
    public void Subtraction_ComputesDifference()
    {
        var a = new Position(5, 7);
        var b = new Position(2, 3);
        Assert.Equal(new Position(3, 4), a - b);
    }

    [Fact]
    public void ChebyshevDistance_ReturnsMaxAxisDifference()
    {
        var a = new Position(0, 0);
        var b = new Position(3, 5);
        Assert.Equal(5, a.ChebyshevDistance(b));
    }

    [Fact]
    public void ChebyshevDistance_DiagonalIsSameAsAxis()
    {
        var a = new Position(0, 0);
        var b = new Position(4, 4);
        Assert.Equal(4, a.ChebyshevDistance(b));
    }

    [Fact]
    public void ManhattanDistance_ReturnsSumOfAxisDifferences()
    {
        var a = new Position(1, 2);
        var b = new Position(4, 6);
        Assert.Equal(7, a.ManhattanDistance(b));
    }

    [Fact]
    public void ChebyshevDistance_SamePoint_IsZero()
    {
        var p = new Position(5, 5);
        Assert.Equal(0, p.ChebyshevDistance(p));
    }
}
