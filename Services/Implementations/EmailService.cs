
using DMS.Services.Interfaces;
using System.Net;
using System.Net.Mail;

namespace DMS.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string message)
        {
            var smtpServer = _configuration["EmailSettings:SmtpServer"];
            var smtpPort = int.Parse(
                _configuration["EmailSettings:SmtpPort"] ?? "587");

            var senderEmail = _configuration["EmailSettings:SenderEmail"];
            var senderPassword = _configuration["EmailSettings:SenderPassword"];

            if (string.IsNullOrWhiteSpace(smtpServer) ||
                string.IsNullOrWhiteSpace(senderEmail) ||
                string.IsNullOrWhiteSpace(senderPassword))
            {
                throw new InvalidOperationException(
                    "Email configuration is incomplete.");
            }

            using var mail = new MailMessage();

            mail.From = new MailAddress(senderEmail);
            mail.To.Add(toEmail);
            mail.Subject = subject;
            mail.Body = message;
            mail.IsBodyHtml = true;

            using var smtp = new SmtpClient(smtpServer, smtpPort)
            {
                Credentials = new NetworkCredential(
                    senderEmail,
                    senderPassword),

                EnableSsl = true
            };

            await smtp.SendMailAsync(mail);
        }
    }
}
