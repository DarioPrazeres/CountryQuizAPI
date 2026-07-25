using CountryQuiz.Application.DTO;
using CountryQuiz.Application.Interfaces;
using CountryQuizAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CountryQuiz.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountryController : ControllerBase
    {
        private readonly ICountryService _countryService;
        public CountryController(ICountryService countryService)
        {
            _countryService = countryService;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var countries = await _countryService.GetAllAsync(ct);
            if(countries.Count == 0) 
                return NotFound();  
            return Ok(countries);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var country = await _countryService.GetByIdAsync(id, ct);
            if (country == null)
                return NotFound(new { message = $"Country with ID {id} not found" });
            return Ok(country);
        }
        
        [HttpGet("search")]
        public async Task<IActionResult> GetByName([FromQuery]string name, CancellationToken ct)
        {
            var country = await _countryService.GetByNameAsync(name, ct);
            if (country == null)
                return NotFound(new { message = $"Country with Name {name} not found" });
            return Ok(country);
        }
        

    }
}
