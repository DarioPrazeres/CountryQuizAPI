using CountryQuizAPI.Models;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace CountryQuizAPI.Data.Seed
{
    public class QuestionSeeder
    {
        private readonly AppDbContext _context;

        public QuestionSeeder(AppDbContext context)
        {
            _context = context;
        }
        public async Task SeedQuestionAsync()
        {
            if (await _context.Questions.AnyAsync())
            {
                Console.WriteLine("Questions already populated.");
                return;
            }
            var countries = _context.Countries.Include(c => c.Borders).ThenInclude(b => b.Neighbor);
            var categories = _context.Categories;

            if (!countries.Any() || !categories.Any())
            {
                Console.WriteLine("Countries or Categories missing. Run other seeders first.");
                return;
            }

            var questions = new List<Question>();
            var random = new Random();

            var cointriesList = await countries.ToListAsync();
            var categoriesList = await categories.ToListAsync();


            foreach (var country in cointriesList)
            {
                //1 - CAPITAL
                if (!string.IsNullOrWhiteSpace(country.Capital))
                {
                    // Se Capital for um array JSON, deserializa
                    List<string> capitals;
                    try
                    {
                        capitals = System.Text.Json.JsonSerializer.Deserialize<List<string>>(country.Capital);
                        if (capitals == null || !capitals.Any())
                        {
                            capitals = new List<string> { country.Capital };
                        }
                    }
                    catch
                    {
                        capitals = new List<string> { country.Capital };
                    }

                    // Cria uma pergunta para cada capital
                    foreach (var capital in capitals.Where(c => !string.IsNullOrWhiteSpace(c)))
                    {
                        var options = countries
                            .AsEnumerable()
                            .OrderBy(x => random.Next())
                            .Take(3)
                            .Select(x => x.Capital)
                            .Where(x => !string.IsNullOrEmpty(x))
                            .ToList();

                        options.Add(capital);
                        options = options.Distinct().OrderBy(x => random.Next()).ToList();

                        questions.Add(new Question
                        {
                            TextEn = capitals.Count > 1
                                ? $"What is one of the capitals of {country.Name}?"
                                : $"What is the capital of {country.Name}?",
                            TextPt = capitals.Count > 1
                                ? $"Qual é uma das capitais de {country.Name}?"
                                : $"Qual é a capital de {country.Name}?",
                            CorrectAnswer = capital,
                            Options = options,
                            CountryId = country.Id,
                            CategoryId = categories.First(c => c.Name == "Capitals").Id
                        });
                    }
                }

                //2 - FLAG
                if (!string.IsNullOrWhiteSpace(country.FlagUrl))
                {
                    var options = countries
                        .AsEnumerable()
                        .OrderBy(x => random.Next())
                        .Take(3)
                        .Select(x => x.Name)
                        .ToList();

                    options.Add(country.Name);
                    options = options.OrderBy(x => random.Next()).ToList();

                    questions.Add(new Question
                    {
                        TextEn = "Which country does this flag belong to?",
                        TextPt = "A que país pertence esta bandeira?",
                        CorrectAnswer = country.Name,
                        Options = options,
                        CountryId = country.Id,
                        CategoryId = categories.First(c => c.Name == "Flags").Id
                    });
                }

                // 3️- REGION
                if (!string.IsNullOrWhiteSpace(country.Region))
                {
                    var allRegions = new List<string>{"Africa", "Asia", "North America", "South America", "Antarctica", "Europe", "Oceania" };

                    if (!allRegions.Contains(country.Region))
                        allRegions.Add(country.Region);

                    var options = allRegions
                        .OrderBy(x => random.Next())
                        .Distinct()
                        .Take(4)
                        .ToList();

                    if (!options.Contains(country.Region))
                        options[random.Next(options.Count)] = country.Region;

                    questions.Add(new Question
                    {
                        TextEn = $"Which region is {country.Name} located in?",
                        TextPt = $"Em que região se localiza {country.Name}?",
                        CorrectAnswer = country.Region,
                        Options = options.OrderBy(x => random.Next()).ToList(),
                        CountryId = country.Id,
                        CategoryId = categories.First(c => c.Name == "Regions").Id,
                        Difficulty = DifficultyLevel.Easy
                    });
                }

                // 4️- POPULATION
                if (country.Population > 0)
                {
                    var similar = countries
                        .OrderBy(x => Math.Abs(x.Population - country.Population))
                        .Take(3)
                        .Select(x => x.Population.ToString())
                        .ToList();

                    similar.Add(country.Population.ToString());
                    similar = similar.OrderBy(x => random.Next()).ToList();

                    questions.Add(new Question
                    {
                        TextEn = $"What is the population of {country.Name} (approx)?",
                        TextPt = $"Qual é a população aproximada de {country.Name}?",
                        CorrectAnswer = country.Population.ToString(),
                        Options = similar,
                        CountryId = country.Id,
                        CategoryId = categories.First(c => c.Name == "Population").Id,
                        Difficulty = DifficultyLevel.Hard
                    });
                }

                // 5️- CURRENCIES
                if (!string.IsNullOrWhiteSpace(country.Currencies))
                {
                    var currencies = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(country.Currencies);
                    if (currencies != null && currencies.Any())
                    {
                        foreach (var currency in currencies.Keys)
                        {
                            var allCurrencies = cointriesList
                                .Where(x => !string.IsNullOrWhiteSpace(x.Currencies))
                                .OrderBy(x => random.Next())
                                .Take(10)
                                .Select(x => x.Currencies)
                                .ToList();

                            var options = allCurrencies
                                .Select(x =>
                                {
                                    var c = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(x);
                                    return c?.Keys.FirstOrDefault();
                                })
                                .Where(x => !string.IsNullOrEmpty(x))
                                .Distinct()
                                .Take(3)
                                .ToList();

                            options.Add(currency);
                            options = options.Distinct().OrderBy(x => random.Next()).ToList();

                            questions.Add(new Question
                            {
                                TextEn = currencies.Count > 1
                                    ? $"Which is one of the currencies used in {country.Name}?"
                                    : $"Which currency is used in {country.Name}?",
                                TextPt = currencies.Count > 1
                                    ? $"Qual é uma das moedas usadas em {country.Name}?"
                                    : $"Qual é a moeda usada em {country.Name}?",
                                CorrectAnswer = currency,
                                Options = options,
                                CountryId = country.Id,
                                CategoryId = categories.First(c => c.Name == "Currencies").Id,
                                Difficulty = DifficultyLevel.Medium
                            });
                        }
                    }
                }

                // 6️- LANGUAGES
                if (!string.IsNullOrWhiteSpace(country.Languages))
                {
                    var languages = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(country.Languages);
                    if (languages != null && languages.Any())
                    {
                        foreach (var lang in languages.Values)
                        {
                            var allLanguages = cointriesList
                                .Where(x => !string.IsNullOrWhiteSpace(x.Languages))
                                .OrderBy(x => random.Next())
                                .Take(10)
                                .Select(x => x.Languages)
                                .ToList();

                            var options = allLanguages
                                .Select(x =>
                                {
                                    var l = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(x);
                                    return l?.Values.FirstOrDefault();
                                })
                                .Where(x => !string.IsNullOrEmpty(x))
                                .Distinct()
                                .Take(3)
                                .ToList();

                            options.Add(lang);
                            options = options.Distinct().OrderBy(x => random.Next()).ToList();

                            questions.Add(new Question
                            {
                                TextEn = languages.Count > 1
                                    ? $"What is one of the official languages of {country.Name}?"
                                    : $"What is the official language of {country.Name}?",
                                TextPt = languages.Count > 1
                                    ? $"Qual é uma das línguas oficiais de {country.Name}?"
                                    : $"Qual é a língua oficial de {country.Name}?",
                                CorrectAnswer = lang,
                                Options = options,
                                CountryId = country.Id,
                                CategoryId = categories.First(c => c.Name == "Languages").Id,
                                Difficulty = DifficultyLevel.Easy
                            });
                        }
                    }
                }

                // 7️- SUBREGIONS
                if (!string.IsNullOrWhiteSpace(country.Subregion))
                {
                    var subregions = countries
                        .AsEnumerable()
                        .Where(x => !string.IsNullOrWhiteSpace(x.Subregion))
                        .Select(x => x.Subregion)
                        .Distinct()
                        .Take(5)
                        .OrderBy(x => random.Next())
                        .ToList();

                    subregions.Add(country.Subregion);
                    subregions = subregions.Distinct().OrderBy(x => random.Next()).ToList();

                    questions.Add(new Question
                    {
                        TextEn = $"Which subregion does {country.Name} belong to?",
                        TextPt = $"A que sub-região pertence {country.Name}?",
                        CorrectAnswer = country.Subregion!,
                        Options = subregions,
                        CountryId = country.Id,
                        CategoryId = categories.First(c => c.Name == "Subregions").Id,
                        Difficulty = DifficultyLevel.Medium
                    });
                }

                // 8️- AREA
                if (!string.IsNullOrWhiteSpace(country.Territory))
                {
                    var areas = countries
                        .AsEnumerable()
                        .Where(x => !string.IsNullOrWhiteSpace(x.Territory))
                        .Select(x => x.Territory)
                        .Distinct()
                        .Take(3)
                        .OrderBy(x => random.Next())
                        .ToList();

                    areas.Add(country.Territory);
                    areas = areas.Distinct().OrderBy(x => random.Next()).ToList();

                    questions.Add(new Question
                    {
                        TextEn = $"How big is {country.Name} in terms of land area?",
                        TextPt = $"Qual é a dimensão territorial de {country.Name}?",
                        CorrectAnswer = country.Territory,
                        Options = areas,
                        CountryId = country.Id,
                        CategoryId = categories.First(c => c.Name == "Area").Id,
                        Difficulty = DifficultyLevel.Hard
                    });
                }

                // 9️- BORDERS
                if (country.Borders != null && country.Borders.Any())
                {
                    var borderNames = country.Borders
                        .AsEnumerable()
                        .Select(b => b.Neighbor.Name)
                        .Where(n => !string.IsNullOrEmpty(n))
                        .ToList();

                    foreach (var borderCountry in borderNames)
                    {
                        var options = countries
                            .AsEnumerable()
                            .Where(c => c.Id != country.Id && !borderNames.Contains(c.Name))
                            .OrderBy(_ => random.Next())
                            .Take(3)
                            .Select(c => c.Name)
                            .ToList();

                        options.Add(borderCountry);
                        options = options.Distinct().OrderBy(_ => random.Next()).ToList();

                        questions.Add(new Question
                        {
                            TextEn = $"Which of these countries shares a border with {country.Name}?",
                            TextPt = $"Qual destes países faz fronteira com {country.Name}?",
                            CorrectAnswer = borderCountry,
                            Options = options,
                            CountryId = country.Id,
                            CategoryId = categories.First(c => c.Name == "Borders").Id,
                            Difficulty = DifficultyLevel.Hard
                        });
                    }
                }

                // 10- MAP
                var optionsMap = await _context.Countries
                    .Where(x => x.Id != country.Id && !string.IsNullOrEmpty(x.Name))
                    .OrderBy(x => EF.Functions.Random())  
                    .Take(3)
                    .Select(x => x.Name)
                    .ToListAsync();
                optionsMap.Add(country.Name);
                optionsMap = optionsMap
                    .Distinct()
                    .OrderBy(_ => random.Next())
                    .ToList();
                questions.Add(new Question
                {
                    TextEn = $"Which country does the highlighted territory on this map belong to?",
                    TextPt = $"A que país pertence o território destacado neste mapa?",
                    CorrectAnswer = country.Name,
                    Options = optionsMap,
                    CountryId = country.Id,
                    CategoryId = categories.First(c => c.Name == "Map").Id,
                    Difficulty = DifficultyLevel.Medium
                });
            }

            await _context.Questions.AddRangeAsync(questions);
            await _context.SaveChangesAsync();

            Console.WriteLine($" Inserted {questions.Count} questions successfully!");
        }
    }
}