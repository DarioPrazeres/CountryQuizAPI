using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Domain.Exceptions
{
    public class GameSessionNotFoundException : Exception
    {
        public GameSessionNotFoundException(int sessionId) : base($"Sessão {sessionId} não encontrada.") { }
    }
}
