using BlazorTutorial.Application.Interfaces;
using BlazorTutorial.Infrastructure.Persistence;
using BlazorTutorial.Infrastructure.Services;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorTutorial.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        var connectionString = configuration.GetConnectionString("OracleConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                "Connection string 'OracleConnection' is not configured. " +
                "Set it via 'dotnet user-secrets set \"ConnectionStrings:OracleConnection\" \"...\"' or the environment variable 'ConnectionStrings__OracleConnection'.");

        // 1. Dapper용 격리된 IDbConnectionFactory 등록
        services.AddSingleton<IDbConnectionFactory>(_ => new OracleDbConnectionFactory(connectionString));

        // 2. EF Core 10 IDbContextFactory 등록 (Blazor Circuit 멀티스레딩 안전성 확보)
        services.AddDbContextFactory<AppDbContext>(options =>
        {
            options.UseOracle(connectionString);
        });

        // 3. 비즈니스 서비스 등록
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IAssetService, AssetService>();
        services.AddScoped<IWorkOrderService, WorkOrderService>();
        services.AddScoped<ITelemetryService, TelemetryService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IBoardService, BoardService>();

        return services;
    }
}
