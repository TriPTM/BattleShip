using BattleShip.Application.Abstractions;
using BattleShip.Domain.Entities;
using BattleShip.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Application.Services.Bot
{
    public class EasyBot : IBotStrategy
    {
        private readonly IRandomService _rng;
        public EasyBot(IRandomService rng) => _rng = rng;


        public Coordinate NextShot(Game game, Player bot, Player opponent)
        {
            var size = game.BoardSize;
            return new Coordinate(_rng.Next(0, size), _rng.Next(0, size));
        }
    }
}
