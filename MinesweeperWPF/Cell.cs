using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MinesweeperWPF.Models
{
    public class Cell
    {
        public int Value { get; set; }
        public bool IsRevealed { get; set; }
        public bool HasFlag { get; set; }

        public Cell()
        {
            Value = 0;
            IsRevealed = false;
            HasFlag = false;
        }

        public bool IsMine => Value == -1;
        public bool IsEmpty => Value == 0;
    }
}