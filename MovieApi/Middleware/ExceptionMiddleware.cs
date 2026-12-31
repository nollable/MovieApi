using Microsoft.AspNetCore.Mvc;
using MovieApi.Core.Exceptions;

namespace MovieApi.Middleware;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context); // släpp vidare anropet genom resten av appen
        }
        catch (AppException ex) // ett av våra egna larm
        {
            // Förväntat fel (404, 409, 422 osv). Warning: inget kraschade, men värt att se.
            logger.LogWarning("{Method} {Path} gav {StatusCode}: {Message}",
                context.Request.Method, context.Request.Path, ex.StatusCode, ex.Message);
            await WriteProblemAsync(context, ex.StatusCode, ex.Title, ex.Message);
        }
        catch (Exception ex) // något vi inte räknat med, till exempel att databasen är nere
        {
            logger.LogError(ex, "Oväntat fel");
            await WriteProblemAsync(context, 500, "Serverfel", "Servern gråter.");
        }
    }

    private static Task WriteProblemAsync(HttpContext context, int status, string title, string detail)
    {
        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
    }
}