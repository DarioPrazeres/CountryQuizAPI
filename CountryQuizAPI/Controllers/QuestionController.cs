using CountryQuiz.Application.DTO;
using CountryQuiz.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CountryQuiz.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionController : ControllerBase
    {
        private readonly IQuestionService _questionService;
        public QuestionController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var  question = await _questionService.GetQuestionByIdAsync(id, ct);
            if (question == null)
                return NotFound(new { message = $"Question with ID {id} not found" });
            return Ok(question);
        }
        
        [HttpGet("random")]
        public async Task<IActionResult> GetQuestionBy([FromQuery] int SessionId, string? category = null, CancellationToken ct=default)
        {
            Guid UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (!string.IsNullOrEmpty(category))
                return BadRequest("Category is Empty");
            var randomQuestions = await _questionService.GetQuestionByCategoryRadomAsync(category, SessionId, UserId, ct);

            if (randomQuestions.Count() == 0)
                return NotFound(new { message = "No questions found for the given criteria" });

            return Ok(randomQuestions);
        }
    }
}
