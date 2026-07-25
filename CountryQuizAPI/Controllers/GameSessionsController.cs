using CountryQuiz.Application.DTO;
using CountryQuiz.Application.Interfaces;
using CountryQuiz.Domain.Entities;
using CountryQuiz.Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CountryQuiz.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GameSessionsController : ControllerBase
    {
        private readonly IGameSessionsService _gameSessions;
        public GameSessionsController(IGameSessionsService gameSessions)
        {
            _gameSessions = gameSessions;
        }
        
        [HttpPost("start")]
        public async Task<IActionResult> StartGameSession(CancellationToken ct)
        {
            Guid UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            try
            {
                var session = await _gameSessions.StartGameSessionAsync(UserId, ct);
                return Ok(session);
            }
            catch (SemVidasDisponiveisException)
            {
                return BadRequest(new { message = "You have no lives left. wait for recharge!" });
            }
            catch (PlayerNotFoundException)
            {
                return Unauthorized();
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetGameSessions(int id)
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            try
            {
                var session = await _gameSessions.GetGameSessionsAsync(id, userId);
                return Ok(session);
            }
            catch (GameSessionNotFoundException)
            {
                return NotFound(new { message = "Session not found" });
            }
        }

        [HttpGet("{id}/end")]
        public async Task<IActionResult> StopGame(int id, CancellationToken ct)
        {
            Guid UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            try
            {
                var session = await _gameSessions.StopGameAsync(id, UserId, ct);
                return Ok(session);
            }
            catch (PlayerNotFoundException)
            {
                return Unauthorized();
            }
        }
    }
}
