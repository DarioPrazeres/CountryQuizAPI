
namespace CountryQuiz.Domain.Exceptions
{
    public class PlayerNotFoundException:Exception
    {
        public Guid playerId { get; set; }
        public PlayerNotFoundException(Guid Id) : base($"The player not Found") => playerId = Id;
    }
}
