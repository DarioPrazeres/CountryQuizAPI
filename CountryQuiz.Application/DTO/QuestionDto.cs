using CountryQuiz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.DTO
{
    public class QuestionDto
    {
        public int Id { get; set; }
        public string TextEn { get; set; }
        public string TextPt { get; set; }
        public string CorrectAnswer { get; set; }
        public List<string> Options { get; set; }
        public int CountryId { get; set; }
        public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Easy;
        public int CategoryId { get; set; }
        public Country? Country { get; set; }
        public Category? Category { get; set; }
    }
}
