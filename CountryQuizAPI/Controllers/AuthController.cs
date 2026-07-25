using CountryQuiz.Application.DTO;
using CountryQuiz.Application.Interfaces;
using CountryQuiz.Application.Services;
using CountryQuiz.Domain.Entities;
using CountryQuiz.Domain.Enums;
using CountryQuiz.Domain.Exceptions;
using CountryQuizAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CountryQuiz.API.Controllers
{
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly OAuthValidationService _oauthValidationService;
        private readonly IConfiguration _configuration;

        public AuthController(
            IAuthService authService,
            OAuthValidationService oauthValidationService,
            IConfiguration configuration)
        {
            _authService = authService;
            _oauthValidationService = oauthValidationService;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.LoginAsync(dto.Email, dto.Password, ct);
            if (!result.Success)
                return Unauthorized(new { message = "Invalid email or password" });

            return Ok(new LoginResponseDTO
            {
                Token = result.Token,
                Id = result.PlayerId!.Value,
                Username = result.Username,
                Email = result.Email
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto, CancellationToken ct)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var result = await _authService.CreateAsync(dto, ct);
                if (!result.Success)
                    return Unauthorized(new { message = "Invalid User" });
                return Ok(new LoginResponseDTO
                {
                    Token = result.Token,
                    Id = result.PlayerId!.Value,
                    Username = result.Username,
                    Email = result.Email
                });
            }
            catch (EmailJaRegistadoException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during registration: {ex.Message}");
                return StatusCode(500, new { message = "Error creating account" });
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] Application.DTO.ForgotPasswordRequest dto, CancellationToken ct)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _authService.ForgotPassword(dto, ct);
                return Ok(new { message = "Password reset email sent successfully" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing password recovery: {ex.Message}");
                return StatusCode(500, new { message = "Error processing request" });
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var authResult = await _authService.ResetPassword(request, ct);

                if (authResult.Success == false)
                    return BadRequest(new { message = "Invalid token" });

                return Ok(new { message = "Password reset successfully" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error resetting password: {ex.Message}");
                return StatusCode(500, new { message = "Error resetting password" });
            }
        }

        [HttpPost("oauth-login")]
        public async Task<IActionResult> OAuthLogin([FromBody] OAuthLoginRequestDTO request, CancellationToken ct)
        {
            if (!Enum.TryParse<AuthProvider>(request.Provider, true, out var provider))
                return BadRequest(new { message = "Provider inválido." });

            try
            {
                var externalUser = await _oauthValidationService.ValidateAsync(provider, request.IdToken, ct);
                var result = await _authService.LoginAuthAsync(externalUser, ct);

                if (!result.Success)
                    return Unauthorized(new { message = "Invalid email or password" });

                return Ok(new LoginResponseDTO
                {
                    Token = result.Token,
                    Id = result.PlayerId!.Value,
                    Username = result.Username,
                    Email = result.Email
                });
            }
            catch (OAuthValidationException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
    }
}
