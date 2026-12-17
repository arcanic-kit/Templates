using CleanArchitecture.Application.Common.Email;
using Microsoft.Extensions.Logging;

namespace CleanArchitecture.Infrastructure.Email;

/// <summary>
/// Writes emails to the log instead of sending them, so the template runs with no email provider. Replace it with an
/// implementation on SMTP or your provider's API (and its settings from configuration) in InfrastructureExtensions.
/// </summary>
internal sealed class LoggingEmailSender(ILogger<LoggingEmailSender> logger) : IEmailSender
{
    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Email to {To}: {Subject}", message.To, message.Subject);

        return Task.CompletedTask;
    }
}
