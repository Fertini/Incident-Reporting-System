using System.Net;
using System.Net.Mail;

namespace SecureIncidentReportingSystem.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<SmtpEmailSender> _logger;

        public SmtpEmailSender(IConfiguration configuration, ILogger<SmtpEmailSender> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendAsync(string toEmail, string subject, string htmlBody)
        {
            var section = _configuration.GetSection("Smtp");
            var host = section["Host"];
            var username = section["Username"];
            var password = section["Password"];
            var enabled = bool.TryParse(section["Enabled"], out var value) && value;

            if (!enabled || string.IsNullOrWhiteSpace(host))
            {
                _logger.LogWarning("SMTP is disabled. Email to {Email} was not sent.", toEmail);
                return;
            }

            var port = int.TryParse(section["Port"], out var parsedPort) ? parsedPort : 587;
            var from = section["FromEmail"] ?? username;
            var fromName = section["FromName"] ?? "Incident Reporting System";

            using var message = new MailMessage
            {
                From = new MailAddress(from!, fromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };
            message.To.Add(toEmail);

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = bool.TryParse(section["EnableSsl"], out var ssl) && ssl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false
            };

            if (!string.IsNullOrWhiteSpace(username))
                client.Credentials = new NetworkCredential(username, password);

            await client.SendMailAsync(message);
        }
    }
}
