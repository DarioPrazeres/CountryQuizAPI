using CountryQuiz.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace CountryQuiz.Infrastructure.Email
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _senderEmail;
        private readonly string _senderPassword;
        public SmtpEmailSender(IConfiguration configuration)
        {
            _smtpHost = configuration["EmailSettings:SmtpHost"]
                ?? throw new InvalidOperationException("SmtpHost não configurado");
            _smtpPort = int.Parse(configuration["EmailSettings:SmtpPort"]
                ?? throw new InvalidOperationException("SmtpPort não configurado"));
            _senderEmail = configuration["EmailSettings:SenderEmail"]
                ?? throw new InvalidOperationException("SenderEmail não configurado");
            _senderPassword = configuration["EmailSettings:SenderPassword"]
                ?? throw new InvalidOperationException("SenderPassword não configurado");
        }

        public async Task SendAsync(string toEmail, string subject, string htmlBody, CancellationToken ct = default)
        {
            using var client = new SmtpClient(_smtpHost)
            {
                Port = _smtpPort,
                Credentials = new NetworkCredential(_senderEmail, _senderPassword),
                EnableSsl = true
            };
            using var mailMessage = new MailMessage
            {
                From = new MailAddress(_senderEmail),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            mailMessage.To.Add(toEmail);
            await client.SendMailAsync(mailMessage, ct);
        }
    }
}
