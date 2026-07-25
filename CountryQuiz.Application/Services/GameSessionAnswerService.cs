using CountryQuiz.Application.DTO;
using CountryQuiz.Application.Interfaces;
using CountryQuiz.Domain.Exceptions;
using CountryQuiz.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.Services
{
    public class GameSessionAnswerService : IGameSessionAnswerService
    {
        private readonly IGameSessionsRepository _gameSessionsRepository;
        private readonly IQuestionRepository _questionRepository;
        private readonly IPlayerRepository _playerRepository;
        private readonly IClock _clock;

        public GameSessionAnswerService(IGameSessionsRepository gameSessionsRepository, IQuestionRepository questionRepository, IPlayerRepository playerRepository, IClock clock)
        {
            _gameSessionsRepository = gameSessionsRepository;
            _questionRepository = questionRepository;
            _playerRepository = playerRepository;
            _clock = clock;
        }

        public async Task<GameAnswerResultDto> RegisterGameAnswer(Guid playerId, int IdSession, GameAnswerDto answer, CancellationToken ct)
        {
            var player = await _playerRepository.GetByIdAsync(playerId, ct);
            if (player is null)
                throw new PlayerNotFoundException(playerId);

            var question = await _questionRepository.GetQuestionByIdAsync(answer.QuestionId, ct);
            if (question is null)
                throw new QuestionNotFoundException(answer.QuestionId);

            var session = await _gameSessionsRepository.GetGameSessionsActiveAsync(IdSession, playerId, ct);
            if (session is null)
                throw new GameSessionNotFoundException(session.Id);

            var IsCorrectAnswer = question.CorrectAnswer == answer.SelectedAnswer;
            session.RegisterAnswer(answer.QuestionId, answer.SelectedAnswer, IsCorrectAnswer, _clock);
            var answerRegister = session.Answers.Last();

            if (!answer.IsCorrect)
                player.PerderVida();

            if (session.TodasPerguntasRespondidas)
                session.StopGame();
            else
                session.IniciarPergunta(_clock);

            await _gameSessionsRepository.UpdateAsync(session, ct);
            await _playerRepository.UpdateAsync(player, ct);

            return new GameAnswerResultDto
            {
                Correct = answerRegister.IsCorrect,
                RemainingLives = player.Lives,
                NextLifeRechargeAt = player.ProximaRecargaVidaEm(),
                CurrentSessionScore = session.Score,
                Level = player.Level,
                SessionFinished = !session.IsActive,
            };
        }

    }
}
