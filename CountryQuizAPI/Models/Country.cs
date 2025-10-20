namespace CountryQuizAPI.Models
{
    public class Country:ModelBase
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public string Capital { get; set; } 
        public string Region { get; set; }
        public string Subregion { get; set; }
        public long Population { get; set; }
        public string FlagUrl { get; set; }
        public string Languages { get; set; }
        public string Currencies { get; set; }
        public string Territory { get; set; }
        public string? Code { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public ICollection<CountryBorder> Borders { get; set; } = new List<CountryBorder>();
        public ICollection<CountryBorder> Neighbors { get; set; } = new List<CountryBorder>();
        public ICollection<Question>? Questions { get; set; }
    }
}
