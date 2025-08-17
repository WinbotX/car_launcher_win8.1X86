using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WinBotX.Views
{
    public partial class GamesView : UserControl
    {
        private string[,] _board;
        private string _currentPlayer;
        private bool _isGameEnd;

        public GamesView()
        {
            InitializeComponent();
            NewGame();
        }

        private void NewGame()
        {
            _board = new string[3, 3];
            _currentPlayer = "X";
            _isGameEnd = false;

            StatusTextBlock.Text = "Player X's Turn";

            foreach (Button button in GameBoard.Children.OfType<Button>())
            {
                button.Content = string.Empty;
                button.IsEnabled = true;
            }
        }

        private void GameButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isGameEnd) return;

            var button = (Button)sender;
            var tag = button.Tag.ToString();
            var parts = tag.Split(',');
            int row = int.Parse(parts[0]);
            int col = int.Parse(parts[1]);

            if (string.IsNullOrEmpty(_board[row, col]))
            {
                _board[row, col] = _currentPlayer;
                button.Content = _currentPlayer;
                button.IsEnabled = false;

                if (CheckForWin())
                {
                    StatusTextBlock.Text = $"Player {_currentPlayer} Wins!";
                    _isGameEnd = true;
                    DisableBoard();
                }
                else if (IsBoardFull())
                {
                    StatusTextBlock.Text = "It's a Draw!";
                    _isGameEnd = true;
                }
                else
                {
                    _currentPlayer = (_currentPlayer == "X") ? "O" : "X";
                    StatusTextBlock.Text = $"Player {_currentPlayer}'s Turn";
                }
            }
        }

        private bool CheckForWin()
        {
            // Check rows
            for (int i = 0; i < 3; i++)
            {
                if (!string.IsNullOrEmpty(_board[i, 0]) && _board[i, 0] == _board[i, 1] && _board[i, 1] == _board[i, 2])
                    return true;
            }

            // Check columns
            for (int i = 0; i < 3; i++)
            {
                if (!string.IsNullOrEmpty(_board[0, i]) && _board[0, i] == _board[1, i] && _board[1, i] == _board[2, i])
                    return true;
            }

            // Check diagonals
            if (!string.IsNullOrEmpty(_board[0, 0]) && _board[0, 0] == _board[1, 1] && _board[1, 1] == _board[2, 2])
                return true;
            if (!string.IsNullOrEmpty(_board[0, 2]) && _board[0, 2] == _board[1, 1] && _board[1, 1] == _board[2, 0])
                return true;

            return false;
        }

        private bool IsBoardFull()
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (string.IsNullOrEmpty(_board[i, j]))
                        return false;
                }
            }
            return true;
        }

        private void DisableBoard()
        {
            foreach (Button button in GameBoard.Children.OfType<Button>())
            {
                button.IsEnabled = false;
            }
        }

        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            NewGame();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = (MainWindow)Application.Current.MainWindow;
            mainWindow.NavigateToHome();
        }
    }
}
