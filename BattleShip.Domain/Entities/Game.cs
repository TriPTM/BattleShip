using BattleShip.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Domain.Entities
{
    public class Game
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public int BoardSize { get; init; } = 10;
        public GameStatus Status { get; set; } = GameStatus.WaitingForPlayer;
        public Player Host { get; }
        public Player? Guest { get; private set; }
        public bool VsBot { get; init; }
        public Difficulty? BotDifficulty { get; init; }
        public Guid CurrentTurnPlayerId { get; set; }


        public Game(string hostName, int boardSize = 10, bool vsBot = false, Difficulty? diff = null)
        {
            BoardSize = boardSize;
            Host = new Player(boardSize, hostName);
            VsBot = vsBot;
            BotDifficulty = diff;
            CurrentTurnPlayerId = Host.Id;
        }


        public void SetGuest(string name)
        {
            if (Guest != null) return;
            Guest = new Player(BoardSize, name);
        }
    }
}
