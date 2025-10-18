using BattleShip.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Application.Abstractions
{
    public interface IGameRepository
    {
        Task<Game?> GetAsync(Guid id, CancellationToken ct = default);
        Task AddAsync(Game game, CancellationToken ct = default);
        Task UpdateAsync(Game game, CancellationToken ct = default);
    }
}
