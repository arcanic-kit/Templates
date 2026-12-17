namespace CleanArchitecture.Application.Common.Email;

/// <summary>
/// Sends emails. Declared here, in the application's terms, and implemented by Infrastructure, so the use cases
/// never depend on an email provider and tests substitute it.
/// </summary>
public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
