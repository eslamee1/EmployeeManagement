using System.Reflection;
using System.Text.Json.Serialization;
using EmployeeManagement.API.Middleware;
using EmployeeManagement.Application;
using EmployeeManagement.Application.Configuration;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Infrastructure;
using EmployeeManagement.Infrastructure.Configuration;
using EmployeeManagement.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// --- Composition root -------------------------------------------------------
builder.Services.AddApplication();
builder.Services.AddInfrastructure(ResolveConnectionString(builder.Configuration));

// Payroll parameters are deployment configuration, not code. They are bound once and validated
// at startup so a typo can never produce a wrong salary at request time.
var payrollOptions = builder.Configuration
    .GetSection(PayrollOptions.SectionName)
    .Get<PayrollOptions>() ?? new PayrollOptions();

builder.Services.AddSingleton(payrollOptions);
builder.Services.AddSingleton<IPayrollConfigurationProvider, PayrollConfigurationProvider>();

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Enums travel as names ("Active"), never as opaque numbers.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
    });

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    // Model-binding failures use the same RFC 7807 shape as business validation failures.
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .ToDictionary(
                entry => entry.Key,
                entry => entry.Value!.Errors
                    .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage)
                        ? "The value is invalid."
                        : error.ErrorMessage)
                    .ToArray());

        var problem = new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred.",
            Detail = "See the errors field for details.",
            Instance = context.HttpContext.Request.Path
        };
        problem.Extensions["traceId"] = context.HttpContext.TraceIdentifier;

        // JsonResult fixes the media type regardless of the caller's Accept header. Its executor
        // serialises the runtime value type, so ValidationProblemDetails keeps its "errors" map.
        return new JsonResult(problem)
        {
            StatusCode = StatusCodes.Status400BadRequest,
            ContentType = "application/problem+json"
        };
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Employee Management & Payroll API",
        Version = "v1",
        Description =
            "Employee CRUD with server-side validation, pagination and filtering, plus monthly " +
            "payslip generation with configurable progressive tax brackets and social insurance. " +
            "Errors follow RFC 7807 Problem Details."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
    }
});

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddHealthChecks();

var app = builder.Build();

// --- Startup checks ---------------------------------------------------------
await using (var scope = app.Services.CreateAsyncScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    // Fail fast on invalid payroll configuration: an invalid payslip is worse than a down API.
    scope.ServiceProvider.GetRequiredService<IPayrollConfigurationProvider>()
        .GetConfiguration()
        .Validate();

    if (app.Configuration.GetValue("Database:AutoMigrate", true))
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await dbContext.Database.MigrateAsync();

        if (app.Configuration.GetValue("Database:Seed", true))
        {
            await DbSeeder.SeedAsync(dbContext, logger);
        }

        logger.LogInformation("Database migrated and ready.");
    }
}

// --- Pipeline ---------------------------------------------------------------
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Employee Management & Payroll API v1");
    options.DocumentTitle = "Employee Management API";
});

app.UseCors("Frontend");
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

static string ResolveConnectionString(IConfiguration configuration)
{
    return configuration.GetConnectionString("DefaultConnection")
           ?? throw new InvalidOperationException(
               "Connection string 'DefaultConnection' is missing. Set ConnectionStrings__DefaultConnection " +
               "or configure ConnectionStrings:DefaultConnection in appsettings.");
}

// Exposes the implicit Program class to integration tests if they are added later.
public partial class Program;
