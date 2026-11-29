using EmployeeManagement.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {

        }
        catch (Exception exception)
        {
            await HandleAsync(context, exception);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        if (context.Response.HasStarted)
        {
            _logger.LogError(exception, "Unhandled exception after the response had already started.");
            return;
        }

        var problem = Map(exception, context);

        if (problem.Status >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception while processing {Method} {Path}.",
                context.Request.Method, context.Request.Path);
        }
        else
        {
            _logger.LogWarning("Request {Method} {Path} failed with {Status}: {Title}",
                context.Request.Method, context.Request.Path, problem.Status, problem.Title);
        }

        context.Response.Clear();
        context.Response.StatusCode = problem.Status!.Value;
        context.Response.ContentType = "application/problem+json";

        if (problem is ValidationProblemDetails validationProblem)
        {
            await context.Response.WriteAsJsonAsync(
                validationProblem,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: context.RequestAborted);
        }
        else
        {
            await context.Response.WriteAsJsonAsync(
                problem,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: context.RequestAborted);
        }
    }

    private static ProblemDetails Map(Exception exception, HttpContext context)
    {
        ProblemDetails problem;

        if (exception is DuplicateEmailException duplicateEmail)
        {

            problem = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Email already in use.",
                Detail = duplicateEmail.Message
            };
            problem.Extensions["errors"] = new Dictionary<string, string[]>
            {
                ["email"] = new[] { duplicateEmail.Message }
            };
        }
        else
        {
            problem = exception switch
            {
            ValidationException validation => new ValidationProblemDetails(
                validation.Errors.ToDictionary(pair => pair.Key, pair => pair.Value))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "One or more validation errors occurred.",
                Detail = "See the errors field for details."
            },

            UnauthorizedException unauthorized => new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Authentication failed.",
                Detail = unauthorized.Message
            },

            EmployeeNotFoundException notFound => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Employee not found.",
                Detail = notFound.Message
            },

            NotFoundException notFound => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Not found.",
                Detail = notFound.Message
            },

            ConflictException conflict => CreateConflictProblem(conflict),

            InactiveEmployeeException inactive => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Employee is inactive.",
                Detail = inactive.Message
            },

            InvalidPayrollConfigurationException configuration => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Payroll configuration is invalid.",

                Detail = configuration.Message
            },

            DbUpdateException => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "The request conflicts with an existing record.",
                Detail = "The data could not be saved because it violates a database constraint."
            },

            DomainException domain => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "The request could not be processed.",
                Detail = domain.Message
            },

            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An unexpected error occurred.",
                Detail = "The server could not complete the request. Please try again later."
            }
            };
        }

        problem.Instance = context.Request.Path;
        problem.Extensions["traceId"] = context.TraceIdentifier;

        return problem;
    }

    private static ProblemDetails CreateConflictProblem(ConflictException conflict)
    {
        if (conflict.Errors.Count > 0)
        {
            return new ValidationProblemDetails(conflict.Errors.ToDictionary(p => p.Key, p => p.Value))
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Conflict.",
                Detail = conflict.Message
            };
        }

        return new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Conflict.",
            Detail = conflict.Message
        };
    }
}
