using CountryQuiz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.DTO
{
    public class GameAnswerDto
    {
        public int Id { get; set; }
        [Required]
        public int GameSessionId { get; set; }
        [Required]
        public int QuestionId { get; set; }
        [Required]
        public string SelectedAnswer { get; set; } = string.Empty;
        [Required]
        public bool IsCorrect { get; set; }
        public Question Question { get; set; }
        public GameSession GameSession { get; set; }
    }
}
