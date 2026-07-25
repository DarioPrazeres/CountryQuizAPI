using CountryQuiz.Application.DTO;
using CountryQuiz.Application.Interfaces;
using CountryQuiz.Domain.Entities;
using CountryQuiz.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CountryQuiz.Application.Services
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _countryRepo;

        public CountryService(ICountryRepository countryRepo)
        {
            _countryRepo = countryRepo;
        }

        public Task AddAsync(CountryDto model, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public async Task<List<CountryDto>> GetAllAsync(CancellationToken ct)
        {
            var result = await _countryRepo.GetAllAsync(ct);
            if (result.Count == 0) return null;
            return MapToDo(result);
        }

        public async Task<CountryDto> GetByIdAsync(int id, CancellationToken ct)
        {
            var result = await _countryRepo.GetByIdAsync(id, ct);
            if (result == null) return null;
            return MapToDo(result);
        }

        public async Task<CountryDto> GetByNameAsync(string name, CancellationToken ct)
        {
            var result = await _countryRepo.GetByNameAsync(name, ct);
            if (result == null) return null;
            return MapToDo(result);
        }

        private List<CountryDto> MapToDo(List<Country> result)
        {
            var list = new List<CountryDto>();
            foreach(var item in result)
            {
                list.Add(MapToDo(item));
            }
            return list;
        }

        private CountryDto MapToDo(Country country) 
        {
            return new CountryDto
            {
                Name = country.Name,
                Capital = country.Capital,
                Region = country.Region,
                Subregion = country.Subregion,
                Population = country.Population,
                FlagUrl = country.FlagUrl,
                Languages = country.Languages,
                Currencies = country.Currencies,
                Territory = country.Territory,
                Code = country.Code,
                Latitude = country.Latitude,
                Longitude = country.Longitude,
            };
        }
    }
}
