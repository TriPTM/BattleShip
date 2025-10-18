using BattleShip.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Domain.Entities
{
    public class Ship
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public int Length { get; init; }
        public List<Coordinate> Coordinates { get; } = new();
        public HashSet<Coordinate> Hits { get; } = new();
        public bool IsSunk => Hits.Count >= Length;
        public Ship(int length) => Length = length;
    }
}
