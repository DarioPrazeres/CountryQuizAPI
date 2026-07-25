using CountryQuiz.Domain.Entities;
using CountryQuiz.Domain.Exceptions;
using CountryQuiz.Domain.Interfaces;
using CountryQuiz.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CountryQuiz.Infrastructure.Repositories
{
    public class GameSessionsRepository : IGameSessionsRepository
    {
        private readonly AppDbContext _context;

        public GameSessionsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(GameSession Model, CancellationToken ct)
        {
            var sessionExisting = await _context.GameSessions.SingleOrDefaultAsync(p => p.PlayerId == Model.PlayerId && p.IsActive == true);
            if (sessionExisting is not null) throw new GameSessionIsActiveException(sessionExisting.Id);
            _context.GameSessions.Add(Model);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid Id, CancellationToken ct)
        {
            var session = await _context.GameSessions.FindAsync(new object[] { Id }, ct);
            if (session is not null)
                _context.GameSessions.Remove(session);

            await _context.SaveChangesAsync(ct);
        }

        public async Task<GameSession> GetGameSessionsActiveAsync(int Id, CancellationToken ct = default)
        {
            var model = await _context.GameSessions
                .Include(p => p.Player)
                .SingleOrDefaultAsync(s => s.Id == Id && s.IsActive == true);
            if (model is null) return null;
            return model;
        }

        public async Task<GameSession> GetGameSessionsAsync(int Id, Guid playerId, CancellationToken ct = default)
        {
            var model = await _context.GameSessions.SingleOrDefaultAsync(s => s.Id == Id && s.PlayerId == playerId);
            if (model is null) return null;
            return model;
        }
        
        public async Task<GameSession> GetGameSessionsActiveAsync(int Id, Guid playerId, CancellationToken ct = default)
        {
            var model = await _context.GameSessions
                .Include(p => p.Player)
                .SingleOrDefaultAsync(s => s.Id == Id && s.PlayerId == playerId && s.IsActive == true);
            if (model is null) return null;
            return model;
        }
        
        public async Task UpdateAsync(GameSession model, CancellationToken ct)
        {
            _context.Update(model);
            await _context.SaveChangesAsync(ct);
        }

        public Task<List<GameSession>> GetAllGameSessionsByPlayerIdAsync(Guid playerId, CancellationToken ct = default)
        {
            var model = _context.GameSessions.Where(s => s.PlayerId == playerId).ToListAsync();
            return model;
        }
    }
}
