using ApiRefactor.Application;
using ApiRefactor.Repositories;

namespace ApiRefactor.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddWaveDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<DatabaseOptions>(configuration.GetSection(DatabaseOptions.SectionName));
            services.AddScoped<ISqliteConnectionFactory, SqliteConnectionFactory>();
            services.AddScoped<IWaveRepository, SqliteWaveRepository>();
            services.AddScoped<IWaveService, WaveService>();
            return services;
        }
    }
}
