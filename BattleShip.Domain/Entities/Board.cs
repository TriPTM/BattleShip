using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Domain.Entities
{
    public class Board
    {
        public int Size { get; }
        public Cell[,] Cells { get; }
        public List<Ship> Ships { get; } = new();


        public Board(int size)
        {
            Size = size;
            Cells = new Cell[size, size];
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    Cells[r, c] = new Cell(r, c);
        }


        public bool AllShipsSunk() => Ships.All(s => s.IsSunk);
    }
}
