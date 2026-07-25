using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Configuration;

namespace CountryQuiz.Infrastructure.Service
{
    public class EmailService
    {
        private readonly string smtpHost;
        private readonly int smtpPort;
        private readonly string senderEmail;
        private readonly string senderPassword;

        public EmailService(IConfiguration configuration)
        {
            smtpHost = configuration["EmailSettings:SmtpHost"];
            smtpPort = int.Parse(configuration["EmailSettings:SmtpPort"]);
            senderEmail = configuration["EmailSettings:SenderEmail"];
            senderPassword = configuration["EmailSettings:SenderPassword"];
        }

        private SmtpClient CreateClient()
        {
            return new SmtpClient(smtpHost)
            {
                Port = smtpPort,
                Credentials = new NetworkCredential(senderEmail, senderPassword),
                EnableSsl = true
            };
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            using var client = CreateClient();

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            await client.SendMailAsync(mailMessage);
        }

        public async Task SendPasswordResetEmail(string toEmail, string link)
        {
            string subject = "Redefinir Senha";

            string htmlBody =
                $@"<p>Olá,</p>
               <p>Você solicitou a redefinição de senha.</p>
               <p>Clique no link abaixo para criar uma nova senha:</p>
               <p><a href='{link}'>Redefinir Senha</a></p>
               <p>Se você não fez esta solicitação, ignore este e-mail.</p>";

            await SendEmailAsync(toEmail, subject, htmlBody);
        }


    }
}
