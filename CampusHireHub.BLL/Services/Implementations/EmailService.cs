using System.Net;
using System.Net.Mail;
using CampusHireHub.BLL.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CampusHireHub.BLL.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendAsync(string toEmail, string subject, string body)
        {
            string? host = _config["Smtp:Host"];

            // if smtp is not set up (local machine / demo) just print the mail in the console
            if (string.IsNullOrWhiteSpace(host))
            {
                _logger.LogWarning("SMTP is not configured. Email to {Email} | {Subject} | {Body}", toEmail, subject, body);
                return;
            }

            int port = int.Parse(_config["Smtp:Port"] ?? "587");
            string from = _config["Smtp:From"] ?? _config["Smtp:UserName"]!;

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = bool.Parse(_config["Smtp:EnableSsl"] ?? "true"),
                Credentials = new NetworkCredential(_config["Smtp:UserName"], _config["Smtp:Password"])
            };

            using var message = new MailMessage(from, toEmail, subject, body);

            try
            {
                await client.SendMailAsync(message);
            }
            catch (Exception ex)
            {
                // do not break register/forgot password just because mail server is down
                _logger.LogError(ex, "Could not send email to {Email}", toEmail);
            }
        }
    }
}
