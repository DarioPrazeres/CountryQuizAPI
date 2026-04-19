using System;
using System.ComponentModel.DataAnnotations;
using CountryQuizAPI.Utility;

namespace CountryQuizAPI.Models
{
    public class Player:ModelBase
    {
        public Guid Id { get; set; }
        [Required, MaxLength(100)]
        public string UserName { get; set; }
        [Required]
        public string Name { get; set; }
        [Required, DataType(DataType.EmailAddress), EmailAddress]
        public string Email { get; set; }

        [Required]
        [PasswordStrong]
        public string Password { get; set; }
        public string? AvatarUrl { get; set; }

        public int Lives { get; set; } = 5;
        public int Score { get; set; } = 0;
        public int Level { get; set; } = 1;

        public DateTime? LastLifeUpdate { get; set; } = DateTime.UtcNow;

        public int TotalGames { get; set; } = 0;
        public int TotalCorrectAnswers { get; set; } = 0;
        public double AccuracyRate { get; set; } = 0;

        public string? PasswordResetToken { get; set; }
        public DateTime? PasswordResetTokenExpiry { get; set; }
        public ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();
        public ICollection<Progress> Progress { get; set; } = new List<Progress>();
    }
}
