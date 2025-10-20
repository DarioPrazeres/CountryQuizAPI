namespace CountryQuizAPI.Models
{
    public class GameSession:ModelBase
    {
        public int Id { get; set; }
        public int PlayerId { get; set; }
        public Player Player { get; set; }

        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? FinishedAt { get; set; }

        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }

        public ICollection<PlayerAnswer> Answers { get; set; }
    }
}
