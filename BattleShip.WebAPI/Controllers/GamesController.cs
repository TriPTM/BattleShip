using BattleShip.Application.DTOs;
using BattleShip.Application.Services;
using BattleShip.Domain.Enums;
using BattleShip.WebAPI.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace BattleShip.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : Controller
    {
        private readonly GameService _svc;
        private readonly IHubContext<GameHub> _hub;


        public GamesController(GameService svc, IHubContext<GameHub> hub)
        { _svc = svc; _hub = hub; }


        [HttpPost]
        public async Task<ActionResult<CreateGameResponse>> Create([FromBody] CreateGameRequest req, CancellationToken ct)
        {
            var res = await _svc.CreateGameAsync(req, ct);
            var view = await _svc.GetViewAsync(res.GameId, ct);
            await _hub.Clients.Group(res.GameId.ToString()).SendAsync("GameUpdated", view, ct);
            return Ok(res);
        }


        [HttpPost("{id:guid}/join")]
        public async Task<ActionResult> Join([FromRoute] Guid id, [FromBody] JoinGameRequest req, CancellationToken ct)
        {
            var view = await _svc.JoinAsync(id, req, ct);
            if (view is null) return NotFound();
            await _hub.Clients.Group(id.ToString()).SendAsync("GameUpdated", view, ct);
            return Ok(view);
        }


        [HttpGet("{id:guid}")]
        public async Task<ActionResult<GameView>> Get([FromRoute] Guid id, CancellationToken ct)
        {
            var view = await _svc.GetViewAsync(id, ct);
            return view is null ? NotFound() : Ok(view);
        }


        [HttpPost("{id:guid}/fire/{shooterId:guid}")]
        public async Task<ActionResult> Fire([FromRoute] Guid id, [FromRoute] Guid shooterId, [FromBody] FireRequest req, CancellationToken ct)
        {
            var (result, view, botShot) = await _svc.FireAsync(id, shooterId, req, ct);
            if (view is null) return NotFound();
            await _hub.Clients.Group(id.ToString()).SendAsync("ShotResolved", new { result = result.ToString(), humanShot = req, botShot }, ct);
            await _hub.Clients.Group(id.ToString()).SendAsync("GameUpdated", view, ct);
            return Ok(new { result = result.ToString(), view, botShot });
        }


        [HttpPost("bot")]
        public async Task<ActionResult<CreateGameResponse>> CreateBot([FromQuery] string hostName = "You", [FromQuery] Difficulty difficulty = Difficulty.Easy, CancellationToken ct = default)
        {
            var res = await _svc.CreateGameAsync(new CreateGameRequest(hostName, 10, true, difficulty), ct);
            var view = await _svc.GetViewAsync(res.GameId, ct);
            await _hub.Clients.Group(res.GameId.ToString()).SendAsync("GameUpdated", view, ct);
            return Ok(res);
        }
    }
}
