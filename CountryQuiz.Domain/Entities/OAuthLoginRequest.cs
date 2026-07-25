namespace CountryQuiz.Domain.Entities
{
    public class OAuthLoginRequest
    {
        public string Provider { get; set; }
        public string IdToken { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string? Picture { get; set; }
    }
}
