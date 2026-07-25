using System.Text.Json.Serialization;

namespace CountryQuiz.Domain.Entities
{
    public class Country:ModelBase
    {
        public int Id { get; private set; } 
        public string Name { get; private set; }
        public string? Capital { get; private set; } 
        public string Region { get; private set; }
        public string Subregion { get; private set; }
        public long Population { get; private set; } = 0;
        public string FlagUrl { get; private set; }
        public string Languages { get; private set; }
        public string Currencies { get; private set; }
        public string? Territory { get; private set; }
        public string? Code { get; private set; }
        public double? Latitude { get; private set; }
        public double? Longitude { get; private set; }

        public ICollection<CountryBorder> Borders { get; private set; } = new List<CountryBorder>();
        public static Country Add(string name, string capital, string region, string code, string subregion, long population, string flagUrl, object languages, object currencies, double? latitude, double? longitude, object territory)
        {
            return new Country
            {
                Name = name,
                Capital = capital,
                Region = region,
                Code = code,
                Subregion = subregion,
                Population = population,
                FlagUrl = flagUrl,
                Languages = languages != null ? System.Text.Json.JsonSerializer.Serialize(languages) : null,
                Currencies = currencies != null ? System.Text.Json.JsonSerializer.Serialize(currencies) : null,
                Latitude = latitude,
                Longitude = longitude,
                Territory = territory.ToString()
            };
        }
    }
}
