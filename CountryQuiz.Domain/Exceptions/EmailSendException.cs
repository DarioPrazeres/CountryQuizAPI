using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Domain.Exceptions
{
    public class EmailSendException:Exception
    {
        public EmailSendException(string ToEmail) : base($"Falha ao enviar email para {ToEmail}") { }
    }
}
