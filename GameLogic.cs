using System;

namespace MinesweeperWPF.Models
{
    public class GameLogic
    {
        private GameBoard board;
        private bool isGameActive;

        public bool IsGameActive => isGameActive;
        public GameBoard Board => board;

        public event Action GameWon;
        public event Action GameLost;
        public event Action<int, int> CellChanged;

        public GameLogic(GameBoard board)
        {
            this.board = board;
            this.isGameActive = true;
        }

        public int GetFlagCount()
        {
            int count = 0;
            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    if (board.Cells[y, x].HasFlag) count++;
                }
            }
            return count;
        }

        public bool ToggleFlag(int x, int y)
        {
            if (!isGameActive) return false;
            if (!board.IsInsideBoard(x, y)) return false;

            Cell cell = board.Cells[y, x];

            if (cell.IsRevealed) return false;

            cell.HasFlag = !cell.HasFlag;
            CellChanged?.Invoke(x, y);
            return true;
        }

        public bool RevealCell(int x, int y)
        {
            if (!isGameActive) return false;
            if (!board.IsInsideBoard(x, y)) return false;

            Cell cell = board.Cells[y, x];

            if (cell.IsRevealed) return false;
            if (cell.HasFlag) return false;

            if (cell.IsMine)
            {
                isGameActive = false;
                CellChanged?.Invoke(x, y);
                GameLost?.Invoke();
                return false;
            }

            RevealRecursive(x, y);
            CellChanged?.Invoke(x, y);

            if (CheckWin())
            {
                isGameActive = false;
                GameWon?.Invoke();
            }

            return true;
        }

        private void RevealRecursive(int x, int y)
        {
            if (!board.IsInsideBoard(x, y)) return;

            Cell cell = board.Cells[y, x];

            if (cell.IsRevealed) return;
            if (cell.HasFlag) return;
            if (cell.IsMine) return;

            cell.IsRevealed = true;
            CellChanged?.Invoke(x, y);

            if (cell.IsEmpty)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        RevealRecursive(x + dx, y + dy);
                    }
                }
            }
        }

        private bool CheckWin()
        {
            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    Cell cell = board.Cells[y, x];
                    if (!cell.IsMine && !cell.IsRevealed)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        public void Reset(GameBoard newBoard)
        {
            board = newBoard;
            isGameActive = true;

            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    CellChanged?.Invoke(x, y);
                }
            }
        }

        public void RevealAllMines()
        {
            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    if (board.Cells[y, x].IsMine)
                    {
                        board.Cells[y, x].IsRevealed = true;
                        CellChanged?.Invoke(x, y);
                    }
                }
            }
        }

        public int GetMinesCount()
        {
            return board.TotalMines;
        }

        public int GetBoardWidth()
        {
            return board.Width;
        }

        public int GetBoardHeight()
        {
            return board.Height;
        }

        public Cell GetCell(int x, int y)
        {
            return board.Cells[y, x];
        }
    }
}