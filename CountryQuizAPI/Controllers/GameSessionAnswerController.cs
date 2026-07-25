using CountryQuiz.Application.DTO;
using CountryQuiz.Application.Interfaces;
using CountryQuiz.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CountryQuiz.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GameSessionAnswerController : ControllerBase
    {
        private readonly IGameSessionAnswerService _gameSessionService;
        
        public GameSessionAnswerController(IGameSessionAnswerService gameSessionService)
        {
            _gameSessionService = gameSessionService;
        }

        [HttpPost("{idSession}/answers")]
        public async Task<IActionResult> VerifyAnswer(int idSession, [FromBody] GameAnswerDto answer, CancellationToken ct)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            try
            {
                var result = await _gameSessionService.RegisterGameAnswer(userId, idSession, answer, ct);
                return Ok(result);
            }
            catch (GameSessionNotFoundException)
            {
                return NotFound(new { message = "Session not found" });
            }
            catch (PlayerNotFoundException)
            {
                return Unauthorized();
            }
            catch (QuestionNotFoundException)
            {
                return NotFound(new { message = "Question not found" });
            }
            catch (GameSessionIsActiveException)
            {
                return BadRequest(new { message = "This session has already ended" });
            }
        }
    }
}
