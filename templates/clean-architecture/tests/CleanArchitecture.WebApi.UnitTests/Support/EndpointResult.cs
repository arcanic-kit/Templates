using Arcanic.Endpoints;
using Arcanic.Endpoints.Responses;
using Arcanic.Result;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitecture.WebApi.UnitTests.Support;

/// <summary>Reads the status code and <see cref="ApiResponse{TData}"/> body an endpoint's result is sent with.</summary>
/// <remarks>
/// The result goes through the same result mapping and default response factory as in Program.cs, so a test checks
/// what the client gets without starting a server.
/// </remarks>
internal static class EndpointResult
{
    private static readonly IServiceProvider Services = BuildServices();

    public static int StatusCodeOf(Result result) =>
        Assert.IsAssignableFrom<IStatusCodeHttpResult>(ToHttpResult(result)).StatusCode ?? StatusCodes.Status200OK;

    public static ApiResponse<TData> BodyOf<TData>(Result<TData> result) =>
        Assert.IsType<ApiResponse<TData>>(Assert.IsAssignableFrom<IValueHttpResult>(ToHttpResult(result)).Value);

    private static IResult ToHttpResult(Result result)
    {
        var httpContext = new DefaultHttpContext { RequestServices = Services };
        var type = result.GetType();

        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Result<>))
        {
            var toHttpResult = typeof(ResultHttpExtensions).GetMethods()
                .Single(static method => method.Name == nameof(ResultHttpExtensions.ToHttpResult) && method.GetGenericArguments().Length == 1)
                .MakeGenericMethod(type.GetGenericArguments());

            return (IResult)toHttpResult.Invoke(null, [result, httpContext])!;
        }

        return result.ToHttpResult(httpContext);
    }

    private static ServiceProvider BuildServices()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddArcanicEndpoints().AddResultMapping();

        return services.BuildServiceProvider();
    }
}
