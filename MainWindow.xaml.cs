using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using MinesweeperWPF.Models;

namespace MinesweeperWPF
{
    public partial class MainWindow : Window
    {
        private GameLogic logic;
        private Button[,] buttons;

        public MainWindow()
        {
            InitializeComponent();
            StartNewGame(9, 9, 10);
        }

        private void StartNewGame(int width, int height, int totalMines)
        {
            GameBoard board = new GameBoard(width, height, totalMines);
            logic = new GameLogic(board);
            buttons = new Button[height, width];

            logic.GameWon += OnGameWon;
            logic.GameLost += OnGameLost;
            logic.CellChanged += OnCellChanged;

            CreateGameBoard();
            UpdateUI();
        }

        private void CreateGameBoard()
        {
            GamePanel.Children.Clear();

            for (int y = 0; y < logic.GetBoardHeight(); y++)
            {
                for (int x = 0; x < logic.GetBoardWidth(); x++)
                {
                    Button cell = new Button();
                    cell.Width = 35;
                    cell.Height = 35;
                    cell.FontSize = 16;
                    cell.FontWeight = FontWeights.Bold;
                    cell.Margin = new Thickness(1);
                    cell.Background = Brushes.LightGray;
                    cell.Tag = new Tuple<int, int>(x, y);

                    cell.Click += Cell_Click;
                    cell.MouseRightButtonDown += Cell_RightClick;

                    buttons[y, x] = cell;
                    GamePanel.Children.Add(cell);
                }
            }
        }

        private void Cell_Click(object sender, RoutedEventArgs e)
        {
            Button cell = sender as Button;
            Tuple<int, int> pos = cell.Tag as Tuple<int, int>;
            int x = pos.Item1;
            int y = pos.Item2;

            logic.RevealCell(x, y);
            UpdateUI();
        }

        private void Cell_RightClick(object sender, MouseButtonEventArgs e)
        {
            Button cell = sender as Button;
            Tuple<int, int> pos = cell.Tag as Tuple<int, int>;
            int x = pos.Item1;
            int y = pos.Item2;

            logic.ToggleFlag(x, y);
            UpdateUI();
            e.Handled = true;
        }

        private void OnCellChanged(int x, int y)
        {
            UpdateCell(x, y);
        }

        private void UpdateUI()
        {
            for (int y = 0; y < logic.GetBoardHeight(); y++)
            {
                for (int x = 0; x < logic.GetBoardWidth(); x++)
                {
                    UpdateCell(x, y);
                }
            }

            MinesLeftText.Text = logic.GetMinesCount().ToString();
            FlagsUsedText.Text = logic.GetFlagCount().ToString();
        }

        private void UpdateCell(int x, int y)
        {
            Button cell = buttons[y, x];
            Cell gameCell = logic.GetCell(x, y);

            if (gameCell.IsRevealed)
            {
                cell.Background = Brushes.White;

                if (gameCell.IsMine)
                {
                    cell.Content = "💣";
                    cell.Foreground = Brushes.Red;
                    cell.FontSize = 20;
                }
                else if (gameCell.IsEmpty)
                {
                    cell.Content = "";
                }
                else
                {
                    cell.Content = gameCell.Value.ToString();
                    cell.Foreground = GetNumberColor(gameCell.Value);
                }
            }
            else if (gameCell.HasFlag)
            {
                cell.Content = "🚩";
                cell.Foreground = Brushes.Red;
                cell.FontSize = 18;
                cell.Background = Brushes.LightGray;
            }
            else
            {
                cell.Content = "";
                cell.Background = Brushes.LightGray;
            }
        }

        private Brush GetNumberColor(int number)
        {
            switch (number)
            {
                case 1: return Brushes.Blue;
                case 2: return Brushes.Green;
                case 3: return Brushes.Red;
                case 4: return Brushes.DarkBlue;
                case 5: return Brushes.DarkRed;
                case 6: return Brushes.DarkCyan;
                case 7: return Brushes.Magenta;
                case 8: return Brushes.DarkGray;
                default: return Brushes.Black;
            }
        }

        private void OnGameWon()
        {
            ResetButton.Content = "🏆";
            logic.RevealAllMines();
            UpdateUI();

            MessageBox.Show("ПОБЕДА! 🎉\nВы открыли все безопасные клетки!",
                "Победа!", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OnGameLost()
        {
            ResetButton.Content = "💀";
            logic.RevealAllMines();
            UpdateUI();

            MessageBox.Show("ПОРАЖЕНИЕ! 💀\nВы наступили на мину!",
                "Поражение!", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void ResetGame()
        {
            ResetButton.Content = "=)";
            StartNewGame(logic.GetBoardWidth(), logic.GetBoardHeight(), logic.GetMinesCount());
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            ResetGame();
        }

        private void DifficultyButton_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            string difficulty = btn.Tag.ToString();

            switch (difficulty)
            {
                case "Easy":
                    StartNewGame(9, 9, 10);
                    break;
                case "Medium":
                    StartNewGame(16, 16, 40);
                    break;
                case "Hard":
                    StartNewGame(30, 16, 99);
                    break;
            }
        }
    }
}