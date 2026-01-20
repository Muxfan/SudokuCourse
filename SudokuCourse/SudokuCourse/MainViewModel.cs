using System;
using System.ComponentModel;
using SudokuCourse.Core;

namespace SudokuCourse
{
    public enum InputResult
    {
        None = 0,
        Placed = 1,
        NoteToggled = 2,
        InvalidMove = 3,
        NotRunning = 4
    }

    public sealed class MainViewModel : INotifyPropertyChanged
    {
        private SudokuBoard _board;
        private PuzzlePack _currentPuzzle;

        private int _selectedRow;
        private int _selectedCol;

        private bool _noteMode;
        private bool _isRunning;
        private bool _preventErrors;

        private Difficulty _difficulty;

        public event PropertyChangedEventHandler PropertyChanged;

        public MainViewModel()
        {
            _board = new SudokuBoard();
            _currentPuzzle = null;

            _selectedRow = -1;
            _selectedCol = -1;

            _noteMode = false;
            _isRunning = false;

            _preventErrors = true;

            _difficulty = Difficulty.Easy;

            _board.ResetEmpty();
        }

        public SudokuBoard Board
        {
            get { return _board; }
        }

        public bool NoteMode
        {
            get { return _noteMode; }
            set
            {
                _noteMode = value;
                OnPropertyChanged("NoteMode");
            }
        }

        public bool PreventErrors
        {
            get { return _preventErrors; }
            set
            {
                _preventErrors = value;
                OnPropertyChanged("PreventErrors");
            }
        }

        public bool IsRunning
        {
            get { return _isRunning; }
        }

        public Difficulty CurrentDifficulty
        {
            get { return _difficulty; }
        }

        public int SelectedRow
        {
            get { return _selectedRow; }
        }

        public int SelectedCol
        {
            get { return _selectedCol; }
        }

        public void PrepareGame(Difficulty difficulty)
        {
            _difficulty = difficulty;
            _currentPuzzle = SudokuPuzzles.GetRandomPuzzle(difficulty);

            _board.LoadPuzzle(_currentPuzzle.Puzzle, _currentPuzzle.Solution);

            _selectedRow = -1;
            _selectedCol = -1;

            _isRunning = false;

            OnPropertyChanged("Board");
            OnPropertyChanged("IsRunning");
        }

        public void StartGame()
        {
            if (_currentPuzzle == null)
            {
                _currentPuzzle = SudokuPuzzles.GetRandomPuzzle(_difficulty);
                _board.LoadPuzzle(_currentPuzzle.Puzzle, _currentPuzzle.Solution);
            }

            _isRunning = true;
            OnPropertyChanged("IsRunning");
        }

        public void StopGame()
        {
            _isRunning = false;
            OnPropertyChanged("IsRunning");
        }

        public void SelectCell(int row, int col)
        {
            _selectedRow = row;
            _selectedCol = col;
        }

        public InputResult InputDigit(int digit)
        {
            if (!_isRunning)
            {
                return InputResult.NotRunning;
            }

            if (_selectedRow < 0 || _selectedCol < 0)
            {
                return InputResult.None;
            }

            SudokuCell cell = _board.GetCell(_selectedRow, _selectedCol);

            if (cell.IsFixed)
            {
                return InputResult.None;
            }

            if (_noteMode)
            {
                cell.ToggleNote(digit);
                OnPropertyChanged("Board");
                return InputResult.NoteToggled;
            }

            // Предотвращение ошибок: проверяем по решению
            if (_preventErrors && _currentPuzzle != null)
            {
                int correct = _currentPuzzle.Solution[_selectedRow, _selectedCol];
                if (digit != correct)
                {
                    return InputResult.InvalidMove;
                }
            }

            // Доп. проверка по правилам, когда включен режим предотвращения
            if (_preventErrors)
            {
                bool validByRules = _board.IsMoveValidByRules(_selectedRow, _selectedCol, digit);
                if (!validByRules)
                {
                    return InputResult.InvalidMove;
                }
            }

            cell.SetUserValue(digit);

            OnPropertyChanged("Board");
            return InputResult.Placed;
        }

        public void ClearCell()
        {
            if (!_isRunning)
            {
                return;
            }

            if (_selectedRow < 0 || _selectedCol < 0)
            {
                return;
            }

            SudokuCell cell = _board.GetCell(_selectedRow, _selectedCol);
            cell.ClearUserValue();

            OnPropertyChanged("Board");
        }

        public bool IsSolved()
        {
            if (_currentPuzzle == null)
            {
                return false;
            }

            return _board.IsSolvedCorrectly(_currentPuzzle.Solution);
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
