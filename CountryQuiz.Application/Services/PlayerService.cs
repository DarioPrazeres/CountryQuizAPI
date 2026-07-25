using CountryQuiz.Application.DTO;
using CountryQuiz.Application.Interfaces;
using CountryQuiz.Domain.Entities;
using CountryQuiz.Domain.Interfaces;
using CountryQuizAPI.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.Services
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _repo;

        public PlayerService(IPlayerRepository repo) 
        {
            _repo = repo;
        }

        public async Task<Player> GetByIdAsync(Guid id, CancellationToken ct)
        {
            if (id == Guid.Empty)
                return null;
            var player = await _repo.GetByIdAsync(id, ct);
            return player;  
        }

        public Task<Player> GetStatusAsync(Guid id, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<PlayerResponseDto> UpdateAsync(Guid id, UpdatePlayerDto dto, CancellationToken ct)
        {
            var player = await _repo.GetByIdAsync(id, ct);
            if (player == null)
                return null;
            player.AtualizarPerfil(dto.UserName, dto.Name, dto.AvatarUrl);
            await _repo.UpdateAsync(player, ct);
            return new PlayerResponseDto
            {
                Id = player.Id,
                UserName = player.UserName,
                Name = player.Name,
                Email = player.Email,
                AvatarUrl = player.AvatarUrl,
                Lives = player.Lives,
                Score = player.Score,
                Level = player.Level
            };
        }
    }
}
