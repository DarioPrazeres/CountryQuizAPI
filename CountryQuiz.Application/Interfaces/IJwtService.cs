using CountryQuiz.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(Player player);
    }
}
