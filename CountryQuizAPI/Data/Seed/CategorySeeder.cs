using Microsoft.EntityFrameworkCore;
using System.Text.Json.Nodes;
using System.Net.Http.Json;
using Newtonsoft.Json.Linq;
using CountryQuizAPI.Models;
using System.Reflection.Emit;

namespace CountryQuizAPI.Data.Seed
{
    public class CategorySeeder
    {
        private readonly AppDbContext _context;

        public CategorySeeder(AppDbContext context)
        {
            _context = context;
        }

        public async Task SeedCategoriesAsync()
        {
            if (await _context.Categories.AnyAsync())
            {
                Console.WriteLine("Categories already populated.");
                return;
            }
            var categories = new List<Category>();
            try
            {
                categories.Add(new Category { Id = 1, Name = "Flags", Description = "Identify the country's flag" } );
                categories.Add(new Category { Id = 2, Name = "Capitals", Description = "Guess the capital of the country" });
                categories.Add(new Category { Id = 3, Name = "Population", Description = "Compare populations between countries" });
                categories.Add(new Category { Id = 4, Name = "Regions", Description = "Guess which region the country belongs to" });
                categories.Add(new Category { Id = 5, Name = "Currencies", Description = "Discover the currency used in the country" });
                categories.Add(new Category { Id = 6, Name = "Languages", Description = "Identify the official language of the country" });
                categories.Add(new Category { Id = 7, Name = "Subregions", Description = "Identify the correct subregion of the country" });
                categories.Add(new Category { Id = 8, Name = "Area", Description = "Guess which country has a larger land area" });
                categories.Add(new Category { Id = 9, Name = "Borders", Description = "Find out which countries share borders" });
                categories.Add(new Category { Id = 10, Name = "Map", Description = "Guess the country's location on the world map" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing category: {ex.Message}");
            }

            _context.Categories.AddRange(categories);
            await _context.SaveChangesAsync();

            Console.WriteLine($"Inserted {categories.Count} countries successfully!");

        }
    }
}
