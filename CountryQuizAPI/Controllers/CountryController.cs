using CountryQuizAPI.Data;
using CountryQuizAPI.Models;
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
        
        [HttpPost]
        public IActionResult Post(Country country) 
        {
            _context.Countries.Add(country);
            _context.SaveChanges();
            return Ok(country);
        }
        
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Country updatedCountry)
        {
            var existingCountry = _context.Countries.Find(id);
            if (existingCountry == null)
                return NotFound(new { message = $"Country with ID {id} not found" });

            _context.Entry(existingCountry).CurrentValues.SetValues(updatedCountry);
            existingCountry.DateUpdate = DateTime.UtcNow;

            _context.SaveChanges();

            return Ok(new { message = "Country updated successfully", data = existingCountry });
        }

    }
}
