using System.Data;

namespace CountryQuizAPI.Models
{
    public abstract class ModelBase
    {
        public DateTime DateRegister { get; set; } = DateTime.UtcNow;
        public DateTime DateUpdate { get; set; } = DateTime.UtcNow;
    }
}
