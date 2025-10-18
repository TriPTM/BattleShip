using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Domain.Entities
{
    public class Player
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public Board Board { get; }
        public int Score { get; set; }


        public Player(int boardSize, string name)
        {
            Name = name;
            Board = new Board(boardSize);
        }
    }
}
