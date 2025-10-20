namespace CountryQuizAPI.Models
{
    public class GameAnswer:ModelBase
    {
        public int Id { get; set; }
        public int GameSessionId { get; set; }
        public GameSession GameSession { get; set; }

        public int QuestionId { get; set; }
        public Question Question { get; set; }

        public string SelectedAnswer { get; set; } = string.Empty;  
        public bool IsCorrect { get; set; } 
        public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;
    }
}
