using System.Net;
using System.Net.Mail;
using EmployeeManagement.Models;
using Microsoft.Extensions.Options;

namespace EmployeeManagement.Services.Notifications;

public class EmailNotificationChannel : INotificationChannel
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailNotificationChannel> _logger;

    public EmailNotificationChannel(IOptions<EmailSettings> settings, ILogger<EmailNotificationChannel> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public string ChannelName => "Email";

    public async Task SendAsync(NotificationMessage message)
    {
        // Lets you test the "notification failed but employee is still saved" scenario
        if (_settings.SimulateFailure)
            throw new InvalidOperationException("Simulated email failure (Email:SimulateFailure is true).");

        // No SMTP server configured -> just log the email so the app works out of the box
        if (string.IsNullOrWhiteSpace(_settings.Host))
        {
            _logger.LogInformation("[Email simulated] To: {To} | Subject: {Subject} | Body: {Body}",
                message.RecipientEmail, message.Subject, message.Body);
            return;
        }

        using var mail = new MailMessage
        {
            From = new MailAddress(_settings.FromEmail, _settings.FromName),
            Subject = message.Subject,
            Body = message.Body
        };
        mail.To.Add(message.RecipientEmail);

        using var client = new SmtpClient(_settings.Host, _settings.Port)
        {
            EnableSsl = _settings.EnableSsl,
            Credentials = new NetworkCredential(_settings.UserName, _settings.Password)
        };

        await client.SendMailAsync(mail);
    }
}
