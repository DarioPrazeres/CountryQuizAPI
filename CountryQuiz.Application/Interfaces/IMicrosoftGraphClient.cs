using CountryQuizAPI.DTO.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.Interfaces
{
    public interface IMicrosoftGraphClient
    {
        Task<MicrosoftGraphUser> GetUserAsync(string acessToken, CancellationToken cancellationToken);
    }
}
