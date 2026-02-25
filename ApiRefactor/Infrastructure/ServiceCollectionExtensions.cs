using ApiRefactor.Application;
using ApiRefactor.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace ApiRefactor.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddWaveDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
            services.AddDbContext<WaveDbContext>((serviceProvider, options) =>
            {
                var databaseOptions = serviceProvider.GetRequiredService<IOptions<DatabaseOptions>>().Value;
                options.UseSqlite(databaseOptions.ConnectionString);
            });
            services.AddScoped<IWaveRepository, SqliteWaveRepository>();
            services.AddScoped<IWaveService, WaveService>();
            return services;
        }
    }
}
