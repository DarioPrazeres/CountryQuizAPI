using CountryQuiz.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.Interfaces
{
    public interface IGameSessionAnswerService
    {
        Task<GameAnswerResultDto> RegisterGameAnswer(Guid playerId, int IdSession, GameAnswerDto answer, CancellationToken ct);
    }
}
