using Microsoft.AspNetCore.Mvc;
using MorpionApi.Models;
using MorpionApi.Services;

namespace MorpionApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {
        private readonly GameEngineService _gameEngine;

        public GameController(GameEngineService gameEngine)
        {
            _gameEngine = gameEngine;
        }

        [HttpPost]
        public ActionResult<Game> StartNewGame()
        {
            return Ok(_gameEngine.CreateGame());
        }

        [HttpGet]
        public ActionResult<Game> GetCurrentGame()
        {
            var game = _gameEngine.GetCurrentGame();
            if (game == null) return NotFound("Aucune partie en cours. Créez-en une avec un POST.");

            return Ok(game);
        }

        [HttpPost("play")]
        public ActionResult<Game> PlayTurn([FromBody] int position)
        {
            var game = _gameEngine.PlayMove(position);
            if (game == null) return BadRequest("Impossible de jouer (partie terminée ou non initiée).");

            return Ok(game);
        }
    }
}