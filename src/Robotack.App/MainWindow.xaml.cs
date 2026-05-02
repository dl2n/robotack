using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Robotack.Engine;
using Windows.System;
using Windows.UI;

namespace Robotack.App;

public sealed partial class MainWindow : Window
{
    private const int CellSize = 14;

    private GameState _game = null!;
    private readonly LevelConfig _config = LevelConfig.Default;

    public MainWindow()
    {
        InitializeComponent();
        StartNewGame();

        // Handle keyboard input
        Content.KeyDown += OnKeyDown;
        Content.Focus(FocusState.Programmatic);

        // Redraw on resize
        GameCanvas.SizeChanged += (_, _) => Render();
    }

    private void StartNewGame()
    {
        _game = new GameState(_config);
        _game.StartLevel(1);
        UpdateStatusBar();
        Render();
    }

    private void OnKeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
    {
        Direction? direction = MapKeyToDirection(e.Key);

        if (direction is null && e.Key == VirtualKey.T)
        {
            if (_game.TeleportsRemaining > 0)
            {
                _game.Teleport();
                AfterMove();
            }
            return;
        }

        if (direction is null)
            return;

        if (_game.TryPlayerMove(direction.Value))
        {
            AfterMove();
        }
    }

    private void AfterMove()
    {
        UpdateStatusBar();
        Render();

        if (_game.IsGameOver)
        {
            StatusText.Text = $"Game Over! Final Score: {_game.Score}. Press R to restart.";
            Content.KeyDown -= OnKeyDown;
            Content.KeyDown += OnRestartKey;
        }
        else if (_game.IsLevelComplete)
        {
            _game.StartLevel(_game.Level + 1);
            UpdateStatusBar();
            Render();
            StatusText.Text = $"Level {_game.Level}! Robots: {_game.RobotCount}";
        }
    }

    private void OnRestartKey(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.R)
        {
            Content.KeyDown -= OnRestartKey;
            Content.KeyDown += OnKeyDown;
            StartNewGame();
        }
    }

    private static Direction? MapKeyToDirection(VirtualKey key) => key switch
    {
        VirtualKey.H => Direction.West,
        VirtualKey.L => Direction.East,
        VirtualKey.K => Direction.North,
        VirtualKey.J => Direction.South,
        VirtualKey.Y => Direction.NorthWest,
        VirtualKey.U => Direction.NorthEast,
        VirtualKey.B => Direction.SouthWest,
        VirtualKey.N => Direction.SouthEast,
        (VirtualKey)0xBE => Direction.Stay, // OEM period key
        _ => null,
    };

    private void UpdateStatusBar()
    {
        ScoreText.Text = $"Score: {_game.Score}";
        LivesText.Text = $"Lives: {_game.Lives}";
        LevelText.Text = $"Level: {_game.Level}";
        TeleportsText.Text = $"Teleports: {_game.TeleportsRemaining}";
    }

    private void Render()
    {
        GameCanvas.Children.Clear();

        var board = _game.Board;

        // Calculate offset to center the board
        double boardPixelWidth = board.Width * CellSize;
        double boardPixelHeight = board.Height * CellSize;
        double offsetX = Math.Max(0, (GameCanvas.ActualWidth - boardPixelWidth) / 2);
        double offsetY = Math.Max(0, (GameCanvas.ActualHeight - boardPixelHeight) / 2);

        // Draw grid cells
        for (int y = 0; y < board.Height; y++)
        {
            for (int x = 0; x < board.Width; x++)
            {
                var pos = new Position(x, y);
                var cellType = board[pos];

                if (cellType == CellType.Empty)
                    continue;

                var rect = CreateCellRect(cellType);
                Canvas.SetLeft(rect, offsetX + x * CellSize);
                Canvas.SetTop(rect, offsetY + y * CellSize);
                GameCanvas.Children.Add(rect);
            }
        }

        // Draw robots
        foreach (var robotPos in _game.RobotPositions)
        {
            var rect = CreateEntityRect(Colors.Red);
            Canvas.SetLeft(rect, offsetX + robotPos.X * CellSize);
            Canvas.SetTop(rect, offsetY + robotPos.Y * CellSize);
            GameCanvas.Children.Add(rect);
        }

        // Draw player on top
        var playerRect = CreateEntityRect(Colors.LimeGreen);
        Canvas.SetLeft(playerRect, offsetX + _game.PlayerPosition.X * CellSize);
        Canvas.SetTop(playerRect, offsetY + _game.PlayerPosition.Y * CellSize);
        GameCanvas.Children.Add(playerRect);
    }

    private Rectangle CreateCellRect(CellType cellType) => new()
    {
        Width = CellSize - 1,
        Height = CellSize - 1,
        Fill = cellType switch
        {
            CellType.Obstacle => new SolidColorBrush(Colors.Gray),
            CellType.JunkPile => new SolidColorBrush(Colors.SaddleBrown),
            _ => new SolidColorBrush(Colors.Transparent),
        },
    };

    private static Rectangle CreateEntityRect(Color color) => new()
    {
        Width = CellSize - 1,
        Height = CellSize - 1,
        Fill = new SolidColorBrush(color),
    };
}
