using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SAMS.Application.Interfaces;
using SAMS.Application.Services;
using SAMS.Core.Interfaces;
using SAMS.Infrastructure.Authentication;
using SAMS.Infrastructure.ExternalServices;
using SAMS.Infrastructure.PrismaClient;

namespace SAMS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<PrismaServiceOptions>(
            configuration.GetSection(PrismaServiceOptions.SectionName));
        services.Configure<JwtSettings>(
            configuration.GetSection(JwtSettings.SectionName));

        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        services.AddScoped<IHealthService, HealthService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IAuthService, AuthService>();

        services.AddHttpClient<IPrismaApiClient, PrismaApiClient>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<PrismaServiceOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds > 0 ? options.TimeoutSeconds : 30);

            if (!string.IsNullOrWhiteSpace(options.ServiceAuthSecret))
            {
                client.DefaultRequestHeaders.Remove("X-Service-Key");
                client.DefaultRequestHeaders.Add("X-Service-Key", options.ServiceAuthSecret);
            }
        });

        return services;
    }
}

