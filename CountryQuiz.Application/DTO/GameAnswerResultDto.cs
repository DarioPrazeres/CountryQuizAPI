using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.DTO
{
    public class GameAnswerResultDto
    {
        public bool Correct { get; internal set; }
        public int RemainingLives { get; internal set; }
        public object NextLifeRechargeAt { get; internal set; }
        public int CurrentSessionScore { get; internal set; }
        public int Level { get; internal set; }
        public bool SessionFinished { get; internal set; }
    }
}
