using CountryQuiz.Application.DTO;

namespace CountryQuiz.Application.Interfaces
{
    public interface ICountryService
    {
        Task<CountryDto> GetByIdAsync(int id, CancellationToken ct);
        Task<CountryDto> GetByNameAsync(string name, CancellationToken ct);
        Task<List<CountryDto>> GetAllAsync(CancellationToken ct);
    }
}
