using System.Diagnostics;
using Arcanic.Mediator.Abstractions;
using Arcanic.Mediator.Abstractions.Pipeline;
using Arcanic.Result;
using Microsoft.Extensions.Logging;

namespace CleanArchitecture.Application.Common.Behaviors;

/// <summary>
/// Logs every message the mediator dispatches, how long it took, and the errors of a failed <see cref="Result"/>.
/// A pipeline behavior is the place for such cross-cutting concerns, so handlers keep only their use case.
/// </summary>
public sealed class LoggingBehavior<TMessage, TResponse>(ILogger<LoggingBehavior<TMessage, TResponse>> logger)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    public async Task<TResponse> HandleAsync(TMessage message, PipelineDelegate<TResponse> next, CancellationToken cancellationToken = default)
    {
        var messageName = typeof(TMessage).Name;
        var startedAt = Stopwatch.GetTimestamp();

        var response = await next(cancellationToken);

        var elapsed = Stopwatch.GetElapsedTime(startedAt);

        if (response is Result { IsFailure: true } failure)
        {
            logger.LogWarning(
                "{MessageName} failed in {ElapsedMilliseconds} ms: {Errors}",
                messageName,
                elapsed.TotalMilliseconds,
                string.Join("; ", failure.Errors.Select(static error => error.Code)));
        }
        else
        {
            logger.LogInformation("{MessageName} handled in {ElapsedMilliseconds} ms", messageName, elapsed.TotalMilliseconds);
        }

        return response;
    }
}
