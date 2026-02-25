using ApiRefactor.Application.Commands.UpsertWave;
using ApiRefactor.Application.Queries.GetWaveById;
using ApiRefactor.Application.Queries.GetWaves;
using Microsoft.Extensions.DependencyInjection;

namespace ApiRefactor.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IGetWavesQueryHandler, GetWavesQueryHandler>();
            services.AddScoped<IGetWaveByIdQueryHandler, GetWaveByIdQueryHandler>();
            services.AddScoped<IUpsertWaveCommandHandler, UpsertWaveCommandHandler>();
            return services;
        }
    }
}
