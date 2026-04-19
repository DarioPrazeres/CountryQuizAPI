using CountryQuizAPI.Data;
using CountryQuizAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CountryQuizAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionController : ControllerBase
    {
        private readonly AppDbContext _context;
        public QuestionController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public IActionResult GetId(int id)
        {
            var question = _context.Questions
                .Include(q => q.Country)
                .Include(q => q.Category)
                .FirstOrDefault(q => q.Id == id);
            if (question == null)
                return NotFound(new { message = $"Question with ID {id} not found" });
            return Ok(question);
        }
        
        [HttpGet("random")]
        public IActionResult GetBy([FromQuery] string? category = null, [FromQuery] int count = 5)
        {
            //colocar a verificacao de não duplicar 
            var query = _context.Questions
            .Include(q => q.Country)
            .Include(q => q.Category)
            .AsQueryable();

            if (!string.IsNullOrEmpty(category))
                query = query.Where(q => q.Category.Name == category);

            var randomQuestions = query
                .OrderBy(q => Guid.NewGuid())
                .Take(count)
                .ToList();

            if (!randomQuestions.Any())
                return NotFound(new { message = "No questions found for the given criteria" });

            return Ok(randomQuestions);
        }
        
        [HttpPost]
        public IActionResult Create(Question question)
        {
            _context.Questions.Add(question);
            _context.SaveChanges();
            return Ok();
        }   
        
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Question updatedQuestion)
        {
            var existingQuestion = _context.Questions.Find(id);
            if (existingQuestion == null)
                return NotFound(new { message = $"Question with ID {id} not found" });

            _context.Entry(existingQuestion).CurrentValues.SetValues(updatedQuestion);
            existingQuestion.DateUpdate = DateTime.UtcNow;

            _context.SaveChanges();

            return Ok(new { message = "Question updated successfully", data = existingQuestion });
        }
    }
}
