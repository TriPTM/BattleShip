using BattleShip.Domain.Enums;
using BattleShip.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Domain.Entities
{
    public class Cell
    {
        public Coordinate Pos { get; init; }
        public CellStatus Status { get; set; } = CellStatus.Empty;
        public Guid? ShipId { get; set; }
        public Cell(int r, int c) { Pos = new Coordinate(r, c); }
    }
}
