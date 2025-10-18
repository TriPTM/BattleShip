using BattleShip.Application.Abstractions;
using BattleShip.Application.DTOs;
using BattleShip.Application.Services.Bot;
using BattleShip.Domain.Entities;
using BattleShip.Domain.Enums;
using BattleShip.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BattleShip.Application.Services
{
    public class GameService
    {
        private readonly IGameRepository _repo;
        private readonly IRandomService _rng;
        private readonly EasyBot _easy;
        private readonly MediumBot _medium;
        private readonly HardBot _hard;


        public GameService(IGameRepository repo, IRandomService rng)
        {
            _repo = repo; _rng = rng;
            _easy = new EasyBot(rng);
            _medium = new MediumBot(rng);
            _hard = new HardBot(rng);
        }

        public async Task<CreateGameResponse> CreateGameAsync(CreateGameRequest req, CancellationToken ct = default)
        {
            var game = new Game(req.HostName, req.BoardSize, req.VsBot, req.Difficulty);
            RandomlyPlaceShips(game.Host);
            if (game.VsBot)
            {
                game.SetGuest("BOT");
                RandomlyPlaceShips(game.Guest!);
                game.Status = GameStatus.InProgress;
            }
            await _repo.AddAsync(game, ct);
            return new CreateGameResponse(game.Id);
        }


        public async Task<GameView?> GetViewAsync(Guid id, CancellationToken ct = default)
        {
            var game = await _repo.GetAsync(id, ct);
            return game is null ? null : ToView(game);
        }


        public async Task<GameView?> JoinAsync(Guid gameId, JoinGameRequest req, CancellationToken ct = default)
        {
            var game = await _repo.GetAsync(gameId, ct);
            if (game is null) return null;
            if (!game.VsBot && game.Guest is null)
            {
                game.SetGuest(req.GuestName);
                game.Status = GameStatus.InProgress;
                await _repo.UpdateAsync(game, ct);
            }
            return ToView(game);
        }

        public async Task<(ShotResult result, GameView? view, Coordinate? botShot)> FireAsync(Guid gameId, Guid shooterId, FireRequest req, CancellationToken ct = default)
        {
            var game = await _repo.GetAsync(gameId, ct);
            if (game is null) return (ShotResult.Miss, null, null);
            if (game.Status != GameStatus.InProgress) return (ShotResult.Miss, ToView(game), null);
            if (game.CurrentTurnPlayerId != shooterId) return (ShotResult.Miss, ToView(game), null);


            var (shooter, target) = game.Host.Id == shooterId ? (game.Host, game.Guest!) : (game.Guest!, game.Host);
            var shot = new Coordinate(req.Row, req.Col);
            var res = ApplyShot(target, shot);


            if (res is ShotResult.AlreadyTried)
                return (res, ToView(game), null);


            if (res is ShotResult.Hit or ShotResult.Sunk)
                shooter.Score += 1;


            if (target.Board.AllShipsSunk())
            {
                game.Status = GameStatus.Finished;
                await _repo.UpdateAsync(game, ct);
                return (ShotResult.Won, ToView(game), null);
            }


            // swap turn
            game.CurrentTurnPlayerId = target.Id;
            await _repo.UpdateAsync(game, ct);


            // If vs bot and it's now bot's turn, let bot fire immediately
            Coordinate? botShot = null;
            if (game.VsBot && target.Name == "BOT" && game.Status == GameStatus.InProgress)
            {
                var (bot, human) = (target, shooter);
                var botCoord = PickBotShot(game);
                botShot = botCoord;
                var botRes = ApplyShot(human, botCoord);
                if (botRes is ShotResult.Hit or ShotResult.Sunk)
                {
                    bot.Score += 1;
                    if (_hard is HardBot hard)
                    {
                        // push neighbors as next targets for hard bot
                        hard.EnqueueTargetsAround(botCoord);
                    }
                }


                if (human.Board.AllShipsSunk())
                {
                    game.Status = GameStatus.Finished;
                }
                else
                {
                    // back to human turn
                    game.CurrentTurnPlayerId = human.Id;
                }
                await _repo.UpdateAsync(game, ct);
            }


            return (res, ToView(game), botShot);
        }

        private Coordinate PickBotShot(Game game)
        {
            var bot = game.Guest!;
            var human = game.Host;
            return game.BotDifficulty switch
            {
                Difficulty.Easy => _easy.NextShot(game, bot, human),
                Difficulty.Medium => _medium.NextShot(game, bot, human),
                Difficulty.Hard => _hard.NextShot(game, bot, human),
                _ => _easy.NextShot(game, bot, human)
            };
        }


        private ShotResult ApplyShot(Player target, Coordinate shot)
        {
            if (!shot.InBounds(target.Board.Size)) return ShotResult.Miss;
            var cell = target.Board.Cells[shot.Row, shot.Col];
            if (cell.Status is CellStatus.Hit or CellStatus.Miss)
                return ShotResult.AlreadyTried;


            if (cell.Status == CellStatus.Ship && cell.ShipId is not null)
            {
                cell.Status = CellStatus.Hit;
                var ship = target.Board.Ships.First(s => s.Id == cell.ShipId);
                ship.Hits.Add(shot);
                return ship.IsSunk ? ShotResult.Sunk : ShotResult.Hit;
            }
            else
            {
                cell.Status = CellStatus.Miss;
                return ShotResult.Miss;
            }
        }

        private void RandomlyPlaceShips(Player p)
        {
            // classic lengths: 5,4,3,3,2
            int[] lengths = new[] { 5, 4, 3, 3, 2 };
            foreach (var len in lengths)
            {
                var placed = false; int guard = 0;
                while (!placed && guard++ < 500)
                {
                    bool horizontal = _rng.NextBool();
                    int r = _rng.Next(0, p.Board.Size);
                    int c = _rng.Next(0, p.Board.Size);
                    if (CanPlace(p.Board, r, c, len, horizontal))
                    {
                        Place(p.Board, r, c, len, horizontal);
                        placed = true;
                    }
                }
            }
        }

        private static bool CanPlace(Board board, int r, int c, int length, bool horizontal)
        {
            int dr = horizontal ? 0 : 1;
            int dc = horizontal ? 1 : 0;
            for (int i = 0; i < length; i++)
            {
                int rr = r + dr * i, cc = c + dc * i;
                if (rr < 0 || rr >= board.Size || cc < 0 || cc >= board.Size) return false;
                if (board.Cells[rr, cc].Status != Domain.Enums.CellStatus.Empty) return false;
            }
            return true;
        }


        private static void Place(Board board, int r, int c, int length, bool horizontal)
        {
            var ship = new Ship(length);
            int dr = horizontal ? 0 : 1;
            int dc = horizontal ? 1 : 0;
            for (int i = 0; i < length; i++)
            {
                int rr = r + dr * i, cc = c + dc * i;
                board.Cells[rr, cc].Status = Domain.Enums.CellStatus.Ship;
                board.Cells[rr, cc].ShipId = ship.Id;
                ship.Coordinates.Add(new Coordinate(rr, cc));
            }
            board.Ships.Add(ship);
        }

        private static GameView ToView(Game g)
        {
            static BoardView B(Board b)
            {
                var cells = new List<CellView>(b.Size * b.Size);
                for (int r = 0; r < b.Size; r++)
                    for (int c = 0; c < b.Size; c++)
                        cells.Add(new CellView(r, c, b.Cells[r, c].Status.ToString()));
                return new BoardView(b.Size, cells);
            }
            var host = new PlayerView(g.Host.Id, g.Host.Name, g.Host.Score, B(g.Host.Board));
            var guest = g.Guest is null ? null : new PlayerView(g.Guest.Id, g.Guest.Name, g.Guest.Score, B(g.Guest.Board));
            return new GameView(g.Id, g.Status, g.CurrentTurnPlayerId, host, guest, g.VsBot, g.BotDifficulty);
        }
    }
}
