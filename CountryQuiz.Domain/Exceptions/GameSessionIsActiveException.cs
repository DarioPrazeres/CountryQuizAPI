using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Domain.Exceptions
{
    public class GameSessionIsActiveException:Exception
    {
        public GameSessionIsActiveException(int id) : base($"The User has Game session Open") { }
    }
}
