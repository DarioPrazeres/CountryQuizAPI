using System;
using System.ComponentModel.DataAnnotations;
using CountryQuiz.Domain.Entities;
using CountryQuiz.Domain.Enums;
using CountryQuiz.Domain.Exceptions;
using CountryQuizAPI.Models;

namespace CountryQuiz.Domain.Entities
{
    public class Player:ModelBase
    {
        public Guid Id { get; private set; }
        public string UserName { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string Password { get; private set; }
        public string? AvatarUrl { get; private set; }
        public int Lives { get; private set; }
        public int Score { get; private set; }
        public int Level { get; private set; }
        public DateTime? LastLifeUpdate { get; private set; } = DateTime.UtcNow;
        public int TotalGames { get; private set; } = 0;
        public int TotalCorrectAnswers { get; private set; } = 0;
        public double AccuracyRate { get; set; } = 0;
        public string? PasswordResetToken { get; private set; }
        public DateTime? PasswordResetTokenExpiry { get; set; }
        public ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();
        public ICollection<Progress> Progress { get; set; } = new List<Progress>();
        public AuthProvider AuthProvider { get; set; } = AuthProvider.Local;
        public string? ExternalProvider { get; set; }
        public const int MaxLives = 5;
        private static readonly TimeSpan IntervaloRecargaVida = TimeSpan.FromMinutes(30);

        private Player() { }
        
        public static Player Criar(string name, string email, string passwordHash)
        {
            return new Player
            {
                Id = Guid.NewGuid(),
                Name = name,
                Email = email,
                Password = passwordHash,
                DateRegister = DateTime.UtcNow,
                DateUpdate = DateTime.UtcNow,
                Lives = 5,
                Score = 0,
                Level = 1
            };
        }

        public bool HasLivesAvailable() => Lives > 0;
        public void ConsumirVida()
        {
            if (!HasLivesAvailable())
                throw new SemVidasDisponiveisException(Id);

            Lives--;
            LastLifeUpdate = DateTime.UtcNow;
        }

        public void PerderVida()
        {
            if (Lives > 0)
            {
                Lives--;
                LastLifeUpdate = DateTime.UtcNow; 
            }
        }
        public DateTime? ProximaRecargaVidaEm()
        {
            if (Lives >= MaxLives)
                return null; 

            return LastLifeUpdate.Value.Add(IntervaloRecargaVida);
        }
        public static Player CriarOAuth(string name, string email, AuthProvider provider)
        {
            return new Player
            {
                Id = Guid.NewGuid(),
                Name = name,
                Email = email,
                DateRegister = DateTime.UtcNow,
                DateUpdate = DateTime.UtcNow,
                Lives = 5,
                Score = 0,
                Level = 1,
                AuthProvider = provider
            };
        }

        public void AtualizarPerfil(string? userName, string? name, string? avatarUrl)
        {
            UserName = userName ?? UserName;
            Name = name ?? Name;
            AvatarUrl = avatarUrl ?? AvatarUrl;
            DateUpdate = DateTime.UtcNow;
        }

        public string GerarTokenResetPassword()
        {
            PasswordResetToken = Guid.NewGuid().ToString("N");
            PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);
            return PasswordResetToken;
        }

        public bool TokenResetValido(string token)
            => PasswordResetToken is null
            && PasswordResetToken == token
            && PasswordResetTokenExpiry > DateTime.UtcNow;

        public void RedefinirPassword(string newHash)
        {
            Password = newHash;
            PasswordResetToken = null;
            PasswordResetTokenExpiry = null;
        }
    }
}
