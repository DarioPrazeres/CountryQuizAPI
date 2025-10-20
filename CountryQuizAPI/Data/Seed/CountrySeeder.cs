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
            if(await _context.Countries.AnyAsync())
            {
                Console.WriteLine("Countries already populated.");
                return;
            }
            Console.WriteLine("Fetching countries from RestCountries API...");
            var response = await _httpClient.GetAsync("https://restcountries.com/v3.1/all");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var countries = JArray.Parse(content);

            var countryList = new List<Country>();

            foreach (var country in countries)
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
                    var population = (long)country["population"];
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
                        Longitude = longitude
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
            foreach(var item in countries) 
            {
                var code = item["cca3"]?.ToString();
                var borders = item["borders"]?.ToObject<List<string>>();

                if (code == null || borders == null) continue;

                var country = await _context.Countries.FirstOrDefaultAsync(c => c.Code == code);
                if (country == null) continue;

                foreach (var neighborCode in borders)
                {
                    var neighbor = await _context.Countries.FirstOrDefaultAsync(c => c.Code == neighborCode);
                    if (neighbor != null)
                    {
                        _context.CountryBorders.Add(new CountryBorder
                        {
                            CountryId = country.Id,
                            NeighborId = neighbor.Id
                        });
                    }
                }
            }

        }
    }
}
