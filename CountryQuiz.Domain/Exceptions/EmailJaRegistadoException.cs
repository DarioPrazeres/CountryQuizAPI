using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Domain.Exceptions
{
    public class EmailJaRegistadoException : Exception
    {
        public EmailJaRegistadoException(string email) : base($"O email {email} já está registado") { }
    }
}
