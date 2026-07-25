using CountryQuiz.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.Interfaces
{
    public interface IGameSessionsService
    {
        Task<GameSessionDto> StartGameSessionAsync(Guid playerId, CancellationToken ct = default);
        Task<GameSessionDto> GetGameSessionsAsync(int Id, Guid PlayerId, CancellationToken ct = default);
        Task<GameSessionDto> StopGameAsync(int Id, Guid UserId, CancellationToken ct = default);
    }
}
