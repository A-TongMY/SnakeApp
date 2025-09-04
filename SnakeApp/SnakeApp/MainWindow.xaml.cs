using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SnakeApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Dictionary<GridValue, ImageSource> gridValToImage = new()
        {
            { GridValue.Grid, Images.Empty },
            { GridValue.Snake, Images.Body },
            { GridValue.Item, Images.Food }
        };

        private readonly Dictionary<Directions, int> dirToRotation = new()
        {
            { Directions.Up, 0 },
            { Directions.Right, 90 },
            { Directions.Down, 180 },
            { Directions.Left, 270 },
        };

        private readonly int rows = 15, cols = 25;
        private readonly Image[,] gridImage;
        private GameState gameState;
        private bool gameRunning;
        public MainWindow()
        {
            InitializeComponent();
            gridImage = SetupdGrid();
            gameState = new GameState(rows, cols);
        }

        private async Task GameLoop()
        {
            while (!gameState.IsOver)
            {
                await Task.Delay(100);
                gameState.Move();
                Draw();
            }
        }

        private Image[,] SetupdGrid()
        {
            Image[,] images = new Image[rows, cols];
            GameGrid.Rows = rows;
            GameGrid.Columns = cols;
            GameGrid.Width = GameGrid.Height * (cols / (double)rows);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Image image = new Image
                    {
                        Source = Images.Empty,
                        RenderTransformOrigin = new Point(0.5, 0.5)
                    };

                    images[r, c] = image;
                    GameGrid.Children.Add(image);
                }
            }
            return images;
        }

        private void Draw()
        {
            DrawGrid();
            DrawSnakeHead();
            ScoreText.Text = $"Score {gameState.Score}";
        }

        private async Task RunGame()
        {
            Draw();
            await ShowCountDown();
            Overlay.Visibility = Visibility.Hidden;
            await GameLoop();
            await ShowGameOver();
            gameState = new GameState(rows, cols);
        }

        private async void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (Overlay.Visibility == Visibility.Visible)
            {
                e.Handled = true;
            }

            if (!gameRunning)
            {
                gameRunning = true;
                await RunGame();
                gameRunning = false;
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {

            if (!gameState.IsOver)
            {
                switch (e.Key)
                {
                    case Key.W:
                        gameState.ChangeDirection(Directions.Up);
                        break;
                    case Key.A:
                        gameState.ChangeDirection(Directions.Left);
                        break;
                    case Key.S:
                        gameState.ChangeDirection(Directions.Down);
                        break;
                    case Key.D:
                        gameState.ChangeDirection(Directions.Right);
                        break;
                }
            }
        }

        private void DrawGrid()
        {
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    GridValue gridVal = gameState.Grid[r, c];
                    gridImage[r, c].Source = gridValToImage[gridVal];
                    gridImage[r, c].RenderTransform = Transform.Identity;
                }
            }
        }

        private void DrawSnakeHead()
        {
            Position headPos = gameState.HeadPosition();
            Image image = gridImage[headPos.Row, headPos.Column];
            image.Source = Images.Head;

            int rotation = dirToRotation[gameState.Dir];
            image.RenderTransform = new RotateTransform(rotation);
        }

        private async Task ShowCountDown()
        {
            for (int i = 3; i >= 1; i--)
            {
                OverlayText.Text = i.ToString();
                await Task.Delay(500);
            }
        }

        private async Task ShowGameOver()
        {
            await DrawDeadSnake();
            await Task.Delay(100);
            Overlay.Visibility = Visibility.Visible;
            OverlayText.Text = $"PRESS ANY KEY TO RESTART";

        }
        private async Task DrawDeadSnake()
        {
            List<Position> positions = new List<Position>(gameState.SnakePositions());

            for (int i = 0; i < positions.Count; i ++)
            {
                Position pos = positions[i];
                ImageSource src = (i == 0) ? Images.DeadHead : Images.DeadBody;
                gridImage[pos.Row, pos.Column].Source = src;
                await Task.Delay(50);
            }
        }
    }
}
