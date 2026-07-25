using CountryQuiz.Domain.Entities;
using CountryQuiz.Domain.Exceptions;
using CountryQuiz.Domain.Interfaces;
using CountryQuiz.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Infrastructure.Repositories
{
    public class PlayerRepository : IPlayerRepository
    {
        private readonly AppDbContext _context;

        public PlayerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Player> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            var player = await _context.Players.SingleOrDefaultAsync(x => x.Email == email);
            return player;
        }

        public async Task AddAsync(Player player, CancellationToken ct)
        {
            if (await _context.Players.AnyAsync(p => p.Email == player.Email))
                throw new EmailJaRegistadoException(player.Email);
            _context.Players.Add(player);
            await _context.SaveChangesAsync();       
        }

        public async Task DeleteAsync(Guid Id, CancellationToken ct)
        {
            _context.Remove(Id);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Player player, CancellationToken ct)
        {
            await _context.SaveChangesAsync(ct);
        }

        public async Task<Player> GetByTokenAsync(string token, CancellationToken ct = default)
        {
            var player = await _context.Players.SingleOrDefaultAsync(x => x.PasswordResetToken == token);
            return player;
        }

        public async Task<Player> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var player = await _context.Players
                .SingleOrDefaultAsync(x => x.Id == id);
            return player;
        }

        public Task<Player> GetStatusAsync(Guid id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> PlayerHasLives(Guid PlayerId)
        {
            var player = await _context.Players.SingleOrDefaultAsync(x => x.Id == PlayerId);
            return player.Lives > 0;
        }
    }
}
