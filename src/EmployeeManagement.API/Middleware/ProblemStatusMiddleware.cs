using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Middleware;

public sealed class ProblemStatusMiddleware
{
    private readonly RequestDelegate _next;

    public ProblemStatusMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        await _next(context);

        if (context.Response.StatusCode is not (401 or 403) || context.Response.HasStarted)
        {
            return;
        }

        var status = context.Response.StatusCode;
        var preservedHeaders = context.Response.Headers
            .Where(header => !header.Key.StartsWith("Content-", StringComparison.OrdinalIgnoreCase)
                             && !string.Equals(
                                 header.Key,
                                 "Transfer-Encoding",
                                 StringComparison.OrdinalIgnoreCase))
            .ToArray();

        context.Response.Clear();
        context.Response.StatusCode = status;

        foreach (var header in preservedHeaders)
        {
            context.Response.Headers[header.Key] = header.Value;
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = status == StatusCodes.Status401Unauthorized
                ? "Authentication is required."
                : "You do not have permission to perform this action.",
            Detail = status == StatusCodes.Status401Unauthorized
                ? "Provide a valid Bearer token in the Authorization header."
                : "Your role is not allowed to access this resource.",
            Instance = context.Request.Path
        };
        problem.Extensions["traceId"] = context.TraceIdentifier;

        await context.Response.WriteAsJsonAsync(
            problem,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: context.RequestAborted);
    }
}
