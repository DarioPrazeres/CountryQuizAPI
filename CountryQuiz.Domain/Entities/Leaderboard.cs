namespace CountryQuiz.Domain.Entities
{
    public class Leaderboard:ModelBase
    {
        public int Id { get; set; }
        public int PlayerId { get; set; }
        public Player Player { get; set; }

        public int TotalScore { get; set; }
        public int TotalGames { get; set; }
        public double AccuracyRate { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
