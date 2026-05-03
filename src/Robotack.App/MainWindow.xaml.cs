using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Robotack.Engine;
using Windows.System;
using Windows.UI;

namespace Robotack.App;

public enum GamePhase { Selecting, Playing, GameOver }

public sealed partial class MainWindow : Window
{
    private GameState _game = null!;
    private LevelConfig _config = LevelConfig.Normal;
    private bool _helpVisible = true;
    private bool _animating;
    private GamePhase _phase = GamePhase.Selecting;

    // Computed on each resize
    private double _cellSize;
    private double _offsetX;
    private double _offsetY;

    public MainWindow()
    {
        InitializeComponent();

        EasyButton.Click += (_, _) => SelectDifficulty(LevelConfig.Easy);
        NormalButton.Click += (_, _) => SelectDifficulty(LevelConfig.Normal);
        HardButton.Click += (_, _) => SelectDifficulty(LevelConfig.Hard);

        Content.KeyDown += OnKeyDown;
        Content.Focus(FocusState.Programmatic);

        GameCanvas.SizeChanged += (_, _) => RecalcLayout();

        ShowDifficultySelector();
    }

    private void ShowDifficultySelector()
    {
        _phase = GamePhase.Selecting;
        DifficultyOverlay.Visibility = Visibility.Visible;
        GameOverOverlay.Visibility = Visibility.Collapsed;
    }

    private void SelectDifficulty(LevelConfig config)
    {
        _config = config;
        DifficultyOverlay.Visibility = Visibility.Collapsed;
        StartNewGame();
        Content.Focus(FocusState.Programmatic);
    }

    private void StartNewGame()
    {
        _game = new GameState(_config);
        _game.StartLevel(1);
        _phase = GamePhase.Playing;
        GameOverOverlay.Visibility = Visibility.Collapsed;
        DifficultyOverlay.Visibility = Visibility.Collapsed;

        // Hard mode: hide shots UI
        bool showShots = _config.ShotsPerLevel > 0;
        ShotsText.Visibility = showShots ? Visibility.Visible : Visibility.Collapsed;
        ShootHelpRun.Text = showShots ? "  [Shift] Shoot" : "";

        DifficultyText.Text = _config.DifficultyName;
        UpdateStatusBar();
        RecalcLayout();
    }

    private void RecalcLayout()
    {
        double availW = GameCanvas.ActualWidth;
        double availH = GameCanvas.ActualHeight;
        if (availW <= 0 || availH <= 0) return;

        // Use board dimensions from game, or default config if no game yet
        int boardW = _game?.Board.Width ?? _config.BoardWidth;
        int boardH = _game?.Board.Height ?? _config.BoardHeight;

        // Uniform scaling — pick the smaller ratio, floor to integer for crisp pixels
        _cellSize = Math.Floor(Math.Min(availW / boardW, availH / boardH));
        if (_cellSize < 2) _cellSize = 2;

        double totalW = boardW * _cellSize;
        double totalH = boardH * _cellSize;
        _offsetX = (availW - totalW) / 2;
        _offsetY = (availH - totalH) / 2;

        if (_game is not null)
        {
            if (_animating)
                return; // don't clear the canvas mid-animation
            Render();
        }
        else
            DrawGridOnly(boardW, boardH);
    }

    private void DrawGridOnly(int boardW, int boardH)
    {
        GameCanvas.Children.Clear();
        DrawGridLines(boardW, boardH, _cellSize);
    }

    private void OnKeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
    {
        if (_animating) return;

        // Backslash toggles help box in any phase
        if (e.Key == (VirtualKey)0xDC)
        {
            _helpVisible = !_helpVisible;
            HelpBox.Visibility = _helpVisible ? Visibility.Visible : Visibility.Collapsed;
            return;
        }

        // E/N/H to select difficulty (during Selecting or GameOver)
        if (_phase == GamePhase.Selecting || _phase == GamePhase.GameOver)
        {
            LevelConfig? picked = e.Key switch
            {
                VirtualKey.E => LevelConfig.Easy,
                VirtualKey.N => LevelConfig.Normal,
                VirtualKey.H => LevelConfig.Hard,
                _ => null,
            };
            if (picked is not null)
            {
                SelectDifficulty(picked);
                return;
            }

            // R to restart same difficulty (GameOver only)
            if (_phase == GamePhase.GameOver && e.Key == VirtualKey.R)
            {
                StartNewGame();
                return;
            }
            return;
        }

        // --- Playing phase ---

        // Teleport
        if (e.Key == VirtualKey.T)
        {
            if (_game.TeleportsRemaining > 0)
            {
                _game.Teleport();
                AfterMove();
            }
            return;
        }

        // Check for Shift+directional = shoot
        var shiftState = Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Shift);
        bool shiftHeld = shiftState.HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);

        Direction? direction = MapKeyToDirection(e.Key);
        if (direction is null)
            return;

        if (shiftHeld && direction == Direction.Stay)
        {
            // Shift+. = Freeze: auto-stand until level complete or player dies
            AnimateFreeze();
            return;
        }

        if (shiftHeld && direction != Direction.Stay)
        {
            if (_game.ShotsRemaining > 0)
            {
                var shotResult = _game.TryShoot(direction.Value);
                if (shotResult is not null && shotResult.Path.Count > 0)
                {
                    AnimateShot(shotResult);
                    return;
                }
                AfterMove();
            }
        }
        else
        {
            if (_game.TryPlayerMove(direction.Value))
                AfterMove();
        }
    }

    private void AnimateShot(ShotResult shot)
    {
        _animating = true;
        double cs = _cellSize;
        double dotSize = cs / 2;
        double dotOffset = (cs - dotSize) / 2;

        var dot = new Ellipse
        {
            Width = dotSize,
            Height = dotSize,
            Fill = new SolidColorBrush(Colors.Yellow),
        };
        GameCanvas.Children.Add(dot);

        int stepIndex = 0;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(80) };

        timer.Tick += (_, _) =>
        {
            if (stepIndex < shot.Path.Count)
            {
                var pos = shot.Path[stepIndex];
                Canvas.SetLeft(dot, _offsetX + pos.X * cs + dotOffset);
                Canvas.SetTop(dot, _offsetY + pos.Y * cs + dotOffset);
                stepIndex++;
            }
            else
            {
                timer.Stop();
                GameCanvas.Children.Remove(dot);
                _animating = false;
                AfterMove();
            }
        };

        // Show first position immediately, then tick for the rest
        var firstPos = shot.Path[0];
        Canvas.SetLeft(dot, _offsetX + firstPos.X * cs + dotOffset);
        Canvas.SetTop(dot, _offsetY + firstPos.Y * cs + dotOffset);
        stepIndex = 1;
        timer.Start();
    }

    private void AnimateFreeze()
    {
        _animating = true;
        int tickCount = 0;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(120) };

        timer.Tick += (_, _) =>
        {
            tickCount++;
            // Speed up every 5 ticks: drop 20ms, floor at 60ms
            if (tickCount % 5 == 0)
            {
                int ms = Math.Max(60, (int)timer.Interval.TotalMilliseconds - 20);
                timer.Interval = TimeSpan.FromMilliseconds(ms);
            }

            _game.TryPlayerMove(Direction.Stay);
            UpdateStatusBar();
            Render();

            if (_game.IsGameOver || _game.IsLevelComplete)
            {
                timer.Stop();
                _animating = false;
                AfterMove();
            }
        };

        // Execute the first stand immediately
        _game.TryPlayerMove(Direction.Stay);
        UpdateStatusBar();
        Render();

        if (_game.IsGameOver || _game.IsLevelComplete)
        {
            _animating = false;
            AfterMove();
            return;
        }

        timer.Start();
    }

    private void AfterMove()
    {
        UpdateStatusBar();
        Render();

        if (_game.IsGameOver)
        {
            _phase = GamePhase.GameOver;
            GameOverOverlay.Visibility = Visibility.Visible;
        }
        else if (_game.IsLevelComplete)
        {
            _game.StartLevel(_game.Level + 1);
            UpdateStatusBar();
            Render();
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
        ShotsText.Text = $"Shots: {_game.ShotsRemaining}";
    }

    private void Render()
    {
        GameCanvas.Children.Clear();
        var board = _game.Board;
        double cs = _cellSize;

        DrawGridLines(_game.Board.Width, _game.Board.Height, cs);

        // Draw board cells (obstacles, junk piles)
        for (int y = 0; y < board.Height; y++)
        {
            for (int x = 0; x < board.Width; x++)
            {
                var pos = new Position(x, y);
                var cellType = board[pos];
                if (cellType == CellType.Empty) continue;

                var rect = new Rectangle
                {
                    Width = cs - 1,
                    Height = cs - 1,
                    Fill = cellType switch
                    {
                        CellType.Obstacle => new SolidColorBrush(Colors.Gray),
                        CellType.JunkPile => new SolidColorBrush(Colors.SaddleBrown),
                        _ => new SolidColorBrush(Colors.Transparent),
                    },
                };
                Canvas.SetLeft(rect, _offsetX + x * cs);
                Canvas.SetTop(rect, _offsetY + y * cs);
                GameCanvas.Children.Add(rect);
            }
        }

        // Draw robots
        foreach (var robotPos in _game.RobotPositions)
        {
            var rect = MakeEntityRect(cs, Colors.Red);
            Canvas.SetLeft(rect, _offsetX + robotPos.X * cs);
            Canvas.SetTop(rect, _offsetY + robotPos.Y * cs);
            GameCanvas.Children.Add(rect);
        }

        // Draw player on top
        var playerRect = MakeEntityRect(cs, Colors.LimeGreen);
        Canvas.SetLeft(playerRect, _offsetX + _game.PlayerPosition.X * cs);
        Canvas.SetTop(playerRect, _offsetY + _game.PlayerPosition.Y * cs);
        GameCanvas.Children.Add(playerRect);
    }

    private void DrawGridLines(int boardW, int boardH, double cs)
    {
        var brush = new SolidColorBrush(Color.FromArgb(24, 255, 255, 255)); // ~10% white
        var edgeBrush = new SolidColorBrush(Color.FromArgb(80, 255, 255, 255)); // ~31% white

        double totalW = boardW * cs;
        double totalH = boardH * cs;

        // Vertical lines
        for (int x = 0; x <= boardW; x++)
        {
            bool isEdge = x == 0 || x == boardW;
            var line = new Line
            {
                X1 = _offsetX + x * cs,
                Y1 = _offsetY,
                X2 = _offsetX + x * cs,
                Y2 = _offsetY + totalH,
                Stroke = isEdge ? edgeBrush : brush,
                StrokeThickness = isEdge ? 1.0 : 0.5,
            };
            GameCanvas.Children.Add(line);
        }

        // Horizontal lines
        for (int y = 0; y <= boardH; y++)
        {
            bool isEdge = y == 0 || y == boardH;
            var line = new Line
            {
                X1 = _offsetX,
                Y1 = _offsetY + y * cs,
                X2 = _offsetX + totalW,
                Y2 = _offsetY + y * cs,
                Stroke = isEdge ? edgeBrush : brush,
                StrokeThickness = isEdge ? 1.0 : 0.5,
            };
            GameCanvas.Children.Add(line);
        }
    }

    private static Rectangle MakeEntityRect(double cs, Color color) => new()
    {
        Width = cs - 1,
        Height = cs - 1,
        Fill = new SolidColorBrush(color),
    };
}
