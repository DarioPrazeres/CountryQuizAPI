using CountryQuiz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Domain.Interfaces
{
    public interface IGameSessionsRepository: IModel<GameSession>
    {
        Task<GameSession> GetGameSessionsActiveAsync(int Id, Guid playerId, CancellationToken ct = default);
        Task<GameSession> GetGameSessionsActiveAsync(int Id, CancellationToken ct = default);
        Task<GameSession> GetGameSessionsAsync(int Id, Guid playerId, CancellationToken ct = default);
        Task<List<GameSession>> GetAllGameSessionsByPlayerIdAsync(Guid playerId, CancellationToken ct = default);

    }
}
