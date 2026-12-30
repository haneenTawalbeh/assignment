using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Text.Encodings.Web;
using TruckTrack.Core.Services;
using TruckTrack.Infra.Settings;

namespace TruckTrack.Infra.Services
{
    public class EmailService(
        IOptions<EmailSettings> emailOptions,
        ILogger<EmailService> logger) : IEmailService
    {
        // Load SMTP settings from the application configuration.
        private readonly EmailSettings _settings = emailOptions.Value;

        // Sends a notification when a trip starts, including its tracking link.
        public async Task SendTripStartedEmailAsync(
            string customerEmail,
            string customerName,
            string tripReference,
            string trackingToken,
            CancellationToken ct = default)
        {
            // Build the public tracking URL using the trip token.
            var trackingUrl =
                 $"{_settings.TrackingBaseUrl.TrimEnd('/')}/public-tracking?token={Uri.EscapeDataString(trackingToken)}";

            // Encode dynamic values before inserting them into HTML.
            var safeName = HtmlEncoder.Default.Encode(customerName);
            var safeReference = HtmlEncoder.Default.Encode(tripReference);
            var safeUrl = HtmlEncoder.Default.Encode(trackingUrl);

            // Prepare the trip-started email content.
            var message = $"""
                <h2>Your trip has started</h2>
                <p>Hello {safeName},</p>
                <p>Your trip <strong>{safeReference}</strong> is now in progress.</p>
                <p>You can track your trip using this link:</p>
                <p><a href="{safeUrl}">Track Your Trip</a></p>
                <p>Thank you for choosing TruckTrack.</p>
                """;

            await SendEmailAsync(
                customerEmail,
                $"Trip {tripReference} Started",
                message,
                throwOnError: false,
                ct);
        }

        // Sends a notification when the trip has been delivered.
        public async Task SendTripDeliveredEmailAsync(
            string customerEmail,
            string customerName,
            string tripReference,
            CancellationToken ct = default)
        {
            // Encode dynamic values before inserting them into HTML.
            var safeName = HtmlEncoder.Default.Encode(customerName);
            var safeReference = HtmlEncoder.Default.Encode(tripReference);

            // Prepare the trip-delivered email content.
            var message = $"""
                <h2>Your trip has been delivered</h2>
                <p>Hello {safeName},</p>
                <p>Your trip <strong>{safeReference}</strong>
                has been successfully delivered.</p>
                <p>Thank you for choosing TruckTrack.</p>
                """;

            await SendEmailAsync(
                customerEmail,
                $"Trip {tripReference} Delivered",
                message,
                throwOnError: false,
                ct);
        }

        // Sends a password reset email with a single-use link.
        public async Task SendPasswordResetEmailAsync(
            string toEmail,
            string userName,
            string resetLink,
            int expiryMinutes,
            CancellationToken ct = default)
        {
            var safeName = HtmlEncoder.Default.Encode(userName);
            var safeUrl = HtmlEncoder.Default.Encode(resetLink);

            var message = $"""
                <h2>Reset your password</h2>
                <p>Hello {safeName},</p>
                <p>We received a request to reset your TruckTrack password.</p>
                <p><a href="{safeUrl}">Reset Password</a></p>
                <p>This link expires in {expiryMinutes} minutes and can only be used once.</p>
                <p>If you did not request this, you can ignore this email.</p>
                """;

            await SendEmailAsync(
                toEmail,
                "TruckTrack - Reset Your Password",
                message,
                throwOnError: true,
                ct);
        }

        // Connects to the SMTP server and sends the prepared email.
        private async Task SendEmailAsync(
            string toEmail,
            string subject,
            string htmlBody,
            bool throwOnError,
            CancellationToken ct)
        {
            try
            {
                // Create and configure the email message.
                var message = new MimeMessage();

                message.From.Add(new MailboxAddress(
                    _settings.FromName,
                    _settings.FromEmail));

                message.To.Add(MailboxAddress.Parse(toEmail));
                message.Subject = subject;

                message.Body = new BodyBuilder
                {
                    HtmlBody = htmlBody
                }.ToMessageBody();

                // Create an SMTP client and connect to the configured server.
                using var client = new SmtpClient();

                await client.ConnectAsync(
                    _settings.Host,
                    _settings.Port,
                    SecureSocketOptions.StartTlsWhenAvailable,
                    ct);

                // Authenticate only when SMTP credentials are configured.
                if (!string.IsNullOrWhiteSpace(_settings.UserName))
                    await client.AuthenticateAsync(_settings.UserName, _settings.Password, ct);

                // Send the email and close the SMTP connection.
                await client.SendAsync(message, ct);
                await client.DisconnectAsync(true, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Failed to send email: {Subject}", subject);

                if (throwOnError)
                    throw;
            }
        }
    }
}