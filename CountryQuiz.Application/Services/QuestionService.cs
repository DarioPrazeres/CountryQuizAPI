using CountryQuiz.Application.DTO;
using CountryQuiz.Application.Interfaces;
using CountryQuiz.Domain.Entities;
using CountryQuiz.Domain.Exceptions;
using CountryQuiz.Domain.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly IQuestionRepository _questionRepo;
        private readonly IGameSessionsRepository _gameSessionRepo;

        public QuestionService(IQuestionRepository questionRepo, IGameSessionsRepository gameSessionRepo) 
        {
            _questionRepo = questionRepo;
            _gameSessionRepo = gameSessionRepo;
        }        
        
        public async Task<QuestionDto> GetQuestionByCategoryAsync(int categoryId, CancellationToken ct)
        {
            var question = await _questionRepo.GetQuestionByCategoryAsync(categoryId, ct);
            if (question == null) return null;
            return MapToDo(question);
        }

        public async Task<QuestionDto> GetQuestionByCategoryAsync(string category, CancellationToken ct)
        {
            var question = await _questionRepo.GetQuestionByCategoryAsync(category, ct);
            if (question == null) return null;
            return MapToDo(question);
        }

        public async Task<List<QuestionDto>> GetQuestionByCategoryRadomAsync(string category, int sessionId,Guid playerId, CancellationToken ct)
        {
            var session = await _gameSessionRepo.GetGameSessionsActiveAsync(sessionId, playerId, ct);
            if (session is null) 
                throw new GameSessionIsActiveException(sessionId);

            var questions = await _questionRepo.GetQuestionsByCategoryAsync(category, ct);
            if (questions == null) 
                return null;
            var randomQuestions = questions.OrderBy(q => Guid.NewGuid()).Take(session.TotalQuestions).ToList();
            return MapToDo(randomQuestions);
        }

        public async Task<QuestionDto> GetQuestionByIdAsync(int id, CancellationToken ct)
        {
            var question = await _questionRepo.GetQuestionByIdAsync(id, ct);
            if (question == null) return null;
            return MapToDo(question);
        }

        private List<QuestionDto> MapToDo(List<Question> questions)
        {
            var result = new List<QuestionDto>();
            foreach (var question in questions)
            {
                result.Add(MapToDo(question));
            }
            return result;
        }
            

        private QuestionDto MapToDo(Question model) 
        {
            return new QuestionDto
            {
                Id = model.Id,
                TextEn = model.TextEn,
                TextPt = model.TextPt,
                Options = model.Options,
                CountryId = model.CountryId,
                CategoryId = model.CategoryId,
                Difficulty = model.Difficulty,
            };
        }
    }
}
