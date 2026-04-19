using CountryQuizAPI.Data;
using CountryQuizAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CountryQuizAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GameSessionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public GameSessionsController(AppDbContext context)
        {
            _context = context;
        }
        
        [HttpPost("start")]
        public IActionResult StartGameSession()
        {
            Guid UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var player = _context.Players.Find(UserId);
            if (player == null) return Unauthorized();
            if (player.Lives <= 0) return BadRequest(new { message = "You have no lives left. Wait for recharge!" });
            //player.Lives = -1;

            var session = new GameSession
            {
                PlayerId = player.Id,
                StartedAt = DateTime.UtcNow,
                TotalQuestions = 5,
            };

            _context.GameSessions.Add(session);
            _context.SaveChanges();

            return Ok(new
            {
                sessionId = session.Id,
                UserId = player.Id,
                remainingLives = player.Lives,
                questionsCount = session.TotalQuestions,
                startedAt = session.StartedAt

            });
        }

        [HttpGet("{id}")]
        public IActionResult GetGameSessions(int id)
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var session = _context.GameSessions.FirstOrDefault(s => s.Id == id && s.PlayerId == userId);
            if (session == null) return NotFound(new { message = "Session not found" });
            return Ok(session);
        }

        [HttpPut("{id}/update")]
        public IActionResult Update(int id, [FromBody] GameSession session)
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var existingSession = _context.GameSessions.FirstOrDefault(s => s.Id == id && s.PlayerId == userId);

            existingSession.DateUpdate = DateTime.UtcNow;
            _context.SaveChanges();

            return Ok();
        }

        [HttpGet("{id}/end")]
        public IActionResult StopGame(int id)
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var session = _context.GameSessions.FirstOrDefault(s => s.Id == id && s.PlayerId == userId);
            if (session == null) return NotFound(new { message = "Session Not Found" });
            if (session.FinishedAt == null) return NotFound(new { message = "Session Already Ended" });

            session.FinishedAt = DateTime.Now;
            session.Score = (session.CorrectAnswers * 10) - (session.WrongAnswers * 2);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Session ended",
                sessionId = session.Id,
                totalScore = session.Score,
                correct = session.CorrectAnswers,
                wrong = session.WrongAnswers
            });
        }
    }
}
