using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Domain.Exceptions
{
    public class QuestionNotStartedException:Exception
    {
        public QuestionNotStartedException(int id) : base($"Question not started {id}") { }
    }
}
