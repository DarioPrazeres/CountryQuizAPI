namespace CountryQuiz.Application.DTO
{
    public class LoginResponseDTO
    {
        public string Token { get; set; }
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
    }
}
