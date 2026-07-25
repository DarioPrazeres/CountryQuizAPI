namespace CountryQuiz.Application.DTO
{
    public class CountryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Capital { get; set; }
        public string Region { get; set; }
        public string Subregion { get; set; }
        public long Population { get; set; } = 0;
        public string FlagUrl { get; set; }
        public string Languages { get; set; }
        public string Currencies { get; set; }
        public string? Territory { get; set; }
        public string? Code { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
