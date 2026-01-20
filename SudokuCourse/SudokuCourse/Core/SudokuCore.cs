using System;

namespace SudokuCourse.Core
{
    public enum Difficulty
    {
        Easy = 0,
        Medium = 1,
        Hard = 2
    }

    public sealed class SudokuCell
    {
        private int _value;
        private bool _isFixed;
        private bool[] _notes;

        public SudokuCell()
        {
            _value = 0;
            _isFixed = false;
            _notes = new bool[10];
        }

        public int Value
        {
            get { return _value; }
        }

        public bool IsFixed
        {
            get { return _isFixed; }
        }

        public void SetFixedValue(int value)
        {
            ValidateDigit(value);
            _value = value;
            _isFixed = true;
            ClearNotes();
        }

        public void SetUserValue(int value)
        {
            ValidateDigitOrEmpty(value);

            if (_isFixed)
            {
                return;
            }

            _value = value;
            if (_value != 0)
            {
                ClearNotes();
            }
        }

        public void ClearUserValue()
        {
            if (_isFixed)
            {
                return;
            }

            _value = 0;
        }

        public bool GetNote(int digit)
        {
            ValidateDigit(digit);
            return _notes[digit];
        }

        public void ToggleNote(int digit)
        {
            ValidateDigit(digit);

            if (_isFixed)
            {
                return;
            }

            if (_value != 0)
            {
                return;
            }

            _notes[digit] = !_notes[digit];
        }

        public void ClearNotes()
        {
            int i;
            for (i = 1; i <= 9; i++)
            {
                _notes[i] = false;
            }
        }

        private static void ValidateDigit(int value)
        {
            if (value < 1 || value > 9)
            {
                throw new ArgumentOutOfRangeException("value");
            }
        }

        private static void ValidateDigitOrEmpty(int value)
        {
            if (value < 0 || value > 9)
            {
                throw new ArgumentOutOfRangeException("value");
            }
        }
    }

    public sealed class SudokuBoard
    {
        private SudokuCell[,] _cells;

        public SudokuBoard()
        {
            _cells = new SudokuCell[9, 9];

            int r;
            int c;
            for (r = 0; r < 9; r++)
            {
                for (c = 0; c < 9; c++)
                {
                    _cells[r, c] = new SudokuCell();
                }
            }
        }

        public SudokuCell GetCell(int row, int col)
        {
            ValidateRowCol(row, col);
            return _cells[row, col];
        }

        public void ResetEmpty()
        {
            int r;
            int c;
            for (r = 0; r < 9; r++)
            {
                for (c = 0; c < 9; c++)
                {
                    _cells[r, c] = new SudokuCell();
                }
            }
        }

        public void LoadPuzzle(int[,] puzzle, int[,] solution)
        {
            if (puzzle == null)
            {
                throw new ArgumentNullException("puzzle");
            }
            if (solution == null)
            {
                throw new ArgumentNullException("solution");
            }

            ResetEmpty();

            int r;
            int c;

            for (r = 0; r < 9; r++)
            {
                for (c = 0; c < 9; c++)
                {
                    int fixedValue = puzzle[r, c];
                    if (fixedValue != 0)
                    {
                        _cells[r, c].SetFixedValue(fixedValue);

                        if (solution[r, c] != fixedValue)
                        {
                            throw new ArgumentException("Puzzle does not match solution.");
                        }
                    }
                }
            }
        }

        public bool IsMoveValidByRules(int row, int col, int value)
        {
            ValidateRowCol(row, col);
            ValidateDigit(value);

            if (_cells[row, col].IsFixed)
            {
                return false;
            }

            int i;

            for (i = 0; i < 9; i++)
            {
                if (i != col)
                {
                    if (_cells[row, i].Value == value)
                    {
                        return false;
                    }
                }
            }

            for (i = 0; i < 9; i++)
            {
                if (i != row)
                {
                    if (_cells[i, col].Value == value)
                    {
                        return false;
                    }
                }
            }

            int startRow = (row / 3) * 3;
            int startCol = (col / 3) * 3;

            int r;
            int c;

            for (r = startRow; r < startRow + 3; r++)
            {
                for (c = startCol; c < startCol + 3; c++)
                {
                    if (r == row && c == col)
                    {
                        continue;
                    }

                    if (_cells[r, c].Value == value)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public bool IsSolvedCorrectly(int[,] solution)
        {
            if (solution == null)
            {
                throw new ArgumentNullException("solution");
            }

            int r;
            int c;

            for (r = 0; r < 9; r++)
            {
                for (c = 0; c < 9; c++)
                {
                    int v = _cells[r, c].Value;
                    if (v == 0)
                    {
                        return false;
                    }

                    if (solution[r, c] != v)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static void ValidateRowCol(int row, int col)
        {
            if (row < 0 || row > 8)
            {
                throw new ArgumentOutOfRangeException("row");
            }
            if (col < 0 || col > 8)
            {
                throw new ArgumentOutOfRangeException("col");
            }
        }

        private static void ValidateDigit(int value)
        {
            if (value < 1 || value > 9)
            {
                throw new ArgumentOutOfRangeException("value");
            }
        }
    }

    public sealed class PuzzlePack
    {
        public int[,] Puzzle;
        public int[,] Solution;

        public PuzzlePack(int[,] puzzle, int[,] solution)
        {
            Puzzle = puzzle;
            Solution = solution;
        }
    }

    public static class SudokuPuzzles
    {
        private static readonly Random _random = new Random();

        public static PuzzlePack GetRandomPuzzle(Difficulty difficulty)
        {
            PuzzlePack[] list;

            if (difficulty == Difficulty.Easy)
            {
                list = GetEasyList();
            }
            else if (difficulty == Difficulty.Medium)
            {
                list = GetMediumList();
            }
            else
            {
                list = GetHardList();
            }

            int index = _random.Next(0, list.Length);
            return list[index];
        }

        private static PuzzlePack[] GetEasyList()
        {
            PuzzlePack[] list = new PuzzlePack[3];
            list[0] = Easy1();
            list[1] = Easy2();
            list[2] = Easy3();
            return list;
        }

        private static PuzzlePack[] GetMediumList()
        {
            PuzzlePack[] list = new PuzzlePack[3];
            list[0] = Medium1();
            list[1] = Medium2();
            list[2] = Medium3();
            return list;
        }

        private static PuzzlePack[] GetHardList()
        {
            PuzzlePack[] list = new PuzzlePack[3];
            list[0] = Hard1();
            list[1] = Hard2();
            list[2] = Hard3();
            return list;
        }

        // ---------- EASY ----------
        private static PuzzlePack Easy1()
        {
            int[,] s = new int[9, 9]
            {
                {5,3,4,6,7,8,9,1,2},
                {6,7,2,1,9,5,3,4,8},
                {1,9,8,3,4,2,5,6,7},
                {8,5,9,7,6,1,4,2,3},
                {4,2,6,8,5,3,7,9,1},
                {7,1,3,9,2,4,8,5,6},
                {9,6,1,5,3,7,2,8,4},
                {2,8,7,4,1,9,6,3,5},
                {3,4,5,2,8,6,1,7,9}
            };

            int[,] p = new int[9, 9]
            {
                {5,3,0,6,7,8,0,1,2},
                {6,0,2,1,9,0,3,4,8},
                {0,9,8,3,4,2,5,0,7},
                {8,5,9,0,6,1,4,2,0},
                {4,2,0,8,0,3,7,9,1},
                {7,1,3,9,2,0,0,5,6},
                {9,6,1,5,3,7,2,8,0},
                {2,8,7,4,0,9,6,0,5},
                {3,4,5,2,8,6,1,7,9}
            };

            return new PuzzlePack(p, s);
        }

        private static PuzzlePack Easy2()
        {
            int[,] s = new int[9, 9]
            {
                {8,2,7,1,5,4,3,9,6},
                {9,6,5,3,2,7,1,4,8},
                {3,4,1,6,8,9,7,5,2},
                {5,9,3,4,6,8,2,7,1},
                {4,7,2,5,1,3,6,8,9},
                {6,1,8,9,7,2,4,3,5},
                {7,8,6,2,3,5,9,1,4},
                {1,5,4,7,9,6,8,2,3},
                {2,3,9,8,4,1,5,6,7}
            };

            int[,] p = new int[9, 9]
            {
                {8,2,0,1,5,4,0,9,6},
                {0,6,5,3,2,7,1,4,8},
                {3,4,1,0,8,9,7,0,2},
                {5,9,3,4,6,8,0,7,0},
                {4,0,2,5,1,3,6,8,9},
                {6,1,8,9,7,2,4,3,5},
                {7,8,6,2,3,5,9,1,4},
                {1,5,4,7,9,6,8,2,3},
                {2,3,9,8,4,1,5,6,7}
            };

            return new PuzzlePack(p, s);
        }

        private static PuzzlePack Easy3()
        {
            int[,] s = new int[9, 9]
            {
                {4,8,3,9,2,1,6,5,7},
                {9,6,7,3,4,5,8,2,1},
                {2,5,1,8,7,6,4,9,3},
                {5,4,8,1,3,2,9,7,6},
                {7,2,9,5,6,4,1,3,8},
                {1,3,6,7,9,8,2,4,5},
                {3,7,2,6,8,9,5,1,4},
                {8,1,4,2,5,3,7,6,9},
                {6,9,5,4,1,7,3,8,2}
            };

            int[,] p = new int[9, 9]
            {
                {4,8,3,0,2,1,6,5,7},
                {9,0,7,3,4,5,8,2,1},
                {2,5,1,8,7,6,0,9,3},
                {5,4,8,1,3,2,9,7,0},
                {7,2,9,5,0,4,1,3,8},
                {1,3,6,7,9,8,2,0,5},
                {3,7,2,6,8,9,5,1,4},
                {8,1,4,2,5,3,7,6,9},
                {6,9,5,4,1,7,3,8,2}
            };

            return new PuzzlePack(p, s);
        }

        // ---------- MEDIUM ----------
        private static PuzzlePack Medium1()
        {
            PuzzlePack basePack = Easy2();
            int[,] s = basePack.Solution;
            int[,] p = (int[,])basePack.Puzzle.Clone();

            p[0, 0] = 0;
            p[0, 1] = 0;
            p[1, 3] = 0;
            p[2, 2] = 0;
            p[3, 0] = 0;
            p[4, 8] = 0;

            return new PuzzlePack(p, s);
        }

        private static PuzzlePack Medium2()
        {
            PuzzlePack basePack = Easy1();
            int[,] s = basePack.Solution;
            int[,] p = (int[,])basePack.Puzzle.Clone();

            p[0, 5] = 0;
            p[1, 2] = 0;
            p[2, 3] = 0;
            p[3, 4] = 0;
            p[4, 0] = 0;
            p[6, 7] = 0;
            p[7, 8] = 0;

            return new PuzzlePack(p, s);
        }

        private static PuzzlePack Medium3()
        {
            PuzzlePack basePack = Easy3();
            int[,] s = basePack.Solution;
            int[,] p = (int[,])basePack.Puzzle.Clone();

            p[0, 2] = 0;
            p[2, 0] = 0;
            p[2, 8] = 0;
            p[4, 7] = 0;
            p[6, 3] = 0;
            p[7, 6] = 0;

            return new PuzzlePack(p, s);
        }

        // ---------- HARD ----------
        private static PuzzlePack Hard1()
        {
            PuzzlePack basePack = Easy1();
            int[,] s = basePack.Solution;
            int[,] p = (int[,])basePack.Puzzle.Clone();

            p[0, 0] = 0;
            p[0, 1] = 0;
            p[0, 3] = 0;
            p[1, 0] = 0;
            p[1, 4] = 0;
            p[2, 1] = 0;
            p[3, 3] = 0;
            p[4, 5] = 0;
            p[5, 6] = 0;
            p[7, 1] = 0;

            return new PuzzlePack(p, s);
        }

        private static PuzzlePack Hard2()
        {
            PuzzlePack basePack = Easy2();
            int[,] s = basePack.Solution;
            int[,] p = (int[,])basePack.Puzzle.Clone();

            p[0, 0] = 0;
            p[0, 4] = 0;
            p[1, 1] = 0;
            p[2, 7] = 0;
            p[3, 5] = 0;
            p[4, 3] = 0;
            p[6, 8] = 0;
            p[7, 2] = 0;
            p[8, 6] = 0;

            return new PuzzlePack(p, s);
        }

        private static PuzzlePack Hard3()
        {
            PuzzlePack basePack = Easy3();
            int[,] s = basePack.Solution;
            int[,] p = (int[,])basePack.Puzzle.Clone();

            p[0, 0] = 0;
            p[0, 3] = 0;
            p[1, 6] = 0;
            p[2, 4] = 0;
            p[3, 7] = 0;
            p[4, 2] = 0;
            p[5, 1] = 0;
            p[6, 5] = 0;
            p[7, 8] = 0;
            p[8, 0] = 0;

            return new PuzzlePack(p, s);
        }
    }
}
