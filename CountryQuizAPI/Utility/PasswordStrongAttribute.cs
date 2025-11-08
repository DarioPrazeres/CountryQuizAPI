using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace CountryQuizAPI.Utility
{
    public class PasswordStrongAttribute:ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null) return false;
            string password = value.ToString();

            var regex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$");

            return regex.IsMatch(password);
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} deve conter no mínimo 8 caracteres, incluindo letra maiúscula, minúscula, número e símbolo.";
        }
    }
}
