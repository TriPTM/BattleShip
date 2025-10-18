using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Application.Abstractions
{
    public interface IRandomService
    {
        int Next(int min, int max);
        bool NextBool();
    }
}
