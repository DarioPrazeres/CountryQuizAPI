using CountryQuiz.Application.Interfaces;
using CountryQuiz.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.Services
{
    public class OAuthValidationService
    {
        public readonly IReadOnlyDictionary<AuthProvider, IOAuthProvider> _providers;
        public OAuthValidationService(IEnumerable<IOAuthProvider> providers)
        {
            _providers = providers.ToDictionary(p => p.Provider);
        }
        public Task<ExternalAuthUserInfo> ValidateAsync(AuthProvider provider, string token, CancellationToken ct = default)
        {
            if (!_providers.TryGetValue(provider, out var handler))
                throw new NotSupportedException($"Provider {provider} not suported");
            return handler.ValidateTokenAsync(token, ct);
        }
    }
}
