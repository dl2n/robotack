namespace Robotack.Engine;

/// <summary>
/// The type of content occupying a board cell.
/// </summary>
public enum CellType
{
    Empty,
    Obstacle,
    JunkPile,
}

/// <summary>
/// Represents the game board grid. Tracks static cell contents (obstacles, junk piles).
/// Dynamic entities (player, robots) are tracked separately.
/// </summary>
public class Board
{
    private readonly CellType[,] _cells;

    public int Width { get; }
    public int Height { get; }

    public Board(int width, int height)
    {
        Width = width;
        Height = height;
        _cells = new CellType[width, height];
    }

    public CellType this[Position pos]
    {
        get => _cells[pos.X, pos.Y];
        set => _cells[pos.X, pos.Y] = value;
    }

    /// <summary>
    /// Returns true if the position is within the board boundaries.
    /// </summary>
    public bool InBounds(Position pos) =>
        pos.X >= 0 && pos.X < Width && pos.Y >= 0 && pos.Y < Height;

    /// <summary>
    /// Returns true if the cell is empty (no obstacle or junk pile).
    /// </summary>
    public bool IsEmpty(Position pos) => InBounds(pos) && _cells[pos.X, pos.Y] == CellType.Empty;

    /// <summary>
    /// Returns true if the position blocks player movement.
    /// </summary>
    public bool BlocksPlayer(Position pos) =>
        !InBounds(pos) || _cells[pos.X, pos.Y] != CellType.Empty;

    /// <summary>
    /// Places a junk pile at the given position.
    /// </summary>
    public void PlaceJunkPile(Position pos) => _cells[pos.X, pos.Y] = CellType.JunkPile;

    /// <summary>
    /// Places an obstacle at the given position.
    /// </summary>
    public void PlaceObstacle(Position pos) => _cells[pos.X, pos.Y] = CellType.Obstacle;

    /// <summary>
    /// Resets all cells to empty.
    /// </summary>
    public void Clear()
    {
        Array.Clear(_cells);
    }

    /// <summary>
    /// Returns the center position of the board.
    /// </summary>
    public Position Center => new(Width / 2, Height / 2);
}
