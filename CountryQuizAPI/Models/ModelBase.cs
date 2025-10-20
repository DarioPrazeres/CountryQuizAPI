using System.Data;

namespace CountryQuizAPI.Models
{
    public class ModelBase
    {
        public DateTime DateRegister { get; set; } = DateTime.Now;
        public DataSetDateTime DateUpdate { get; set; }
    }
}
