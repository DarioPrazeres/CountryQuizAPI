using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Domain.Exceptions
{
    public class LimitedAnswersExtendedException : Exception
    {
        public LimitedAnswersExtendedException(int Id) : base($"The answers is over limited") { }
    }
}
