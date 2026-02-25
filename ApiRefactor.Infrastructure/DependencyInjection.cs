using ApiRefactor.Application.Abstractions;
using ApiRefactor.Infrastructure.Configuration;
using ApiRefactor.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
        services.AddDbContext<WaveDbContext>((serviceProvider, options) =>
        {
            var databaseOptions = serviceProvider.GetRequiredService<IOptions<DatabaseOptions>>().Value;
            options.UseSqlite(databaseOptions.ConnectionString);
        });
        services.AddScoped<SqliteWaveRepository>();
        services.AddScoped<IWaveQueryRepository>(sp => sp.GetRequiredService<SqliteWaveRepository>());
        services.AddScoped<IWaveCommandRepository>(sp => sp.GetRequiredService<SqliteWaveRepository>());
        return services;
    }
}
