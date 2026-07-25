using CountryQuiz.Application.DTO;
using CountryQuizAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResult> LoginAsync(string username, string password, CancellationToken ct = default);
        Task<AuthResult> CreateAsync(RegisterDto dto, CancellationToken ct = default);
        Task<AuthResult> ForgotPassword(ForgotPasswordRequest request, CancellationToken ct = default);
        Task<AuthResult> ResetPassword(ResetPasswordRequest request, CancellationToken ct = default);
        Task<AuthResult> LoginAuthAsync(ExternalAuthUserInfo dto, CancellationToken ct = default);
    }
}
