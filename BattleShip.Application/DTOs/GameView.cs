using BattleShip.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Application.DTOs
{
    public record CellView(int Row, int Col, string Status);
    public record BoardView(int Size, IEnumerable<CellView> Cells);
    public record PlayerView(Guid Id, string Name, int Score, BoardView Board);
    public record GameView(Guid Id, GameStatus Status, Guid CurrentTurnPlayerId, PlayerView Host, PlayerView? Guest, bool VsBot, Difficulty? BotDifficulty);
}
