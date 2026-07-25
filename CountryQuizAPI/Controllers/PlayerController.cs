using CountryQuiz.Application.Interfaces;
using CountryQuiz.Domain.Interfaces;
using CountryQuiz.Infrastructure.Repositories;
using CountryQuizAPI.DTO;
using CountryQuizAPI.Models;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CountryQuiz.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerService _playerService;
        private readonly IConfiguration _configuration;

        public PlayerController(IPlayerService
            playerService,
            IConfiguration configuration)
        {
            _configuration = configuration;
            _playerService = playerService;
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            var player = await _playerService.GetByIdAsync(id, ct);

            if (player is null)
                return NotFound(new { message = "Player not found" });

            return Ok(new
            {
                player.Id,
                player.UserName,
                player.Name,
                player.Email,
                player.AvatarUrl,
                player.Lives,
                player.Score,
                player.Level
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePlayerDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _playerService.UpdateAsync(id, dto, ct); 

            if (updated is null)
                return NotFound(new { message = $"Player with ID {id} not found" });

            return Ok(new { message = "Player updated successfully", data = updated });
        }

        [HttpGet("{id}/status")]
        public async Task<IActionResult> GetStatus(Guid id, CancellationToken ct)
        {
            var player = await _playerService.GetStatusAsync(id, ct);

            if (player == null)
                return NotFound(new { message = "Player not found" });

            return Ok(new
            {
                userId = player.Id,
                lives = player.Lives,
                level = player.Level,
                score = player.Score,
                nextLifeRechargeAt = player.LastLifeUpdate
            });
        }

    }
}