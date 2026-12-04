using System.Net;
using System.Net.Mail;

namespace AutoCareIdentity.Services
{
    public interface IEmailService
    {
        Task EnviarCorreoAsync(string destinatario, string asunto, string cuerpoHtml);
    }

    public class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public SmtpEmailService(IConfiguration config) => _config = config;

        public async Task EnviarCorreoAsync(string destinatario, string asunto, string cuerpoHtml)
        {
            var smtpServer = _config["EmailSettings:SmtpServer"]!;
            var port = int.Parse(_config["EmailSettings:Port"] ?? "587");
            var senderEmail = _config["EmailSettings:SenderEmail"]!;
            var password = _config["EmailSettings:Password"]!;

            using var client = new SmtpClient(smtpServer, port)
            {
                Credentials = new NetworkCredential(senderEmail, password),
                EnableSsl = true
            };

            var mail = new MailMessage(senderEmail, destinatario, asunto, cuerpoHtml)
            {
                IsBodyHtml = true
            };

            await client.SendMailAsync(mail);
        }
    }
}

