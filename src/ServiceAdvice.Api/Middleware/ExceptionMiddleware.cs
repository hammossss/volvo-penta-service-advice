using Microsoft.AspNetCore.Mvc;
using ServiceAdvice.Api.Services;

namespace ServiceAdvice.Api.Middleware;

public sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ApiException exception)
        {
            await WriteProblemAsync(context, exception.StatusCode, exception.Message);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Ett oväntat fel inträffade.");
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError, "Ett oväntat fel inträffade.");
        }
    }

    private static Task WriteProblemAsync(HttpContext context, int status, string message)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = message
        });
    }
}
