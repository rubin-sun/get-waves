using ApiRefactor.Domain;

namespace ApiRefactor.Application.Abstractions
{
    public interface IWaveCommandRepository
    {
        Task UpsertAsync(Wave wave);
    }
}
