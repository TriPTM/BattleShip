using BattleShip.Application.Abstractions;
using BattleShip.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Infrastructure.Persistence
{
    public class InMemoryGameRepository : IGameRepository
    {
        private static readonly Dictionary<Guid, Game> _store = new();
        private static readonly SemaphoreSlim _lock = new(1, 1);


        public async Task AddAsync(Game game, CancellationToken ct = default)
        {
            await _lock.WaitAsync(ct);
            try { _store[game.Id] = game; }
            finally { _lock.Release(); }
        }


        public async Task<Game?> GetAsync(Guid id, CancellationToken ct = default)
        {
            await _lock.WaitAsync(ct);
            try { return _store.TryGetValue(id, out var g) ? g : null; }
            finally { _lock.Release(); }
        }


        public async Task UpdateAsync(Game game, CancellationToken ct = default)
        {
            await _lock.WaitAsync(ct);
            try { _store[game.Id] = game; }
            finally { _lock.Release(); }
        }
    }
}
