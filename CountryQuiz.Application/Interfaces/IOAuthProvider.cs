using CountryQuiz.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.Interfaces
{
    public record ExternalAuthUserInfo(string ProviderId, string Email, string Name, AuthProvider Provider);
    public interface IOAuthProvider
    {
        AuthProvider Provider { get; }
        Task<ExternalAuthUserInfo> ValidateTokenAsync(string token, CancellationToken ct = default);
    }
}
