namespace CountryQuizAPI.Models
{
    public class Question:ModelBase
    {
        public int Id { get; set; } 
        public string Text { get; set; }
        public string CorrectAnswer { get; set; }
        public List<string> Options { get; set; }

        public int CountryId { get; set; }
        public Country Country { get; set; }
        public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Easy;
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public ICollection<PlayerAnswer>? PlayerAnswers { get; set; }
    }
}
