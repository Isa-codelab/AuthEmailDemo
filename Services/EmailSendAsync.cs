using System.Net.Mail;
using System.Net;

namespace AuthEmailDemo.Services
{
    public class EmailSendAsync : IEmailSendAsync
    {
        private readonly IConfiguration _config;

        public EmailSendAsync( IConfiguration config)
        {
            _config = config;
        }
        public async Task SendAsync(string email, string subject, string message)
        {   

            var host = _config["MailTrap:Host"];
            var port = int.Parse(_config["MailTrap:Port"]);
            var username = _config["MailTrap:Username"];
            var password = _config["MailTrap:Password"];

            var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress("no-replay@meuprojeto.com"),
                Subject = subject,
                Body = message,
                IsBodyHtml = true
            };
            
            mailMessage.To.Add(email);

            await client.SendMailAsync(mailMessage);
            
        }
    }
}