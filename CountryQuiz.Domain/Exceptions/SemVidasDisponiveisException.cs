using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Domain.Exceptions
{
    public class SemVidasDisponiveisException : Exception
    {
        public Guid playerId { get; set; }
        public SemVidasDisponiveisException(Guid Id) : base($"The player has not lives") => playerId = Id;
    }
}
