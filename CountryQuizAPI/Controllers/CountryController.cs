using CountryQuizAPI.Data;
using Microsoft.AspNetCore.Mvc;

namespace CountryQuizAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountryController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CountryController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var countries = _context.Countries.ToList();
            return Ok(countries);
        }
        [HttpGet("{id}")]
        public IActionResult GetId(int id)
        {
            var country = _context.Countries.Find(id);
            if (country == null)
                return NotFound(new { message = $"Country with ID {id} not found" });
            return Ok(country);
        }
        [HttpGet("search")]
        public IActionResult GetBy([FromQuery]string name)
        {
            var country = _context.Countries.FirstOrDefault(q => q.Name == name); 
            if (country == null)
                return NotFound(new { message = $"Country with Name {name} not found" });
            return Ok(country);
        }
    }
}
