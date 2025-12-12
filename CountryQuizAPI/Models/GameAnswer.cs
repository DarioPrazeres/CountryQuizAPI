using System.ComponentModel.DataAnnotations;

namespace CountryQuizAPI.Models
{
    public class GameAnswer:ModelBase
    {
        public int Id { get; set; }
        [Required]
        public int GameSessionId { get; set; }
        [Required]
        public int QuestionId { get; set; }
        [Required]
        public string SelectedAnswer { get; set; } = string.Empty;
        [Required]
        public bool IsCorrect { get; set; } 
        public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;
        public Question Question { get; set; }
        public GameSession GameSession { get; set; }
    }
}
