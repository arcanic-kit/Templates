namespace ModularMonolith.Notifications.Email;

/// <summary>
/// Sends emails. Only this module sends emails, so the abstraction lives here, not in a shared project: the event
/// handlers never depend on an email provider, and tests substitute it.
/// </summary>
internal interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
