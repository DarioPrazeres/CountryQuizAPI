using CountryQuiz.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Domain.Exceptions
{
    public class OAuthValidationException: Exception
    {
        public AuthProvider Provider { get; }
        public OAuthValidationException(AuthProvider provider, string message): base (message)
        => Provider = provider;
    }
}
