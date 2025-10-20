using Microsoft.EntityFrameworkCore;
using CountryQuizAPI.Models;
using System.Text.Json;

namespace CountryQuizAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<CountryBorder> CountryBorders { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<GameSession> GameSessions { get; set; }
        public DbSet<PlayerAnswer> PlayerAnswers { get; set; }
        public DbSet<Leaderboard> Leaderboards { get; set; }
        public DbSet<Progress> Progress { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Chave composta CountryBorder
            modelBuilder.Entity<CountryBorder>()
                .HasKey(cb => new { cb.CountryId, cb.NeighborId });

            modelBuilder.Entity<CountryBorder>()
                .HasOne(cb => cb.Country)
                .WithMany(c => c.Borders)
                .HasForeignKey(cb => cb.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CountryBorder>()
                .HasOne(cb => cb.Neighbor)
                .WithMany()
                .HasForeignKey(cb => cb.NeighborId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Question>()
                .Property(q => q.Options)
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null)
                );
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<ModelBase>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.DateRegister = DateTime.UtcNow;
                    entry.Entity.DateUpdate = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.DateUpdate = DateTime.UtcNow;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }


    }
}
