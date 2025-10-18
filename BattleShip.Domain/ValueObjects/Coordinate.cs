using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Domain.ValueObjects
{
    public readonly record struct Coordinate(int Row, int Col)
    {
        public bool InBounds(int size) => Row >= 0 && Row < size && Col >= 0 && Col < size;
    }
}
