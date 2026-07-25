using CountryQuiz.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.Interfaces
{
    public interface IQuestionService
    {
       Task<QuestionDto> GetQuestionByIdAsync(int id, CancellationToken ct);
       Task<QuestionDto> GetQuestionByCategoryAsync(string category, CancellationToken ct);
       Task<QuestionDto> GetQuestionByCategoryAsync(int category, CancellationToken ct);
       Task<List<QuestionDto>> GetQuestionByCategoryRadomAsync(string category, int sessionId, Guid playerId, CancellationToken ct);
    }
}
