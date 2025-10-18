using BattleShip.Domain.Entities;
using BattleShip.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Application.Abstractions
{
    public interface IBotStrategy
    {
        Coordinate NextShot(Game game, Player bot, Player opponent);
    }
}
