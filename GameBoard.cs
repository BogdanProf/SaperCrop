using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace MinesweeperWPF.Models
{
    public class GameBoard
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int TotalMines { get; private set; }
        public Cell[,] Cells { get; private set; }

        public GameBoard(int width, int height, int totalMines)
        {
            Width = width;
            Height = height;
            TotalMines = totalMines;
            Cells = new Cell[height, width];

            InitializeEmptyBoard();
            PlaceMines();
            CalculateNumbers();
        }
        private void InitializeEmptyBoard()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Cells[y, x] = new Cell();
                }
            }
        }
        private void PlaceMines()
        {
            Random rand = new Random();
            int placedMines = 0;

            while (placedMines < TotalMines)
            {
                int x = rand.Next(Width);
                int y = rand.Next(Height);

                if (!Cells[y, x].IsMine)
                {
                    Cells[y, x].Value = -1;
                    placedMines++;
                }
            }
        }
        private void CalculateNumbers()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (Cells[y, x].IsMine) continue;

                    int mineCount = 0;

                    for (int dy = -1; dy <= 1; dy++)
                    {
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            if (dx == 0 && dy == 0) continue;

                            int nx = x + dx;
                            int ny = y + dy;

                            if (nx >= 0 && nx < Width && ny >= 0 && ny < Height)
                            {
                                if (Cells[ny, nx].IsMine) mineCount++;
                            }
                        }
                    }

                    Cells[y, x].Value = mineCount;
                }
            }
        }
        public bool IsInsideBoard(int x, int y)
        {
            return x >= 0 && x < Width && y >= 0 && y < Height;
        }
    }
}