using CountryQuiz.Infrastructure.Data.Seed;

namespace CountryQuiz.Infrastructure.Data
{
    public class DataSeeder
    {
        private readonly AppDbContext _context;
        private readonly CountrySeeder _country_seeder;
        private readonly CategorySeeder _category_seeder;
        private readonly QuestionSeeder _question_seeder;

        public DataSeeder(AppDbContext context, CountrySeeder country_seeder, CategorySeeder category_seeder, QuestionSeeder question_seeder)
        {
            _context = context;
            _country_seeder = country_seeder;
            _category_seeder = category_seeder;
            _question_seeder = question_seeder;
        }

        public async Task SeedAllAsync()
        {
            await _country_seeder.SeedCountriesAsync();
            await _category_seeder.SeedCategoriesAsync();
            await _question_seeder.SeedQuestionAsync();
        }
    }
}
