using System;

namespace CountryQuizAPI.Models
{
    public class Player:ModelBase
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string? AvatarUrl { get; set; }

        public int TotalGames { get; set; }
        public int TotalCorrectAnswers { get; set; }
        public double AccuracyRate { get; set; }

        public ICollection<GameSession> GameSessions { get; set; }
        public Progress? Progress { get; set; }
    }
}
