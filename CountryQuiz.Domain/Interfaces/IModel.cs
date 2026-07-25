using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Domain.Interfaces
{
    public interface IModel<T>
    {
        Task AddAsync(T Model, CancellationToken ct);
        Task UpdateAsync(T model, CancellationToken ct);
        Task DeleteAsync(Guid Id, CancellationToken ct);
    }
}
