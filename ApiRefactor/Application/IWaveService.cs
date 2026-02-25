using ApiRefactor.Contracts;
using ApiRefactor.Models;

namespace ApiRefactor.Application
{
    public interface IWaveService
    {
        Waves GetWavesWithPagination(DateTime? lastWaveDate, int? lastWaveId, int limit);
        Wave? GetWaveById(Guid id);
        void UpsertWave(UpsertWaveCommand command);
    }
}
