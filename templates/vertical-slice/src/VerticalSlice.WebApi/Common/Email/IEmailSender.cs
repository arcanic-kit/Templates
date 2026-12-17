namespace VerticalSlice.WebApi.Common.Email;

/// <summary>
/// Sends emails. Declared in Common, in the application's terms, and implemented in Infrastructure/Email, so the
/// slices never depend on an email provider and tests substitute it.
/// </summary>
public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
