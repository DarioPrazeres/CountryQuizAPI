using CountryQuiz.Application.DTO;
using CountryQuiz.Application.Interfaces;
using CountryQuiz.Domain.Entities;
using CountryQuiz.Domain.Exceptions;
using CountryQuiz.Domain.Interfaces;
using System.Reflection;

namespace CountryQuiz.Application.Services
{
    public class GameSessionsService : IGameSessionsService
    {
        private readonly IGameSessionsRepository _gameSessionsRepository;
        private readonly IPlayerRepository _playerRepo;
        private readonly IClock _clock;

        public GameSessionsService(IGameSessionsRepository gameSessionsRepository, IPlayerRepository playerRepo, IClock clock)
        {
            _playerRepo = playerRepo;
            _gameSessionsRepository = gameSessionsRepository;
            _clock = clock;
        }

        public async Task<GameSessionDto> GetGameSessionsAsync(int Id, Guid PlayedId, CancellationToken ct = default)
        {
            var session = await _gameSessionsRepository.GetGameSessionsAsync(Id, PlayedId, ct);
            if (session == null)
                throw new GameSessionNotFoundException(Id);
            return MapToDto(session);
        }

        public async Task<GameSessionDto> StartGameSessionAsync(Guid playerId, CancellationToken ct = default)
        {
            var player = await _playerRepo.GetByIdAsync(playerId, ct);
            if (player == null)
                throw new PlayerNotFoundException(playerId);
            player.ConsumirVida();
            await _playerRepo.UpdateAsync(player, ct);

            var session = GameSession.StartGameSession(playerId, player.Level);
            session.IniciarPergunta(_clock);
            await _gameSessionsRepository.AddAsync(session, ct);
            return new GameSessionDto
            {
                Id = session.Id,
                PlayerId = session.PlayerId,
                StartedAt = session.StartedAt,
                TotalQuestions = session.TotalQuestions
            };
        }

        public async Task<GameSessionDto> StopGameAsync(int Id, Guid UserId, CancellationToken ct = default)
        {
            var session = await _gameSessionsRepository.GetGameSessionsActiveAsync(Id, UserId, ct);
            var player = session.Player;
            if(session is null)
                throw new GameSessionNotFoundException(Id);

            session.StopGame();
            await _gameSessionsRepository.UpdateAsync(session, ct);
            return MapToDto(session);
        }
        
        private GameSessionDto MapToDto(GameSession session)
        {
            return new GameSessionDto
            {
                Id = session.Id,
                PlayerId = session.PlayerId,
                StartedAt = session.StartedAt,
                FinishedAt = session.FinishedAt,
                Score = session.Score,
                TotalQuestions = session.TotalQuestions,
                CorrectAnswers = session.CorrectAnswers,
                WrongAnswers = session.WrongAnswers,
                IsActive = session.IsActive,
            };
        }
    }
}
