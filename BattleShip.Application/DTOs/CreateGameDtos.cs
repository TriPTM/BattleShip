using BattleShip.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Application.DTOs
{
    public record CreateGameRequest(string HostName, int BoardSize = 10, bool VsBot = false, Difficulty? Difficulty = null);
    public record CreateGameResponse(Guid GameId);
}
