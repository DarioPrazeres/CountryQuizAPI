using System.Diagnostics.Metrics;

namespace CountryQuiz.Domain.Entities
{
    public class Question:ModelBase
    {
        public int Id { get; private set; } 
        public string TextEn { get; private set; }
        public string TextPt { get; private set; }
        public string CorrectAnswer { get; private set; }
        public List<string> Options { get; private set; }
        public int CountryId { get; private set; }
        public Country Country { get; private set; }
        public DifficultyLevel Difficulty { get; private set; } = DifficultyLevel.Easy;
        public int CategoryId { get; private set; }
        public Category Category { get; private set; }

        public static Question Add(string TextEn, string TextPt, string CorrectAnswer, List<string> OptiosAnswers, int CountrId, int CategoryId, DifficultyLevel level = DifficultyLevel.Easy)
        {
            return new Question
            {
                TextEn = TextEn,
                TextPt = TextPt,
                CorrectAnswer = CorrectAnswer,
                Options = OptiosAnswers,
                CountryId = CountrId,
                CategoryId = CategoryId,
                Difficulty = level
            };
        }
    }
}
