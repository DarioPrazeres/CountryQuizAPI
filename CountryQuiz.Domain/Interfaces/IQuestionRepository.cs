using CountryQuiz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Domain.Interfaces
{
    public interface IQuestionRepository
    {
        Task<Question> GetQuestionByIdAsync(int id, CancellationToken ct);
        Task<Question> GetQuestionByCategoryAsync(int category, CancellationToken ct); 
        Task<List<Question>> GetQuestionsByCategoryAsync(string category, CancellationToken ct); 
        Task<Question> GetQuestionByCategoryAsync(string category, CancellationToken ct);
    }
}
