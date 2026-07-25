using System.ComponentModel.DataAnnotations;

namespace CountryQuiz.Domain.Entities
{
    public class Category:ModelBase
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
