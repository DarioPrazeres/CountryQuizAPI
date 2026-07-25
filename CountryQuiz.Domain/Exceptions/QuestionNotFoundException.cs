
namespace CountryQuiz.Domain.Exceptions
{
    public class QuestionNotFoundException:Exception
    {
        public int questionId { get; set; }
        public QuestionNotFoundException(int Id) : base($"The question not Found") => questionId = Id;
    }
}
