using System.Net;
using System.Net.Mail;
using System.Text;

namespace FleetHr.Api.Services;

public sealed class SmtpOptions
{
    public string? Host { get; set; }
    public int Port { get; set; } = 587;
    public bool UseSsl { get; set; } = true;
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string FromAddress { get; set; } = "hr@acmelogistics.local";
    public string FromName { get; set; } = "Acme Logistics HR";
}

public interface IMailSender
{
    Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken);
}

public sealed partial class SmtpOrDevSinkMailSender : IMailSender
{
    private readonly SmtpOptions _options;
    private readonly ILogger<SmtpOrDevSinkMailSender> _logger;

    public SmtpOrDevSinkMailSender(IConfiguration configuration, ILogger<SmtpOrDevSinkMailSender> logger)
    {
        _options = configuration.GetSection("Smtp").Get<SmtpOptions>() ?? new SmtpOptions();
        _logger = logger;
    }

    public async Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.Host))
        {
            LogDevSinkDelivery(_logger, subject.Length, body.Length);
            return;
        }

        using var message = new MailMessage
        {
            From = new MailAddress(_options.FromAddress, _options.FromName, Encoding.UTF8),
            Subject = subject,
            SubjectEncoding = Encoding.UTF8,
            Body = body,
            BodyEncoding = Encoding.UTF8,
            IsBodyHtml = false,
        };
        message.To.Add(new MailAddress(toEmail));

        using var client = new SmtpClient(_options.Host, _options.Port)
        {
            EnableSsl = _options.UseSsl,
        };
        if (!string.IsNullOrWhiteSpace(_options.Username))
        {
            client.Credentials = new NetworkCredential(_options.Username, _options.Password ?? string.Empty);
        }

        await client.SendMailAsync(message, cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "[DEV-MAIL-SINK] Delivered HR letter (subject length: {SubjectLength}, body length: {BodyLength}).")]
    private static partial void LogDevSinkDelivery(ILogger logger, int subjectLength, int bodyLength);
}
