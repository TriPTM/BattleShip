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
    public class MediumBot : IBotStrategy
    {
        private readonly IRandomService _rng;
        private readonly HashSet<Coordinate> _tried = new();
        public MediumBot(IRandomService rng) => _rng = rng;


        public Coordinate NextShot(Game game, Player bot, Player opponent)
        {
            var size = game.BoardSize;
            Coordinate pick;
            int guard = 0;
            do
            {
                pick = new Coordinate(_rng.Next(0, size), _rng.Next(0, size));
            } while (_tried.Contains(pick) && guard++ < 1000);


            _tried.Add(pick);
            return pick;
        }
    }
}
