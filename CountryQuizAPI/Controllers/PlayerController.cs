using CountryQuizAPI.Data;
using CountryQuizAPI.DTO;
using CountryQuizAPI.Models;
using CountryQuizAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace CountryQuizAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlayerController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PlayerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto, [FromServices] JwtService jwtService)
        {
            var player = _context.Players.SingleOrDefault(x => x.Email == dto.Email);
            if (player == null) 
                return Unauthorized("Email or Password invalid!");
            bool IsPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, player.Password);
            if (!IsPasswordValid)
                return Unauthorized("Email or Password invalid!");
            var token = jwtService.GenerateToken(player);
            var response = new LoginReponseDTO
            {
                Token = token,
                Id = player.Id,
                Username = player.UserName,
                Email = player.Email,
            };
            return Ok(response);                
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] Player player)
        {
            if(!ModelState.IsValid) 
                return BadRequest(ModelState);
            player.Password = BCrypt.Net.BCrypt.HashPassword(player.Password);
            _context.Players.Add(player);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = player.Id }, player);
        }
        
        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var player = _context.Players.Find(id);
            if (player == null)
                return NotFound();
            var playerResponse = new
            {
                player.Id,
                player.UserName,
                player.Name,
                player.Email,
                player.AvatarUrl,
                player.Lives,
                player.Score,
                player.Level
            };
            return Ok(playerResponse);
        }
        
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Player updatePlayer)
        {
            var existingPlayer = _context.Players.Find(id);
            if (existingPlayer == null)
                return NotFound(new { message = $"Player with ID {id} not found" });
            _context.Players.Entry(existingPlayer).CurrentValues.SetValues(updatePlayer);
            existingPlayer.DateUpdate = DateTime.UtcNow;
            _context.SaveChanges();
            return Ok(new { message = "Player updated successfully", data = existingPlayer });
        }
        [HttpGet("{id}/status")] 
        public IActionResult GetStatus(int id)
        {
            var player = _context.Players.Find(id);
            //var sessions = _context.GameAnswers.Where(x => x. == id);


            return Ok(new
            {
                userId = player.Id,
                lives = player.Lives,
                level = player.Level,
                score = player.Score,
                nextLifeRechargeAt = player.LastLifeUpdate,
            });
        }
    }
}
