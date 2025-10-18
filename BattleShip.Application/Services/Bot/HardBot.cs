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
    public class HardBot : IBotStrategy
    {
        private readonly IRandomService _rng;
        private readonly Queue<Coordinate> _targets = new();
        private readonly HashSet<Coordinate> _fired = new();
        public HardBot(IRandomService rng) => _rng = rng;


        public Coordinate NextShot(Game game, Player bot, Player opponent)
        {
            // If we have adjacent targets from a previous hit, try them first
            while (_targets.Count > 0)
            {
                var t = _targets.Dequeue();
                if (!_fired.Contains(t) && t.InBounds(game.BoardSize))
                {
                    _fired.Add(t);
                    return t;
                }
            }


            // Otherwise parity shooting (checkerboard) to maximize coverage
            var size = game.BoardSize;
            for (int tries = 0; tries < 2000; tries++)
            {
                int r = _rng.Next(0, size);
                int c = _rng.Next(0, size);
                if ((r + c) % 2 != 0) continue; // parity filter
                var cand = new Coordinate(r, c);
                if (_fired.Add(cand)) return cand;
            }


            // fallback
            var fallback = new Coordinate(_rng.Next(0, size), _rng.Next(0, size));
            _fired.Add(fallback);
            return fallback;
        }


        // Allow service to push new targets when a hit occurs
        public void EnqueueTargetsAround(Coordinate hit)
        {
            _targets.Enqueue(new Coordinate(hit.Row + 1, hit.Col));
            _targets.Enqueue(new Coordinate(hit.Row - 1, hit.Col));
            _targets.Enqueue(new Coordinate(hit.Row, hit.Col + 1));
            _targets.Enqueue(new Coordinate(hit.Row, hit.Col - 1));
        }
    }
}
