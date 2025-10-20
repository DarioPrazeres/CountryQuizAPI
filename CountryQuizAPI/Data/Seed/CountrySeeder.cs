using Microsoft.EntityFrameworkCore;
using System.Text.Json.Nodes;
using System.Net.Http.Json;
using Newtonsoft.Json.Linq;
using CountryQuizAPI.Models;

namespace CountryQuizAPI.Data.Seed
{
    public class CountrySeeder
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;

        public CountrySeeder(AppDbContext context)
        {
            _context = context;
            _httpClient = new HttpClient();
        }
        public async Task SeedCountriesAsync()
        {
            if (await _context.Countries.AnyAsync())
            {
                Console.WriteLine("Countries already populated.");
                return;
            }

            Console.WriteLine("Fetching countries from RestCountries API...");

            // Primeira chamada: dados básicos (10 campos)
            var response1 = await _httpClient.GetAsync(
                "https://restcountries.com/v3.1/all?fields=name,population,capital,cca3,flags,region,subregion,latlng,languages,currencies"
            );
            response1.EnsureSuccessStatusCode();
            var content1 = await response1.Content.ReadAsStringAsync();
            var countriesData = JArray.Parse(content1);

            // Segunda chamada: area e borders (4 campos)
            var response2 = await _httpClient.GetAsync(
                "https://restcountries.com/v3.1/all?fields=cca3,borders,area"
            );
            response2.EnsureSuccessStatusCode();
            var content2 = await response2.Content.ReadAsStringAsync();
            var borderData = JArray.Parse(content2);

            // Criar dicionário com area dos países
            var areaDict = borderData.ToDictionary(
                item => item["cca3"]?.ToString(),
                item => item["area"]?.Value<double>()
            );

            var countryList = new List<Country>();

            foreach (var country in countriesData)
            {
                try
                {
                    var name = country["name"]?["common"]?.ToString() ?? "Unknown";
                    var capitalsArray = country["capital"]?.ToObject<List<string>>();
                    var capital = capitalsArray != null && capitalsArray.Any()
                                    ? string.Join(", ", capitalsArray)
                                    : null;
                    var code = country["cca3"]?.ToString();
                    var region = country["region"]?.ToString();
                    var subregion = country["subregion"]?.ToString();
                    var population = country["population"]?.Value<long>() ?? 0;
                    var flagUrl = country["flags"]?["png"]?.ToString();

                    var languages = country["languages"]?.ToObject<Dictionary<string, string>>();
                    var currencies = country["currencies"]?.ToObject<Dictionary<string, object>>();

                    var latlngArray = country["latlng"]?.ToObject<List<double>>();
                    double? latitude = null, longitude = null;

                    if (latlngArray != null && latlngArray.Count == 2)
                    {
                        latitude = latlngArray[0];
                        longitude = latlngArray[1];
                    }

                    // Buscar area do dicionário
                    double? territory = null;
                    if (code != null && areaDict.ContainsKey(code))
                    {
                        territory = areaDict[code];
                    }

                    countryList.Add(new Country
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
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error parsing country: {ex.Message}");
                }
            }

            _context.Countries.AddRange(countryList);
            await _context.SaveChangesAsync();

            Console.WriteLine($"Inserted {countryList.Count} countries successfully!");

            Console.WriteLine("Linking country borders...");

            var countryDict = countryList.ToDictionary(c => c.Code, c => c);
            var borderList = new List<CountryBorder>();

            foreach (var item in borderData)
            {
                var code = item["cca3"]?.ToString();
                var borders = item["borders"]?.ToObject<List<string>>();

                if (code == null || borders == null || !countryDict.ContainsKey(code))
                    continue;

                var country = countryDict[code];

                foreach (var neighborCode in borders)
                {
                    if (countryDict.TryGetValue(neighborCode, out var neighbor))
                    {
                        borderList.Add(new CountryBorder
                        {
                            CountryId = country.Id,
                            NeighborId = neighbor.Id
                        });
                    }
                }
            }

            _context.CountryBorders.AddRange(borderList);
            await _context.SaveChangesAsync();

            Console.WriteLine($"Linked {borderList.Count} country borders successfully!");
        }
    }
}

