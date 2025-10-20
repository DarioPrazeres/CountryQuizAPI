using CountryQuizAPI.Data;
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
    }
}
