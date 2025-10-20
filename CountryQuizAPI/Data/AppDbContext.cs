using Microsoft.EntityFrameworkCore;
using CountryQuizAPI.Models;
using System.Text.Json;

namespace CountryQuizAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<CountryBorder> CountryBorders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Chave composta (CountryId + NeighborId)
            modelBuilder.Entity<CountryBorder>()
                .HasKey(cb => new { cb.CountryId, cb.NeighborId });

            // Relação N:N auto-referenciada
            modelBuilder.Entity<CountryBorder>()
                .HasOne(cb => cb.Country)
                .WithMany(c => c.Borders)
                .HasForeignKey(cb => cb.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CountryBorder>()
                .HasOne(cb => cb.Neighbor)
                .WithMany(c => c.Neighbors)
                .HasForeignKey(cb => cb.NeighborId)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
