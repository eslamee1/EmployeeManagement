using EmployeeManagement.Application.Auth;
using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Interfaces;
using EmployeeManagement.Infrastructure.Auth;
using EmployeeManagement.Infrastructure.Configuration;
using EmployeeManagement.Infrastructure.Persistence;
using EmployeeManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        AuthOptions authOptions)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "The database connection string is missing. Set ConnectionStrings__DefaultConnection " +
                "or configure ConnectionStrings:DefaultConnection in appsettings.");
        }

        authOptions.Validate();

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
                sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IUserStore, DbUserStore>();
        services.AddScoped<IAdminStore, AdminStore>();
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton(authOptions);
        services.AddSingleton<ITokenGenerator, JwtTokenGenerator>();

        return services;
    }
}
