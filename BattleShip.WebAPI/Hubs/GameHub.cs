using System.Text.RegularExpressions;
using Microsoft.AspNetCore.SignalR;

namespace BattleShip.WebAPI.Hubs
{
    public class GameHub : Hub
    {
        // Group = gameId
        public async Task JoinGame(string gameId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, gameId);
        }
    }
}
