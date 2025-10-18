using BattleShip.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Infrastructure.Services
{
    public class RandomService : IRandomService
    {
        private readonly Random _rng = new();
        public int Next(int min, int max) => _rng.Next(min, max);
        public bool NextBool() => _rng.Next(0, 2) == 0;
    }
}
