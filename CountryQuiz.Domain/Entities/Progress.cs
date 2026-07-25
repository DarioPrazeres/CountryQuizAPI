namespace CountryQuiz.Domain.Entities
{
    public class Progress:ModelBase
    {
        public int Id { get; set; }

        public Guid PlayerId { get; set; }
        public Player Player { get; set; }

        public int LastQuestionId { get; set; }
        public Question LastQuestion { get; set; }

        public int CurrentScore { get; set; }
        public int CurrentStreak { get; set; }
    }
}
