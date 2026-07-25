using CountryQuiz.Domain.Entities;
using CountryQuiz.Domain.Interfaces;
using CountryQuiz.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CountryQuiz.Infrastructure.Repositories
{
    public class CountryRepository : ICountryRepository
    {
        private readonly AppDbContext _context;
        public CountryRepository(AppDbContext context) 
        {
            _context = context;
        }
        public async Task AddAsync(Country Model, CancellationToken ct)
        {
            _context.Countries.Add(Model);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Guid Id, CancellationToken ct)
        {
            var session = await _context.GameSessions.FindAsync(new object[] { Id }, ct);
            if (session is not null)
                _context.GameSessions.Remove(session);

            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Country model, CancellationToken ct)
        {
           _context.Update(model);
           await _context.SaveChangesAsync(ct);
        }

        public async Task<Country> GetByIdAsync(int id, CancellationToken ct)
        {
            var country = await _context.Countries.SingleOrDefaultAsync(q => q.Id == id);
            if (country == null)
                return null;
            return country;

        }

        public async Task<Country> GetByNameAsync(string name, CancellationToken ct)
        {
            var country = await _context.Countries.SingleOrDefaultAsync(q => q.Name == name);
            if (country == null)
                return null;
            return country;

        }

        public async Task<List<Country>> GetAllAsync(CancellationToken ct)
        {
            var countries = await _context.Countries.ToListAsync();
            if (countries.Count() == 0)
                return null;
            return countries;  
        }
    }
}
