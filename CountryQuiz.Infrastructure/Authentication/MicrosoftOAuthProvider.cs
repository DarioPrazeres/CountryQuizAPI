using CountryQuiz.Application.Interfaces;
using CountryQuiz.Domain.Enums;
using CountryQuiz.Domain.Exceptions;
using Microsoft.AspNetCore.Routing.Tree;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Infrastructure.Authentication
{
    public class MicrosoftOAuthProvider : IOAuthProvider
    {
        public AuthProvider Provider => AuthProvider.Microsoft;
        private readonly IMicrosoftGraphClient _graphClient;
        private readonly ILogger<MicrosoftOAuthProvider> _logger;
        public MicrosoftOAuthProvider(IMicrosoftGraphClient graphClient, ILogger<MicrosoftOAuthProvider> logger)
        {
            _graphClient = graphClient;
            _logger = logger;
        }

        public async Task<ExternalAuthUserInfo> ValidateTokenAsync(string token, CancellationToken ct = default)
        {
            try
            {
                var user = await _graphClient.GetUserAsync(token, ct);
                var email = user.mail ?? user.userPrincipalName ?? "";
                return new ExternalAuthUserInfo(user.id ?? "", email, user.displayName ?? "", AuthProvider.Microsoft);
            }
            catch(HttpRequestException ex)
            {
                _logger.LogWarning(ex, "Microsoft token faild o validated!");
                throw new OAuthValidationException(AuthProvider.Microsoft, ex.Message);
            }
        }
    }
}
