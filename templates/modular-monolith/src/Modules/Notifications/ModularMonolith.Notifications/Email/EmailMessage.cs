namespace ModularMonolith.Notifications.Email;

internal sealed record EmailMessage(string To, string Subject, string Body);
