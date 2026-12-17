using Arcanic.Mediator;
using Arcanic.Mediator.Command.DependencyInjection;
using Arcanic.Mediator.Query.DependencyInjection;
using Arcanic.Mediator.Request.Abstractions;
using Arcanic.Mediator.Request.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitecture.WebApi.UnitTests.Support;

/// <summary>Builds a real <see cref="IMediator"/> that dispatches to one handler, usually a substitute.</summary>
/// <remarks>
/// Rather than stubbing <see cref="IMediator.SendAsync{TResponse}"/>, an endpoint test substitutes the handler: the
/// request goes through the library's real dispatch, and the test can assert on the exact command or query the
/// endpoint built.
/// </remarks>
internal static class MediatorFactory
{
    public static IMediator ForHandler<THandler>(THandler handler) where THandler : class
    {
        var services = new ServiceCollection();
        var builder = services.AddArcanicMediator();
        builder.ServiceRegistrar.RegisterRequestRequiredServices();
        builder.ServiceRegistrar.RegisterCommandRequiredServices();
        builder.ServiceRegistrar.RegisterQueryRequiredServices();
        services.AddSingleton(handler);

        return services.BuildServiceProvider().GetRequiredService<IMediator>();
    }
}
