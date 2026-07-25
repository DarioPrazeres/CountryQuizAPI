using CountryQuiz.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Application.Services
{
    public class PasswordResetService
    {
        private readonly IEmailSender _emailSender;
        public PasswordResetService(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public Task SendResetLinkAsync(string toEmail, string link, CancellationToken ct) 
        {
            const string subject = "Redefinir Senha";
            var htmBody = BuildResetEmailBody(link);
            return _emailSender.SendAsync(toEmail, subject, htmBody, ct);
        }

        private static string BuildResetEmailBody(string link) =>
        $@"<p>Olá,</p>
           <p>Você solicitou a redefinição de senha.</p>
           <p>Clique no link abaixo para criar uma nova senha:</p>
           <p><a href='{link}'>Redefinir Senha</a></p>
           <p>Se você não fez esta solicitação, ignore este e-mail.</p>";
    }
}
