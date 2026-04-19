namespace CountryQuizAPI.DTO.Helper
{
    // Modelo para resposta do Microsoft Graph API
    public class MicrosoftGraphUser
    {
        public string? id { get; set; }
        public string? displayName { get; set; }
        public string? mail { get; set; }
        public string? userPrincipalName { get; set; }
    }
}
