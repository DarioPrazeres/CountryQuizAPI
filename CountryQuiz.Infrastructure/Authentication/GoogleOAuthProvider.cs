using CountryQuiz.Application.Interfaces;
using CountryQuiz.Domain.Enums;
using CountryQuiz.Domain.Exceptions;
using Google.Apis.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CountryQuiz.Infrastructure.Authentication
{
    public class GoogleOAuthProvider: IOAuthProvider
    {
        public AuthProvider Provider => AuthProvider.Google;
        private readonly string _clientId;
        private readonly ILogger<GoogleOAuthProvider> _logger;

        public GoogleOAuthProvider(IConfiguration configuration, ILogger<GoogleOAuthProvider> logger)
        {
            _clientId = configuration["Authentication:Google:ClientId"]
                ?? throw new InvalidOperationException("Google ClientId not setting");
            _logger = logger;
        }

        public async Task<ExternalAuthUserInfo> ValidateTokenAsync(string token, CancellationToken ct = default)
        {
            try
            {
                var settings = new GoogleJsonWebSignature.ValidationSettings { Audience = new[] { _clientId } };
                var payload = await GoogleJsonWebSignature.ValidateAsync(token, settings);
                return new ExternalAuthUserInfo(payload.Subject, payload.Email, payload.Name, AuthProvider.Google);
            }
            catch (InvalidJwtException exception)
            {
                _logger.LogWarning(exception, "Invalid Token Google");
                throw new OAuthValidationException(AuthProvider.Google, exception.Message);
            }
        }
    }
}
