using CountryQuizAPI.Data;
using CountryQuizAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CountryQuizAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameSessionAnswerController : ControllerBase
    {
        private readonly AppDbContext _context;
        
        public GameSessionAnswerController(AppDbContext context)
        {
            _context = context;
        }
        
        //public IActionResult Index()
        //{
        //    return Ok();
        //}

        [HttpPost("{idSession}/answers")]
        public  IActionResult VerifyAnswer(int idSession, [FromBody] GameAnswer answers)
        {
            Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var question = _context.Questions.Find(answers.QuestionId);
            var player = _context.Players.Find(userId);
            var session = _context.GameSessions.FirstOrDefault(x => x.Id ==answers.GameSessionId && x.IsActive == true);
            if (session == null) return NotFound(new { message = "Session not found" });

            if (question.CorrectAnswer == answers.SelectedAnswer)
            {
                answers.IsCorrect = true;
                session.Score++;
                session.CorrectAnswers++;
            }
            else
            {
                player.Lives--;
                session.CorrectAnswers++;
                answers.IsCorrect = false;
            }                 

            _context.GameAnswers.Add(answers);
            _context.SaveChanges();
            return Ok(new {
                correct= answers.IsCorrect,
                remainingLives= player.Lives,
                nextLifeRechargeIn= player.LastLifeUpdate,
                currentSessionScore= session.Score,
                level = player.Level
            });
        }
    }
}
