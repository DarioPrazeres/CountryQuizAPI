using CountryQuiz.Domain.Entities;
using CountryQuiz.Domain.Interfaces;
using CountryQuiz.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Infrastructure.Repositories
{
    public class QuestionRepository : IQuestionRepository
    {
        private readonly AppDbContext _context;

        public QuestionRepository(AppDbContext context) 
        {
            _context = context;
        }
       
        public async Task<Question> GetQuestionByCategoryAsync(int categoryId, CancellationToken ct)
        {
            var question = await _context.Questions
                .Include(q => q.Category)
                .Include(q => q.Country)
                .SingleOrDefaultAsync(q => q.CategoryId == categoryId);
            return question;
        }

        public async Task<Question> GetQuestionByCategoryAsync(string category, CancellationToken ct)
        {
            var question = await _context.Questions
                .Include(q => q.Category)
                .Include(q => q.Country)
                .SingleOrDefaultAsync(q => q.Category.Name == category);
            return question;
        }

        public async Task<List<Question>> GetQuestionsByCategoryAsync(string category, CancellationToken ct)
        {
            var question = await _context.Questions
                .Include(q => q.Category)
                .Include(q => q.Country)
                .Where(q => q.Category.Name == category).ToListAsync();
            return question;
        }

        public async Task<Question> GetQuestionByIdAsync(int id, CancellationToken ct)
        {
            var question = await _context.Questions
                .Include(q => q.Category)
                .Include(q => q.Country)
                .SingleOrDefaultAsync(q => q.Id == id);
            return question;
        }

    }
}
