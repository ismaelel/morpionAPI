using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MorpionApi.Data;
using MorpionApi.Models;
using MorpionApi.Services;
using System.Security.Claims;

namespace MorpionApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GameController : ControllerBase
    {
        private readonly GameEngineService _gameEngine;
        private readonly AppIdentityDbContext _context;

        public GameController(GameEngineService gameEngine, AppIdentityDbContext context)
        {
            _gameEngine = gameEngine;
            _context = context;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }

        private string GetUserEmail()
        {
            return User.FindFirstValue(ClaimTypes.Name)
                ?? User.FindFirstValue(ClaimTypes.Email)
                ?? "Joueur Anonyme";
        }

        [HttpPost]
        public ActionResult<Game> StartNewGame()
        {
            var userId = GetUserId();
            return Ok(_gameEngine.CreateGame(userId));
        }

        [HttpGet]
        public ActionResult<Game> GetCurrentGame()
        {
            var userId = GetUserId();
            var game = _gameEngine.GetCurrentGame(userId);

            if (game == null) return NotFound("Aucune partie en cours pour ce joueur.");

            return Ok(game);
        }

        [HttpPost("play")]
        public async Task<ActionResult<Game>> PlayTurn([FromBody] int position)
        {
            var userId = GetUserId();
            var game = _gameEngine.PlayMove(userId, position);

            if (game == null) return BadRequest("Impossible de jouer (partie terminée ou non initiée).");

            
            if (game.Resultat != ' ' && game.Resultat != '?')
            {
                var record = new GameRecord
                {
                    UserId = userId,
                    UserEmail = GetUserEmail(),
                    Resultat = game.Resultat,
                    DatePartie = DateTime.UtcNow
                };

                _context.GameRecords.Add(record);
                await _context.SaveChangesAsync();
            }

            return Ok(game);
        }

        [HttpGet("history/me")]
        public async Task<ActionResult<IEnumerable<GameRecord>>> GetMyHistory()
        {
            var userId = GetUserId();
            var monHistorique = await _context.GameRecords
                                              .Where(g => g.UserId == userId)
                                              .OrderByDescending(g => g.DatePartie)
                                              .ToListAsync();
            return Ok(monHistorique);
        }

        [HttpGet("history/all")]
        public async Task<ActionResult<IEnumerable<GameRecord>>> GetAllHistory()
        {
            var historiqueGlobal = await _context.GameRecords
                                                 .OrderByDescending(g => g.DatePartie)
                                                 .ToListAsync();
            return Ok(historiqueGlobal);
        }
    }
}