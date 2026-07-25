namespace CountryQuiz.Domain.Entities
{
    public class GameAnswer : ModelBase
    {
        public int Id { get; private set; }
        public int GameSessionId { get; private set; }
        public int QuestionId { get; private set; }
        public string SelectedAnswer { get; private set; } = string.Empty;
        public bool IsCorrect { get; private set; }
        public DateTime AnsweredAt { get; private set; }

        public Question Question { get; private set; } = null!;
        public GameSession GameSession { get; private set; } = null!;

        private GameAnswer() { }

        internal static GameAnswer Registar(int questionId, string selectedAnswer, bool isCorrect, DateTime respondidoEm)
        {
            return new GameAnswer
            {
                QuestionId = questionId,
                SelectedAnswer = selectedAnswer,
                IsCorrect = isCorrect,
                AnsweredAt = respondidoEm,
            };
        }
    }
}