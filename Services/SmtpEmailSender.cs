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

            var enabled = section.GetValue<bool>("Enabled");

            if (!enabled)
            {
                throw new InvalidOperationException(
                    "SMTP email sending is disabled in configuration.");
            }

            var host = section["Host"];
            var username = section["Username"];
            var password = section["Password"];
            var fromEmail = section["FromEmail"];
            var fromName = section["FromName"];

            var port = section.GetValue<int?>("Port") ?? 587;
            var enableSsl = section.GetValue<bool>("EnableSsl");

            if (string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(fromEmail))
            {
                throw new InvalidOperationException(
                    "SMTP configuration is incomplete. Check your Host, Username, Password and FromEmail settings.");
            }

            if (!enableSsl || port != 587)
            {
                throw new InvalidOperationException(
                    "This configuration expects port 587 with STARTTLS enabled.");
            }

            using var message = new MailMessage
            {
                From = new MailAddress(
                    fromEmail,
                    string.IsNullOrWhiteSpace(fromName)
                        ? "Secure Incident Reporting System"
                        : fromName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };

            message.To.Add(new MailAddress(toEmail));

            using var client = new SmtpClient(host, port)
            {
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(username, password),
                Timeout = 30000
            };

            await client.SendMailAsync(message);

            _logger.LogInformation(
                "Email sent successfully to {Email}. Subject: {Subject}",
                toEmail,
                subject);
        }
    }
}
