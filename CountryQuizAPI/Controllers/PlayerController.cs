using CountryQuizAPI.Data;
using CountryQuizAPI.DTO;
using CountryQuizAPI.Models;
using CountryQuizAPI.Service;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CountryQuizAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlayerController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;
        private readonly OAuthService _oauthService;
        private readonly EmailService _emailService;
        private readonly IConfiguration _configuration;

        public PlayerController(
            AppDbContext context,
            JwtService jwtService,
            OAuthService oauthService,
            IConfiguration configuration,
            EmailService emailService)
        {
            _context = context;
            _jwtService = jwtService;
            _oauthService = oauthService;
            _configuration = configuration;
            _emailService = emailService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var player = await _context.Players.SingleOrDefaultAsync(x => x.Email == dto.Email);

            if (player == null)
                return Unauthorized(new { message = "Invalid email or password" });

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, player.Password);

            if (!isPasswordValid)
                return Unauthorized(new { message = "Invalid email or password" });

            var token = _jwtService.GenerateToken(player);

            var response = new LoginResponseDTO
            {
                Token = token,
                Id = player.Id,
                Username = player.UserName,
                Email = player.Email
            };

            return Ok(response);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (await _context.Players.AnyAsync(p => p.Email == dto.Email))
                    return BadRequest(new { message = "Email already registered" });

                var player = new Player
                {
                    Id = Guid.NewGuid(),
                    UserName = dto.UserName,
                    Name = dto.Name,
                    Email = dto.Email,
                    Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    DateRegister = DateTime.UtcNow,
                    DateUpdate = DateTime.UtcNow,
                    Lives = 5,
                    Score = 0,
                    Level = 1
                };

                _context.Players.Add(player);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = player.Id }, new
                {
                    player.Id,
                    player.UserName,
                    player.Email
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during registration: {ex.Message}");
                return StatusCode(500, new { message = "Error creating account" });
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = await _context.Players.SingleOrDefaultAsync(x => x.Email == request.Email);

                if (user == null)
                    return Ok(new { message = "If the email exists, you will receive password reset instructions" });

                var resetToken = Guid.NewGuid().ToString();
                var resetTokenExpiry = DateTime.UtcNow.AddHours(1);

                user.PasswordResetToken = resetToken;
                user.PasswordResetTokenExpiry = resetTokenExpiry;
                await _context.SaveChangesAsync();

                var resetLink = $"{_configuration["Urls:Frontend"]}/reset-password?token={resetToken}";

                await _emailService.SendPasswordResetEmail(user.Email, resetLink);

                return Ok(new { message = "Password reset email sent successfully" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing password recovery: {ex.Message}");
                return StatusCode(500, new { message = "Error processing request" });
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] Models.ResetPasswordRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = await _context.Players
                    .SingleOrDefaultAsync(x => x.PasswordResetToken == request.Token);

                if (user == null)
                    return BadRequest(new { message = "Invalid token" });

                if (user.PasswordResetTokenExpiry < DateTime.UtcNow)
                    return BadRequest(new { message = "Token expired. Please request a new password reset" });

                user.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
                user.PasswordResetToken = null;
                user.PasswordResetTokenExpiry = null;

                await _context.SaveChangesAsync();

                Console.WriteLine($"Password reset for: {user.Email}");

                return Ok(new { message = "Password reset successfully" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error resetting password: {ex.Message}");
                return StatusCode(500, new { message = "Error resetting password" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var player = await _context.Players.FindAsync(id);

            if (player == null)
                return NotFound(new { message = "Player not found" });

            var playerResponse = new
            {
                player.Id,
                player.UserName,
                player.Name,
                player.Email,
                player.AvatarUrl,
                player.Lives,
                player.Score,
                player.Level
            };

            return Ok(playerResponse);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePlayerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingPlayer = await _context.Players.FindAsync(id);

            if (existingPlayer == null)
                return NotFound(new { message = $"Player with ID {id} not found" });

            existingPlayer.UserName = dto.UserName ?? existingPlayer.UserName;
            existingPlayer.Name = dto.Name ?? existingPlayer.Name;
            existingPlayer.AvatarUrl = dto.AvatarUrl ?? existingPlayer.AvatarUrl;
            existingPlayer.DateUpdate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Player updated successfully", data = existingPlayer });
        }

        [HttpGet("{id}/status")]
        public async Task<IActionResult> GetStatus(Guid id)
        {
            var player = await _context.Players.FindAsync(id);

            if (player == null)
                return NotFound(new { message = "Player not found" });

            return Ok(new
            {
                userId = player.Id,
                lives = player.Lives,
                level = player.Level,
                score = player.Score,
                nextLifeRechargeAt = player.LastLifeUpdate
            });
        }

        [HttpPost("oauth-login")]
        public async Task<IActionResult> OAuthLogin([FromBody] OAuthLoginRequest request)
        {
            try
            {
                Console.WriteLine($"=== OAuth Login ===");
                Console.WriteLine($"Provider: {request.Provider}");

                string email = request.Email;
                string name = request.Name;
                string picture = request.Picture;

                // Validate Google token
                if (request.Provider.ToLower() == "google")
                {
                    var googlePayload = await _oauthService.ValidateGoogleTokenAsync(request.IdToken);

                    if (googlePayload == null)
                    {
                        Console.WriteLine("Invalid Google token!");
                        return Unauthorized(new { message = "Invalid Google token" });
                    }

                    email = googlePayload.Email;
                    name = googlePayload.Name;
                    picture = googlePayload.Picture;

                    Console.WriteLine($"Google - Email: {email}, Name: {name}");
                }
                // Validate Microsoft token
                else if (request.Provider.ToLower() == "microsoft")
                {
                    var microsoftUser = await _oauthService.ValidateMicrosoftTokenAsync(request.IdToken);

                    if (microsoftUser == null)
                    {
                        Console.WriteLine("Invalid Microsoft token!");
                        return Unauthorized(new { message = "Invalid Microsoft token" });
                    }

                    email = microsoftUser.Email;
                    name = microsoftUser.Name;

                    Console.WriteLine($"Microsoft - Email: {email}, Name: {name}");
                }

                // Validate if email was obtained
                if (string.IsNullOrEmpty(email))
                {
                    Console.WriteLine("Email was not obtained from provider!");
                    return BadRequest(new { message = "Email is required" });
                }

                // Check if player already exists
                var player = await _context.Players.SingleOrDefaultAsync(x => x.Email == email);
                bool isNewPlayer = false;

                // If doesn't exist, create new player
                if (player == null)
                {
                    Console.WriteLine($"Creating new player: {email}");

                    player = new Player
                    {
                        Id = Guid.NewGuid(),
                        UserName = name.Split(' ')[0], // First name as username
                        Name = name,
                        Email = email,
                        Password = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString()),
                        AvatarUrl = picture,
                        DateRegister = DateTime.UtcNow,
                        DateUpdate = DateTime.UtcNow,
                        Lives = 5,
                        Score = 0,
                        Level = 1
                    };

                    _context.Players.Add(player);
                    await _context.SaveChangesAsync();

                    Console.WriteLine($"Player created! ID: {player.Id}");
                    isNewPlayer = true;
                }
                else
                {
                    Console.WriteLine($"Player already exists: {player.Email}");
                }

                // Generate JWT token
                var token = _jwtService.GenerateToken(player);

                Console.WriteLine($"JWT token generated for: {player.Email}");
                Console.WriteLine($"===================");

                return Ok(new
                {
                    Token = token,
                    Id = player.Id,
                    Username = player.UserName,
                    Name = player.Name,
                    Email = player.Email,
                    AvatarUrl = player.AvatarUrl,
                    IsNewPlayer = isNewPlayer,
                    Lives = player.Lives,
                    Score = player.Score,
                    Level = player.Level
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }
}