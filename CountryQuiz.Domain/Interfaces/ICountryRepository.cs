using CountryQuiz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Domain.Interfaces
{
    public interface ICountryRepository:IModel<Country>
    {
        Task<Country> GetByIdAsync(int id, CancellationToken ct);
        Task<Country> GetByNameAsync(string name, CancellationToken ct);
        Task<List<Country>> GetAllAsync(CancellationToken ct);
    }
}
