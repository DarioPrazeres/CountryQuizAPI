using CountryQuiz.Application.DTO;
using CountryQuiz.Application.Interfaces;
using CountryQuiz.Application.Options;
using CountryQuiz.Domain.Entities;
using CountryQuiz.Domain.Interfaces;
using CountryQuizAPI.Models;
using Microsoft.Extensions.Options;

namespace CountryQuiz.Application.Services
{
    public class AuthService:IAuthService
    {
        private readonly IPlayerRepository _repo;
        private readonly IJwtService _jwt;
        private readonly PasswordResetService _passwordResetService;
        private string _frontendBaseUrl;

        public AuthService(IPlayerRepository repo, IJwtService jwt, PasswordResetService passwordResetService, IOptions<FrontendOptions> frontendOptions)
        {
            _repo = repo;
            _jwt = jwt;
            _passwordResetService = passwordResetService; 
            _frontendBaseUrl = frontendOptions.Value.BaseUrl;
        }

        public async Task<AuthResult> LoginAsync(string email, string password, CancellationToken ct = default)
        {
            var player = await _repo.GetByEmailAsync(email, ct);
            if (player is null || !BCrypt.Net.BCrypt.Verify(password, player.Password))
                return new AuthResult { Success = false };

            var token = _jwt.GenerateToken(player);
            return new AuthResult
            {
                Success = true,
                Token = token,
                PlayerId = player.Id,
                Username = player.UserName,
                Email = player.Email
            };
        }

        public async Task<AuthResult> LoginAuthAsync(ExternalAuthUserInfo dto, CancellationToken ct = default)
        {
            var player = await _repo.GetByEmailAsync(dto.Email, ct);

            if (player is null)
            {
                player = Player.CriarOAuth(dto.Name, dto.Email, dto.Provider);
                await _repo.AddAsync(player, ct);
            }

            var token = _jwt.GenerateToken(player);
            return new AuthResult
            {
                Success = true,
                Token = token,
                PlayerId = player.Id,
                Username = player.UserName,
                Email = player.Email
            };
        }

        public async Task<AuthResult> CreateAsync(RegisterDto dto, CancellationToken ct = default)
        {
            var player = Player.Criar(dto.Name, dto.Email, BCrypt.Net.BCrypt.HashPassword(dto.Password));
            await _repo.AddAsync(player, ct);
            var token = _jwt.GenerateToken(player);
            return new AuthResult
            {
                Success = true,
                Token = token,
                PlayerId = player.Id,
                Username = player.UserName,
                Email = player.Email
            };
        }
        
        public async Task<AuthResult> ForgotPassword(ForgotPasswordRequest dto, CancellationToken ct = default)
        {
            var player = await _repo.GetByEmailAsync(dto.Email, ct);
            if(player is not null)
            {
                var resetToken = player.GerarTokenResetPassword();
                await _repo.UpdateAsync(player, ct);
                var resetLink = $"{_frontendBaseUrl}/reset-password?token={resetToken}";
                await _passwordResetService.SendResetLinkAsync(player.Email, resetLink, ct);
            }           

            return new AuthResult
            {
                Success = true,
            };
        }

        public async Task<AuthResult> ResetPassword(ResetPasswordRequest dto, CancellationToken ct = default)
        {
            var player = await _repo.GetByTokenAsync(dto.Token, ct);
            if (player is null || !player.TokenResetValido(dto.Token))
                return new AuthResult { Success = false };
            player.RedefinirPassword(BCrypt.Net.BCrypt.HashPassword(dto.NewPassword));
            await _repo.UpdateAsync(player, ct);

            return new AuthResult
            {
                Success = true,
            };
        }
    }
}
