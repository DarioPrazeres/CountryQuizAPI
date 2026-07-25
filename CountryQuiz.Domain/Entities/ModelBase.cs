using System.Data;

namespace CountryQuiz.Domain.Entities
{
    public abstract class ModelBase
    {
        public DateTime DateRegister { get; set; } = DateTime.UtcNow;
        public DateTime DateUpdate { get; set; } = DateTime.UtcNow;
    }
}
