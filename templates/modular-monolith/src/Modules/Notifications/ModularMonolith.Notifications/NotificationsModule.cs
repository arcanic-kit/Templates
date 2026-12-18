using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModularMonolith.Notifications.Email;

namespace ModularMonolith.Notifications;

/// <summary>
/// The Notifications module's entry point: the only public type of the module. The host calls
/// <see cref="AddNotificationsModule"/>, and scans <see cref="Assembly"/> for the module's event handlers.
/// </summary>
public static class NotificationsModule
{
    public static System.Reflection.Assembly Assembly => typeof(NotificationsModule).Assembly;

    public static IHostApplicationBuilder AddNotificationsModule(this IHostApplicationBuilder builder)
    {
        // Stateless, so one instance serves every request.
        builder.Services.AddSingleton<IEmailSender, LoggingEmailSender>();

        return builder;
    }
}
