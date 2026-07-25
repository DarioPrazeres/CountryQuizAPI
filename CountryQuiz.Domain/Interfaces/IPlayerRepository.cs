using CountryQuiz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Domain.Interfaces
{
    public interface IPlayerRepository:IModel<Player>
    {
        Task<Player> GetByEmailAsync(string email, CancellationToken ct = default);
        Task<Player> GetByTokenAsync(string token, CancellationToken ct = default); 
        Task<Player> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Player> GetStatusAsync(Guid id, CancellationToken ct = default);
    }
}
