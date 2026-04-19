using CountryQuizAPI.DTO.Helper;
using Google.Apis.Auth;
using System.Net.Http;
using System.Text.Json;

namespace CountryQuizAPI.Service
{
    public class OAuthService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public OAuthService(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClient = httpClientFactory.CreateClient();
        }

        // Validar token do Google
        public async Task<GoogleJsonWebSignature.Payload?> ValidateGoogleTokenAsync(string idToken)
        {
            try
            {
                Console.WriteLine("Validando token do Google...");

                var clientId = _configuration["Authentication:Google:ClientId"];

                if (string.IsNullOrEmpty(clientId))
                {
                    Console.WriteLine("Google ClientId não configurado!");
                    return null;
                }

                Console.WriteLine($"ClientId: {clientId}");

                var settings = new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[] { clientId }
                };

                var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);

                Console.WriteLine("Token Google validado!");
                Console.WriteLine($"Email: {payload.Email}");
                Console.WriteLine($"Nome: {payload.Name}");

                return payload;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao validar token Google: {ex.Message}");
                return null;
            }
        }

        // Validar token da Microsoft e buscar informações do usuário
        public async Task<MicrosoftUserInfo?> ValidateMicrosoftTokenAsync(string accessToken)
        {
            try
            {
                Console.WriteLine("Validando token da Microsoft...");

                // Buscar informações do usuário usando o access token
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");

                var response = await _httpClient.GetAsync("https://graph.microsoft.com/v1.0/me");

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Erro ao buscar dados do Microsoft Graph: {response.StatusCode}");
                    var errorContent = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Erro: {errorContent}");
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Resposta do Graph: {json}");

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var userInfo = JsonSerializer.Deserialize<MicrosoftGraphUser>(json, options);

                if (userInfo == null)
                {
                    Console.WriteLine("Não foi possível deserializar dados do usuário");
                    return null;
                }

                var email = userInfo.mail ?? userInfo.userPrincipalName ?? "";
                var name = userInfo.displayName ?? "";

                Console.WriteLine("Token Microsoft validado!");
                Console.WriteLine($"Email: {email}");
                Console.WriteLine($"Nome: {name}");

                return new MicrosoftUserInfo
                {
                    Email = email,
                    Name = name,
                    Id = userInfo.id ?? ""
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao validar token Microsoft: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
                return null;
            }
        }
    }
}
