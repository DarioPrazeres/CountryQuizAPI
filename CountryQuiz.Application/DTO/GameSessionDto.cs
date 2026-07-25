using CountryQuiz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.DTO
{
    public class GameSessionDto
    {
        public int Id { get; set; }
        public Guid PlayerId { get; set; }

        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? FinishedAt { get; set; }

        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public int WrongAnswers { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<GameAnswerDto> Answers { get; set; }
        public PlayerResponseDto Player { get; set; }
    }
}
