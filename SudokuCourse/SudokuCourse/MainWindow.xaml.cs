using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using SudokuCourse.Core;

namespace SudokuCourse
{
    public partial class MainWindow : Window
    {
        private MainViewModel _vm;
        private Button[,] _cellButtons;

        private bool _uiReady;

        private DispatcherTimer _timer;
        private int _elapsedSeconds;

        private int _lives;

        private RecordService _recordService;
        private RecordsFileModel _records;

        private DispatcherTimer _statusTimer;

        public MainWindow()
        {
            _uiReady = false;

            InitializeComponent();

            _vm = new MainViewModel();
            this.DataContext = _vm;

            _cellButtons = new Button[9, 9];

            BuildBoardButtons();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;

            _statusTimer = new DispatcherTimer();
            _statusTimer.Interval = TimeSpan.FromSeconds(2);
            _statusTimer.Tick += StatusTimer_Tick;

            _elapsedSeconds = 0;
            TimeText.Text = TimeFormat.ToMmSs(_elapsedSeconds);

            _lives = 3;
            UpdateHearts();

            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "records.json");
            _recordService = new RecordService(filePath);
            _records = _recordService.Load();

            PrepareByComboDifficulty();
            RefreshBoardUI();

            ShowStatus("Выбери сложность и нажми \"Начать игру\".", Brushes.AliceBlue, Brushes.Black);

            _uiReady = true;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _elapsedSeconds++;
            TimeText.Text = TimeFormat.ToMmSs(_elapsedSeconds);
        }

        private void StatusTimer_Tick(object sender, EventArgs e)
        {
            _statusTimer.Stop();
            SetStatus("", Brushes.Transparent, Brushes.Black);
        }

        private void SetStatus(string text, Brush background, Brush foreground)
        {
            StatusText.Text = text;
            StatusBorder.Background = background;
            StatusText.Foreground = foreground;
        }

        private void ShowStatus(string text, Brush background, Brush foreground)
        {
            SetStatus(text, background, foreground);
            _statusTimer.Stop();
            _statusTimer.Start();
        }

        private void PrepareByComboDifficulty()
        {
            Difficulty d = GetDifficultyFromCombo();
            _vm.PrepareGame(d);

            StopTimer();
            SetTimerToZero();

            _lives = 3;
            UpdateHearts();
        }

        private void StartGameNow()
        {
            // Всегда начинаем заново: новый пазл выбранной сложности,
            // сбрасываем время/жизни, включаем ввод
            PrepareByComboDifficulty();

            _vm.StartGame();

            _lives = 3;
            UpdateHearts();

            SetTimerToZero();
            StartTimer();

            RefreshBoardUI();

            ShowStatus("Игра началась. Удачи!", Brushes.AliceBlue, Brushes.Black);
        }

        private void StartTimer()
        {
            _timer.Start();
        }

        private void StopTimer()
        {
            _timer.Stop();
        }

        private void SetTimerToZero()
        {
            _elapsedSeconds = 0;
            TimeText.Text = TimeFormat.ToMmSs(_elapsedSeconds);
        }

        private void UpdateHearts()
        {
            Heart1.Visibility = (_lives >= 1) ? Visibility.Visible : Visibility.Hidden;
            Heart2.Visibility = (_lives >= 2) ? Visibility.Visible : Visibility.Hidden;
            Heart3.Visibility = (_lives >= 3) ? Visibility.Visible : Visibility.Hidden;
        }

        private void BuildBoardButtons()
        {
            BoardGrid.Children.Clear();

            int row;
            int col;

            for (row = 0; row < 9; row++)
            {
                for (col = 0; col < 9; col++)
                {
                    Button b = new Button();
                    b.FontSize = 20;
                    b.Margin = new Thickness(1);
                    b.Padding = new Thickness(0);
                    b.Tag = new CellPos(row, col);
                    b.Click += CellButton_Click;

                    Thickness border = new Thickness(1);

                    if (col % 3 == 0) border.Left = 3;
                    if (row % 3 == 0) border.Top = 3;
                    if (col == 8) border.Right = 3;
                    if (row == 8) border.Bottom = 3;

                    b.BorderThickness = border;
                    b.BorderBrush = Brushes.Black;

                    _cellButtons[row, col] = b;
                    BoardGrid.Children.Add(b);
                }
            }
        }

        private void RefreshBoardUI()
        {
            int row;
            int col;

            for (row = 0; row < 9; row++)
            {
                for (col = 0; col < 9; col++)
                {
                    SudokuCell cell = _vm.Board.GetCell(row, col);
                    Button b = _cellButtons[row, col];

                    if (cell.Value == 0)
                    {
                        b.Content = GetNotesText(cell);
                        b.FontSize = 12;
                    }
                    else
                    {
                        b.Content = cell.Value.ToString();
                        b.FontSize = 20;
                    }

                    if (cell.IsFixed)
                    {
                        b.Foreground = Brushes.Black;
                        b.Background = Brushes.LightGray;
                        b.FontWeight = FontWeights.Bold;
                    }
                    else
                    {
                        b.Foreground = Brushes.DarkBlue;
                        b.Background = Brushes.White;
                        b.FontWeight = FontWeights.Normal;
                    }
                }
            }

            TryRestoreHighlight();
        }

        private void TryRestoreHighlight()
        {
            int r = _vm.SelectedRow;
            int c = _vm.SelectedCol;
            if (r >= 0 && c >= 0)
            {
                HighlightSelected(r, c);
            }
        }

        private string GetNotesText(SudokuCell cell)
        {
            string s = "";
            int d;

            for (d = 1; d <= 9; d++)
            {
                if (cell.GetNote(d))
                {
                    s += d.ToString();
                }
            }

            return s;
        }

        private void CellButton_Click(object sender, RoutedEventArgs e)
        {
            Button b = sender as Button;
            if (b == null)
            {
                return;
            }

            CellPos pos = b.Tag as CellPos;
            if (pos == null)
            {
                return;
            }

            _vm.SelectCell(pos.Row, pos.Col);
            HighlightSelected(pos.Row, pos.Col);
        }

        private void HighlightSelected(int row, int col)
        {
            int r;
            int c;

            for (r = 0; r < 9; r++)
            {
                for (c = 0; c < 9; c++)
                {
                    Button b = _cellButtons[r, c];
                    SudokuCell cell = _vm.Board.GetCell(r, c);

                    Brush baseBrush = cell.IsFixed ? Brushes.LightGray : Brushes.White;

                    if (r == row || c == col)
                    {
                        b.Background = Brushes.Beige;
                    }
                    else
                    {
                        b.Background = baseBrush;
                    }

                    if (r == row && c == col)
                    {
                        b.Background = Brushes.Khaki;
                    }
                }
            }
        }

        private void DigitButton_Click(object sender, RoutedEventArgs e)
        {
            Button b = sender as Button;
            if (b == null)
            {
                return;
            }

            string text = b.Content as string;
            if (text == null)
            {
                return;
            }

            int digit;
            bool ok = int.TryParse(text, out digit);
            if (!ok)
            {
                return;
            }

            InputResult result = _vm.InputDigit(digit);

            if (result == InputResult.NotRunning)
            {
                ShowStatus("Сначала нажми \"Начать игру\".", Brushes.LemonChiffon, Brushes.Black);
                return;
            }

            if (result == InputResult.InvalidMove)
            {
                _lives--;
                UpdateHearts();

                if (_lives <= 0)
                {
                    GameOver();
                    return;
                }

                ShowStatus("Ошибка! Минус жизнь. Осталось: " + _lives.ToString(),
                           Brushes.MistyRose, Brushes.DarkRed);
                return;
            }

            RefreshBoardUI();
            CheckWin();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_vm.IsRunning)
            {
                ShowStatus("Сначала нажми \"Начать игру\".", Brushes.LemonChiffon, Brushes.Black);
                return;
            }

            _vm.ClearCell();
            RefreshBoardUI();
            CheckWin();
        }

        private void StartGameButton_Click(object sender, RoutedEventArgs e)
        {
            StartGameNow();
        }

        private void NewRandomBoardButton_Click(object sender, RoutedEventArgs e)
        {
            PrepareByComboDifficulty();
            RefreshBoardUI();
            ShowStatus("Сгенерирована новая доска. Нажми \"Начать игру\".", Brushes.AliceBlue, Brushes.Black);
        }

        private void DifficultyCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_uiReady)
            {
                return;
            }

            PrepareByComboDifficulty();
            RefreshBoardUI();
            ShowStatus("Сложность изменена. Нажми \"Начать игру\".", Brushes.AliceBlue, Brushes.Black);
        }

        private void RecordsButton_Click(object sender, RoutedEventArgs e)
        {
            _records = _recordService.Load();

            Difficulty diff = GetDifficultyFromCombo();

            RecordsWindow wnd = new RecordsWindow(_records, diff);
            wnd.Owner = this;
            wnd.ShowDialog();
        }

        private Difficulty GetDifficultyFromCombo()
        {
            int index = DifficultyCombo.SelectedIndex;

            if (index == 0)
            {
                return Difficulty.Easy;
            }
            if (index == 1)
            {
                return Difficulty.Medium;
            }
            return Difficulty.Hard;
        }

        private void CheckWin()
        {
            if (!_vm.IsRunning)
            {
                return;
            }

            bool solved = _vm.IsSolved();
            if (!solved)
            {
                return;
            }

            StopTimer();
            _vm.StopGame();

            Difficulty diff = GetDifficultyFromCombo();

            NameDialog dlg = new NameDialog();
            dlg.Owner = this;

            bool? ok = dlg.ShowDialog();
            if (ok != true)
            {
                dlg.PlayerName = "Player";
            }

            string name = dlg.PlayerName;
            if (string.IsNullOrWhiteSpace(name))
            {
                name = "Player";
            }

            string dateText = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            RecordEntry entry = new RecordEntry(name, _elapsedSeconds, dateText);

            _recordService.AddResult(_records, diff, entry, 10);
            _recordService.Save(_records);

            ShowStatus("🎉 Поздравляем! Победа! Время: " + TimeFormat.ToMmSs(_elapsedSeconds),
                       Brushes.Honeydew, Brushes.DarkGreen);
        }

        private void GameOver()
        {
            StopTimer();
            _vm.StopGame();

            ShowStatus("😢 Проигрыш: закончились жизни.", Brushes.MistyRose, Brushes.DarkRed);
        }

        private sealed class CellPos
        {
            public int Row;
            public int Col;

            public CellPos(int row, int col)
            {
                Row = row;
                Col = col;
            }
        }
    }
}
