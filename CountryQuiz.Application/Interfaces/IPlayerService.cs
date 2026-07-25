using CountryQuiz.Application.DTO;
using CountryQuiz.Domain.Entities;
using CountryQuizAPI.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.Interfaces
{
    public interface IPlayerService
    {
        Task<Player> GetByIdAsync(Guid id, CancellationToken ct);
        Task<Player> GetStatusAsync(Guid id, CancellationToken ct);
        Task<PlayerResponseDto> UpdateAsync(Guid id, UpdatePlayerDto dto, CancellationToken ct);
    }
}
