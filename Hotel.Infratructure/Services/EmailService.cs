using Hotel.core.Interfaces;
using Hotel.core.Models;
using Hotel.Infratructure.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Hotel.Infratructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> settings, ILogger<EmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public bool IsConfigured => IsValidEmailSettings(_settings);

        public async Task<EmailSendResult> SendBookingApprovedAsync(
            string toEmail,
            string userName,
            string roomNumber,
            DateTime checkIn,
            DateTime checkOut,
            decimal totalPrice)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                return EmailSendResult.Fail("Guest email address is missing.");
            }

            var subject = "Royal Hotel — Your booking has been accepted";
            var body = $"""
                Dear {userName},

                Great news! Your room booking at Royal Hotel has been approved.

                Room number: {roomNumber}
                Check-in:  {checkIn:dddd, MMMM dd, yyyy}
                Check-out: {checkOut:dddd, MMMM dd, yyyy}
                Total:     ${totalPrice:N2}

                We look forward to welcoming you.

                Royal Hotel Team
                """;

            return await SendEmailAsync(toEmail, subject, body);
        }

        private async Task<EmailSendResult> SendEmailAsync(string toEmail, string subject, string body)
        {
            if (!IsConfigured)
            {
                const string message =
                    "SMTP email is not configured. Add your Gmail and App Password in appsettings.Development.json under \"Email\".";
                _logger.LogWarning("{Message} Target: {Email}", message, toEmail);
                return EmailSendResult.Fail(message);
            }

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
                message.To.Add(MailboxAddress.Parse(toEmail));
                message.Subject = subject;
                message.Body = new TextPart("plain") { Text = body };

                using var client = new SmtpClient();
                var secureSocketOptions = GetSecureSocketOptions(_settings.SmtpPort, _settings.EnableSsl);

                await client.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, secureSocketOptions);
                await client.AuthenticateAsync(_settings.SenderEmail, _settings.Password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                _logger.LogInformation("Email sent to {Email} with subject: {Subject}", toEmail, subject);
                return EmailSendResult.Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
                return EmailSendResult.Fail($"Email failed: {ex.Message}");
            }
        }

        private static SecureSocketOptions GetSecureSocketOptions(int port, bool enableSsl)
        {
            if (!enableSsl)
            {
                return SecureSocketOptions.None;
            }

            return port == 465
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;
        }

        private static bool IsValidEmailSettings(EmailSettings settings)
        {
            if (string.IsNullOrWhiteSpace(settings.SmtpHost) ||
                string.IsNullOrWhiteSpace(settings.SenderEmail) ||
                string.IsNullOrWhiteSpace(settings.Password))
            {
                return false;
            }

            if (settings.SenderEmail.Contains("your-email", StringComparison.OrdinalIgnoreCase) ||
                settings.SenderEmail.Contains("PUT_YOUR_GMAIL", StringComparison.OrdinalIgnoreCase) ||
                settings.Password.Contains("your-app-password", StringComparison.OrdinalIgnoreCase) ||
                settings.Password.Contains("PUT_GMAIL_APP_PASSWORD", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return settings.SenderEmail.Contains('@');
        }
    }
}
