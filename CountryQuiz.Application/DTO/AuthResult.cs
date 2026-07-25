using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.DTO
{
    public record AuthResult
    {
        public bool Success { get; init; }
        public string? Token { get; init; }
        public Guid? PlayerId { get; init; }
        public string? Username { get; init; }
        public string? Email { get; init; }
    }
}
